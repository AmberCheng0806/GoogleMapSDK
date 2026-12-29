using GoogleMapSDK.Contract.Contracts.Components;
using GoogleMapSDK.Contract.Contracts.Presenter;
using System;
using System.Drawing;
using System.Security.Policy;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GoogleMapSDK.UI.WinForms.Components.PlaceCard
{
    public partial class PlaceCard : UserControl, IPlaceCardView
    {
        public new string Name { get; set; }
        public string Type { get; set; }
        public double Rating { get; set; }
        public int UserRatingCount { get; set; }
        public string PriceRange { get; set; }
        public bool? OpenNow { get; set; }
        public string[] WeekdayDescriptions { get; set; }
        public string NextOpenTime { get; set; }
        public string NextCloseTime { get; set; }
        public string PhoneNumber { get; set; }
        public string Photo { get; set; }
        public string OpeningStatus => OpenNow == true ? "營業中" : OpenNow == null ? null : "已打烊";

        /// <summary>資料、版面或圖片載入完成後觸發（Tooltip 可在此重新截圖並重繪地圖）</summary>
        public event EventHandler Rendered;

        private IPlaceCardPresenter PlaceCardPresenter;
        private static readonly HttpClient Http = new HttpClient();

        public PlaceCard(IPlaceCardPresenter placeCardPresenter)
        {
            InitializeComponent();
            PlaceCardPresenter = placeCardPresenter;
            pictureBox1.LoadCompleted += (s, e) => Rendered?.Invoke(this, EventArgs.Empty);
        }

        public async Task GetPlaceCard(string placeId)
        {
            var place = await PlaceCardPresenter.GetPlaceCard(placeId);
            Name = place.Name;
            Type = place.Type;
            UserRatingCount = place.UserRatingCount;
            Rating = place.Rating;
            PriceRange = place.PriceRange;
            OpenNow = place.OpenNow;
            WeekdayDescriptions = place.WeekdayDescriptions;
            NextOpenTime = place.NextOpenTime;
            NextCloseTime = place.NextCloseTime;
            PhoneNumber = place.PhoneNumber;
            Photo = place.Photo;
            await RenderPlaceCard();
        }

        private static bool Has(string s) => !string.IsNullOrWhiteSpace(s);

        private async Task RenderPlaceCard()
        {
            SuspendLayout();

            // 文字內容
            NameLab.Text = Name;
            RatingLab.Text = $"{Rating:0.0}";
            CountLab.Text = $"({UserRatingCount:N0})";
            TypeLab.Text = $"·  {Type}";
            PriceLab.Text = PriceRange;
            StatusLab.Text = OpeningStatus;
            OpenTimeLab.Text = NextOpenTime;
            CloseTimeLab.Text = NextCloseTime;
            PhoneLab.Text = PhoneNumber;

            // 沒資料就隱藏；TableLayoutPanel 的列為 AutoSize，隱藏後會自動收合
            TypeLab.Visible = Has(Type);
            PriceLab.Visible = Has(PriceRange);
            StatusLab.Visible = Has(OpeningStatus);
            openRow.Visible = Has(NextOpenTime);
            closeRow.Visible = Has(NextCloseTime);
            phoneRow.Visible = Has(PhoneNumber);

            // 營業狀態顏色
            if (OpenNow == true)
            {
                StatusLab.BackColor = Color.FromArgb(230, 244, 234);
                StatusLab.ForeColor = Color.FromArgb(24, 128, 56);
            }
            else
            {
                StatusLab.BackColor = Color.FromArgb(252, 232, 230);
                StatusLab.ForeColor = Color.FromArgb(217, 48, 37);
            }

            // 照片
            bool hasPhoto = Has(Photo);
            pictureBox1.Visible = hasPhoto;
            if (hasPhoto) pictureBox1.Image = await LoadBitmapAsync(Photo);
            else pictureBox1.Image = null;

            ResumeLayout(true);
            FitHeightToContent();
            Rendered?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>依目前內容把卡片高度縮到剛好（寬度不變）</summary>
        private void FitHeightToContent()
        {
            rootLayout.PerformLayout();
            int h = rootLayout.GetPreferredSize(new Size(ClientSize.Width, 0)).Height;
            ClientSize = new Size(ClientSize.Width, h);
        }
        public async Task<Bitmap> LoadBitmapAsync(string uri)
        {
            if (string.IsNullOrEmpty(uri)) return null;

            var bytes = await Http.GetByteArrayAsync(uri);
            using (var stream = new MemoryStream(bytes))
            using (var temp = Image.FromStream(stream))
                return new Bitmap(temp);
        }
    }
}