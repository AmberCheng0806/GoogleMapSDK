namespace GoogleMapSDK.UI.WinForms.Components.GMap
{
    partial class GMap
    {
        /// <summary> 
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 元件設計工具產生的程式碼

        /// <summary> 
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            MapPanel = new Panel();
            SuspendLayout();
            // 
            // MapPanel
            // 
            MapPanel.Dock = DockStyle.Fill;
            MapPanel.Location = new Point(0, 0);
            MapPanel.Name = "MapPanel";
            MapPanel.Size = new Size(722, 692);
            MapPanel.TabIndex = 0;
            // 
            // GMap
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(MapPanel);
            Name = "GMap";
            Size = new Size(722, 692);
            ResumeLayout(false);
        }

        #endregion

        private Panel MapPanel;
    }
}
