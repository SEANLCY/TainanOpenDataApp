using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Microsoft.Win32;
using SkiaSharp;
using TainanOpenDataApp.Models;
using TainanOpenDataApp.Services;

namespace TainanOpenDataApp
{
    public partial class MainWindow : Window
    {
        private readonly DataService _dataService = new();
        private string _currentDataset = "獨居老人人數";
        private object? _rawData;
        private readonly ObservableCollection<DisplayRow> _displayRows = new();

        public MainWindow()
        {
            InitializeComponent();
            MainDataGrid.ItemsSource = _displayRows;

            // 填入資料集清單
            foreach (var ds in DataService.Datasets)
                DatasetComboBox.Items.Add(ds.Name);

            DatasetComboBox.SelectedIndex = 0;
            RefreshYearCombo();
            AdjustLayoutForDataset();
            StatusText.Text = "就緒｜請選擇資料集與年度後按下「即時讀取資料」";
        }

        private void DatasetComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StatusText == null || DatasetComboBox == null) return;
            if (DatasetComboBox.SelectedItem is string name)
            {
                _currentDataset = name;
                RefreshYearCombo();
                AdjustLayoutForDataset();
                StatusText.Text = $"已選擇：{_currentDataset}｜請選擇年度後讀取";
            }
        }

        private void RefreshYearCombo()
        {
            if (YearComboBox == null) return;
            YearComboBox.Items.Clear();

            var ds = DataService.Datasets.FirstOrDefault(d => d.Name == _currentDataset);
            if (ds == null) return;

            foreach (var r in ds.Resources)
                YearComboBox.Items.Add(r.Label);

            if (YearComboBox.Items.Count > 0)
                YearComboBox.SelectedIndex = 0;
        }

        private string? GetSelectedCsvUrl()
        {
            var ds = DataService.Datasets.FirstOrDefault(d => d.Name == _currentDataset);
            if (ds == null) return null;
            if (YearComboBox.SelectedItem is not string label) return null;
            return ds.Resources.FirstOrDefault(r => r.Label == label)?.CsvUrl;
        }

        private async void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            var url = GetSelectedCsvUrl();
            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("請先選擇資料集與年度", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var yearLabel = YearComboBox.SelectedItem?.ToString() ?? "";

            LoadButton.IsEnabled = false;
            SaveButton.IsEnabled = false;
            LoadingOverlay.Visibility = Visibility.Visible;
            StatusText.Text = $"正在讀取「{_currentDataset}」{yearLabel}...";

            try
            {
                switch (_currentDataset)
                {
                    case "獨居老人人數":
                        var elderly = await _dataService.GetElderlyAloneAsync(url);
                        _rawData = elderly;
                        BindElderly(elderly);
                        break;

                    case "社區照顧關懷據點":
                        var stations = await _dataService.GetCareStationsAsync(url);
                        _rawData = stations;
                        BindCareStations(stations);
                        break;

                    case "救護車資料":
                        var ambulances = await _dataService.GetAmbulancesAsync(url);
                        _rawData = ambulances;
                        BindAmbulances(ambulances);
                        break;

                    case "中低收入老人特別照顧者":
                        var caregivers = await _dataService.GetSpecialCaregiversAsync(url);
                        _rawData = caregivers;
                        BindSpecialCaregivers(caregivers);
                        break;

                    case "中低收入老人租金/修繕補助":
                        var subsidy = await _dataService.GetHousingSubsidyAsync(url);
                        _rawData = subsidy;
                        BindHousingSubsidy(subsidy);
                        break;
                }

                SaveButton.IsEnabled = true;
                GridTitle.Text = $"資料列表 ｜ {_currentDataset} ｜ {yearLabel}";
                AdjustLayoutForDataset();
                StatusText.Text = NeedsChart()
                    ? $"讀取成功｜{_currentDataset} {yearLabel} 共 {_displayRows.Count} 筆（含圖表）"
                    : $"讀取成功｜{_currentDataset} {yearLabel} 共 {_displayRows.Count} 筆（列表模式）";
                UpdateChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"讀取失敗：\n{ex.Message}\n\n請確認網路連線，或稍後再試。",
                    "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusText.Text = "讀取失敗";
            }
            finally
            {
                LoadingOverlay.Visibility = Visibility.Collapsed;
                LoadButton.IsEnabled = true;
            }
        }

        private void BindElderly(List<ElderlyAloneData> data)
        {
            _displayRows.Clear();
            foreach (var item in data.Where(d => !d.區域別.Contains("總計")))
            {
                _displayRows.Add(new DisplayRow
                {
                    Category = item.區域別,
                    Value1 = item.人數總計,
                    Value2 = item.人數男,
                    Extra = $"女：{item.人數女}"
                });
            }
            MainDataGrid.ItemsSource = null;
            MainDataGrid.ItemsSource = data;
        }

        private void BindCareStations(List<CareStationData> data)
        {
            _displayRows.Clear();
            var groups = data.GroupBy(d => d.區別)
                             .Select(g => new { District = g.Key, Count = g.Count() })
                             .OrderByDescending(x => x.Count)
                             .ToList();

            foreach (var g in groups)
            {
                _displayRows.Add(new DisplayRow
                {
                    Category = g.District,
                    Value1 = g.Count,
                    Extra = "據點數"
                });
            }
            MainDataGrid.ItemsSource = data;
        }

        private void BindAmbulances(List<AmbulanceData> data)
        {
            _displayRows.Clear();
            var groups = data.GroupBy(d => d.行政區)
                             .Select(g => new { District = g.Key, Count = g.Count() })
                             .OrderByDescending(x => x.Count)
                             .ToList();

            foreach (var g in groups)
            {
                _displayRows.Add(new DisplayRow
                {
                    Category = g.District,
                    Value1 = g.Count,
                    Extra = "救護車數"
                });
            }
            MainDataGrid.ItemsSource = data;
        }

        private void BindSpecialCaregivers(List<SpecialCaregiverData> data)
        {
            _displayRows.Clear();
            foreach (var item in data)
            {
                _displayRows.Add(new DisplayRow
                {
                    Category = item.項目別,
                    Value1 = item.合計,
                    Value2 = item.合計男,
                    Extra = $"女：{item.合計女}"
                });
            }
            MainDataGrid.ItemsSource = data;
        }

        private void BindHousingSubsidy(List<HousingSubsidyData> data)
        {
            _displayRows.Clear();
            foreach (var item in data)
            {
                _displayRows.Add(new DisplayRow
                {
                    Category = item.項目別,
                    Value1 = item.總計人數,
                    Value2 = item.總計補助金額,
                    Extra = $"人次：{item.總計人次}"
                });
            }
            MainDataGrid.ItemsSource = data;
        }

        private void ChartType_Changed(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded) return;
            UpdateChart();
        }

        private void TopNCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            UpdateChart();
        }

        private void UpdateChart()
        {
            if (_displayRows.Count == 0)
            {
                CartesianChart.Series = Array.Empty<ISeries>();
                PieChart.Series = Array.Empty<ISeries>();
                return;
            }

            int topN = 15;
            if (TopNCombo.SelectedItem is ComboBoxItem item)
            {
                var text = item.Content?.ToString() ?? "15";
                if (text == "全部") topN = _displayRows.Count;
                else int.TryParse(text, out topN);
            }

            var source = _displayRows.Take(topN).ToList();
            bool isPie = RbPie.IsChecked == true;
            bool isLine = RbLine.IsChecked == true;

            if (isPie)
            {
                CartesianChart.Visibility = Visibility.Collapsed;
                PieChart.Visibility = Visibility.Visible;

                PieChart.Series = source.Select(r => new PieSeries<double>
                {
                    Values = new[] { r.Value1 },
                    Name = r.Category,
                    DataLabelsPaint = new SolidColorPaint(SKColors.White),
                    DataLabelsSize = 11,
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle
                }).ToArray();
            }
            else
            {
                PieChart.Visibility = Visibility.Collapsed;
                CartesianChart.Visibility = Visibility.Visible;

                if (isLine)
                {
                    CartesianChart.Series = new ISeries[]
                    {
                        new LineSeries<double>
                        {
                            Values = source.Select(r => r.Value1).ToArray(),
                            Name = GetValueName(),
                            Fill = null,
                            GeometrySize = 8,
                            Stroke = new SolidColorPaint(SKColors.DodgerBlue, 3)
                        }
                    };
                }
                else
                {
                    CartesianChart.Series = new ISeries[]
                    {
                        new ColumnSeries<double>
                        {
                            Values = source.Select(r => r.Value1).ToArray(),
                            Name = GetValueName(),
                            Fill = new SolidColorPaint(SKColors.CornflowerBlue),
                            MaxBarWidth = 36
                        }
                    };
                }

                CartesianChart.XAxes = new[]
                {
                    new Axis
                    {
                        Labels = source.Select(r => r.Category).ToArray(),
                        LabelsRotation = 28,
                        TextSize = 11
                    }
                };
                CartesianChart.YAxes = new[]
                {
                    new Axis { Name = GetValueName(), TextSize = 12 }
                };
            }
        }

        private string GetValueName() => _currentDataset switch
        {
            "獨居老人人數" => "人數",
            "社區照顧關懷據點" => "據點數",
            "救護車資料" => "救護車數",
            "中低收入老人特別照顧者" => "人數",
            "中低收入老人租金/修繕補助" => "人數",
            _ => "數值"
        };

        /// <summary>
        /// 以詳細列表為主、圖表僅為次要摘要的資料集，不需要保留圖表區域。
        /// </summary>
        private bool NeedsChart() => _currentDataset switch
        {
            "社區照顧關懷據點" => false,
            "救護車資料" => false,
            _ => true
        };

        /// <summary>
        /// 依資料集類型調整右側版面：不需要圖表時隱藏圖表區並讓資料列表佔滿空間。
        /// </summary>
        private void AdjustLayoutForDataset()
        {
            if (ChartSettingsPanel == null || ChartBorder == null) return;

            if (NeedsChart())
            {
                DataGridRow.Height = new GridLength(1.05, GridUnitType.Star);
                SpacerRow.Height = new GridLength(12);
                ChartRow.Height = new GridLength(0.95, GridUnitType.Star);
                ChartBorder.Visibility = Visibility.Visible;
                ChartSettingsPanel.Visibility = Visibility.Visible;
            }
            else
            {
                DataGridRow.Height = new GridLength(1, GridUnitType.Star);
                SpacerRow.Height = new GridLength(0);
                ChartRow.Height = new GridLength(0);
                ChartBorder.Visibility = Visibility.Collapsed;
                ChartSettingsPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (_rawData == null)
            {
                MessageBox.Show("尚無資料可存檔", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var yearLabel = YearComboBox.SelectedItem?.ToString()?.Replace(" ", "") ?? "";
            var dlg = new SaveFileDialog
            {
                Filter = "CSV 檔案 (*.csv)|*.csv|JSON 檔案 (*.json)|*.json",
                FileName = $"{_currentDataset}_{yearLabel}_{DateTime.Now:yyyyMMdd_HHmm}",
                DefaultExt = ".csv"
            };

            if (dlg.ShowDialog() != true) return;

            try
            {
                var selected = MainDataGrid.SelectedItems.Cast<object>().ToList();
                bool useSelected = selected.Count > 0;

                if (dlg.FilterIndex == 1)
                    SaveAsCsv(dlg.FileName, useSelected ? selected : null);
                else
                {
                    var json = System.Text.Json.JsonSerializer.Serialize(
                        useSelected ? selected : _rawData,
                        new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(dlg.FileName, json, System.Text.Encoding.UTF8);
                }

                MessageBox.Show($"已成功存檔至：\n{dlg.FileName}\n\n{(useSelected ? $"（僅存選取的 {selected.Count} 筆）" : "（存全部資料）")}",
                    "存檔成功", MessageBoxButton.OK, MessageBoxImage.Information);
                StatusText.Text = $"已存檔：{Path.GetFileName(dlg.FileName)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"存檔失敗：{ex.Message}", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveAsCsv(string path, List<object>? selected)
        {
            switch (_currentDataset)
            {
                case "獨居老人人數":
                    var eList = selected?.Cast<ElderlyAloneData>().ToList()
                                ?? (_rawData as List<ElderlyAloneData>)!;
                    DataService.SaveToCsv(eList, path,
                        new[] { "區域別", "人數總計", "人數-男", "人數-女" },
                        o =>
                        {
                            var d = (ElderlyAloneData)o;
                            return new[] { d.區域別, d.人數總計.ToString(), d.人數男.ToString(), d.人數女.ToString() };
                        });
                    break;

                case "社區照顧關懷據點":
                    var cList = selected?.Cast<CareStationData>().ToList()
                                ?? (_rawData as List<CareStationData>)!;
                    DataService.SaveToCsv(cList, path,
                        new[] { "區別", "據點名稱", "地址-村里", "地址-街路門牌", "電話", "巷弄站" },
                        o =>
                        {
                            var d = (CareStationData)o;
                            return new[] { d.區別, d.據點名稱, d.地址村里, d.地址街路門牌, d.電話, d.巷弄站 };
                        });
                    break;

                case "救護車資料":
                    var aList = selected?.Cast<AmbulanceData>().ToList()
                                ?? (_rawData as List<AmbulanceData>)!;
                    DataService.SaveToCsv(aList, path,
                        new[] { "行政區", "救護車字號", "牌照號碼", "機構名稱", "救護車種類", "核准情形" },
                        o =>
                        {
                            var d = (AmbulanceData)o;
                            return new[] { d.行政區, d.救護車字號, d.牌照號碼, d.機構名稱, d.救護車種類, d.核准情形 };
                        });
                    break;

                case "中低收入老人特別照顧者":
                    var sList = selected?.Cast<SpecialCaregiverData>().ToList()
                                ?? (_rawData as List<SpecialCaregiverData>)!;
                    DataService.SaveToCsv(sList, path,
                        new[] { "項目別", "合計", "合計男", "合計女" },
                        o =>
                        {
                            var d = (SpecialCaregiverData)o;
                            return new[] { d.項目別, d.合計.ToString(), d.合計男.ToString(), d.合計女.ToString() };
                        });
                    break;

                case "中低收入老人租金/修繕補助":
                    var hList = selected?.Cast<HousingSubsidyData>().ToList()
                                ?? (_rawData as List<HousingSubsidyData>)!;
                    DataService.SaveToCsv(hList, path,
                        new[] { "項目別", "總計人數", "總計人數男", "總計人數女", "總計人次", "總計補助金額", "低收入戶合計人數", "中低收入戶合計人數" },
                        o =>
                        {
                            var d = (HousingSubsidyData)o;
                            return new[] {
                                d.項目別, d.總計人數.ToString(), d.總計人數男.ToString(), d.總計人數女.ToString(),
                                d.總計人次.ToString(), d.總計補助金額.ToString(),
                                d.低收入戶合計人數.ToString(), d.中低收入戶合計人數.ToString()
                            };
                        });
                    break;
            }
        }
    }
}
