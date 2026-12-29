using GoogleMapSDK.Contract.Contracts.API;
using GoogleMapSDK.Contract.Contracts.Components;
using GoogleMapSDK.Contract.Models.AutoComplete;
using GoogleMapSDK.Contract.Options;
using GoogleMapSDK.UI.WinForms.Components.AutoComplete;
using GoogleMapSDK.UI.WinForms.Components.Carousel;
using GoogleMapSDK.UI.WinForms.Components.PlaceCard;
using GoogleMapSDK.UI.WinForms.Components.Reviews;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PlaceCard = GoogleMapSDK.UI.WinForms.Components.PlaceCard.PlaceCard;
using WinFormGMap = GoogleMapSDK.UI.WinForms.Components.GMap.GMap;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace GoogleMapSDK.UI.WinForms
{
    public static class GoogleMapWinFormRegistration
    {
        public static IServiceCollection AddGoogleMapWinFormService(this IServiceCollection services, IConfiguration configuration = null)
        {
            services.AddTransient<BaseAutoComplete<Place>, GoogleMapAutoCompleteTextBox>();
            services.AddSingleton<ICarouselView, Carousel>();
            services.AddSingleton<IReviewsView, Reviews>();
            services.AddSingleton<IPlaceCardView, PlaceCard>();
            services.AddSingleton<WinFormGMap, WinFormGMap>();
            return services;
        }
    }
}
