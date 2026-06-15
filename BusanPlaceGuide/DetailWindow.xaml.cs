using BusanPlaceGuide.Models;
using MahApps.Metro.Controls;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;

namespace BusanPlaceGuide
{
    /// <summary>
    /// DetailWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class DetailWindow : MetroWindow
    {
        private readonly AttractionItem _item;

        public DetailWindow(AttractionItem item)
        {
            InitializeComponent();
            _item = item;
            DataContext = item;

            // 창 제목 업데이트
            Title = item.MAIN_TITLE;

            // 빈 값 처리
            if (string.IsNullOrWhiteSpace(item.HLDY_INFO))
                TbHoliday.Text = "정보 없음";
            if (string.IsNullOrWhiteSpace(item.CNTCT_TEL))
                TbTel.Text = "정보 없음";
            if (string.IsNullOrWhiteSpace(item.TRFC_INFO))
                TbTraffic.Text = "정보 없음";

            // 장애인 편의시설 - 값 있을 때만 표시
            PnlAccessibility.Visibility = string.IsNullOrWhiteSpace(item.MIDDLE_SIZE_RM1)
                ? Visibility.Collapsed
                : Visibility.Visible;
        }

        private void BtnOpenMap_Click(object sender, RoutedEventArgs e)
        {
            // 기본: 카카오맵으로 이동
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
