using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

public class MakeCaptcha
{
    public static Bitmap CreateImage(int width, int height, out string captcha)
    {
        Random rnd = new Random();
        Bitmap result = new Bitmap(width, height);
        Brush[] colors = { Brushes.Black, Brushes.Red, Brushes.RoyalBlue, Brushes.Green };

        Graphics g = Graphics.FromImage((Image)result);
        g.Clear(Color.Gray);

        char symbol;
        string alphabet = "1234567890QWERTYUIOPASDFGHJKLZXCVBNM";
        captcha = "";
        int h = 30;

        // 1. Цикл отрисовки символов и линий
        for (int i = 0; i < 5; ++i)
        {
            int size = rnd.Next(10, h);
            symbol = alphabet[rnd.Next(alphabet.Length)];
            captcha += symbol;

            int Ypos = rnd.Next(height - size - 20);
            int Xpos = rnd.Next(i * h, (i + 1) * h - size);

            g.DrawString(symbol.ToString(),
                new Font("Arial", size),
                colors[rnd.Next(colors.Length)],
                new PointF(Xpos, Ypos));

            Pen skyBluePen = new Pen(colors[rnd.Next(colors.Length)]);
            skyBluePen.Width = rnd.Next(2, 5);

            if (i % 2 == 0)
            {
                g.DrawLine(skyBluePen,
                    new Point(Xpos + 5, Ypos + 5),
                    new Point(Xpos + size + 5, Ypos + size + 5));
            }
        }

        // 2. Цикл отрисовки точек (вынесен за пределы первого цикла)
        // Используем другие имена переменных (x и y), чтобы не было ошибки CS0136
        for (int x = 0; x < width; ++x)
        {
            for (int y = 0; y < height; ++y)
            {
                if (rnd.Next() % 20 == 0)
                    result.SetPixel(x, y, Color.White);
            }
        }

        // 3. Возврат результата (вынесен в самый конец, ошибка CS0161 исчезнет)
        return result;
    }
}

