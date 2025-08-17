using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Infrastructure.DataTransferObjects
{
    public class CoinMarketCryptoCurrencyListingResponse
    {
        public Status Status { get; set; }
        public List<CoinMarketCapExchangeRate> Data { get; set; }
    }

    public class Status
    {
        public DateTime Timestamp { get; set; }
        [JsonPropertyName("error_code")]
        public int ErrorCode { get; set; }
        [JsonPropertyName("error_message")]
        public string ErrorMessage { get; set; }
        public int Elapsed { get; set; }
        [JsonPropertyName("credit_count")]
        public int CreditCount { get; set; }
        public string Notice { get; set; }
        [JsonPropertyName("total_count")]
        public int TotalCount { get; set; }
    }

    public class CoinMarketCapExchangeRate
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Symbol { get; set; }
        public string Slug { get; set; }
        [JsonPropertyName("num_market_pairs")]
        public int NumMarketPairs { get; set; }
        [JsonPropertyName("date_added")]
        public DateTime? DateAdded { get; set; }
        public string[] Tags { get; set; }
        [JsonPropertyName("max_supply")]
        public decimal? MaxSupply { get; set; }
        [JsonPropertyName("circulating_supply")]
        public decimal CirculatingSupply { get; set; }
        [JsonPropertyName("total_supply")]
        public decimal TotalSupply { get; set; }
        public Platform Platform { get; set; }
        [JsonPropertyName("cmc_rank")]
        public int CmcRank { get; set; }
        [JsonPropertyName("last_updated")]
        public DateTime LastUpdated { get; set; }
        [JsonPropertyName("quote")]
        public IDictionary<string, Quote> Quote { get; set; }
    }

    public class Platform
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Symbol { get; set; }
        public string Slug { get; set; }
        [JsonPropertyName("token_address")]
        public string TokenAddress { get; set; }
    }

    public class Quote
    {
        public decimal Price { get; set; }
        [JsonPropertyName("volume_24h")]
        public decimal Volume24H { get; set; }
        [JsonPropertyName("percent_change_1h")]
        public decimal? PercentChange1H { get; set; }
        [JsonPropertyName("percent_change_24h")]
        public decimal? PercentChange24H { get; set; }
        [JsonPropertyName("percent_change_7d")]
        public decimal? PercentChange7D { get; set; }
        [JsonPropertyName("market_cap")]
        public decimal MarketCap { get; set; }
        [JsonPropertyName("last_updated")]
        public DateTime LastUpdated { get; set; }
    }
}
