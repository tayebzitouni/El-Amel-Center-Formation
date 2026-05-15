using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZXing;
using ZXing.Common;
using ZXing.Windows.Compatibility;


namespace El_Amel_Center_Formation.Helpers
{
    public static class BarcodeHelper
    {

        public static Bitmap GenerateStudentBarcode(string uid)
        {
            var writer = new BarcodeWriter
            {
                Format = BarcodeFormat.CODE_128, // barcode type
                Options = new ZXing.Common.EncodingOptions
                {
                    Width = 300,
                    Height = 100,
                    Margin = 2
                }
            };
            return writer.Write(uid); 
        }

    }
}
