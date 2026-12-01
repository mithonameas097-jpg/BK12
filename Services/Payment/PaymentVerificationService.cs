//using _bk12.Models.Payment;

//namespace _bk12.Services.Payment
//{
//    public class PaymentVerificationService
//    {
//        using _bk12.Data;
//using _bk12.Models.Payment;

//namespace _bk12.Services.Payment
//    {
//        public class PaymentVerificationService
//        {
//            private readonly Connection _db;
//            private readonly BakongService _bakongService;

//            public PaymentVerificationService(
//                Connection db,
//                BakongService bakongService)
//            {
//                _db = db;
//                _bakongService = bakongService;
//            }

//            public async Task<PaymentVerificationResult> VerifyAsync(int saleId, Guid userId)
//            {
//                // 1. Retrieve Sale from database
//                await _db.ExecuteDB("")
//                // 2. Check whether Sale is Pending, Paid or Expired
                
//                // 3. Call Bakong using the Sale's QR_MD5

//                // 4. Save RequestJson and ResponseJson

//                // 5. Validate the transaction

//                // 6. If valid, update Sale to Paid

//                return new PaymentVerificationResult
//                {
//                    Success = false,
//                    Status = "Pending",
//                    Message = "Payment has not been confirmed yet."
//                };
//            }
//        }
//    }
//}
//}
