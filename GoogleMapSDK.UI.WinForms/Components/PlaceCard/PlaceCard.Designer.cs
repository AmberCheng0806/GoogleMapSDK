namespace GoogleMapSDK.UI.WinForms.Components.PlaceCard
{
    partial class PlaceCard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 元件設計工具產生的程式碼

        private void InitializeComponent()
        {
            rootLayout = new TableLayoutPanel();
            pictureBox1 = new PictureBox();
            infoLayout = new TableLayoutPanel();
            NameLab = new Label();
            ratingRow = new TableLayoutPanel();
            RatingLab = new Label();
            StarLab = new Label();
            CountLab = new Label();
            TypeLab = new Label();
            PriceLab = new Label();
            separator = new Panel();
            StatusLab = new Label();
            openRow = new TableLayoutPanel();
            OpenCapLab = new Label();
            OpenTimeLab = new Label();
            closeRow = new TableLayoutPanel();
            CloseCapLab = new Label();
            CloseTimeLab = new Label();
            phoneRow = new TableLayoutPanel();
            PhoneCapLab = new Label();
            PhoneLab = new Label();
            rootLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            infoLayout.SuspendLayout();
            ratingRow.SuspendLayout();
            openRow.SuspendLayout();
            closeRow.SuspendLayout();
            phoneRow.SuspendLayout();
            SuspendLayout();
            // 
            // rootLayout：上圖下資訊，列高皆為 AutoSize，隱藏控制項時會自動收合
            // 
            rootLayout.BackColor = Color.White;
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(pictureBox1, 0, 0);
            rootLayout.Controls.Add(infoLayout, 0, 1);
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Margin = new Padding(0);
            rootLayout.Name = "rootLayout";
            rootLayout.RowCount = 3;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(32, 33, 36);
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Margin = new Padding(0);
            pictureBox1.MinimumSize = new Size(0, 160);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(320, 160);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // infoLayout：文字資訊區，8 列皆 AutoSize
            // 
            infoLayout.AutoSize = true;
            infoLayout.BackColor = Color.White;
            infoLayout.ColumnCount = 1;
            infoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            infoLayout.Controls.Add(NameLab, 0, 0);
            infoLayout.Controls.Add(ratingRow, 0, 1);
            infoLayout.Controls.Add(PriceLab, 0, 2);
            infoLayout.Controls.Add(separator, 0, 3);
            infoLayout.Controls.Add(StatusLab, 0, 4);
            infoLayout.Controls.Add(openRow, 0, 5);
            infoLayout.Controls.Add(closeRow, 0, 6);
            infoLayout.Controls.Add(phoneRow, 0, 7);
            infoLayout.Dock = DockStyle.Fill;
            infoLayout.Margin = new Padding(0);
            infoLayout.Name = "infoLayout";
            infoLayout.Padding = new Padding(16, 12, 16, 16);
            infoLayout.RowCount = 8;
            for (int i = 0; i < 8; i++)
                infoLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            infoLayout.TabIndex = 1;
            // 
            // NameLab：名稱（粗體、過長顯示 ...）
            // 
            NameLab.AutoEllipsis = true;
            NameLab.Dock = DockStyle.Fill;
            NameLab.Font = new Font("Microsoft JhengHei UI", 13.5F, FontStyle.Bold);
            NameLab.ForeColor = Color.FromArgb(32, 33, 36);
            NameLab.Margin = new Padding(0);
            NameLab.MinimumSize = new Size(0, 32);
            NameLab.Name = "NameLab";
            NameLab.Size = new Size(288, 32);
            NameLab.TabIndex = 0;
            NameLab.Text = "名稱";
            NameLab.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ratingRow：評分 ★ (評論數) · 類型
            // 
            ratingRow.AutoSize = true;
            ratingRow.ColumnCount = 4;
            ratingRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            ratingRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            ratingRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            ratingRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            ratingRow.Controls.Add(RatingLab, 0, 0);
            ratingRow.Controls.Add(StarLab, 1, 0);
            ratingRow.Controls.Add(CountLab, 2, 0);
            ratingRow.Controls.Add(TypeLab, 3, 0);
            ratingRow.Dock = DockStyle.Fill;
            ratingRow.Margin = new Padding(0, 4, 0, 0);
            ratingRow.Name = "ratingRow";
            ratingRow.RowCount = 1;
            ratingRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            ratingRow.TabIndex = 1;
            // 
            // RatingLab
            // 
            RatingLab.Anchor = AnchorStyles.Left;
            RatingLab.AutoSize = true;
            RatingLab.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            RatingLab.ForeColor = Color.FromArgb(32, 33, 36);
            RatingLab.Margin = new Padding(0);
            RatingLab.Name = "RatingLab";
            RatingLab.TabIndex = 0;
            RatingLab.Text = "0.0";
            // 
            // StarLab
            // 
            StarLab.Anchor = AnchorStyles.Left;
            StarLab.AutoSize = true;
            StarLab.Font = new Font("Microsoft JhengHei UI", 10.5F);
            StarLab.ForeColor = Color.FromArgb(251, 188, 4);
            StarLab.Margin = new Padding(3, 0, 0, 0);
            StarLab.Name = "StarLab";
            StarLab.TabIndex = 1;
            StarLab.Text = "★";
            // 
            // CountLab
            // 
            CountLab.Anchor = AnchorStyles.Left;
            CountLab.AutoSize = true;
            CountLab.Font = new Font("Microsoft JhengHei UI", 9.5F);
            CountLab.ForeColor = Color.FromArgb(112, 117, 122);
            CountLab.Margin = new Padding(3, 0, 0, 0);
            CountLab.Name = "CountLab";
            CountLab.TabIndex = 2;
            CountLab.Text = "(0)";
            // 
            // TypeLab
            // 
            TypeLab.Anchor = AnchorStyles.Left;
            TypeLab.AutoSize = true;
            TypeLab.Font = new Font("Microsoft JhengHei UI", 9.5F);
            TypeLab.ForeColor = Color.FromArgb(112, 117, 122);
            TypeLab.Margin = new Padding(6, 0, 0, 0);
            TypeLab.Name = "TypeLab";
            TypeLab.TabIndex = 3;
            TypeLab.Text = "·  類型";
            // 
            // PriceLab
            // 
            PriceLab.Anchor = AnchorStyles.Left;
            PriceLab.AutoSize = true;
            PriceLab.Font = new Font("Microsoft JhengHei UI", 9.5F);
            PriceLab.ForeColor = Color.FromArgb(112, 117, 122);
            PriceLab.Margin = new Padding(0, 4, 0, 0);
            PriceLab.Name = "PriceLab";
            PriceLab.TabIndex = 2;
            PriceLab.Text = "價位";
            // 
            // separator：分隔線
            // 
            separator.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            separator.BackColor = Color.FromArgb(232, 234, 237);
            separator.Margin = new Padding(0, 12, 0, 12);
            separator.Name = "separator";
            separator.Size = new Size(288, 1);
            separator.TabIndex = 3;
            // 
            // StatusLab：營業狀態標籤（顏色由程式依狀態設定）
            // 
            StatusLab.Anchor = AnchorStyles.Left;
            StatusLab.AutoSize = true;
            StatusLab.BackColor = Color.FromArgb(252, 232, 230);
            StatusLab.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold);
            StatusLab.ForeColor = Color.FromArgb(217, 48, 37);
            StatusLab.Margin = new Padding(0, 0, 0, 4);
            StatusLab.Name = "StatusLab";
            StatusLab.Padding = new Padding(8, 2, 8, 2);
            StatusLab.TabIndex = 4;
            StatusLab.Text = "已打烊";
            // 
            // openRow：開始營業時間
            // 
            openRow.AutoSize = true;
            openRow.ColumnCount = 2;
            openRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            openRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            openRow.Controls.Add(OpenCapLab, 0, 0);
            openRow.Controls.Add(OpenTimeLab, 1, 0);
            openRow.Dock = DockStyle.Fill;
            openRow.Margin = new Padding(0, 4, 0, 0);
            openRow.Name = "openRow";
            openRow.RowCount = 1;
            openRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            openRow.TabIndex = 5;
            // 
            // OpenCapLab
            // 
            OpenCapLab.Anchor = AnchorStyles.Left;
            OpenCapLab.AutoSize = true;
            OpenCapLab.Font = new Font("Microsoft JhengHei UI", 9.5F);
            OpenCapLab.ForeColor = Color.FromArgb(112, 117, 122);
            OpenCapLab.Margin = new Padding(0);
            OpenCapLab.Name = "OpenCapLab";
            OpenCapLab.TabIndex = 0;
            OpenCapLab.Text = "開始營業時間";
            // 
            // OpenTimeLab
            // 
            OpenTimeLab.Anchor = AnchorStyles.Left;
            OpenTimeLab.AutoSize = true;
            OpenTimeLab.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            OpenTimeLab.ForeColor = Color.FromArgb(32, 33, 36);
            OpenTimeLab.Margin = new Padding(0);
            OpenTimeLab.Name = "OpenTimeLab";
            OpenTimeLab.TabIndex = 1;
            OpenTimeLab.Text = "開門時間";
            // 
            // closeRow：打烊時間
            // 
            closeRow.AutoSize = true;
            closeRow.ColumnCount = 2;
            closeRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            closeRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            closeRow.Controls.Add(CloseCapLab, 0, 0);
            closeRow.Controls.Add(CloseTimeLab, 1, 0);
            closeRow.Dock = DockStyle.Fill;
            closeRow.Margin = new Padding(0, 4, 0, 0);
            closeRow.Name = "closeRow";
            closeRow.RowCount = 1;
            closeRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            closeRow.TabIndex = 6;
            // 
            // CloseCapLab
            // 
            CloseCapLab.Anchor = AnchorStyles.Left;
            CloseCapLab.AutoSize = true;
            CloseCapLab.Font = new Font("Microsoft JhengHei UI", 9.5F);
            CloseCapLab.ForeColor = Color.FromArgb(112, 117, 122);
            CloseCapLab.Margin = new Padding(0);
            CloseCapLab.Name = "CloseCapLab";
            CloseCapLab.TabIndex = 0;
            CloseCapLab.Text = "打烊時間";
            // 
            // CloseTimeLab
            // 
            CloseTimeLab.Anchor = AnchorStyles.Left;
            CloseTimeLab.AutoSize = true;
            CloseTimeLab.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            CloseTimeLab.ForeColor = Color.FromArgb(32, 33, 36);
            CloseTimeLab.Margin = new Padding(0);
            CloseTimeLab.Name = "CloseTimeLab";
            CloseTimeLab.TabIndex = 1;
            CloseTimeLab.Text = "打烊時間";
            // 
            // phoneRow：電話
            // 
            phoneRow.AutoSize = true;
            phoneRow.ColumnCount = 2;
            phoneRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            phoneRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            phoneRow.Controls.Add(PhoneCapLab, 0, 0);
            phoneRow.Controls.Add(PhoneLab, 1, 0);
            phoneRow.Dock = DockStyle.Fill;
            phoneRow.Margin = new Padding(0, 4, 0, 0);
            phoneRow.Name = "phoneRow";
            phoneRow.RowCount = 1;
            phoneRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            phoneRow.TabIndex = 7;
            // 
            // PhoneCapLab
            // 
            PhoneCapLab.Anchor = AnchorStyles.Left;
            PhoneCapLab.AutoSize = true;
            PhoneCapLab.Font = new Font("Microsoft JhengHei UI", 9.5F);
            PhoneCapLab.ForeColor = Color.FromArgb(112, 117, 122);
            PhoneCapLab.Margin = new Padding(0);
            PhoneCapLab.Name = "PhoneCapLab";
            PhoneCapLab.TabIndex = 0;
            PhoneCapLab.Text = "電話";
            // 
            // PhoneLab
            // 
            PhoneLab.Anchor = AnchorStyles.Left;
            PhoneLab.AutoSize = true;
            PhoneLab.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            PhoneLab.ForeColor = Color.FromArgb(32, 33, 36);
            PhoneLab.Margin = new Padding(0);
            PhoneLab.Name = "PhoneLab";
            PhoneLab.TabIndex = 1;
            PhoneLab.Text = "電話";
            // 
            // PlaceCard
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(rootLayout);
            Size = new Size(320, 360);
            rootLayout.ResumeLayout(false);
            rootLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            infoLayout.ResumeLayout(false);
            infoLayout.PerformLayout();
            ratingRow.ResumeLayout(false);
            ratingRow.PerformLayout();
            openRow.ResumeLayout(false);
            openRow.PerformLayout();
            closeRow.ResumeLayout(false);
            closeRow.PerformLayout();
            phoneRow.ResumeLayout(false);
            phoneRow.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private TableLayoutPanel infoLayout;
        private TableLayoutPanel ratingRow;
        private TableLayoutPanel openRow;
        private TableLayoutPanel closeRow;
        private TableLayoutPanel phoneRow;
        private Panel separator;
        private PictureBox pictureBox1;
        private Label NameLab;
        private Label RatingLab;
        private Label StarLab;
        private Label CountLab;
        private Label TypeLab;
        private Label PriceLab;
        private Label StatusLab;
        private Label OpenCapLab;
        private Label OpenTimeLab;
        private Label CloseCapLab;
        private Label CloseTimeLab;
        private Label PhoneCapLab;
        private Label PhoneLab;
    }
}