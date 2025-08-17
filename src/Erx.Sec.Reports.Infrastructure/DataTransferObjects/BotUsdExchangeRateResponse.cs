using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Infrastructure.DataTransferObjects
{
    public class BotUsdExchangeRateResponse
    {
        [JsonPropertyName("result")]
        public UsdExchangeRateResponse Result { get; set; }
    }

    public class UsdExchangeRateResponse
    {
        [JsonPropertyName("timestamp")]
        public string Timestamp { get; set; }
        [JsonPropertyName("api")]
        public string Api { get; set; }
        [JsonPropertyName("data")]
        public UsdExchangeRate Data { get; set; }
    }

    public class UsdExchangeRate
    {
        [JsonPropertyName("data_header")]
        public UsdExchangeRateDataHeader DataHeader { get; set; }
        [JsonPropertyName("data_detail")]
        public UsdExchangeRateDataDetail[] DataDetail { get; set; }
    }

    public class UsdExchangeRateDataHeader
    {
        [JsonPropertyName("report_name_eng")]
        public string ReportNameEng { get; set; }
        [JsonPropertyName("report_name_th")]
        public string ReportNameTh { get; set; }
        [JsonPropertyName("report_uoq_name_eng")]
        public string ReportUoqNameEng { get; set; }
        [JsonPropertyName("report_uoq_name_th")]
        public string ReportUoqNameTh { get; set; }
        [JsonPropertyName("report_source_of_data")]
        public UsdExchangeRateReportSourceOfData[] ReportSourceOfData { get; set; }
        [JsonPropertyName("report_remark")]
        public object[] ReportRemark { get; set; }
        [JsonPropertyName("last_updated")]
        public string LastUpdated { get; set; }
    }

    public class UsdExchangeRateReportSourceOfData
    {
        [JsonPropertyName("source_of_data_eng")]
        public string SourceOfDataEng { get; set; }
        [JsonPropertyName("source_of_data_th")]
        public string SourceOfDataTh { get; set; }
    }

    public class UsdExchangeRateDataDetail
    {
        [JsonPropertyName("period")]
        public string Period { get; set; }
        [JsonPropertyName("rate")]
        public string Rate { get; set; }
    }
}
