using System;
using System.Drawing;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;

public class Alif : Bot
{
    private bool movingForward;
    private int arahHindar = 1;

    static void Main(string[] args)
    {
        new Alif().Start();
    }

    Alif() : base(BotInfo.FromFile("Alif.json")) { }

    public override void Run()
    {
        BodyColor = Color.Gray;
        TurretColor = Color.DarkGray;
        RadarColor = Color.Red;
        BulletColor = Color.Orange;
        ScanColor = Color.LightBlue;

        movingForward = true;

        while (IsRunning)
        {
            // Bergerak jauh ke depan sambil membentuk pola lincah
            SetForward(40000);
            movingForward = true;

            SetTurnRight(90);

            // Gun berputar untuk mendeteksi musuh
            SetTurnGunRight(360);

            WaitFor(new TurnCompleteCondition(this));

            // Belok ke arah sebaliknya
            SetTurnLeft(180);
            SetTurnGunRight(360);

            WaitFor(new TurnCompleteCondition(this));

            // Belok lagi agar pola gerak tidak lurus
            SetTurnRight(180);
            SetTurnGunRight(360);

            WaitFor(new TurnCompleteCondition(this));
        }
    }

    public override void OnScannedBot(ScannedBotEvent e)
    {
        double jarak = DistanceTo(e.X, e.Y);

        // Menembak dengan pola seperti Fire
        // Dekat dan energi masih banyak = tembak kuat
        if (jarak < 150 && Energy > 40)
        {
            Fire(3);
        }
        else if (jarak < 350)
        {
            Fire(2);
        }
        else
        {
            Fire(1);
        }

        // Scan ulang agar target tidak mudah hilang
        Rescan();
    }

    public override void OnHitByBullet(HitByBulletEvent e)
    {
        // Menghindar saat terkena tembakan
        arahHindar *= -1;

        if (arahHindar == 1)
        {
            TurnRight(90);
            Forward(150);
        }
        else
        {
            TurnLeft(90);
            Back(150);
        }

        Rescan();
    }

    public override void OnHitWall(HitWallEvent e)
    {
        // Balik arah saat mengenai tembok
        ReverseDirection();
    }

    public override void OnHitBot(HitBotEvent e)
    {
        // Jika menabrak bot, arahkan senjata tepat ke musuh seperti Fire
        var direction = DirectionTo(e.X, e.Y);
        var gunBearing = NormalizeRelativeAngle(direction - GunDirection);
        TurnGunLeft(gunBearing);

        // Tembak kuat
        Fire(3);

        // Jika sedang menyeruduk, balik arah
        if (e.IsRammed)
        {
            ReverseDirection();
        }
    }

    public void ReverseDirection()
    {
        if (movingForward)
        {
            SetBack(40000);
            movingForward = false;
        }
        else
        {
            SetForward(40000);
            movingForward = true;
        }
    }
}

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


