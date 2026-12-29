using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsPresentation;
using GoogleMapSDK.Contract.Contracts.Components;
using GoogleMapSDK.Contract.Contracts.Map;
using GoogleMapSDK.Contract.Contracts.Presenter;
using GoogleMapSDK.Contract.Models.Route;
using GoogleMapSDK.Core.Components.GMap;

namespace GoogleMapSDK.UI.WPF.Components.GMap
{
    /// <summary>
    /// GMap.xaml 的互動邏輯
    /// </summary>
    public partial class GMap : UserControl, IGoogleMap
    {
        private GMapControl gMapControl = new GMapControl();
        private IGMapPresenter GMapPresenter;
        private PlaceCard.PlaceCard PlaceCard;
        public List<LatLng> RouteLatLngs = new List<LatLng>();
        public LatLng Origin;
        public LatLng Desti;
        public LatLng Intermediate;

        private IOverlayService _overlayService;
        private List<string> _markerOverlayNames = new List<string>();
        private List<string> _routeOverlayNames = new List<string>();

        private int _zoom = 16;
        public int Zoom { get => _zoom; set => _zoom = value; }
        private LatLng _centerPosition = new LatLng(25.0420, 121.5700);
        public LatLng CenterPosition { get => _centerPosition; set => _centerPosition = value; }
        private List<LatLng> _lastPoints;

        public GMap(PlaceCard.PlaceCard placeCard, IGMapPresenter gMapPresenter, IOverlayService overlayService)
        {
            InitializeComponent();
            PlaceCard = placeCard;
            GMapPresenter = gMapPresenter;
            GMapPanel.Children.Add(gMapControl);
            gMapControl.SizeChanged += (s, e) => FitRoute();  // 取得尺寸或視窗縮放時重新計算
            //设置地图源
            gMapControl.MapProvider = GMapProviders.GoogleMap;
            //地图中心位置
            gMapControl.Position = new PointLatLng(_centerPosition.Lat, _centerPosition.Lng);
            //缩放级别
            gMapControl.MaxZoom = 25;
            gMapControl.MinZoom = 2;
            gMapControl.Zoom = _zoom;

            _overlayService = overlayService;
            overlayService.OnMarkerAdded += OverlayService_OnMarkerAdded;
            overlayService.OnRoutesAdded += OverlayService_OnRoutesAdded;
        }
        private void FitRoute()
        {
            if (_lastPoints == null || _lastPoints.Count == 0) return;

            int width = (int)gMapControl.ActualWidth;
            int height = (int)gMapControl.ActualHeight;
            if (width <= 0 || height <= 0) return;   // 版面尚未完成，等 SizeChanged 再處理

            var center = MapZoomHelper.GetCenter(_lastPoints);
            gMapControl.Position = new PointLatLng(center.Lat, center.Lng);
            gMapControl.Zoom = MapZoomHelper.GetZoom(_lastPoints, width, height);
        }

        private void OverlayService_OnRoutesAdded(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Remove)
            {
                foreach (var item in e.OldItems)
                {
                    if (item is GMapRoute route)
                    {
                        gMapControl.Markers.Remove(route);
                        _routeOverlayNames.Remove(route.Tag.ToString());
                    }
                }
            }
            else if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
            {
                foreach (var item in e.NewItems)
                {
                    if (item is GMapRoute route)
                    {
                        gMapControl.Markers.Add(route);
                        _routeOverlayNames.Add(route.Tag.ToString());
                        _lastPoints = route.Points.Select(x => new LatLng(x.Lat, x.Lng)).ToList();
                        FitRoute();
                    }
                }
            }
        }

        private void OverlayService_OnMarkerAdded(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Remove)
            {
                foreach (var item in e.OldItems)
                {
                    if (item is GMapMarker marker)
                    {
                        gMapControl.Markers.Remove(marker);
                        string overlayName = marker.Tag?.ToString() ?? "";
                        if (gMapControl.Markers.Count(x => x.Tag.ToString() == overlayName) == 0)
                            _markerOverlayNames.Remove(overlayName);

                        var latLng = RouteLatLngs.FirstOrDefault(x => x.Lat == marker.Position.Lat && x.Lng == marker.Position.Lng);
                        RouteLatLngs.Remove(latLng);
                    }
                }
            }
            if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
            {
                foreach (var item in e.NewItems)
                {
                    if (item is GMapMarker marker)
                    {
                        var toolTip = new ToolTip
                        {
                            Content = new Image
                            {
                                Source = ToBitmapSource(PlaceCard),
                                Stretch = Stretch.None
                            },
                            Padding = new Thickness(0),
                            BorderThickness = new Thickness(0),
                            Background = Brushes.Transparent,
                            HasDropShadow = false
                        };
                        ((Image)(marker.Shape)).ToolTip = toolTip;
                        gMapControl.Markers.Add(marker);
                        var latLng = MapZoomHelper.GetCenter(RouteLatLngs);
                        gMapControl.Position = new PointLatLng(latLng.Lat, latLng.Lng);
                    };

                }
            }
        }

        public async Task GetGMapDatas(string placeId)
        {
            var location = await GMapPresenter.GetGMapDatas(placeId);
            await PlaceCard.LoadAsync(placeId);
            string name = "default";
            if (!_markerOverlayNames.Contains(name))
            {
                _markerOverlayNames.Add(name);
                _overlayService.UpdateMarkerOverlay(new MarkerOverlay());
            };
            _overlayService.AddMarker(location, name);
        }

        public async Task AddRoutes(List<LatLng> latLngs, string name = "default")
        {
            if (Origin == null || Desti == null)
            {
                throw new Exception("起點和終點為必填");
            }
            if (!_routeOverlayNames.Contains(name))
            {
                _routeOverlayNames.Add(name);
                _overlayService.UpdateRouteOverlay(new RouteOverlay());
            };
            var intermediateList = Intermediate == null ? new List<LatLng>() : new List<LatLng> { Intermediate };
            var route = await GMapPresenter.GetRoutes(Origin.Lat, Origin.Lng, Desti.Lat, Desti.Lng, intermediateList);
            for (int i = 0; i < route.routes.Length; i++)
            {
                var list = route.routes[i].polyline.points;
                if (i == 0) _overlayService.AddRoutes(list, name, true);
                else { _overlayService.AddRoutes(list, name, false); };
            }
        }


        public void RemoveRoutes(LatLng latLng, string name = "default")
        {
            if (_routeOverlayNames.Contains(name))
            {
                _routeOverlayNames.Remove(name);
                _overlayService.RemoveRoutes(latLng);
            }
        }

        public void RemoveMarker(LatLng latLng, string name = "default")
        {
            _overlayService.RemoveMarker(latLng);
            if (_overlayService.GetMarkerCount(name) == 0) _markerOverlayNames.Remove(name);
        }

        public void RemoveMarkers(List<LatLng> latLngs, string name = "default")
        {
            _overlayService.RemoveMarkers(latLngs);
        }
        private BitmapSource ToBitmapSource(FrameworkElement element, double dpi = 96)
        {
            // 尚未顯示的控制項，手動排版
            if (!element.IsLoaded)
            {
                element.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                element.Arrange(new Rect(element.DesiredSize));
                element.UpdateLayout();
            }

            double scale = dpi / 96;
            var bitmap = new RenderTargetBitmap(
                (int)System.Math.Ceiling(element.ActualWidth * scale),
                (int)System.Math.Ceiling(element.ActualHeight * scale),
                dpi, dpi, PixelFormats.Pbgra32);

            bitmap.Render(element);
            bitmap.Freeze();
            return bitmap;
        }
    }
}
