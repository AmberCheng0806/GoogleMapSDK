using GoogleMapSDK.Contract.Contracts.API;
using GoogleMapSDK.Contract.Contracts.Components;
using GoogleMapSDK.Contract.Models.AutoComplete;
using GoogleMapSDK.Contract.Models.Route;
using GoogleMapSDK.UI.WPF.Components.AutoComplete;
using GoogleMapSDK.UI.WPF.Components.Carousel;
using GoogleMapSDK.UI.WPF.Components.Review;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GoogleMapSDK.UI.WPF.Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Carousel Carousel;
        private Reviews Reviews;
        private Components.GMap.GMap GMap;
        private LatLng currentLocation;
        public MainWindow(BaseAutoComplete<Place> origin, BaseAutoComplete<Place> desti, BaseAutoComplete<Place> intermediate, Carousel carousel, Reviews reviews, Components.GMap.GMap gMap)
        {
            InitializeComponent();
            origin.OnSelectedItem += OnSelectedOrigin;
            desti.OnSelectedItem += OnSelectedDesti;
            intermediate.OnSelectedItem += OnSelectedIntermediate;

            // 搜尋框：兩個之間留點間距。
            // 後面的下拉清單會蓋住前面的，所以讓排在前面的 ZIndex 較高
            origin.Margin = new Thickness(0, 0, 0, 8);
            desti.Margin = new Thickness(0, 0, 0, 8);
            Panel.SetZIndex(origin, 2);
            AutoCompletePanel.Children.Add(origin);
            AutoCompletePanel.Children.Add(intermediate);
            AutoCompletePanel.Children.Add(desti);
            Button routeBtn = new Button();
            routeBtn.Content = "路線規劃";
            routeBtn.Click += routeBtn_Click;
            Button deletePlaceBtn = new Button();
            deletePlaceBtn.Content = "刪除地點";
            deletePlaceBtn.Click += deletePlaceBtn_Click;
            Button deleteAllPlaceBtn = new Button();
            deleteAllPlaceBtn.Content = "刪除全部地點";
            deleteAllPlaceBtn.Click += DeleteAllPlaceBtn_Click;
            Button deleteRouteBtn = new Button();
            deleteRouteBtn.Content = "刪除路線";
            deleteRouteBtn.Click += DeleteRouteBtn_Click;
            AutoCompletePanel.Children.Add(routeBtn);
            AutoCompletePanel.Children.Add(deletePlaceBtn);
            AutoCompletePanel.Children.Add(deleteRouteBtn);

            // 輪播、地圖、評論放到各自的區塊
            CarouselHost.Child = carousel;
            gMap.Height = double.NaN;   // 高度交給外層 Border 控制
            GMapHost.Child = gMap;
            ReviewsHost.Child = reviews;

            Carousel = carousel;
            Reviews = reviews;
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
            Reviews.PlaceId = placeId;
            Carousel.PlaceId = placeId;
            await GMap.GetGMapDatas(placeId);
        }
        private async void routeBtn_Click(object sender, EventArgs e)
        {
            await GMap.AddRoutes(GMap.RouteLatLngs);
        }
    }
}