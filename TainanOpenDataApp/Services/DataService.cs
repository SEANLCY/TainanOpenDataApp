using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text;
using TainanOpenDataApp.Models;

namespace TainanOpenDataApp.Services
{
    public class DatasetResource
    {
        public string Label { get; set; } = "";
        public string CsvUrl { get; set; } = "";
    }

    public class DatasetInfo
    {
        public string Name { get; set; } = "";
        public List<DatasetResource> Resources { get; set; } = new();
    }

    public class DataService
    {
        private static readonly HttpClient _http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(25)
        };

        public static readonly List<DatasetInfo> Datasets = new()
        {
            new DatasetInfo
            {
                Name = "獨居老人人數",
                Resources = new List<DatasetResource>
                {
                    new() { Label = "115年第3季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/ea79c3f3-73e5-49a3-92c8-ea0d43a84b10" },
                    new() { Label = "115年第2季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/0c62f6ac-573f-4e01-aead-781462bc5357" },
                    new() { Label = "115年第1季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/47f9fc12-d887-43fd-8bec-c9e748bd9428" },
                    new() { Label = "114年第4季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/8c88d5c1-8fe0-4914-8f7c-12fac18ea670" },
                    new() { Label = "114年第3季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/75dc02d0-6ad8-412e-8ba8-2db065414a9e" },
                    new() { Label = "114年第2季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/581d2ad7-74cb-43e8-b03a-a2e8ab675576" },
                    new() { Label = "114年第1季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/93fad45e-ae47-43ee-8979-057f9ec442e8" },
                    new() { Label = "113年第4季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/e28f43f7-231b-4b92-ae3f-d7340bb188fb" },
                    new() { Label = "113年第3季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/250be315-32bf-4642-beae-6fcced02bb14" },
                    new() { Label = "113年第2季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/54ce9263-d734-4148-a50b-734d116dd7e5" },
                    new() { Label = "113年第1季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/ff10393e-3eb6-46b6-8230-617aea6d6a95" },
                }
            },
            new DatasetInfo
            {
                Name = "社區照顧關懷據點",
                Resources = new List<DatasetResource>
                {
                    new() { Label = "115年 (115.02.28)", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/cc0e1aee-9e40-4c4f-8809-af11ab1d4205" },
                    new() { Label = "114年 (115.02.28)", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/ca745f77-baa8-45df-966c-1fe3a3fa545c" },
                    new() { Label = "114年 (114.08.31)", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/086b0d62-c799-4686-9d3b-74caa486c13e" },
                    new() { Label = "114年 (114.05.31)", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/bc19a18d-7368-4364-9c3a-f51f4462551d" },
                    new() { Label = "113年 (113.8.30)", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/4244ed6c-abe2-4322-9400-920f672808b5" },
                    new() { Label = "113年 (113.3.31)", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/f839ed7a-c8d0-4515-9a92-45f2ed4b4c24" },
                    new() { Label = "112年 (112.12.31)", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/49d75aec-1847-416a-8bce-1bdb3cc9293c" },
                }
            },
            new DatasetInfo
            {
                Name = "救護車資料",
                Resources = new List<DatasetResource>
                {
                    new() { Label = "113年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/c1adf62d-88b7-40c6-bed3-470d8964c3cd" },
                    new() { Label = "111年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/89f70ea9-8f14-4c07-b537-cc1a3c0b34af" },
                    new() { Label = "110年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/8d450973-8e5a-42b4-859c-32fc5a5e4573" },
                    new() { Label = "109年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/1cd54f3a-a61d-4699-b61f-28393549e883" },
                    new() { Label = "108年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/e00888bf-961b-44ef-8fb0-15ac1663f8ff" },
                    new() { Label = "106年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/0be9e0c6-1e00-46ea-96d6-09c3cb6a204d" },
                    new() { Label = "105年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/ee8727fb-568d-4ed4-9d53-10a1473538ef" },
                    new() { Label = "104年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/0ebd91c6-4675-4943-b1ef-8c4c20e49f1a" },
                }
            },
            new DatasetInfo
            {
                Name = "中低收入老人特別照顧者",
                Resources = new List<DatasetResource>
                {
                    new() { Label = "115年第2季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/e97273b2-8709-4d17-b76a-befe664b7973" },
                    new() { Label = "115年第1季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/ff8b2d33-5f26-47e2-bf7c-5dabfa598f98" },
                    new() { Label = "114年第4季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/8776489d-872c-4124-b8bb-7b1d92a68d7a" },
                    new() { Label = "114年第3季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/9bf1fa40-95c2-42d3-b086-e2b80314d90e" },
                    new() { Label = "114年第2季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/a0bb7dd2-0c4a-4ceb-ab10-d4536fb2f4da" },
                    new() { Label = "114年第1季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/ad2493b3-6085-4924-8860-592a38420a2d" },
                    new() { Label = "113年第4季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/3557fac7-e08d-464f-bd3f-b38444ae3376" },
                    new() { Label = "113年第3季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/6d121624-d0cb-401d-9da0-b39d1c0393a1" },
                    new() { Label = "113年第2季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/9bfe5c21-8204-43df-973b-1f6fcaceb4e8" },
                    new() { Label = "113年第1季", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/25553f64-ff9b-4b4f-8922-1bae20811fc5" },
                }
            },
            new DatasetInfo
            {
                Name = "中低收入老人租金/修繕補助",
                Resources = new List<DatasetResource>
                {
                    new() { Label = "114年下半年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/8b904829-1416-4b12-afba-bc24931e0c0b" },
                    new() { Label = "114年上半年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/32a16cc5-e42e-45db-ad95-cb2e828459f4" },
                    new() { Label = "113年下半年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/10625e88-8590-49c6-8b2f-79f773ece1ea" },
                    new() { Label = "113年上半年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/f0d7be01-c614-4d14-b800-77131fc9a6ae" },
                    new() { Label = "112年下半年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/799c1221-49f3-4f74-9793-b2e5476beeaa" },
                    new() { Label = "112年上半年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/ecb2bff8-2546-4a7d-8742-a4ce0c19dbda" },
                    new() { Label = "111年下半年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/a6a0cbdb-50fa-4f3b-ad55-abb99838a398" },
                    new() { Label = "111年上半年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/ad833c4d-c07c-4f02-9979-74f94540278e" },
                    new() { Label = "110年下半年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/d462253b-376e-422a-b049-8071d45a2725" },
                    new() { Label = "110年上半年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/6787768c-5acd-4ec8-8151-15310b8fbd0c" },
                    new() { Label = "109年下半年", CsvUrl = "https://data.tainan.gov.tw/File/ResourceCsvDownload/735ee06f-c0f0-4ba9-be50-2d606e331973" },
                }
            }
        };

        public async Task<List<ElderlyAloneData>> GetElderlyAloneAsync(string csvUrl)
        {
            var csv = await DownloadCsvAsync(csvUrl);
            return ParseElderlyAlone(csv);
        }

        public async Task<List<CareStationData>> GetCareStationsAsync(string csvUrl)
        {
            var csv = await DownloadCsvAsync(csvUrl);
            return ParseCareStations(csv);
        }

        public async Task<List<AmbulanceData>> GetAmbulancesAsync(string csvUrl)
        {
            var csv = await DownloadCsvAsync(csvUrl);
            return ParseAmbulances(csv);
        }

        public async Task<List<SpecialCaregiverData>> GetSpecialCaregiversAsync(string csvUrl)
        {
            var csv = await DownloadCsvAsync(csvUrl);
            return ParseSpecialCaregivers(csv);
        }

        public async Task<List<HousingSubsidyData>> GetHousingSubsidyAsync(string csvUrl)
        {
            var csv = await DownloadCsvAsync(csvUrl);
            return ParseHousingSubsidy(csv);
        }

        private async Task<string> DownloadCsvAsync(string url)
        {
            using var response = await _http.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var bytes = await response.Content.ReadAsByteArrayAsync();

            string text;
            try
            {
                text = Encoding.UTF8.GetString(bytes);
                if (text.Contains('\uFFFD') || text.Count(c => c > 127) < 5)
                    text = Encoding.GetEncoding("big5").GetString(bytes);
            }
            catch
            {
                text = Encoding.GetEncoding("big5").GetString(bytes);
            }

            if (text.Length > 0 && text[0] == '\uFEFF')
                text = text[1..];

            return text;
        }

        private List<ElderlyAloneData> ParseElderlyAlone(string csv)
        {
            var list = new List<ElderlyAloneData>();
            using var reader = new StringReader(csv);
            var headerLine = reader.ReadLine();
            if (string.IsNullOrWhiteSpace(headerLine)) return list;

            var headers = SplitCsvLine(headerLine);
            // 各期別欄名不同：舊檔為「區域別,人數-總計,人數-男,人數-女」；
            // 114Q1 總計欄為「人數總計」；114Q3 起為「Seq,序號,區域別,總計,男,女」。
            int idxDistrict = FindCsvColumn(headers, "區域別");
            int idxTotal = FindCsvColumn(headers, "人數-總計", "人數總計", "總計");
            int idxMale = FindCsvColumn(headers, "人數-男", "人數男", "男");
            int idxFemale = FindCsvColumn(headers, "人數-女", "人數女", "女");

            if (idxDistrict < 0 || idxTotal < 0 || idxMale < 0 || idxFemale < 0)
            {
                idxDistrict = 0;
                idxTotal = 1;
                idxMale = 2;
                idxFemale = 3;
            }

            int minCols = Math.Max(Math.Max(idxDistrict, idxTotal), Math.Max(idxMale, idxFemale)) + 1;

            while (reader.ReadLine() is { } line)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var cols = SplitCsvLine(line);
                if (cols.Length < minCols) continue;

                list.Add(new ElderlyAloneData
                {
                    區域別 = cols[idxDistrict].Trim(),
                    人數總計 = ParseInt(cols[idxTotal]),
                    人數男 = ParseInt(cols[idxMale]),
                    人數女 = ParseInt(cols[idxFemale])
                });
            }
            return list;
        }

        private static int FindCsvColumn(string[] headers, params string[] names)
        {
            foreach (var name in names)
            {
                for (int i = 0; i < headers.Length; i++)
                {
                    if (string.Equals(headers[i].Trim(), name, StringComparison.OrdinalIgnoreCase))
                        return i;
                }
            }
            return -1;
        }

        private List<CareStationData> ParseCareStations(string csv)
        {
            var list = new List<CareStationData>();
            using var reader = new StringReader(csv);
            _ = reader.ReadLine();
            while (reader.ReadLine() is { } line)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var cols = SplitCsvLine(line);
                if (cols.Length < 7) continue;

                list.Add(new CareStationData
                {
                    區別 = cols[0].Trim(),
                    據點名稱 = cols[1].Trim(),
                    縣市別代碼 = cols.Length > 2 ? cols[2].Trim() : "",
                    地址行政區域代碼 = cols.Length > 3 ? cols[3].Trim() : "",
                    地址村里 = cols.Length > 4 ? cols[4].Trim() : "",
                    地址街路門牌 = cols.Length > 5 ? cols[5].Trim() : "",
                    電話 = cols.Length > 6 ? cols[6].Trim() : "",
                    巷弄站 = cols.Length > 7 ? cols[7].Trim() : ""
                });
            }
            return list;
        }

        private List<AmbulanceData> ParseAmbulances(string csv)
        {
            var list = new List<AmbulanceData>();
            using var reader = new StringReader(csv);
            _ = reader.ReadLine();
            while (reader.ReadLine() is { } line)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var cols = SplitCsvLine(line);
                if (cols.Length < 6) continue;

                list.Add(new AmbulanceData
                {
                    縣市代碼 = cols[0].Trim(),
                    行政區代碼 = cols.Length > 1 ? cols[1].Trim() : "",
                    行政區 = cols.Length > 2 ? cols[2].Trim() : "",
                    救護車字號 = cols.Length > 3 ? cols[3].Trim() : "",
                    牌照號碼 = cols.Length > 4 ? cols[4].Trim() : "",
                    機構名稱 = cols.Length > 5 ? cols[5].Trim() : "",
                    救護車種類 = cols.Length > 6 ? cols[6].Trim() : "",
                    核准情形 = cols.Length > 7 ? cols[7].Trim() : ""
                });
            }
            return list;
        }

        private List<SpecialCaregiverData> ParseSpecialCaregivers(string csv)
        {
            var list = new List<SpecialCaregiverData>();
            using var reader = new StringReader(csv);
            _ = reader.ReadLine();
            while (reader.ReadLine() is { } line)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var cols = SplitCsvLine(line);
                // 可能有 Seq 欄位在最前
                int offset = 0;
                if (cols.Length > 0 && int.TryParse(cols[0].Trim(), out _))
                    offset = 1;
                if (cols.Length < offset + 4) continue;

                list.Add(new SpecialCaregiverData
                {
                    項目別 = cols[offset].Trim(),
                    合計 = ParseInt(cols[offset + 1]),
                    合計男 = ParseInt(cols[offset + 2]),
                    合計女 = ParseInt(cols[offset + 3])
                });
            }
            return list;
        }

        private List<HousingSubsidyData> ParseHousingSubsidy(string csv)
        {
            var list = new List<HousingSubsidyData>();
            using var reader = new StringReader(csv);
            _ = reader.ReadLine();
            while (reader.ReadLine() is { } line)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var cols = SplitCsvLine(line);
                if (cols.Length < 8) continue;

                list.Add(new HousingSubsidyData
                {
                    項目別 = cols[0].Trim(),
                    總計人數 = ParseInt(cols[1]),
                    總計人數男 = ParseInt(cols[2]),
                    總計人數女 = ParseInt(cols[3]),
                    總計人次 = ParseInt(cols[4]),
                    總計補助金額 = ParseLong(cols[7]),
                    低收入戶合計人數 = cols.Length > 8 ? ParseInt(cols[8]) : 0,
                    低收入戶補助總金額 = cols.Length > 14 ? ParseLong(cols[14]) : 0,
                    中低收入戶合計人數 = cols.Length > 15 ? ParseInt(cols[15]) : 0,
                    中低收入戶補助總金額 = cols.Length > 21 ? ParseLong(cols[21]) : 0
                });
            }
            return list;
        }

        private static string[] SplitCsvLine(string line)
        {
            var result = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;

            foreach (char c in line)
            {
                if (c == '"') { inQuotes = !inQuotes; continue; }
                if (c == ',' && !inQuotes) { result.Add(sb.ToString()); sb.Clear(); continue; }
                sb.Append(c);
            }
            result.Add(sb.ToString());
            return result.ToArray();
        }

        private static int ParseInt(string s)
        {
            s = s.Trim().Replace(",", "");
            return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v) ? v : 0;
        }

        private static long ParseLong(string s)
        {
            s = s.Trim().Replace(",", "");
            return long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out long v) ? v : 0;
        }

        public static void SaveToCsv(IEnumerable<object> rows, string filePath, string[] headers, Func<object, string[]> toColumns)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", headers.Select(h => EscapeCsv(h))));
            foreach (var row in rows)
            {
                var cols = toColumns(row);
                sb.AppendLine(string.Join(",", cols.Select(EscapeCsv)));
            }
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }

        private static string EscapeCsv(string? value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
                return $"\"{value.Replace("\"", "\"\"")}\"";
            return value;
        }
    }
}
