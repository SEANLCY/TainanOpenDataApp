using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TainanOpenDataApp.Models
{
    public class ElderlyAloneData
    {
        public string 區域別 { get; set; } = string.Empty;
        public int 人數總計 { get; set; }
        public int 人數男 { get; set; }
        public int 人數女 { get; set; }
    }

    public class CareStationData
    {
        public string 區別 { get; set; } = string.Empty;
        public string 據點名稱 { get; set; } = string.Empty;
        public string 縣市別代碼 { get; set; } = string.Empty;
        public string 地址行政區域代碼 { get; set; } = string.Empty;
        public string 地址村里 { get; set; } = string.Empty;
        public string 地址街路門牌 { get; set; } = string.Empty;
        public string 電話 { get; set; } = string.Empty;
        public string 巷弄站 { get; set; } = string.Empty;
    }

    public class AmbulanceData
    {
        public string 縣市代碼 { get; set; } = string.Empty;
        public string 行政區代碼 { get; set; } = string.Empty;
        public string 行政區 { get; set; } = string.Empty;
        public string 救護車字號 { get; set; } = string.Empty;
        public string 牌照號碼 { get; set; } = string.Empty;
        public string 機構名稱 { get; set; } = string.Empty;
        public string 救護車種類 { get; set; } = string.Empty;
        public string 核准情形 { get; set; } = string.Empty;
    }

    /// <summary>
    /// 中低收入老人特別照顧者
    /// </summary>
    public class SpecialCaregiverData
    {
        public string 項目別 { get; set; } = string.Empty;
        public int 合計 { get; set; }
        public int 合計男 { get; set; }
        public int 合計女 { get; set; }
    }

    /// <summary>
    /// 中低收入老人租賃房屋租金或住宅修繕補助
    /// </summary>
    public class HousingSubsidyData
    {
        public string 項目別 { get; set; } = string.Empty;
        public int 總計人數 { get; set; }
        public int 總計人數男 { get; set; }
        public int 總計人數女 { get; set; }
        public int 總計人次 { get; set; }
        public long 總計補助金額 { get; set; }
        public int 低收入戶合計人數 { get; set; }
        public int 中低收入戶合計人數 { get; set; }
        public long 低收入戶補助總金額 { get; set; }
        public long 中低收入戶補助總金額 { get; set; }
    }

    public class DisplayRow : INotifyPropertyChanged
    {
        private string _category = string.Empty;
        private double _value1;
        private double _value2;
        private string _extra = string.Empty;

        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(); }
        }

        public double Value1
        {
            get => _value1;
            set { _value1 = value; OnPropertyChanged(); }
        }

        public double Value2
        {
            get => _value2;
            set { _value2 = value; OnPropertyChanged(); }
        }

        public string Extra
        {
            get => _extra;
            set { _extra = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
