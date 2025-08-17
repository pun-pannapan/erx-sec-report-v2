using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission
{
    public class UploadSession
    {
        [JsonPropertyName("sessionID")]
        public string SessionId { get; set; }
        [JsonPropertyName("fileName")]
        public string FileName { get; set; }
        [JsonPropertyName("reportID")]
        public string ReportId { get; set; }
        [JsonPropertyName("comID")]
        public string ComId { get; set; }
        [JsonPropertyName("interRole")]
        public string InterRole { get; set; }
        [JsonPropertyName("numberOfSplit")]
        public int NumberOfSplit { get; set; }
        [JsonPropertyName("fileSize")]
        public int FileSize { get; set; }
        [JsonPropertyName("uploadUrl")]
        public string UploadUrl { get; set; }
        [JsonPropertyName("dbD_No")]
        public string DbdNumber { get; set; }
        [JsonPropertyName("fileDateString")]
        public string FileDateString { get; set; }
        [JsonPropertyName("fileDate")]
        public DateTime FileDateTime { get; set; }
        [JsonPropertyName("assetID")]
        public object AssetId { get; set; }
        [JsonPropertyName("licenseNo")]
        public string LicenseNo { get; set; }
        [JsonPropertyName("isOverDue")]
        public bool IsOverDue { get; set; }
        [JsonPropertyName("isReRun")]
        public bool IsReRun { get; set; }
        [JsonPropertyName("uploadNo")]
        public int UploadNo { get; set; }
        [JsonPropertyName("expire")]
        public DateTime Expire { get; set; }
        [JsonPropertyName("fileSplit")]
        public IEnumerable<FileSplit> FileSplits { get; set; }
    }
}
