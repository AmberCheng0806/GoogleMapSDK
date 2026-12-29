using GoogleMapSDK.Contract.Models.Route;
using System;
using System.Collections.Generic;

public static class MapZoomHelper
{
    private const double WorldTilePx = 256.0;

    /// <summary>
    /// 依一組座標點，計算能讓所有點都放進地圖視窗的 zoom。
    /// </summary>
    /// <param name="points">座標點清單</param>
    /// <param name="mapWidthPx">地圖控制項寬度（CSS/邏輯像素）</param>
    /// <param name="mapHeightPx">地圖控制項高度（CSS/邏輯像素）</param>
    /// <param name="paddingPx">四周預留邊距（像素），避免點貼著邊緣</param>
    /// <param name="minZoom">zoom 下限（點很分散時不要縮得比這更小）</param>
    /// <param name="maxZoom">zoom 上限（只有一個點或點很近時使用）</param>
    /// <param name="zoomOffset">最後再加減的微調值，例如 -1 表示再拉遠一級</param>
    public static int GetZoom(
        List<LatLng> points,
        int mapWidthPx,
        int mapHeightPx,
        int paddingPx = 40,
        int minZoom = 3,
        int maxZoom = 18,
        int zoomOffset = 0)
    {
        if (points == null || points.Count == 0)
            return maxZoom;

        // 1. 找出最大/最小經緯度
        double minLat = double.MaxValue, maxLat = double.MinValue;
        double minLng = double.MaxValue, maxLng = double.MinValue;

        foreach (var p in points)
        {
            if (p.Lat < minLat) minLat = p.Lat;
            if (p.Lat > maxLat) maxLat = p.Lat;
            if (p.Lng < minLng) minLng = p.Lng;
            if (p.Lng > maxLng) maxLng = p.Lng;
        }

        // 2. 扣掉邊距後的可用像素
        double usableW = Math.Max(1, mapWidthPx - paddingPx * 2);
        double usableH = Math.Max(1, mapHeightPx - paddingPx * 2);

        // 3. 計算緯度/經度佔整個世界的比例（緯度需經過 Mercator 轉換）
        double latFraction = (LatToMercatorY(maxLat) - LatToMercatorY(minLat)) / Math.PI;
        double lngFraction = (maxLng - minLng) / 360.0;

        // 4. 分別算出寬、高需要的 zoom，取較小者（較遠）
        double zoomH = CalcZoom(usableH, latFraction);
        double zoomW = CalcZoom(usableW, lngFraction);

        double zoom = Math.Min(zoomH, zoomW);
        if (double.IsInfinity(zoom) || double.IsNaN(zoom))
            zoom = maxZoom; // 只有一個點，或所有點重疊

        int result = (int)Math.Floor(zoom) + zoomOffset;
        return Math.Max(minZoom, Math.Min(maxZoom, result));
    }

    /// <summary>
    /// 取得所有點的中心座標（地圖要置中時使用）。
    /// 緯度用 Mercator 中點，視覺上會比單純平均更準。
    /// </summary>
    public static LatLng GetCenter(List<LatLng> points)
    {
        if (points == null || points.Count == 0)
            return new LatLng(0, 0);

        double minLat = double.MaxValue, maxLat = double.MinValue;
        double minLng = double.MaxValue, maxLng = double.MinValue;

        foreach (var p in points)
        {
            if (p.Lat < minLat) minLat = p.Lat;
            if (p.Lat > maxLat) maxLat = p.Lat;
            if (p.Lng < minLng) minLng = p.Lng;
            if (p.Lng > maxLng) maxLng = p.Lng;
        }

        double midY = (LatToMercatorY(minLat) + LatToMercatorY(maxLat)) / 2.0;
        double centerLat = MercatorYToLat(midY);
        double centerLng = (minLng + maxLng) / 2.0;
        return new LatLng(centerLat, centerLng);
    }

    // ---- 內部計算 ----

    private static double CalcZoom(double mapPx, double worldFraction)
    {
        // worldFraction = 0 時會得到 +Infinity，由呼叫端處理
        return Math.Log(mapPx / WorldTilePx / worldFraction) / Math.Log(2.0);
    }

    // 回傳值範圍約 -π/2 ~ π/2（與原 JS 的 latRad 相同的縮放）
    private static double LatToMercatorY(double lat)
    {
        double s = Math.Sin(lat * Math.PI / 180.0);
        double y = Math.Log((1 + s) / (1 - s)) / 2.0;
        return Math.Max(Math.Min(y, Math.PI), -Math.PI) / 2.0;
    }

    private static double MercatorYToLat(double y)
    {
        // LatToMercatorY 的反運算
        double merc = y * 2.0;
        return (2.0 * Math.Atan(Math.Exp(merc)) - Math.PI / 2.0) * 180.0 / Math.PI;
    }
}
