using GoogleMapSDK.Contract.Contracts.API;
using GoogleMapSDK.Contract.Contracts.Presenter;
using GoogleMapSDK.Contract.Contracts.Service;
using GoogleMapSDK.Contract.Models.Route;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoogleMapSDK.Core.Components.GMap
{
    internal class GMapPresenter : IGMapPresenter
    {
        private IPlaceDetailService placeDetailService;
        private IGoogleMapAPIContext googleMapAPIContext;
        public GMapPresenter(IPlaceDetailService placeDetailService, IGoogleMapAPIContext googleMapAPIContext)
        {
            this.placeDetailService = placeDetailService;
            this.googleMapAPIContext = googleMapAPIContext;
        }
        public async Task<LatLng> GetGMapDatas(string placeId)
        {
            var detail = await placeDetailService.GetPlaceDetail(placeId);
            return new LatLng(detail.location.latitude, detail.location.longitude);
        }

        public async Task<Routes> GetRoutes(double originLat, double originLng, double destinationLat, double destinationLng, List<LatLng> intermediates = null)
        {
            return await googleMapAPIContext.RouteContext.ComputeRoutesBylatLng(new RouteRequestByLatLng(originLat, originLng, destinationLat, destinationLng, intermediates));
        }
    }
}
