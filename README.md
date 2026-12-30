# 臺南市高齡照護與緊急救護資源視覺化系統

期末專題｜政府開放資料 + LiveCharts2 + 存檔功能

## 專案說明

本專案依範例 6（AQI 空氣品質監測）擴充，改用 **LiveCharts2**，並即時讀取政府資料開放平臺三筆臺南市資料：

1. [臺南市獨居老人人數](https://data.gov.tw/dataset/172377)
2. [臺南市社區照顧關懷據點及C級巷弄站聯絡名冊](https://data.gov.tw/dataset/103346)
3. [臺南市救護車資料](https://data.gov.tw/dataset/6833)

## 功能

- 即時從政府開放資料平台下載 CSV 並解析
- DataGrid 呈現完整資料
- 使用 **LiveCharts2** 繪製長條圖 / 圓餅圖 / 折線圖
- 可選擇 Top N 或全部資料繪圖
- 支援「存檔選定資料」（CSV 或 JSON），若有選取列則只存選取部分

## 開發環境需求

- Visual Studio 2022（建議 17.8 以上）
- .NET 8 SDK
- Windows 10/11

## 如何開啟與執行

1. 解壓縮後，用 Visual Studio 開啟 `TainanOpenDataApp.sln`
2. 第一次開啟會自動還原 NuGet 套件（LiveChartsCore.SkiaSharpView.WPF）
3. 按 F5 或「開始偵錯」即可執行

若 NuGet 還原失敗，可在「套件管理員主控台」執行：

```
Update-Package -reinstall
```

或手動安裝：

```
Install-Package LiveChartsCore.SkiaSharpView.WPF -Version 2.0.0-rc5.4
```

## 專案結構

```
TainanOpenDataApp/
├── TainanOpenDataApp.sln
├── TainanOpenDataApp/
│   ├── TainanOpenDataApp.csproj
│   ├── App.xaml / App.xaml.cs
│   ├── MainWindow.xaml / MainWindow.xaml.cs
│   ├── Models/
│   │   └── DataModels.cs
│   └── Services/
│       └── DataService.cs
└── README.md
```

## 資料授權

資料來自政府資料開放平臺，採「政府資料開放授權條款-第1版」。

## 作者

期末專題｜2026
