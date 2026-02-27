using DreamHome.App_Code;
using DreamHome.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DreamHome.Controllers
{
    [AuthorizeSession]
    public class ClientController : Controller
    {
        HomeDecorDBEntities db = new HomeDecorDBEntities();
        static string UserId = string.Empty; 
        // GET: Client
        void ShowCurrentUserDetails()
        {
           UserId = Session["userid"].ToString();
            ClientMaster cl = db.ClientMasters.Find(UserId);
            ViewBag.UserName = cl.Name;
            string picpath=string.Empty;
            if (cl.Img_File.Length > 0)
                picpath = "/Content/UserPics/" + cl.Img_File;
            else if (cl.Gender == "Male")
                picpath = "/Content/Images/male.jpeg";
            else
                picpath = "/Content/Images/female.jpeg";
            ViewBag.UserPics = picpath;
        }
        public ActionResult Index()
        {
            ShowCurrentUserDetails();
            return View();
        }
        public ActionResult KidsRoomDesign()
        {
            ShowCurrentUserDetails();
            return View();
        }
        public ActionResult HouseArchitecture()
        {
            ShowCurrentUserDetails();
            return View();
        }
        public ActionResult GardenDesign()
        {
            ShowCurrentUserDetails();
            return View();
        }
        public ActionResult HallDesign()
        {
            ShowCurrentUserDetails();
            return View();
        }
        public ActionResult BedroomDesign()
        {
            ShowCurrentUserDetails();
            return View();
        }
        public ActionResult Feedback()
        {
            ShowCurrentUserDetails();

            return View();
        }
        [HttpPost]
        public ActionResult Feedback(FeedbackMaster fm)
        {
            string msg = "";
            try
            {
                fm.UserId = Session["userId"].ToString();
                fm.Feedback_DT = DateTime.Now;
                db.FeedbackMasters.Add(fm);
                db.SaveChanges();
                msg = "Feedback saved successfully";
            }
            catch
            {
                msg = "Sorry! unable to saved your feedback";
            }
            ViewBag.Message = msg;
            return View();
        }
        public ActionResult FindDesign()
        {
            ShowCurrentUserDetails();
            List<UploadMaster> Lstum = db.UploadMasters.OrderByDescending(x=>x.Upload_Id).ToList();
            return View(Lstum);
        }
        [HttpPost]
        public ActionResult FindDesign(string Searchvalue)
        {
            ShowCurrentUserDetails();
            List<UploadMaster> Lstum = db.UploadMasters.Where(x=>x.Category.Contains(Searchvalue)).OrderByDescending(x=>x.Upload_Id). ToList();

            return View(Lstum);
        }
        public FileResult Download(string fname)
        {
            ShowCurrentUserDetails();
            string FilePath = "~/Content/Designs/" + fname;
            return File(FilePath, "application/force-download",Path.GetFileName(FilePath));
        }
        public ActionResult TopDesign()
        {
            List<UploadMaster> lm = db.UploadMasters.OrderByDescending(x => x.Upload_DT).ToList();

            ShowCurrentUserDetails();

            return View(lm);
        }
        public ActionResult MyDesign()
        {
            List<SpecificDesignMaster> lm = db.SpecificDesignMasters.OrderByDescending(x => x.ForClient).ToList();
            ShowCurrentUserDetails();

            return View(lm);
        }
        [HttpGet]
        public ActionResult MyProfile()
        {
            ShowCurrentUserDetails();
            ClientMaster cl = db.ClientMasters.Find(UserId);
            return View(cl);
        }
        [HttpPost]
        public ActionResult MyProfile(ClientMaster cl)
        {
            string msg = string.Empty;
            ClientMaster clbd = db.ClientMasters.Find(UserId);
            HttpPostedFileBase myfile = Request.Files["UserPics"];
            bool IsFileError = false;
            string PicName = string.Empty;
            if (myfile != null)
            {
                if (myfile.ContentLength > 0)
                {
                    PicName = Path.GetRandomFileName() + myfile.FileName;
                    string FileType = PicName.Substring(PicName.LastIndexOf('.')).ToUpper();
                    if (FileType == ".JPG" || FileType == ".JPEG" || FileType == ".PNG")
                    {
                        string PicPath = Server.MapPath("/Content/UserPics");
                        if (!Directory.Exists(PicPath))
                            Directory.CreateDirectory(PicPath);
                        myfile.SaveAs(PicPath + "/" + PicName);
                        clbd.Img_File = PicName;
                    }
                    else
                    {
                        msg = "Please choose a valid image file for profile picture.";
                        IsFileError = true;
                    }
                }
            }
            if (IsFileError == false)
            {
                try
                {
                    clbd.Name = cl.Name;
                    clbd.Gender = cl.Gender;
                    clbd.Address = cl.Address;
                    clbd.Mob_No = cl.Mob_No;
                    db.Entry(clbd);
                    db.SaveChanges();
                    msg = "Your profile update successfully";
                }
                catch
                {
                    msg = "Sorry! unable to update profile.";
                }

            }
            ViewBag.Message = msg;
            ShowCurrentUserDetails();
            return View(clbd);
        }
        public ActionResult RequestDesign()
        {
            
            ShowCurrentUserDetails();
            return View();
        }
        [HttpPost]
        public ActionResult RequestDesign(RequestMaster rm)
        {
            string msg = "";
            try
            {
                rm.Requested_Dt = DateTime.Now;
                rm.Requested_By = Session["userId"].ToString();
                db.RequestMasters.Add(rm);
                db.SaveChanges();
                msg = "Request is Added Successfully";
            }
            catch
            {
                msg = "Sorry! Request is not Added";
            }
            ShowCurrentUserDetails();
            ViewBag.Message = msg;
            return View();
        }
        public ActionResult Developers()
        {
            ShowCurrentUserDetails();

            return View();
        }
        public ActionResult ChangePassword()
        {
            ShowCurrentUserDetails();
            return View();
        }
        [HttpPost]
        public ActionResult ChangePassword(string Pass, string NewPass, string ConfPass)
        {
            ShowCurrentUserDetails();
            string msg = "";
            if (NewPass == ConfPass)
            {
                string uid = Session["userid"].ToString();
                Cryptography cg = new Cryptography();
                Pass = cg.EncryptMyPassword(Pass);
                NewPass = cg.EncryptMyPassword(NewPass);
                LoginMaster lg = db.LoginMasters.SingleOrDefault(x => x.UserId == uid && x.pass == Pass);
                if (lg != null)
                {
                    lg.pass = NewPass;
                    db.Entry(lg);
                    db.SaveChanges();
                    msg = "Password changed successfully";
                }
                else
                {
                    msg = "Sorry!unable to save your password";
                }
            }
            else
            {
                msg = "Password and Confirm password not matched";
            }
            ViewBag.Message = msg;
            return View();
        }
        public ActionResult LogOut()
        {
            Session.Abandon();
            Session.Clear();
            Session.Remove("userid");
            return View();
        }
    }
}
