using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QRCODE_MLC.Models
{
    public class QrModel
    {
        public string GSTIN { get; set; }
        public string RegistrationNo { get; set; }
        public string OnwerName1 { get; set; }
        public string OnwerName2 { get; set; }
        public string FormNo { get; set; }
        public string DateTime { get; set; }
        public string LeaseAddress { get; set; }
        public string TypeOfVehicle { get; set; }
        public string RegistrationOfVehicle { get; set; }
        public string NameOfDriver { get; set; }
        public string NameOfMineral { get; set; }
        public string WeightOfMineral { get; set; }
        public string SaleValueTax { get; set; }
        public string CGST { get; set; }
        public string SGST { get; set; }
        public string NameOfPurchaser { get; set; }
        public string AddressOfDestination { get; set; }
        public string Destination { get; set; }
        public string ValidUpto { get; set; }
        public string QrURL { get; set; }
        public string InvoiceNo { get; set; }
        public string Dt { get; set; }
        public string InvoiceValue { get; set; }
        public string VehicleNo { get; set; }
        public string ConsigneeCode { get; set; }
        public string Name { get; set; }
        public string TotalTravelDistance { get; set; }
        public string PaybleMineralRollingCess { get; set; }
        public string IsPayable { get; set; }
        public string IsFormType { get; set; }
        public decimal? Amount1 { get; set; }
        public decimal? Amount2 { get; set; }
    }
}