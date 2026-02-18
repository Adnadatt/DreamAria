using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AmusementPark.Models;
using System.IO;
using iText.Kernel.Pdf;
using org.apache.pdfbox.pdmodel;
using org.apache.pdfbox.util;
using System.Collections;

namespace AmusementPark.Controllers
{
    public class HomeController : Controller
    {
        JobAppsEntities db = new JobAppsEntities();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult Jobs()
        {
            return View();
        }

        public ActionResult ApplicationForm()
        {
            return View();
        }

        public ActionResult RideOperator()
        {
            return View();
        }

        public ActionResult Administrator()
        {
            return View();
        }

        public ActionResult HairStylist()
        {
            return View();
        }

        

        [HttpPost]
        public ActionResult JobFinApply(string fname, string lname, string email, string phoneNum, string address, string address2, string city, string state, string postalcode, string position, string prevemploy, string availability, string otherpos, string comments, HttpPostedFileBase file)
        {
            
            int score = 0;
            if (file != null && file.ContentLength > 0)
            {
                string serverPath = Server.MapPath("/ResumeFiles/");
                string filePath = Path.Combine(serverPath, Path.GetFileName(file.FileName));
                file.SaveAs(filePath);
                string text = ConvertPdfToText(filePath.ToString());
                score = CalculateAIResumeScore(text, position);
                
            }

            String pos = "";
            if (position.Equals("administration"))
            {
                pos = "Administrator";
            }else if (position.Equals("hairstylist"))
            {
                pos = "Hair Stylist";
            } else if (position.Equals("rideoperator"))
            {
                pos = "Ride Operator";
            } else
            {
                pos = position;
            }

            var newApp = GetNewApp(fname, lname, email, phoneNum, address, address2, city, state, postalcode, pos, prevemploy, availability, otherpos, comments, file, score);
            db.JobAppInfoes.Add(newApp);
            db.SaveChanges();
            return View();
        }

        private static JobAppInfo GetNewApp(string fname, string lname, string email, string phoneNumber, string address, string address2, string city, string state, string postalcode, string position, string prevemploy, string availability, string otherpos, string comments, HttpPostedFileBase file, int score)
        {
            return new JobAppInfo()
            {
                FirstName = fname,
                LastName = lname,
                Email = email,
                PhoneNum = phoneNumber,
                Address = address,
                Address2 = address2,
                City = city,
                State = state,
                PostalCode = postalcode,
                Position = position,
                PrevEmploy = prevemploy,
                WeeklyAvail = availability,
                OtherPos = otherpos,
                Comments = comments,
                Resume = file == null? "": Path.GetFileName(file.FileName),
                Score = score
            };
        }

        static string ConvertPdfToText(string pdfFilePath) {
            PDDocument doc = PDDocument.load(pdfFilePath);
            PDFTextStripper stripper = new PDFTextStripper();
            return stripper.getText(doc);
        }

        static int CalculateAIResumeScore(string text, string pos)
        {
            string[] rideOp = { "control", "attentive", "friendly", "moniter", "customer service", "guest service", "detail oriented", "instruction", "communication", "english", "cleaning", "quick learner"};
            string[] hairstylist = { "beauty", "sanitization", "creative", "attentive", "braiding", "coloring", "shampooing", "conditioning", "cutting", "communication", "professional", "cosmetology", "styling", "hairstylist", "customer service", "barber", "blow-drying"};
            string[] admin = { "organization", "friendly", "professional", "scheduling", "communication", "detail oriented", "MS Office", "Microsoft Excel", "receptionist", "customer service"};

            int score = 0;
            if (pos.Equals("rideoperator"))
            {
                for(int i = 0; i<rideOp.Length; i++)
                {
                    if (text.IndexOf(rideOp[i]) > -1){score++;}
                }
            }else if (pos.Equals("hairstylist")){
                for (int i = 0; i < hairstylist.Length; i++)
                {
                    if (text.IndexOf(hairstylist[i]) > -1){score++;}
                }
            }else if (pos.Equals("administration")){
                for (int i = 0; i < admin.Length; i++)
                {
                    if (text.IndexOf(admin[i]) > -1){score++;}
                }
            }
            return score;
        }
    }
}