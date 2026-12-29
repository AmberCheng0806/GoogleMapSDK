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
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace GoogleMapSDK.UI.WPF.Components.GMap
{
    public class MarkerOverlay : IOverlay
    {
        private ObservableCollection<GMapMarker> _markers = new ObservableCollection<GMapMarker>();

        public int Count => _markers.Count;

        public void Add(LatLng latLng, string name = "default", bool isMain = false)
        {
            var marker = _markers.FirstOrDefault(x => x.Position.Lat == latLng.Lat && x.Position.Lng == latLng.Lng);
            if (marker == null)
            {
                Image image = new Image
                {
                    Width = 20,
                    Height = 34,
                    Source = new BitmapImage(new Uri("D://搬家/red-dot.png")),
                };
                GMapMarker gMapMarker = new GMapMarker(new PointLatLng(latLng.Lat, latLng.Lng))
                {
                    Shape = image,
                    // 水滴型圖片：底部尖端對準座標
                    Offset = new Point(-10, -34),
                    Tag = name
                };
                _markers.Add(gMapMarker);
            };
        }

        public void Add(List<LatLng> latLngs, string name = "default", bool isMain = false)
        {
            foreach (var item in latLngs)
            {
                Add(item, name);
            }
        }

        public void AddCollectionChanged(NotifyCollectionChangedEventHandler e)
        {
            _markers.CollectionChanged += e;
        }

        public void Remove(LatLng latLng, string name = "default")
        {
            var marker = _markers.FirstOrDefault(x => x.Position.Lat == latLng.Lat && x.Position.Lng == latLng.Lng);
            if (marker != null) _markers.Remove(marker);
        }

        public void Remove(List<LatLng> latLngs, string name = "default")
        {
            foreach (var item in latLngs.ToList())
            {
                Remove(item, name);
            }
        }

        public void RemoveAll(string name = "default")
        {
            foreach (var item in _markers)
            {
                _markers.Remove(item);
            }
        }
    }
}
