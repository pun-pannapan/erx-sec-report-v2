using Erx.Sec.Reports.Domain.JsonConverters;
using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission
{
    public class SecUploadStatus
    {
        [JsonPropertyName("uploading_id")]
        public string UploadingId { get; set; }
        [JsonPropertyName("report_type")]
        public string ReportType { get; set; }
        [JsonPropertyName("file_name")]
        public string FileName { get; set; }
        [JsonPropertyName("status")]
        public string Status { get; set; }
        [JsonPropertyName("upload_datetime")]
        public string UploadDatetime { get; set; }
        [JsonPropertyName("report_date")]
        public string ReportDate { get; set; }
        [JsonPropertyName("upload_no")]
        public int UploadNo { get; set; }
        [JsonPropertyName("intermediary_role")]
        public string IntermediaryRole { get; set; }
        [JsonPropertyName("overdue")]
        [JsonConverter(typeof(BooleanJsonConverter))]
        public bool Overdue { get; set; }
        [JsonPropertyName("unlock")]
        [JsonConverter(typeof(BooleanJsonConverter))]
        public bool Unlock { get; set; }
        [JsonPropertyName("upload_user")]
        public string UploadUser { get; set; }
    }
}
