# 臺南市高齡照護與緊急救護資源視覺化系統

期末專題｜政府開放資料 + LiveCharts2 + 存檔功能

## 專案說明

本專案依範例 6（AQI 空氣品質監測）擴充，改用 **LiveCharts2**，並即時讀取政府資料開放平臺多筆臺南市資料：

1. [臺南市獨居老人人數](https://data.gov.tw/dataset/172377)
2. [臺南市社區照顧關懷據點及C級巷弄站聯絡名冊](https://data.gov.tw/dataset/103346)
3. [臺南市救護車資料](https://data.gov.tw/dataset/6833)
4. [中低收入老人特別照顧者](https://data.gov.tw/dataset/173130)
5. [中低收入老人租金／修繕補助](https://data.gov.tw/dataset/138737)

## 功能

- 即時從政府開放資料平台下載 CSV 並解析
- DataGrid 呈現完整資料
- 使用 **LiveCharts2** 繪製長條圖／圓餅圖／折線圖
- 可選擇 Top N 或全部資料繪圖
- 支援「存檔選定資料」（CSV 或 JSON），若有選取列則只存選取部分
- **智慧版面**：以詳細列表為主的資料（社區照顧關懷據點、救護車）會自動隱藏圖表區，讓資料列表佔滿空間

## 開發環境需求

- Visual Studio 2022（建議 17.8 以上）
- .NET 8 SDK
- Windows 10/11

## 專案結構
