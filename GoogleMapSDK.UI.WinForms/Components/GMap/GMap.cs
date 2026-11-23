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
        private GMapControl GMapControl = new GMapControl();
        private IGMapPresenter GMapPresenter;
        private IPlaceCardView PlaceCard;
        private List<GMapOverlay> markerOverlays = new List<GMapOverlay>();
        private GMapOverlay routeOverlay = new GMapOverlay("routes");
        public List<LatLng> RouteLatLngs = new List<LatLng>();

        public GMap(IGMapPresenter gMapPresenter, IPlaceCardView placeCard)
        {
            InitializeComponent();
            GMapPresenter = gMapPresenter;
            PlaceCard = placeCard;
            MapPanel.Dock = DockStyle.Fill;
            GMapControl.Dock = DockStyle.Fill;
            MapPanel.Controls.Add(GMapControl);
            //设置地图源
            GMapControl.MapProvider = GMapProviders.GoogleMap;
            //地图中心位置
            GMapControl.Position = new PointLatLng(25.0420, 121.5700);
            //缩放级别
            GMapControl.MaxZoom = 25;
            GMapControl.MinZoom = 2;
            GMapControl.Zoom = 16;
            //将图层添加到地图
            GMapControl.Overlays.Add(routeOverlay);
        }

        public async Task GetGMapDatas(string placeId)
        {
            var location = await GMapPresenter.GetGMapDatas(placeId);
            await PlaceCard.GetPlaceCard(placeId);
            AddMarker(location);
            RouteLatLngs.Add(location);
        }
        public void AddMarker(LatLng location, string name = "default")
        {
            var overlay = markerOverlays.FirstOrDefault(x => x.Id == name);
            if (overlay == null)
            {
                overlay = new GMapOverlay(name);
                markerOverlays.Add(overlay);
                GMapControl.Overlays.Add(overlay);
            }
            CreateMarker(location, overlay);
        }
        private void CreateMarker(LatLng location, GMapOverlay mapOverlay)
        {
            var point = new PointLatLng(location.Lat, location.Lng);
            var marker = new GMarkerGoogle(point, GMarkerGoogleType.red_dot);
            var toolTip = new GoogleMapToolTip(marker, (UserControl)PlaceCard);
            marker.ToolTipText = "HELLO";
            marker.ToolTip = toolTip;
            marker.ToolTipMode = MarkerTooltipMode.OnMouseOver;
            GMapControl.Position = point;
            mapOverlay.Markers.Add(marker);
        }
        public void AddMarkers(List<LatLng> latLngs, string name = "default")
        {
            foreach (var item in latLngs)
            {
                AddMarker(item, name);
            }
        }
        public void AddRoutes(List<LatLng> latLngs, string name = "default")
        {
            CreateRoutes(latLngs);
        }
        private void CreateRoutes(List<LatLng> latLngs)
        {
            routeOverlay.Routes.Clear();
            IEnumerable<PointLatLng> points = latLngs.Select(x => new PointLatLng(x.Lat, x.Lng));
            GMapRoute gmapRoute = new GMapRoute(points, "route");
            gmapRoute.Stroke = new Pen(Color.Red, 3);
            routeOverlay.Routes.Add(gmapRoute);
        }


        public void RemoveMarker(LatLng latLng, string name = "default")
        {
            var overlay = markerOverlays.FirstOrDefault(x => x.Id == name);
            if (overlay == null) return;
            var marker = overlay.Markers.FirstOrDefault(x => x.Position.Lat == latLng.Lat && x.Position.Lng == latLng.Lng);
            if (marker == null) return;
            overlay.Markers.Remove(marker);
        }

        public void RemoveMarkers(List<LatLng> latLngs, string name = "default")
        {
            foreach (var latLng in latLngs)
            {
                RemoveMarker(latLng, name);
            }
        }

        public void RemoveRoutes(LatLng latLng, string name = "default")
        {
            var point = RouteLatLngs.FirstOrDefault(x => x.Lat == latLng.Lat && x.Lng == latLng.Lng);
            if (point == null) return;
            RouteLatLngs.Remove(point);
            if (RouteLatLngs.Count >= 2)
            {
                CreateRoutes(RouteLatLngs);
            }
            else
            {
                routeOverlay.Routes.Clear();
            }
        }
    }
}
