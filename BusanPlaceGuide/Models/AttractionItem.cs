using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace BusanPlaceGuide.Models
{
    public class AttractionItem
    {
        [JsonPropertyName("UC_SEQ")]
        public int UC_SEQ { get; set; }

        [JsonPropertyName("MAIN_TITLE")]
        public string MAIN_TITLE { get; set; } = "";

        [JsonPropertyName("GUGUN_NM")]
        public string GUGUN_NM { get; set; } = "";

        [JsonPropertyName("LAT")]
        public double LAT { get; set; }

        [JsonPropertyName("LNG")]
        public double LNG { get; set; }

        [JsonPropertyName("PLACE")]
        public string PLACE { get; set; } = "";

        [JsonPropertyName("TITLE")]
        public string TITLE { get; set; } = "";

        [JsonPropertyName("SUBTITLE")]
        public string SUBTITLE { get; set; } = "";

        [JsonPropertyName("ADDR1")]
        public string ADDR1 { get; set; } = "";

        [JsonPropertyName("CNTCT_TEL")]
        public string CNTCT_TEL { get; set; } = "";

        [JsonPropertyName("HOMEPAGE_URL")]
        public string HOMEPAGE_URL { get; set; } = "";

        [JsonPropertyName("TRFC_INFO")]
        public string TRFC_INFO { get; set; } = "";

        [JsonPropertyName("USAGE_DAY")]
        public string USAGE_DAY { get; set; } = "";

        [JsonPropertyName("HLDY_INFO")]
        public string HLDY_INFO { get; set; } = "";

        [JsonPropertyName("USAGE_DAY_WEEK_AND_TIME")]
        public string USAGE_DAY_WEEK_AND_TIME { get; set; } = "";

        [JsonPropertyName("USAGE_AMOUNT")]
        public string USAGE_AMOUNT { get; set; } = "";

        [JsonPropertyName("MIDDLE_SIZE_RM1")]
        public string MIDDLE_SIZE_RM1 { get; set; } = "";

        [JsonPropertyName("MAIN_IMG_NORMAL")]
        public string MAIN_IMG_NORMAL { get; set; } = "";

        [JsonPropertyName("MAIN_IMG_THUMB")]
        public string MAIN_IMG_THUMB { get; set; } = "";

        [JsonPropertyName("ITEMCNTNTS")]
        public string ITEMCNTNTS { get; set; } = "";

        [JsonIgnore]
        public string DisplayTitle
        {
            get
            {
                if (string.IsNullOrWhiteSpace(MAIN_TITLE))
                    return "";

                return Regex.Replace(
                    MAIN_TITLE,
                    @"\s*\((?:한|영|중|중간|중번|일)(?:\s*,\s*(?:한|영|중|중간|중번|일))*\)\s*$",
                    ""
                );
            }
        }

        // 카카오맵 URL 헬퍼
        public string KakaoMapUrl =>
            $"https://map.kakao.com/link/map/{Uri.EscapeDataString(DisplayTitle)},{LAT},{LNG}";

        // 네이버지도 URL 헬퍼
        public string NaverMapUrl =>
            $"https://map.naver.com/v5/search/{Uri.EscapeDataString(DisplayTitle)}";
    }

    public class ApiResponse
    {
        // 실제 응답 최상위 키: "getAttractionKr"
        [JsonPropertyName("getAttractionKr")]
        public AttractionListData? GetAttractionKr { get; set; }
    }

    public class AttractionListData
    {
        [JsonPropertyName("header")]
        public ApiHeader? Header { get; set; }

        // 실제 배열 키: "item" (list 아님)
        [JsonPropertyName("item")]
        public List<AttractionItem>? Item { get; set; }

        [JsonPropertyName("numOfRows")]
        public int NumOfRows { get; set; }

        [JsonPropertyName("pageNo")]
        public int PageNo { get; set; }

        [JsonPropertyName("totalCount")]
        public int TotalCount { get; set; }
    }

    public class ApiHeader
    {
        [JsonPropertyName("code")]
        public string Code { get; set; } = "";

        [JsonPropertyName("message")]
        public string Message { get; set; } = "";
    }
}
