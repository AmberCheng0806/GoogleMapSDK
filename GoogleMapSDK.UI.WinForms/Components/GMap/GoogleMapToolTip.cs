using GMap.NET.WindowsForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GoogleMapSDK.UI.WinForms.Components.GMap
{
    public class GoogleMapToolTip : GMapToolTip
    {
        private UserControl userControl;
        private Bitmap cache;
        public GoogleMapToolTip(GMapMarker marker, UserControl userControl) : base(marker)
        {
            this.userControl = userControl;
            Offset = new Point(14, -44);
        }
        public override void OnRender(Graphics g)
        {
            if (cache == null) Refresh();

            var pos = Marker.ToolTipPosition;
            var ctrl = Marker.Overlay?.Control;

            float w = cache.Width;
            float h = cache.Height;
            const int gap = 40;

            float x = pos.X - w / 2f;
            float y = pos.Y - h - gap;

            if (ctrl != null)
            {
                if (y < 0) y = pos.Y + gap / 2f;

                x = Math.Max(0, Math.Min(x, ctrl.Width - w));
                y = Math.Max(0, Math.Min(y, ctrl.Height - h));
            }

            g.DrawImage(cache, x, y, w, h);
        }
        public void Refresh()
        {
            cache?.Dispose();
            if (!userControl.IsHandleCreated)
                userControl.CreateControl();

            userControl.PerformLayout();

            cache = new Bitmap(userControl.Width, userControl.Height);
            userControl.DrawToBitmap(cache, new Rectangle(Point.Empty, userControl.Size));
        }
    }
}
