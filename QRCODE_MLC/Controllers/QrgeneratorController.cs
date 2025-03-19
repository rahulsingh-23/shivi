using QRCODE_MLC.Models;
using QRCoder;
using System;
using System.Drawing;
using System.IO;
using System.Web.Mvc;

namespace QRCODE_MLC.Controllers
{
    public class QrgeneratorController : Controller
    {
        // GET: Qrgenerator
        public ActionResult Index()
        {
            QrModel model = new QrModel();
            model.GSTIN = "05AAPFP3357G1Z2";
            model.DateTime = DateTime.Now.ToString("dd/MM/yyyy h:mm:ss tt");
            model.ValidUpto = DateTime.Now.AddHours(10).ToString("dd/MM/yyyy h:mm:ss tt");
            model.NameOfPurchaser = "M/S MAHALAXMI CONSTRUCTION";
            return View(model);
        }

        [HttpPost]
        public ActionResult Index(QrModel model)
        {
            return RedirectToAction("PrintQr", model);
        }

        public ActionResult PrintQr(QrModel model)
        {
            QRCodeGenerator ObjQr = new QRCodeGenerator();
            //Registration No: SC66000066Form J No: IJ00066021017Vehicle No: UK06CA5378Mineral: GritMineral Weight: 10.00 TonDestination
            //Address: GADINEKIDriver Mob No: N/A
            //Valid Upto: 15/01/2022 6:40:27 PM
            // Set show QR value
            var strDateTime = Convert.ToDateTime(model.ValidUpto).ToString("dd/MM/yyyy h:mm:ss tt");
            var strPrint = "Registration No: " + model.RegistrationNo + "" +
                "Form J No: " + model.FormNo + "Vehicle No: " + model.RegistrationOfVehicle + "Mineral: " + model.NameOfMineral +
                "Mineral Weight: " + model.WeightOfMineral + "TonDestination Address: " + model.Destination +
                "Driver Mob No: N / A        Valid Upto: " + strDateTime + "";

            QRCodeData qrCodeData = ObjQr.CreateQrCode(strPrint, QRCodeGenerator.ECCLevel.Q);
            Bitmap bitMap = new QRCode(qrCodeData).GetGraphic(20);
            using (MemoryStream ms = new MemoryStream())
            {
                bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                byte[] byteImage = ms.ToArray();
                model.QrURL = "data:image/png;base64," + Convert.ToBase64String(byteImage);
            }
            model.ValidUpto = strDateTime;
            return View(model);
        }

    }
}