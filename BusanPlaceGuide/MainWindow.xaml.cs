using BusanPlaceGuide.Models;
using BusanPlaceGuide.Services;
using MahApps.Metro.Controls;
using System.Windows;
using System.Windows.Controls;

namespace BusanPlaceGuide
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : MetroWindow
    {
        private readonly AttractionApiService _apiService = new();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                LoadingOverlay.Visibility = Visibility.Visible;
                BtnSearch.IsEnabled = false;

                int page = (int)(NumPage.Value ?? 1);
                int rowSize = (int)(NumPageSize.Value ?? 10);

                var (items, total) = await _apiService.FetchAsync(page, rowSize);

                DgList.ItemsSource = items;

                TbStatusMsg.Text = total > 0
                    ? $"{page}페이지  |  {rowSize}건 표시  |  전체 {total:N0}건"
                    : "검색 결과가 없습니다";
            }
            catch (Exception ex)
            {
                TbApiStatus.Text = "API 연결 오류";
                TbStatusMsg.Text = $"오류: {ex.Message}";
                MessageBox.Show($"데이터를 불러오지 못했습니다.\n\n{ex.Message}",
                                "오류", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally
            {
                LoadingOverlay.Visibility = Visibility.Collapsed;
                BtnSearch.IsEnabled = true;
            }
        }

        private void DgList_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void DgList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (DgList.SelectedItem is AttractionItem item)
                OpenDetail(item);
        }

        private void BtnDetail_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is AttractionItem item)
                OpenDetail(item);
        }

        private void OpenDetail(AttractionItem item)
        {
            var win = new DetailWindow(item) { Owner = this };
            win.ShowDialog();
        }

        private async void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            NumPage.Value = 1;
            NumPageSize.Value = 10;

            await LoadDataAsync();
        }
    }
}