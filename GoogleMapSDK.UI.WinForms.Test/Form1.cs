using GoogleMapSDK.API;
using GoogleMapSDK.Contract.Contracts.API;
using GoogleMapSDK.Contract.Contracts.Components;
using GoogleMapSDK.Contract.Contracts.Presenter;
using GoogleMapSDK.Contract.Models.AutoComplete;
using GoogleMapSDK.Contract.Models.Review;
using GoogleMapSDK.UI.WinForms.Components.AutoComplete;
using GoogleMapSDK.UI.WinForms.Components.Carousel;
using GoogleMapSDK.UI.WinForms.Components.GMap;
using GoogleMapSDK.UI.WinForms.Components.Reviews;
using IoC_Container.Attributes;
using IoC_Container.Factory;
using WinFormGMap = GoogleMapSDK.UI.WinForms.Components.GMap.GMap;

namespace GoogleMapSDK.UI.WinForms.Test
{
    public partial class Form1 : Form
    {
        private ICarouselView Carousel;
        private IReviewsView Reviews;
        private WinFormGMap GMap;
        public Form1(BaseAutoComplete<Place> origin, BaseAutoComplete<Place> desti, BaseAutoComplete<Video> videoTest, ICarouselView carousel, IReviewsView reviews, WinFormGMap gMap)
        {
            InitializeComponent();
            origin.OnSelectedItem += OnSelectedItem;
            desti.OnSelectedItem += OnSelectedItem;
            Carousel = carousel;
            Reviews = reviews;
            FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel();
            flowLayoutPanel.Dock = DockStyle.Fill;
            flowLayoutPanel.AutoScroll = true;
            flowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            Controls.Add(flowLayoutPanel);
            flowLayoutPanel.Controls.Add(origin);
            flowLayoutPanel.Controls.Add(desti);
            Button routeBtn = new Button();
            routeBtn.Text = "¸ô½u³W¹º";
            routeBtn.Click += OnClick;
            flowLayoutPanel.Controls.Add(routeBtn);
            flowLayoutPanel.Controls.Add(videoTest);
            flowLayoutPanel.Controls.Add((Control)carousel);
            flowLayoutPanel.Controls.Add((Control)reviews);
            gMap.Size = new Size(1000, 1500);
            flowLayoutPanel.Controls.Add(gMap);
            GMap = gMap;
        }

        private async void OnSelectedItem(object? sender, Place place)
        {
            string placeId = place.Value;
            await Reviews.GetReviews(placeId);
            await Carousel.GetImages(placeId);
            await GMap.GetGMapDatas(placeId);
        }

        private void OnSelectedItem(object? sender, Video video)
        {
            MessageBox.Show(video.Title);
        }
        private void OnClick(object sender, EventArgs e)
        {
            GMap.AddRoutes(GMap.RouteLatLngs);
        }
    }
}
