using QRCODE_MLC.Models;
using System.Web.Mvc;

namespace QRCODE_MLC.Controllers
{
    public class InsuranceController : Controller
    {
        // GET: Insurance
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult UnitedIndia(InsuranceModel model)
        {
            return View(model);
        }
    }
}