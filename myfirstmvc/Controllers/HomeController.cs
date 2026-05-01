using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace myfirstmvc.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            int Productid = 9001;
            string Name = "apple";
            String Quantity = "1kg";
            decimal Price = 199.99m;
            bool status = true;



            ViewData["Productid"] = Productid;
            ViewData["Name"] = Name;
            ViewData["Quantity"] = Quantity;
            ViewData["Price"] = Price;
            ViewData["status"] = status;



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
    }
}