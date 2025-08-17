using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Erx.Sec.Reports.Infrastructure.JsonConverters;

namespace Erx.Sec.Reports.Infrastructure.DataTransferObjects
{
    public class BotMultipleExchangeRateResponse
    {
        public Result Result { get; set; }
    }

    public class Result
    {
        [JsonPropertyName("timestamp")]
        public string Timestamp { get; set; }
        [JsonPropertyName("api")]
        public string Api { get; set; }
        [JsonPropertyName("data")]
        public Data Data { get; set; }
    }

    public class Data
    {
        [JsonPropertyName("data_header")]
        public DataHeader DataHeader { get; set; }
        [JsonPropertyName("data_detail")]
        public IEnumerable<DataDetail> Details { get; set; }
    }

    public class DataHeader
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
        public IEnumerable<ReportSourceOfData> SourceOfData { get; set; }
        [JsonPropertyName("report_remark")]
        public IEnumerable<ReportRemark> Remarks { get; set; }
        [JsonPropertyName("last_updated")]
        public DateTime LastUpdated { get; set; }
    }

    public class ReportSourceOfData
    {
        [JsonPropertyName("source_of_data_eng")]
        public string SourceOfDataEng { get; set; }
        [JsonPropertyName("source_of_data_th")]
        public string SourceOfDataTh { get; set; }
    }

    public class ReportRemark
    {
        [JsonPropertyName("report_remark_eng")]
        public string ReportRemarkEng { get; set; }
        [JsonPropertyName("report_remark_th")]
        public string ReportRemarkTh { get; set; }
    }

    public class DataDetail
    {
        [JsonPropertyName("period")]
        [JsonConverter(typeof(UnixMillisecondsDateTimeConverter))]
        public DateTime Period { get; set; }
        [JsonPropertyName("currency_id")]
        public string CurrencyId { get; set; }
        [JsonPropertyName("currency_name_th")]
        public string CurrencyNameTh { get; set; }
        [JsonPropertyName("currency_name_eng")]
        public string CurrencyNameEng { get; set; }
        [JsonPropertyName("buying_sight")]
        [JsonConverter(typeof(StringToDecimalConverter))]
        public decimal BuyingSight { get; set; }
        [JsonPropertyName("buying_transfer")]
        [JsonConverter(typeof(StringToDecimalConverter))]
        public decimal BuyingTransfer { get; set; }
        [JsonPropertyName("selling")]
        [JsonConverter(typeof(StringToDecimalConverter))]
        public decimal Selling { get; set; }
        [JsonPropertyName("mid_rate")]
        [JsonConverter(typeof(StringToDecimalConverter))]
        public decimal MidRate { get; set; }
    }
}
