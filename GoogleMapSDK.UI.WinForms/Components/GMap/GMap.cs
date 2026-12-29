using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using GoogleMapSDK.Contract.Contracts.Components;
using GoogleMapSDK.Contract.Contracts.Map;
using GoogleMapSDK.Contract.Contracts.Presenter;
using GoogleMapSDK.Contract.Models.Route;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GoogleMapSDK.UI.WinForms.Components.GMap
{
    public partial class GMap : UserControl, IGoogleMap
    {
        private GMapControl gMapControl = new GMapControl();
        private IGMapPresenter GMapPresenter;
        private IPlaceCardView PlaceCard;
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

        public GMap(IGMapPresenter gMapPresenter, IPlaceCardView placeCard, IOverlayService overlayService)
        {
            InitializeComponent();
            GMapPresenter = gMapPresenter;
            PlaceCard = placeCard;
            MapPanel.Dock = DockStyle.Fill;
            gMapControl.Dock = DockStyle.Fill;
            MapPanel.Controls.Add(gMapControl);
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

        private void OverlayService_OnRoutesAdded(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Remove)
            {
                foreach (var item in e.OldItems)
                {
                    if (item is GMapRoute route)
                    {
                        var overlap = gMapControl.Overlays.LastOrDefault(x => x.Id == route.Tag.ToString());
                        gMapControl.Overlays.Remove(overlap);
                        _routeOverlayNames.Remove(route.Tag.ToString());
                        gMapControl.Refresh();
                    }
                }
            }
            else if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
            {
                foreach (var item in e.NewItems)
                {
                    if (item is GMapRoute route)
                    {
                        var overlay = new GMapOverlay(route.Tag.ToString());
                        if (!_routeOverlayNames.Contains(route.Tag.ToString())) _routeOverlayNames.Add(route.Tag.ToString());
                        overlay.Routes.Add(route);
                        gMapControl.Overlays.Add(overlay);
                        var pointList = route.Points.Select(x => new LatLng(x.Lat, x.Lng)).ToList();
                        var center = MapZoomHelper.GetCenter(pointList);
                        gMapControl.Position = new PointLatLng(center.Lat, center.Lng);
                        gMapControl.Zoom = MapZoomHelper.GetZoom(pointList, gMapControl.Width, gMapControl.Height);
                    }

                }
            }
        }

        private void OverlayService_OnMarkerAdded(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Remove)
            {
                foreach (var item in e.OldItems)
                {
                    if (item is GMapMarker marker)
                    {
                        string overlayName = marker.Tag?.ToString() ?? "";
                        var overlay = gMapControl.Overlays.FirstOrDefault(x => x.Id == overlayName);
                        overlay.Markers.Remove(marker);
                        if (overlay.Markers.Count == 0)
                        {
                            gMapControl.Overlays.Remove(overlay);
                        }
                        var latLng = RouteLatLngs.FirstOrDefault(x => x.Lat == marker.Position.Lat && x.Lng == marker.Position.Lng);
                        if (latLng != null) RouteLatLngs.Remove(latLng);
                    }
                }
            }
            if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
            {
                foreach (var item in e.NewItems)
                {
                    if (item is GMapMarker marker)
                    {
                        var toolTip = new GoogleMapToolTip(marker, (UserControl)PlaceCard);
                        marker.ToolTipText = "PlaceCard";
                        marker.ToolTip = toolTip;
                        marker.ToolTipMode = MarkerTooltipMode.Always;

                        var overlay = gMapControl.Overlays.FirstOrDefault(x => x.Id == marker.Tag.ToString());
                        if (overlay == null)
                        {
                            overlay = new GMapOverlay(marker.Tag.ToString());
                            gMapControl.Overlays.Add(overlay);
                        }
                        overlay.Markers.Add(marker);
                        var latLng = MapZoomHelper.GetCenter(RouteLatLngs);
                        gMapControl.Position = new PointLatLng(latLng.Lat, latLng.Lng);
                        marker.ToolTipMode = MarkerTooltipMode.OnMouseOver;
                    }

                }
            }
        }

        public async Task GetGMapDatas(string placeId)
        {
            var location = await GMapPresenter.GetGMapDatas(placeId);
            await PlaceCard.GetPlaceCard(placeId);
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
    }
}
