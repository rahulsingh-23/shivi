using QRCODE_MLC.Models;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;

namespace QRCODE_MLC.Controllers
{
    public class TestController : Controller
    {
        // GET: Test
        public ActionResult Index()
        {
            QrModel model = new QrModel();
            model.Name = "MAHALAXMI CONSTRUCTION";
            return View(model);
        }

        [HttpPost]
        public ActionResult PrintQr(QrModel model)
        {
            QRCodeGenerator ObjQr = new QRCodeGenerator();
            //Registration No: SC66000066Form J No: IJ00066021017Vehicle No: UK06CA5378Mineral: GritMineral Weight: 10.00 TonDestination
            //Address: GADINEKIDriver Mob No: N/A
            //Valid Upto: 15/01/2022 6:40:27 PM
            // Set show QR value
            var strDateTime = Convert.ToDateTime(model.Dt).ToString("dd-MMM-yyyy");
            var strPrint = "IOCL Invoice No:" + model.InvoiceNo + ",Dt:" + strDateTime + ", Invoice Value:" + model.InvoiceValue + ",Vehicle No:" + model.VehicleNo
                + " Consignee Code:" + model.ConsigneeCode + ", Name:(" + model.Name + ")";

            QRCodeData qrCodeData = ObjQr.CreateQrCode(strPrint, QRCodeGenerator.ECCLevel.Q);
            Bitmap bitMap = new QRCode(qrCodeData).GetGraphic(20);
            using (MemoryStream ms = new MemoryStream())
            {
                bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                byte[] byteImage = ms.ToArray();
                model.QrURL = "data:image/png;base64," + Convert.ToBase64String(byteImage);
            }
            model.Name = string.Format(@"{0}", Guid.NewGuid()).Replace("-", "9");
            return View(model);
        }
    }
}