using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;

namespace DreamHome.App_Code
{
    internal class EmailSender
    {
        string MyEmailId, MyEmailPassCode;
        public EmailSender() 
        {
            MyEmailId = "er.akash146@gmail.com";
            MyEmailPassCode = "xbqamvtjgqishzmr";
        }
        internal bool SendMyEmail(string SendTo,string Subject,string Message)
        {
            try
            {
                // Setting protocol
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                smtp.UseDefaultCredentials = false;
                NetworkCredential nc = new NetworkCredential
                (MyEmailId, MyEmailPassCode);
                smtp.Credentials = nc;
                smtp.EnableSsl = true;
                //Setting MailMessage
                MailMessage msg = new MailMessage();
                MailAddress maFrom = new MailAddress(MyEmailId);
                MailAddress maTo = new MailAddress(SendTo);
                msg.Sender = maFrom;
                msg.To.Add(maTo);
                msg.Subject=Subject;
                msg.From = maFrom;
                Message = Message + "\n\nThanks & Regards-\nHome Decor Team\n Contact No: +91-9876543210";
                msg.Body = Message;
                smtp.Send(msg);
                return true;
            }
            catch 
            {
                return false;
            }
        }
    }
}
