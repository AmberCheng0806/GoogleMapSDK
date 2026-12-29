using GoogleMapSDK.Contract.Models.Route;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoogleMapSDK.Contract.Contracts.Map
{
    public interface IOverlayService
    {
        Dictionary<string, IOverlay> MarkerOverlays { get; }
        Dictionary<string, IOverlay> RouteOverlays { get; }
        event NotifyCollectionChangedEventHandler? OnMarkerAdded;
        event NotifyCollectionChangedEventHandler? OnRoutesAdded;
        void AddMarker(LatLng location, string name = "default");
        void AddMarkers(List<LatLng> latLngs, string name = "default");
        void RemoveMarker(LatLng latLng, string name = "default");
        void RemoveMarkers(List<LatLng> latLngs, string name = "default");
        void AddRoutes(List<LatLng> latLngs, string name = "default", bool isMain = false);
        void RemoveRoutes(LatLng latLng, string name = "default");
        void UpdateMarkerOverlay(IOverlay marker);
        void UpdateRouteOverlay(IOverlay route);
        int GetMarkerCount(string name);
        void RemoveAllMarkers(string name = "default");
        void RemoveAllRoutes(string name = "default");
    }
}
