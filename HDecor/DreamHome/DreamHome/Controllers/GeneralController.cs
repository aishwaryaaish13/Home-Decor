using DreamHome.App_Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DreamHome.Models;
using System.IO;

namespace DreamHome.Controllers
{
    public class GeneralController : Controller
    {

        static string[] CodeAndImage = new string[2];
        HomeDecorDBEntities db= new HomeDecorDBEntities();
        [NonAction]

        void ShowNewCaptcha()
        {
            HumanDetector hd = new HumanDetector();
            CodeAndImage = hd.GetRandomCodeAndImage();
            ViewBag.Image = CodeAndImage[1];
        }
        public JsonResult GetCaptcha()
        {
            ShowNewCaptcha();
            return Json(CodeAndImage[1], JsonRequestBehavior.AllowGet);
        }
        [NonAction]
        void LoadNotifications()
        {
            List<NotificationMaster> LstNm = db.NotificationMasters.OrderByDescending(x => x.Notification_Id).Take(5).ToList();
            ViewBag.Notification = LstNm;
        }
        public ActionResult Index()
        {
            LoadNotifications();
            return View();
        }
        
        [HttpPost]
        public ActionResult SaveEnquiry(EnquiryMaster em)
        {
            string msg = "";
            try
            {
                em.Enquiry_DT = DateTime.Now;
                db.EnquiryMasters.Add(em);
                db.SaveChanges();
                msg = "Thanks for contacting us.We will contact you soon!";
            }
            catch
            {
                msg = "Sorry!unable to save the record of enquiry";
            }
            TempData["eq"] = msg;
            return RedirectToAction("Index");
        }
        public ActionResult AboutUs()
        {
            return View();
        }
        public ActionResult Developers()
        {

            return View();

        }
        public ActionResult NewDesign()
        {
            List<UploadMaster> lm = db.UploadMasters.OrderByDescending(x => x.Upload_DT).Take(5).ToList();

            return View(lm);
        }
        public ActionResult ContactUs()
        {
            return View();
        }
        public ActionResult SignUp()
        {
            ShowNewCaptcha();
            return View();
        }
        [HttpPost]
        public ActionResult SignUp(ClientMaster cm,string TxtCaptcha)
        {
            string msg = string.Empty;
            if (TxtCaptcha == CodeAndImage[0])
            {
                string upass, cpass;
                upass = Request["Upass"];
                cpass = Request["Cpass"];
                if (upass == cpass)
                {
                    HttpPostedFileBase myfile = Request.Files["UserPic"];
                    bool IsFileError = false;
                    string PicName = string.Empty;
                    if (myfile != null)
                    {
                        if (myfile.ContentLength > 0)
                        {
                            PicName = Path.GetRandomFileName() + myfile.FileName;
                            string FileType = PicName.Substring(PicName.LastIndexOf(".")).ToUpper();
                            if (FileType == ".JPG" || FileType == ".JPEG" || FileType == ".PNG")
                            {
                                string PicPath = Server.MapPath("/Content/UserPics");
                                if (!Directory.Exists(PicPath)) Directory.CreateDirectory(PicPath);
                                myfile.SaveAs(PicPath + "/" + PicName);
                            }
                            else
                            {
                                msg = "Please Choose a valid image file for Profile picture.";
                                IsFileError = true;
                            }
                        }
                    }
                    if (IsFileError == false)
                    {
                        // ARRANGING values to save in USermaster table
                        try
                        {
                            cm.Reg_Dt = DateTime.Now;
                            cm.Img_File = PicName;
                            db.ClientMasters.Add(cm);
                            db.SaveChanges();
                            LoginMaster lm = new LoginMaster();
                            Cryptography cg = new Cryptography();
                            lm.pass = cg.EncryptMyPassword(upass);
                            lm.UserId = cm.Email_Id;
                            lm.UserType = "Client";
                            db.LoginMasters.Add(lm);
                            db.SaveChanges();
                            msg = "Congratulations! You are Registered Successfully.";
                            EmailSender es = new EmailSender();
                            string emsg = "Hello " + cm.Name + ".\n\nWelcome to Home Decor. Thanks for Showing Trust in Our Services.Your Account is Created Successfully";
                            es.SendMyEmail(cm.Email_Id, "Greetings From Home Decor", emsg);
                        }
                        catch
                        {
                            msg = "!Sorry Due to some technical errors; we are unable to process your REquest.";
                        }
                    }
                }
                else
                {
                    msg = "Password and confirm password must be same.";
                }
            }
            else
            {
                msg = "Invalid Captcha code. Please try again.";
            }
            ViewBag.Message = msg;
            ShowNewCaptcha();
            return View();
        }
        public ActionResult LogIn()
        {
            return View();

        }
        [HttpPost]
        public ActionResult LogIn(LoginMaster lm)
        {
            Cryptography cg = new Cryptography();
            lm.pass = cg.EncryptMyPassword(lm.pass);
            LoginMaster lgdb = db.LoginMasters.SingleOrDefault(x => x.UserId == lm.UserId && x.pass == lm.pass && x.UserType == lm.UserType);
            if (lgdb != null)
            {
                if (lm.UserType == "CLIENT")
                {
                    Session["userId"] = lm.UserId;
                    return RedirectToAction("Index", "Client");

                }
                else
                {
                    if (lm.UserType == "ADMIN")
                    {    
                        Session["adminid"] = lm.UserId;
                    return RedirectToAction("Dashboard", "Admin");

                }

                }
            }
            else
            {
                ViewBag.Result = "Invalid UserID And Password.";
            }
                return View();

            
        }
    }
}