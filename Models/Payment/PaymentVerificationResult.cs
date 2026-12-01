namespace _bk12.Models.Payment
{
    public class PaymentVerificationResult
    {
        public bool Success { get; set; }
        public string Status { get; set; } = "Pending";
        public string Message { get; set; } = string.Empty;
    }
}
