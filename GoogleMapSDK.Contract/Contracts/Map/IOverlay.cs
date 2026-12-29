using GoogleMapSDK.Contract.Models.Route;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoogleMapSDK.Contract.Contracts.Map
{
    public interface IOverlay
    {
        void Add(LatLng latLng, string name = "default", bool isMain = false);
        void Add(List<LatLng> latLngs, string name = "default", bool isMain = false);
        void Remove(LatLng latLng, string name = "default");
        void Remove(List<LatLng> latLngs, string name = "default");
        void RemoveAll(string name = "default");
        void AddCollectionChanged(NotifyCollectionChangedEventHandler e);
        int Count { get; }
    }
}
