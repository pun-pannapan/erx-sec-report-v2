using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission
{
    public class SecFailLog
    {
        [JsonPropertyName("uploading_id")]
        public string UploadingId { get; set; }
        [JsonPropertyName("data_list")]
        public List<Log> Logs { get; set; }
    }

    public class Log
    {
        [JsonPropertyName("error_no")]
        public int ErrorNo { get; set; }
        [JsonPropertyName("row")]
        public int Row { get; set; }
        [JsonPropertyName("column")]
        public string Column { get; set; }
        [JsonPropertyName("error_value")]
        public string ErrorValue { get; set; }
        [JsonPropertyName("error_message")]
        public string ErrorMessage { get; set; }
    }
}
