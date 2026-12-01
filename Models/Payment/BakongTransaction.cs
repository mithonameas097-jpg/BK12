
using System.Text.Json.Serialization;

namespace _bk12.Models.Payment
{
    public class BakongTransaction
    {
        [JsonPropertyName("responseCode")]
        public int ResponseCode { get; set; }
        [JsonPropertyName("responseMessage")]
        public string? ResponseMessage { get; set; }
        [JsonPropertyName("errorCode")]
        public int? ErrorCode { get; set; }
        [JsonPropertyName("data")]
        public BakongTransactionData? Data { get; set; }
    }

    public class BakongTransactionData
    {
        [JsonPropertyName("hash")]
        public string? Hash { get; set; }
        [JsonPropertyName("fromAccountId")]
        public string? FromAccountId { get; set; }
        [JsonPropertyName("toAccountId")]
        public string? ToAccountId { get; set; }
        [JsonPropertyName("currency")]
        public string? Currency { get; set; }
        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        [JsonPropertyName("createdDateMs")]
        public double? CreatedDateMs { get; set; }
        [JsonPropertyName("acknowledgedDateMs")]
        public double? AcknowledgedDateMs { get; set; }
    }
}
