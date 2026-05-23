using System;
using System.Drawing;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;

public class MANIAa : Bot
{
    bool movingForward;
    int moveDir = 1;

    static void Main(string[] args)
    {
        new MANIAa().Start();
    }

    MANIAa() : base(BotInfo.FromFile("MANIAa.json")) { }

    public override void Run()
    {
        // warna bot
        BodyColor = Color.Purple;
        TurretColor = Color.DarkGray;
        RadarColor = Color.Black;
        BulletColor = Color.Red;
        ScanColor = Color.Purple;

        movingForward = true;

        while (IsRunning)
        {
            // jika dekat dinding, bot menghindar
            if (X < 100 || X > ArenaWidth - 100 || Y < 100 || Y > ArenaHeight - 100)
            {
                ReverseDirection();
                SetTurnRight(90);
            }
            else
            {
                // bergerak maju sambil belok agar tidak kaku
                SetForward(120);
                SetTurnRight(25 * moveDir);

                // memutar senjata untuk scan musuh
                SetTurnGunRight(360);
            }
            // tunggu sampai belok selesai
            WaitFor(new TurnCompleteCondition(this));
        }
    }

    public override void OnScannedBot(ScannedBotEvent e)
    {
        // menghitung jarak musuh dari posisi bot
        double distance = Math.Sqrt(Math.Pow(e.X - X, 2) + Math.Pow(e.Y - Y, 2));

        // greedy: pilih power tembakan berdasarkan energi dan jarak musuh
        if (Energy < 20)
        {
            Fire(1); // hemat energi
        }
        else if (distance < 80)
        {
            Fire(3);          // musuh sangat dekat, tembak kuat
            SetForward(180);  // rush/pressure untuk tabrak
        }
        else if (distance < 150)
        {
            Fire(2);          // jarak menengah dekat
            SetTurnRight(15 * moveDir);
        }
        else if (distance < 350)
        {
            Fire(2);
            SetForward(120 * moveDir);
        }
        else
        {
            Fire(1);          // musuh jauh, hemat energi
            SetForward(150);
        }

        // ubah arah berkala supaya gerakan tidak mudah ditebak
        if (TurnNumber % 12 == 0)
        {
            moveDir *= -1;
        }
        Rescan();
    }

    public override void OnHitByBullet(HitByBulletEvent e)
    {
        // jika terkena peluru, langsung ubah arah untuk menghindar
        moveDir *= -1;
        SetTurnRight(70 * moveDir);
        SetForward(130 * moveDir);
        Rescan();
    }

    public override void OnHitBot(HitBotEvent e)
    {
        // saat menabrak bot, tembak kuat lalu mundur/reposition
        double direction = DirectionTo(e.X, e.Y);
        double gunBearing = NormalizeRelativeAngle(direction - GunDirection);

        TurnGunLeft(gunBearing);
        Fire(3);
        SetBack(100);
        SetTurnRight(90);
        Go();
    }

    public override void OnHitWall(HitWallEvent e)
    {
        // jika menabrak dinding, balik arah
        ReverseDirection();
        SetTurnRight(90);
        Go();
    }

    public void ReverseDirection()
    {
        // fungsi untuk mengganti arah maju/mundur
        if (movingForward)
        {
            SetBack(250);
            movingForward = false;
        }
        else
        {
            SetForward(250);
            movingForward = true;
        }
    }
}

// class untuk mengecek apakah belokan sudah selesai
public class TurnCompleteCondition : Condition
{
    private readonly Bot bot;

    public TurnCompleteCondition(Bot bot)
    {
        this.bot = bot;
    }

    public override bool Test()
    {
        return bot.TurnRemaining == 0;
    }
}