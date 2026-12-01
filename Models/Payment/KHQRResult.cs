namespace _bk12.Models.Payment
{
    public class KHQRResult
    {
        public string Payload { get; set; }
        public string MD5 { get; set; }
        public byte[] QRImage { get; set; }
    }
}

