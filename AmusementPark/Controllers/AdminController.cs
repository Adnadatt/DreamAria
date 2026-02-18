using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AmusementPark.Models;

namespace AmusementPark.Controllers
{
    public class AdminController : Controller
    {
        JobAppsEntities db = new JobAppsEntities();
        public ActionResult Index()
        {
            int count = db.JobAppInfoes.Select(q => q.AppID).Count();

            int rideOpCount = db.JobAppInfoes.Select(q => q.Position.Equals("rideoperator")).Count();
            var ss = (from p in db.JobAppInfoes.GroupBy(p => p.Position)
            select new
            {
                count = p.Count(),
                p.FirstOrDefault().Position,
            }).ToList();
            ViewBag.jobsCount = Json(ss);
            ViewBag.numApplicants = count;
            ViewBag.rideOpCount = rideOpCount;

            ViewData.Model = db.JobAppInfoes.ToList();

            return View(db.JobAppInfoes.OrderByDescending(q => q.AppID).ToList());
        }

        
    }
}