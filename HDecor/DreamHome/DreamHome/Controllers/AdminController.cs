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
    [AuthorizeAdmin]

    public class AdminController : Controller
    {
        HomeDecorDBEntities db = new HomeDecorDBEntities();
        // GET: Admin
        public ActionResult Dashboard()
        {
            return View();
        }
        public ActionResult ChangePassword()
        {
            return View();
        }
        public ActionResult logout()
        {
            Session.Abandon();
            Session.Clear();
            Session.Remove("adminid");
            return View();
        }
        [NonAction]
        List<NotificationMaster> GetAllNotifications()
        {
            List<NotificationMaster> lst = db.NotificationMasters.OrderByDescending(x=>x.Notification_Id).ToList();
            return lst;
        }
        public ActionResult AddNotification()
        {
            List<NotificationMaster> lst = GetAllNotifications();
            return View(lst);
        }
        [HttpPost]
        public ActionResult AddNotification(NotificationMaster nm)
        {
            string msg = "";
            try
            {
                nm.Notification_DT = DateTime.Now;
                db.NotificationMasters.Add(nm);
                db.SaveChanges();
                msg = "Notification Saved Successfully";
            }
            catch
            {
                msg = "Sorry! unable to save this notification";
            }
                ViewBag.Message = msg;
            List<NotificationMaster> lst = GetAllNotifications();
            return View(lst);
        }
        public JsonResult RemoveNoti(int NotificationId)
        {
            string msg = string.Empty;
            try
            {
                NotificationMaster nmdb = db.NotificationMasters.Find(NotificationId);
                db.NotificationMasters.Remove(nmdb);
                db.SaveChanges();
                msg = "Success";
            }
            catch
            {
                msg = "FAIL";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public JsonResult UpdateNoti(int NotificationId,string Message)
        {
            string msg = string.Empty;
            try
            {
                NotificationMaster nmdb = db.NotificationMasters.Find(NotificationId);
                nmdb.Notification_Text = Message;
                db.Entry(nmdb);
                db.SaveChanges();
                msg = "Success";
            }
            catch
            {
                msg = "FAIL";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public ActionResult EnquiryManage()
        {
            List<EnquiryMaster> lm=db.EnquiryMasters.OrderByDescending(x=>x.EnquiryId).ToList();
            return View(lm);
        }
        public ActionResult MyClients()
        {
            List<ClientMaster> lstCm = db.ClientMasters.OrderByDescending(x=>x.Reg_Dt).ToList();
            return View(lstCm);
        }
        public ActionResult RemoveUser(string uid)
        {
            string s = string.Empty;
            try
            {
                ClientMaster cmdb = db.ClientMasters.Find(uid);
                db.ClientMasters.Remove(cmdb);
                db.SaveChanges();
                s = "User Account Remove Successfully.";
            }
            catch
            {
                s = "Sorry! Unable to Delete User Account.";
            }
            TempData["msg"] = s;
            return RedirectToAction("MyClients","Admin");
        }
        void BindClientDetails()
        {
            List<ClientMaster> lstcm = db.ClientMasters.OrderByDescending(x => x.Email_Id).ToList();
            List<SelectListItem> ddlClient = new List<SelectListItem>();
            foreach (ClientMaster rm in lstcm)
            {
                SelectListItem sli = new SelectListItem();
                sli.Value = rm.Email_Id.ToString();
                sli.Text = rm.Name + "-" + rm.Email_Id;
                ddlClient.Add(sli);
            }
            ViewBag.ForClient = ddlClient;
        }
        public ActionResult SpecificDesign()
        {
            BindClientDetails();
            return View();

        }
        [HttpPost]
        public ActionResult SpecificDesign(SpecificDesignMaster sd)
        {
            string msg = string.Empty;
            HttpPostedFileBase myfile = Request.Files["Design_Pic"];
            if (myfile != null)
            {
                if (myfile.ContentLength > 0)
                {
                    string filepath = Server.MapPath("/Content/Designs");
                    if (!Directory.Exists(filepath))
                        Directory.CreateDirectory(filepath);
                    sd.Design_Pic = Path.GetRandomFileName() + myfile.FileName;
                    myfile.SaveAs(filepath + "/" + sd.Design_Pic);
                    //arranging values to save in database
                    sd.Upload_Dt = DateTime.Now;
                    db.SpecificDesignMasters.Add(sd);
                    db.SaveChanges();
                    msg = "Project code submitted  successfully.";

                }
                else
                {
                    msg = "please choose a file.";
                }
            }
            else
            {
                msg = "Please choose a file";
            }
            ViewBag.Message = msg;
            BindClientDetails();
            return View();
        }
        public ActionResult PostDesigns()
        {
            return View();
        }
        [HttpPost]
        public ActionResult PostDesigns(UploadMaster um)
        {
            string msg = string.Empty;
            HttpPostedFileBase myfile = Request.Files["UserPic"];
            if (myfile != null)
            {
                if (myfile.ContentLength > 0)
                {
                    string filepath = Server.MapPath("/Content/Designs");
                    if (!Directory.Exists(filepath))
                        Directory.CreateDirectory(filepath);
                    um.Img_File = Path.GetRandomFileName() + myfile.FileName;
                    myfile.SaveAs(filepath+"/" + um.Img_File);
                    um.Upload_DT= DateTime.Now;
                    db.UploadMasters.Add(um);
                    db.SaveChanges();
                    msg = "Project Code Submitted Successfully";
                }
                else

                    msg = "Please Choose a File.";
            }
            else
                msg = "Please Choose a file.";
            
            ViewBag.msg = msg;
            return View();
        }
        public ActionResult MyDesigns()
        {
            List<UploadMaster> lm = db.UploadMasters.OrderByDescending(x => x.Upload_DT).ToList();

            return View(lm);
        }
        public ActionResult DesignRequest()
        {
            List<RequestMaster> lm = db.RequestMasters.OrderByDescending(x => x.Requested_Dt).ToList();

            return View(lm);
        }
        public ActionResult ViewFeedback()
        {
            List<FeedbackMaster> lstfm = db.FeedbackMasters.OrderByDescending(x=> x.Feedback_Id).ToList();
            return View(lstfm);
        }
        public ActionResult Developers()
        {
            return View();
        }




    }
}