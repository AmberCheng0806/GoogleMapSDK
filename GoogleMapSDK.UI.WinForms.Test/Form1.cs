using GoogleMapSDK.API;
using GoogleMapSDK.Contract.Contracts.API;
using GoogleMapSDK.Contract.Contracts.Components;
using GoogleMapSDK.Contract.Contracts.Map;
using GoogleMapSDK.Contract.Contracts.Presenter;
using GoogleMapSDK.Contract.Models.AutoComplete;
using GoogleMapSDK.Contract.Models.Review;
using GoogleMapSDK.Contract.Models.Route;
using GoogleMapSDK.Core.Components.GMap;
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
        private LatLng currentLocation;
        public Form1(BaseAutoComplete<Place> origin, BaseAutoComplete<Place> desti, BaseAutoComplete<Place> intermediate, BaseAutoComplete<Video> videoTest, ICarouselView carousel, IReviewsView reviews, WinFormGMap gMap)
        {
            InitializeComponent();
            origin.OnSelectedItem += OnSelectedOrigin;
            desti.OnSelectedItem += OnSelectedDesti;
            intermediate.OnSelectedItem += OnSelectedIntermediate;
            Carousel = carousel;
            Reviews = reviews;
            FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel();
            flowLayoutPanel.Dock = DockStyle.Fill;
            flowLayoutPanel.AutoScroll = true;
            flowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            Controls.Add(flowLayoutPanel);
            flowLayoutPanel.Controls.Add(origin);
            flowLayoutPanel.Controls.Add(intermediate);
            flowLayoutPanel.Controls.Add(desti);
            Button routeBtn = new Button();
            routeBtn.Text = "路線規劃";
            routeBtn.Click += routeBtn_Click;
            Button deletePlaceBtn = new Button();
            deletePlaceBtn.Text = "刪除地點";
            deletePlaceBtn.Click += deletePlaceBtn_Click;
            Button deleteAllPlaceBtn = new Button();
            deleteAllPlaceBtn.Text = "刪除全部地點";
            deleteAllPlaceBtn.Click += DeleteAllPlaceBtn_Click;
            Button deleteRouteBtn = new Button();
            deleteRouteBtn.Text = "刪除路線";
            deleteRouteBtn.Click += DeleteRouteBtn_Click;
            flowLayoutPanel.Controls.Add(routeBtn);
            flowLayoutPanel.Controls.Add(deletePlaceBtn);
            flowLayoutPanel.Controls.Add(deleteAllPlaceBtn);
            flowLayoutPanel.Controls.Add(deleteRouteBtn);
            flowLayoutPanel.Controls.Add(videoTest);
            flowLayoutPanel.Controls.Add((Control)carousel);
            flowLayoutPanel.Controls.Add((Control)reviews);
            gMap.Size = new Size(1000, 1500);
            flowLayoutPanel.Controls.Add(gMap);
            GMap = gMap;
        }

        private void DeleteAllPlaceBtn_Click(object? sender, EventArgs e)
        {
            GMap.RemoveMarkers(GMap.RouteLatLngs);
        }

        private void DeleteRouteBtn_Click(object? sender, EventArgs e)
        {
            GMap.RemoveRoutes(currentLocation);
        }

        private void deletePlaceBtn_Click(object? sender, EventArgs e)
        {
            GMap.RemoveMarker(currentLocation);
        }

        private async void OnSelectedOrigin(object? sender, Place place)
        {
            if (GMap.Origin != null)
            {
                GMap.RemoveMarker(GMap.Origin);
                GMap.RemoveRoutes(GMap.Origin);
                GMap.Origin = null;
            }
            if (place == null) return;
            OnSelectedItem(place);
            GMap.Origin = place.Location;
            GMap.RouteLatLngs.Add(GMap.Origin);
        }
        private async void OnSelectedDesti(object? sender, Place place)
        {
            if (GMap.Desti != null)
            {
                GMap.RemoveMarker(GMap.Desti);
                GMap.RemoveRoutes(GMap.Desti);
                GMap.Desti = null;
            };
            if (place == null) return;
            OnSelectedItem(place);
            GMap.Desti = place.Location;
            GMap.RouteLatLngs.Add(GMap.Desti);
        }

        private async void OnSelectedIntermediate(object? sender, Place place)
        {
            if (GMap.Intermediate != null)
            {
                GMap.RemoveMarker(GMap.Intermediate);
                GMap.RemoveRoutes(GMap.Intermediate);
                GMap.Intermediate = null;
            };
            if (place == null) return;
            OnSelectedItem(place);
            GMap.Intermediate = place.Location;
            GMap.RouteLatLngs.Add(GMap.Intermediate);
        }
        private async void OnSelectedItem(Place place)
        {
            currentLocation = place.Location;
            string placeId = place.Value;
            await Reviews.GetReviews(placeId);
            await Carousel.GetImages(placeId);
            await GMap.GetGMapDatas(placeId);
        }

        private async void routeBtn_Click(object sender, EventArgs e)
        {
            await GMap.AddRoutes(GMap.RouteLatLngs);
        }
    }
}
