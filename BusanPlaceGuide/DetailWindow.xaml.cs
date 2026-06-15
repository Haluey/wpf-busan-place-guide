using BusanPlaceGuide.Models;
using CefSharp;
using MahApps.Metro.Controls;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Input;

namespace BusanPlaceGuide
{
    public partial class DetailWindow : MetroWindow
    {
        private readonly AttractionItem _item;

        public DetailWindow(AttractionItem item)
        {
            InitializeComponent();
            _item = item;
            DataContext = item;

            Title = item.DisplayTitle;

            if (string.IsNullOrWhiteSpace(item.HLDY_INFO))
                TbHoliday.Text = "정보 없음";

            if (string.IsNullOrWhiteSpace(item.CNTCT_TEL))
                TbTel.Text = "정보 없음";

            if (string.IsNullOrWhiteSpace(item.TRFC_INFO))
                TbTraffic.Text = "정보 없음";

            if (string.IsNullOrWhiteSpace(item.HOMEPAGE_URL))
                PnlHomepage.Visibility = Visibility.Collapsed;

            PnlAccessibility.Visibility = string.IsNullOrWhiteSpace(item.MIDDLE_SIZE_RM1)
                ? Visibility.Collapsed
                : Visibility.Visible;

            Loaded += DetailWindow_Loaded;
        }

        private void DetailWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadLeafletMap();
        }

        private void LoadLeafletMap()
        {
            if (_item.LAT == 0 || _item.LNG == 0)
                return;

            string html = CreateLeafletHtml(_item);

            MapBrowser.LoadHtml(html, "http://localhost/");
        }

        private string CreateLeafletHtml(AttractionItem item)
        {
            string lat = item.LAT.ToString(CultureInfo.InvariantCulture);
            string lng = item.LNG.ToString(CultureInfo.InvariantCulture);

            string title = System.Net.WebUtility.HtmlEncode(item.DisplayTitle);
            string address = System.Net.WebUtility.HtmlEncode(item.ADDR1);

            return $$"""
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <meta charset="utf-8" />
                        <title>OpenStreetMap</title>

                        <link rel="stylesheet"
                              href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css" />

                        <script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js"></script>

                        <style>
                            html, body {
                                width: 100%;
                                height: 100%;
                                margin: 0;
                                padding: 0;
                                overflow: hidden;
                            }

                            #map {
                                width: 100%;
                                height: 100%;
                            }

                            .popup-title {
                                font-weight: 700;
                                font-size: 14px;
                                margin-bottom: 4px;
                            }

                            .popup-address {
                                font-size: 12px;
                                color: #555;
                                line-height: 1.4;
                            }
                        </style>
                    </head>
                    <body>
                        <div id="map"></div>

                        <script>
                            const lat = {{lat}};
                            const lng = {{lng}};

                            const map = L.map('map', {
                                zoomControl: true
                            });

                            L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                                maxZoom: 19,
                                attribution: '&copy; OpenStreetMap contributors'
                            }).addTo(map);

                            const marker = L.marker([lat, lng]).addTo(map);

                            marker.bindPopup(`
                                <div class="popup-title">{{title}}</div>
                                <div class="popup-address">{{address}}</div>
                            `);

                            function refreshMap() {
                                setTimeout(() => {
                                    map.invalidateSize(true);
                                    map.setView([lat, lng], 17, { animate: false });
                                    marker.setLatLng([lat, lng]);
                                }, 100);
                            }

                            window.refreshMap = refreshMap;

                            setTimeout(refreshMap, 300);
                            setTimeout(refreshMap, 800);
                        </script>
                    </body>
                    </html>
                    """;
        }

        private void BtnOpenMap_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo(_item.KakaoMapUrl) { UseShellExecute = true });
        }

        private void BtnKakaoMap_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo(_item.KakaoMapUrl) { UseShellExecute = true });
        }

        private void BtnNaverMap_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo(_item.NaverMapUrl) { UseShellExecute = true });
        }

        private void TbHomepage_Click(object sender, MouseButtonEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_item.HOMEPAGE_URL))
                Process.Start(new ProcessStartInfo(_item.HOMEPAGE_URL) { UseShellExecute = true });
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e) => Close();
    }
}