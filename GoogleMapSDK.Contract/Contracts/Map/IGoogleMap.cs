using GoogleMapSDK.Contract.Models.Route;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoogleMapSDK.Contract.Contracts.Map
{
    public interface IGoogleMap
    {
        Task GetGMapDatas(string placeId);
        void RemoveMarker(LatLng latLng, string name = "default");
        void RemoveMarkers(List<LatLng> latLngs, string name = "default");
        Task AddRoutes(List<LatLng> latLngs, string name = "default");
        void RemoveRoutes(LatLng latLng, string name = "default");
        int Zoom { get; set; }
        LatLng CenterPosition { get; set; }
    }
}
