using System;
using System.Drawing;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;

public class MyBotGw : Bot
{
    double enemyX, enemyY, enemySpeed, enemyDirection;
    bool enemyFound = false;
    int moveDir = 1;
    Random rand = new Random();

    static void Main(string[] args) {
        new MyBotGw().Start();
    }

    MyBotGw() : base(BotInfo.FromFile("MyBotGw.json")) { }

    public override void Run()
    {
        // Custom warna
        BodyColor = Color.Red;
        TurretColor = Color.DarkRed;
        RadarColor = Color.Black;
        BulletColor = Color.Green;
        ScanColor = Color.Yellow;

        // Memisahkan gerakan body, gun, dan radar agar bisa bergerak bersamaan secara independen
        AdjustGunForBodyTurn = true;
        AdjustRadarForGunTurn = true;
        AdjustRadarForBodyTurn = true;

        // LOOP UTAMA: Harus terus berjalan mandiri
        while (IsRunning)
        {
            if (!enemyFound)
            {
                // JIKA MUSUH BELUM KETEMU: Radar WAJIB berputar terus mencari
                SetTurnRadarRight(360);
            }
            else
            {
                // RESET STATE: Jika dalam beberapa turn musuh hilang dari radar, 
                // kita paksa cari lagi di turn berikutnya
                enemyFound = false;
            }

            // Gerakan acak berkala di loop utama agar bot tidak diam saat mencari musuh
            if (TurnNumber % 15 == 0)
            {
                moveDir *= -1;
                SetTurnRight(15 + rand.Next(25));
                SetForward(100 * moveDir);
            }

            Go(); // Eksekusi perintah per-turn
        }
    }

    public override void OnScannedBot(ScannedBotEvent e)
    {
        enemyFound = true; // Kunci status musuh ditemukan

        enemyX = e.X;
        enemyY = e.Y;
        enemySpeed = e.Speed;
        enemyDirection = e.Direction;

        double dist = DistanceTo(enemyX, enemyY);
        double absBearing = DirectionTo(enemyX, enemyY);

        // 1. 🔥 RADAR LOCK (Langsung mengunci posisi musuh agar tidak loss)
        double radarTurn = NormalizeRelativeAngle(absBearing - RadarDirection);
        SetTurnRadarRight(radarTurn * 2.0); // Overshoot x2 agar radar bolak-balik mengunci target

        // 2. 🔥 GREEDY TARGETING WITH LINEAR PREDICTION (Derajat ke Radian Fix)
        double power = Math.Min(3.0, 750.0 / dist);
        if (Energy < 20) power = 1.0; 

        if (dist < 120)
        {
            // Jarak dekat langsung arahkan meriam dan tembak maksimum
            double gunTurn = NormalizeRelativeAngle(absBearing - GunDirection);
            SetTurnGunRight(gunTurn);
            if (Math.Abs(gunTurn) < 5) Fire(3.0);
        }
        else
        {
            // Prediksi masa depan posisi musuh (Linear Predictive)
            double bulletSpeed = 20 - 3 * power;
            double time = dist / bulletSpeed;

            // Konversi e.Direction (Derajat) ke Radian untuk Math C#
            double enemyRad = enemyDirection * (Math.PI / 180.0);
            double futureX = enemyX + Math.Cos(enemyRad) * enemySpeed * time;
            double futureY = enemyY + Math.Sin(enemyRad) * enemySpeed * time;

            // Batasi kalkulasi agar tidak membidik di luar tembok arena
            futureX = Math.Max(18, Math.Min(ArenaWidth - 18, futureX));
            futureY = Math.Max(18, Math.Min(ArenaHeight - 18, futureY));

            double aim = DirectionTo(futureX, futureY);
            double gunTurn = NormalizeRelativeAngle(aim - GunDirection);

            SetTurnGunRight(gunTurn);

            if (Math.Abs(gunTurn) < 7)
                Fire(power);
        }

        // 3. 🔥 GACOR MOVEMENT (Orbiting / Circle Strafing)
        double moveAngle;
        if (dist > 350)
        {
            // Jika musuh terlalu jauh, langsung kejar secara agresif (Greedy)
            moveAngle = NormalizeRelativeAngle(absBearing - Direction);
            SetTurnRight(moveAngle);
            SetForward(140 * moveDir);
        }
        else
        {
            // Jika dekat, muterin musuh (90 derajat dari posisi musuh) sambil maju mundur zig-zag
            moveAngle = NormalizeRelativeAngle(absBearing + 90 - (25 * moveDir));
            SetTurnRight(moveAngle);
            SetForward(120 * moveDir);
        }

        // Ganti arah maju-mundur secara berkala saat bertarung agar musuh bingung
        if (TurnNumber % 12 == 0)
        {
            moveDir *= -1;
        }

        // WAJIB ADA GO() DI SINI: Memastikan setiap kali musuh terscan, 
        // bot langsung bereaksi melakukan kalkulasi di atas tanpa nunggu loop Run() selesai.
        Go(); 
    }

    public override void OnHitByBullet(HitByBulletEvent e)
    {
        // Kabur/menghindar secara instan saat terkena tembakan
        moveDir *= -1;
        SetTurnRight(60 + rand.Next(40));
        SetForward(130 * moveDir);
        Go();
    }

    public override void OnHitWall(HitWallEvent e)
    {
        // Keluar dari dinding instan
        moveDir *= -1;
        SetTurnRight(85 * moveDir);
        SetForward(110 * moveDir);
        Go();
    }

    public override void OnHitBot(HitBotEvent e)
    {
        // Ram musuh! Mundur dikit langsung tembak mati
        moveDir *= -1;
        SetForward(60 * moveDir);
        Fire(3.0); 
        Go();
    }
}