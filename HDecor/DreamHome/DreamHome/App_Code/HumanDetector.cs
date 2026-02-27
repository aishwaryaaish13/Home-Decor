using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;

namespace DreamHome.App_Code
{
    public class HumanDetector
    {


        string GenerateRandomCode()
        {
            string Code = string.Empty;
            char ch;
            Random r = new Random();
            ch = (char)r.Next(65, 90);
            Code = Code + ch;
            ch = (char)r.Next(70, 88);
            Code = Code + ch;
            ch = (char)r.Next(49, 57);
            Code = Code + ch;
            ch = (char)r.Next(100, 122);
            Code = Code + ch;
            ch = (char)r.Next(75, 90);
            Code = Code + ch;
            ch = (char)r.Next(97, 115);
            Code = Code + ch;
            int n = r.Next(1, 50);
            if (n % 2 == 0)
            {
                if (n > 25)
                    ch = (char)r.Next(70, 90);
                else
                    ch = (char)r.Next(50, 57);
                Code = Code + ch;
            }
            return Code;
        }
        internal string[] GetRandomCodeAndImage()
        {
            Bitmap bmp = new Bitmap(150, 40);
            SolidBrush blackBrush = new SolidBrush(Color.Black);
            Pen LightPinkPen = new Pen(Color.LightPink);
            Font f = new Font("Cursive", 22, FontStyle.Strikeout, GraphicsUnit.Pixel);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            g.DrawRectangle(LightPinkPen, 2, 2, 145, 34);
            string code = GenerateRandomCode();
            g.DrawString(code, f, blackBrush, 15, 8);
            g.Flush();
            //Saving Image in Server....
            string fpath = HttpContext.Current.Server.MapPath("/Content/CaptchaImages");
            if (!Directory.Exists(fpath))
                Directory.CreateDirectory(fpath);
            string FileName = Path.GetRandomFileName() + ".jpg";
            bmp.Save(fpath + "/" + FileName, ImageFormat.Jpeg);
            // Arranging Values to return;
            string[] arr = new string[2];
            arr[0] = code;
            arr[1] = FileName;
            return arr;

        }
    }
}