using GoogleMapSDK.Contract.Contracts.Map;
using GoogleMapSDK.Contract.Models.Route;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GoogleMapSDK.Contract.Models.Route.Routes;

namespace GoogleMapSDK.Core.Components.GMap
{
    public class OverlayService : IOverlayService
    {
        private static Dictionary<string, IOverlay> _markers = new Dictionary<string, IOverlay>();
        public Dictionary<string, IOverlay> MarkerOverlays { get => _markers; }
        private Dictionary<string, IOverlay> _routes = new Dictionary<string, IOverlay>();
        public Dictionary<string, IOverlay> RouteOverlays { get => _routes; }
        public event NotifyCollectionChangedEventHandler? OnMarkerAdded;
        public event NotifyCollectionChangedEventHandler? OnRoutesAdded;
        private IOverlay _marker;
        private IOverlay _route;

        public OverlayService()
        {
        }
        public void UpdateMarkerOverlay(IOverlay marker)
        {
            _marker = marker;
            _marker.AddCollectionChanged(OnMarkerAdded);
        }
        public void UpdateRouteOverlay(IOverlay route)
        {
            _route = route;
            _route.AddCollectionChanged(OnRoutesAdded);
        }

        public void AddMarker(LatLng location, string name = "default")
        {
            var overlap = _marker;
            if (!_markers.ContainsKey(name))
            {
                _markers.Add(name, overlap);
            };
            try
            {
                _markers[name].Add(location, name);
            }

            catch (Exception ex)
            { }
        }

        public void AddMarkers(List<LatLng> latLngs, string name = "default")
        {
            foreach (var item in latLngs)
            {
                AddMarker(item, name);
            }
        }

        public void AddRoutes(List<LatLng> latLngs, string name = "default", bool isMain = false)
        {
            var overlap = _route;
            if (_routes.ContainsKey(name))
            {
                _routes.Remove(name);
            };
            _routes.Add(name, overlap);
            _routes[name].Add(latLngs, name, isMain);
        }

        public void RemoveMarker(LatLng latLng, string name = "default")
        {
            if (_markers.ContainsKey(name))
            {
                _markers[name].Remove(latLng);
            }
        }

        public void RemoveMarkers(List<LatLng> latLngs, string name = "default")
        {
            if (_markers.ContainsKey(name))
            {
                _markers[name].Remove(latLngs);
            }
        }

        public void RemoveRoutes(LatLng latLng, string name = "default")
        {
            if (_routes.ContainsKey(name))
            {
                _routes[name].Remove(latLng);
                _routes.Remove(name);
            }
        }

        public int GetMarkerCount(string name)
        {
            return _markers[name].Count;
        }

        public void RemoveAllMarkers(string name = "default")
        {
            if (_markers.ContainsKey(name))
            {
                _markers[name].RemoveAll(name);
            }
        }

        public void RemoveAllRoutes(string name = "default")
        {
            if (_routes.ContainsKey(name))
            {
                _routes[name].RemoveAll(name);
            }
        }
    }
}
