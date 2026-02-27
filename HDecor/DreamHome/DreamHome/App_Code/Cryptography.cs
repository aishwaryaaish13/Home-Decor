using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DreamHome.App_Code
{
    public class Cryptography
    {
       public string EncryptMyPassword(string plaintext)
        { 
            string cyperText=string.Empty;
            int ASCII;
            char Newch;
            foreach(char ch in plaintext)
            {
                ASCII = ch;
                if (ASCII >= 65 && ASCII <= 90)
                    ASCII = 65 - ASCII + 90;
                else if (ASCII >= 97 && ASCII <= 122)
                    ASCII = 65 - ASCII + 122;
                else if (ASCII >= 48 && ASCII <= 57)
                    ASCII = ASCII + 1;
                Newch = (char)ASCII;
                cyperText = cyperText + Newch;

                

            }
            return cyperText;
        }
    }
}