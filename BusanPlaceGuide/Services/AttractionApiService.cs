using BusanPlaceGuide.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace BusanPlaceGuide.Services
{
    public class AttractionApiService
    {
        private readonly HttpClient _http;

        private const string API_KEY = "f3caf9ca5d4667dd02d750572157b264b224ca67ee78d3f96320f270e20426c6";
        private const string BASE_URL =
            "https://apis.data.go.kr/6260000/AttractionService/getAttractionKr";

        public AttractionApiService()
        {
            _http = new HttpClient();
            _http.Timeout = TimeSpan.FromSeconds(15);
        }

        public async Task<(List<AttractionItem> Items, int Total)> FetchAsync(
            int pageNo = 1,
            int numOfRows = 10)
        {
            var url = $"{BASE_URL}" +
                      $"?serviceKey={API_KEY}" +
                      $"&pageNo={pageNo}" +
                      $"&numOfRows={numOfRows}" +
                      $"&resultType=json";

            var response = await _http.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            // 파싱 전 디버그용 (문제 시 확인)
            System.Diagnostics.Debug.WriteLine($"[API] {url}");
            System.Diagnostics.Debug.WriteLine($"[JSON] {json[..Math.Min(300, json.Length)]}");

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var root = JsonSerializer.Deserialize<ApiResponse>(json, options);

            // header 오류 체크
            var header = root?.GetAttractionKr?.Header;
            if (header != null && header.Code != "00")
                throw new Exception($"API 오류: {header.Code} - {header.Message}");

            // 실제 키: "item" (list 아님)
            var items = root?.GetAttractionKr?.Item ?? new List<AttractionItem>();
            var total = root?.GetAttractionKr?.TotalCount ?? 0;
            return (items, total);
        }
    }
}
