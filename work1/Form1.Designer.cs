namespace work1
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.axMapControl1 = new ESRI.ArcGIS.Controls.AxMapControl();
            this.axLicenseControl2 = new ESRI.ArcGIS.Controls.AxLicenseControl();
            this.axLicenseControl1 = new ESRI.ArcGIS.Controls.AxLicenseControl();
            this.panel2 = new System.Windows.Forms.Panel();
            this.axTOCControl2 = new ESRI.ArcGIS.Controls.AxTOCControl();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dgvAttributes = new System.Windows.Forms.DataGridView();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.axToolbarControl1 = new ESRI.ArcGIS.Controls.AxToolbarControl();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.文件ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.打开地图文件ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.打开矢量文件shpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.查询ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.语义查询ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuLayer = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.查看属性表ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.唯一值着色ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.开启关闭标注ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.恢复默认渲染ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.修改颜色ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.删除选择要素ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblStatus = new System.Windows.Forms.StatusStrip();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.axMapControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.axLicenseControl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.axLicenseControl1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.axTOCControl2)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttributes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.axToolbarControl1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.contextMenuLayer.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.CausesValidation = false;
            this.panel1.Controls.Add(this.axMapControl1);
            this.panel1.Controls.Add(this.axLicenseControl2);
            this.panel1.Controls.Add(this.axLicenseControl1);
            this.panel1.Location = new System.Drawing.Point(269, 85);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(349, 375);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // axMapControl1
            // 
            this.axMapControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.axMapControl1.Location = new System.Drawing.Point(0, 0);
            this.axMapControl1.Name = "axMapControl1";
            this.axMapControl1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axMapControl1.OcxState")));
            this.axMapControl1.Size = new System.Drawing.Size(349, 375);
            this.axMapControl1.TabIndex = 0;
            this.axMapControl1.OnMouseDown += new ESRI.ArcGIS.Controls.IMapControlEvents2_Ax_OnMouseDownEventHandler(this.axMapControl1_OnMouseDown);
            // 
            // axLicenseControl2
            // 
            this.axLicenseControl2.Enabled = true;
            this.axLicenseControl2.Location = new System.Drawing.Point(66, 135);
            this.axLicenseControl2.Name = "axLicenseControl2";
            this.axLicenseControl2.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axLicenseControl2.OcxState")));
            this.axLicenseControl2.Size = new System.Drawing.Size(32, 32);
            this.axLicenseControl2.TabIndex = 4;
            // 
            // axLicenseControl1
            // 
            this.axLicenseControl1.Enabled = true;
            this.axLicenseControl1.Location = new System.Drawing.Point(66, 108);
            this.axLicenseControl1.Name = "axLicenseControl1";
            this.axLicenseControl1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axLicenseControl1.OcxState")));
            this.axLicenseControl1.Size = new System.Drawing.Size(32, 32);
            this.axLicenseControl1.TabIndex = 4;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.axTOCControl2);
            this.panel2.Location = new System.Drawing.Point(12, 85);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(239, 201);
            this.panel2.TabIndex = 1;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // axTOCControl2
            // 
            this.axTOCControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.axTOCControl2.Location = new System.Drawing.Point(0, 0);
            this.axTOCControl2.Name = "axTOCControl2";
            this.axTOCControl2.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axTOCControl2.OcxState")));
            this.axTOCControl2.Size = new System.Drawing.Size(239, 201);
            this.axTOCControl2.TabIndex = 1;
            this.axTOCControl2.OnMouseDown += new ESRI.ArcGIS.Controls.ITOCControlEvents_Ax_OnMouseDownEventHandler(this.axTOCControl2_OnMouseDown);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.dgvAttributes);
            this.panel3.Controls.Add(this.richTextBox1);
            this.panel3.Location = new System.Drawing.Point(12, 302);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(239, 158);
            this.panel3.TabIndex = 2;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // dgvAttributes
            // 
            this.dgvAttributes.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvAttributes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAttributes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAttributes.Location = new System.Drawing.Point(0, 0);
            this.dgvAttributes.Name = "dgvAttributes";
            this.dgvAttributes.RowTemplate.Height = 27;
            this.dgvAttributes.Size = new System.Drawing.Size(239, 158);
            this.dgvAttributes.TabIndex = 1;
            // 
            // richTextBox1
            // 
            this.richTextBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBox1.Location = new System.Drawing.Point(0, 0);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(239, 158);
            this.richTextBox1.TabIndex = 0;
            this.richTextBox1.Text = "";
            this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // axToolbarControl1
            // 
            this.axToolbarControl1.Location = new System.Drawing.Point(12, 31);
            this.axToolbarControl1.Name = "axToolbarControl1";
            this.axToolbarControl1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axToolbarControl1.OcxState")));
            this.axToolbarControl1.Size = new System.Drawing.Size(606, 28);
            this.axToolbarControl1.TabIndex = 3;
            this.axToolbarControl1.OnMouseDown += new ESRI.ArcGIS.Controls.IToolbarControlEvents_Ax_OnMouseDownEventHandler(this.axToolbarControl1_OnMouseDown);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.文件ToolStripMenuItem,
            this.查询ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(630, 28);
            this.menuStrip1.TabIndex = 4;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 文件ToolStripMenuItem
            // 
            this.文件ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.打开地图文件ToolStripMenuItem,
            this.打开矢量文件shpToolStripMenuItem});
            this.文件ToolStripMenuItem.Name = "文件ToolStripMenuItem";
            this.文件ToolStripMenuItem.Size = new System.Drawing.Size(51, 24);
            this.文件ToolStripMenuItem.Text = "文件";
            // 
            // 打开地图文件ToolStripMenuItem
            // 
            this.打开地图文件ToolStripMenuItem.Name = "打开地图文件ToolStripMenuItem";
            this.打开地图文件ToolStripMenuItem.Size = new System.Drawing.Size(234, 24);
            this.打开地图文件ToolStripMenuItem.Text = "打开地图文件（.mxd）";
            this.打开地图文件ToolStripMenuItem.Click += new System.EventHandler(this.打开地图文件ToolStripMenuItem_Click);
            // 
            // 打开矢量文件shpToolStripMenuItem
            // 
            this.打开矢量文件shpToolStripMenuItem.Name = "打开矢量文件shpToolStripMenuItem";
            this.打开矢量文件shpToolStripMenuItem.Size = new System.Drawing.Size(234, 24);
            this.打开矢量文件shpToolStripMenuItem.Text = "打开矢量文件（.shp）";
            this.打开矢量文件shpToolStripMenuItem.Click += new System.EventHandler(this.打开矢量文件shpToolStripMenuItem_Click);
            // 
            // 查询ToolStripMenuItem
            // 
            this.查询ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.语义查询ToolStripMenuItem});
            this.查询ToolStripMenuItem.Name = "查询ToolStripMenuItem";
            this.查询ToolStripMenuItem.Size = new System.Drawing.Size(51, 24);
            this.查询ToolStripMenuItem.Text = "查询";
            // 
            // 语义查询ToolStripMenuItem
            // 
            this.语义查询ToolStripMenuItem.Name = "语义查询ToolStripMenuItem";
            this.语义查询ToolStripMenuItem.Size = new System.Drawing.Size(138, 24);
            this.语义查询ToolStripMenuItem.Text = "语义查询";
            this.语义查询ToolStripMenuItem.Click += new System.EventHandler(this.语义查询ToolStripMenuItem_Click);
            // 
            // contextMenuLayer
            // 
            this.contextMenuLayer.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.查看属性表ToolStripMenuItem,
            this.唯一值着色ToolStripMenuItem,
            this.开启关闭标注ToolStripMenuItem,
            this.恢复默认渲染ToolStripMenuItem,
            this.修改颜色ToolStripMenuItem,
            this.删除选择要素ToolStripMenuItem});
            this.contextMenuLayer.Name = "contextMenuLayer";
            this.contextMenuLayer.Size = new System.Drawing.Size(175, 148);
            this.contextMenuLayer.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuLayer_Opening);
            // 
            // 查看属性表ToolStripMenuItem
            // 
            this.查看属性表ToolStripMenuItem.Name = "查看属性表ToolStripMenuItem";
            this.查看属性表ToolStripMenuItem.Size = new System.Drawing.Size(174, 24);
            this.查看属性表ToolStripMenuItem.Text = "查看属性表";
            this.查看属性表ToolStripMenuItem.Click += new System.EventHandler(this.查看属性表ToolStripMenuItem_Click);
            // 
            // 唯一值着色ToolStripMenuItem
            // 
            this.唯一值着色ToolStripMenuItem.Name = "唯一值着色ToolStripMenuItem";
            this.唯一值着色ToolStripMenuItem.Size = new System.Drawing.Size(174, 24);
            this.唯一值着色ToolStripMenuItem.Text = "唯一值着色";
            this.唯一值着色ToolStripMenuItem.Click += new System.EventHandler(this.唯一值着色ToolStripMenuItem_Click);
            // 
            // 开启关闭标注ToolStripMenuItem
            // 
            this.开启关闭标注ToolStripMenuItem.Name = "开启关闭标注ToolStripMenuItem";
            this.开启关闭标注ToolStripMenuItem.Size = new System.Drawing.Size(174, 24);
            this.开启关闭标注ToolStripMenuItem.Text = "开启/关闭标注";
            this.开启关闭标注ToolStripMenuItem.Click += new System.EventHandler(this.开启关闭标注ToolStripMenuItem_Click);
            // 
            // 恢复默认渲染ToolStripMenuItem
            // 
            this.恢复默认渲染ToolStripMenuItem.Name = "恢复默认渲染ToolStripMenuItem";
            this.恢复默认渲染ToolStripMenuItem.Size = new System.Drawing.Size(174, 24);
            this.恢复默认渲染ToolStripMenuItem.Text = "恢复默认渲染";
            this.恢复默认渲染ToolStripMenuItem.Click += new System.EventHandler(this.恢复默认渲染ToolStripMenuItem_Click);
            // 
            // 修改颜色ToolStripMenuItem
            // 
            this.修改颜色ToolStripMenuItem.Name = "修改颜色ToolStripMenuItem";
            this.修改颜色ToolStripMenuItem.Size = new System.Drawing.Size(174, 24);
            this.修改颜色ToolStripMenuItem.Text = "修改颜色";
            this.修改颜色ToolStripMenuItem.Click += new System.EventHandler(this.修改颜色ToolStripMenuItem_Click);
            // 
            // 删除选择要素ToolStripMenuItem
            // 
            this.删除选择要素ToolStripMenuItem.Name = "删除选择要素ToolStripMenuItem";
            this.删除选择要素ToolStripMenuItem.Size = new System.Drawing.Size(174, 24);
            this.删除选择要素ToolStripMenuItem.Text = "删除选择要素";
            this.删除选择要素ToolStripMenuItem.Click += new System.EventHandler(this.删除选中要素ToolStripMenuItem_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(0, 461);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(630, 22);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "statusStrip1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(630, 483);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.axToolbarControl1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "武大地理信息软件";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.axMapControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.axLicenseControl2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.axLicenseControl1)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.axTOCControl2)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttributes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.axToolbarControl1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.contextMenuLayer.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private ESRI.ArcGIS.Controls.AxMapControl axMapControl1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private ESRI.ArcGIS.Controls.AxLicenseControl axLicenseControl2;
        private ESRI.ArcGIS.Controls.AxLicenseControl axLicenseControl1;
        private ESRI.ArcGIS.Controls.AxTOCControl axTOCControl2;
        private ESRI.ArcGIS.Controls.AxToolbarControl axToolbarControl1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 文件ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 打开地图文件ToolStripMenuItem;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.DataGridView dgvAttributes;
        private System.Windows.Forms.ToolStripMenuItem 查询ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 语义查询ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 打开矢量文件shpToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuLayer;
        private System.Windows.Forms.ToolStripMenuItem 查看属性表ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 唯一值着色ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 开启关闭标注ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 恢复默认渲染ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 修改颜色ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 删除选择要素ToolStripMenuItem;
        private System.Windows.Forms.StatusStrip lblStatus;
    }
}

