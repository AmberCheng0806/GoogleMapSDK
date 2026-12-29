using GMap.NET;
using GMap.NET.WindowsPresentation;
using GoogleMapSDK.Contract.Contracts.Map;
using GoogleMapSDK.Contract.Models.Route;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Shapes;

namespace GoogleMapSDK.UI.WPF.Components.GMap
{
    public class RouteOverlay : IOverlay
    {
        private ObservableCollection<GMapRoute> _routes = new ObservableCollection<GMapRoute>();

        public int Count => _routes.Count;
        public void Add(LatLng latLng, string name = "default", bool isMain = false)
        {
        }

        public void Add(List<LatLng> latLngs, string name = "default", bool isMain = false)
        {
            IEnumerable<PointLatLng> points = latLngs.Select(x => new PointLatLng(x.Lat, x.Lng));
            GMapRoute gmapRoute = new GMapRoute(points);
            gmapRoute.Shape = new Path
            {
                Stroke = isMain ? Brushes.Red : Brushes.BlueViolet,
                StrokeThickness = 3,
                StrokeLineJoin = PenLineJoin.Round,
                Opacity = 1.0
            };
            gmapRoute.ZIndex = isMain ? 1 : 0;   // 主要路線畫在上層，避免被其他路線蓋住
            gmapRoute.Tag = name;
            _routes.Add(gmapRoute);
        }

        public void AddCollectionChanged(NotifyCollectionChangedEventHandler e)
        {
            _routes.CollectionChanged += e;
        }

        public void Remove(LatLng latLng, string name = "default")
        {
            Clear();
        }

        public void Remove(List<LatLng> latLngs, string name = "default")
        {
            Clear();
        }

        public void RemoveAll(string name = "default")
        {
            Clear();
        }
        private void Clear()
        {
            while (_routes.Count != 0) { _routes.Remove(_routes.First()); }
        }
    }
}
