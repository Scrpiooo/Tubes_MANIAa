using System;
using System.Drawing;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;

public class bot1 : Bot
{
    // penanda apakah bot sedang maju
    bool movingForward;

    // method utama saat bot dijalankan
    static void Main(string[] args)
    {
        new bot1().Start();
    }

    // membaca file json bot
    bot1() : base(BotInfo.FromFile("bot1.json")) { }

    // perilaku utama bot
    public override void Run()
    {
        BodyColor = Color.Blue;

        movingForward = true;

        // loop selama bot masih hidup
        while (IsRunning)
        {
            // kalau dekat tembok arena
            if (X < 80 || X > ArenaWidth - 80 || Y < 80 || Y > ArenaHeight - 80)
            {
                ReverseDirection(); // balik arah
                SetTurnRight(90); // belok supaya tidak nabrak
            }
            else
            {
                // gerak maju terus
                SetForward(40000);

                // belok sedikit terus supaya gerak lebih smooth
                SetTurnRight(25);

                // scan arena
                TurnGunRight(360);
            }

            // tunggu sampai belok selesai
            WaitFor(new TurnCompleteCondition(this));
        }
    }

    // saat melihat musuh
    public override void OnScannedBot(ScannedBotEvent e)
    {
        // hitung jarak musuh dari posisi bot
        double distance = Math.Sqrt(Math.Pow(e.X - X, 2) + Math.Pow(e.Y - Y, 2));

        // kalau energi rendah, hemat peluru
        if (Energy < 20)
        {
            Fire(1);
        }

        // kalau musuh dekat banget, agresif
        else if (distance < 80)
        {
            Fire(3);
            SetForward(150); // maju untuk pressure/tabrak
        }

        // kalau jarak menengah
        else if (distance < 150)
        {
            Fire(2);
        }

        // kalau jauh
        else
        {
            Fire(1);
        }
    }

    // kalau nabrak bot lain
    public override void OnHitBot(HitBotEvent e)
    {
        // mundur lalu ubah arah
        SetBack(100);
        SetTurnRight(90);
    }

    // kalau tetap kena tembok
    public override void OnHitWall(HitWallEvent e)
    {
        ReverseDirection();
        SetTurnRight(90);
    }

    // fungsi buat ganti arah maju/mundur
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