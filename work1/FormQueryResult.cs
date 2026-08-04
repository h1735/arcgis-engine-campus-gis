using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.SystemUI;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using ESRI.ArcGIS.DataSourcesFile;
using ESRI.ArcGIS.Display;   

namespace work1
{
    public partial class FormQueryResult : Form
    {

        // 1. 移植相同的结构体记录位置信息
        public struct ControlRect
        {
            public int Left;
            public int Top;
            public int Width;
            public int Height;
        }

        private float _initialWidth;
        private float _initialHeight;
        private List<ControlRect> _oldControls = new List<ControlRect>();


        // FormQueryResult.cs 内部逻辑
        private IFeatureLayer _layer;
        private IMapControl3 _mapControl;

        public FormQueryResult(DataTable data, IFeatureLayer layer, IMapControl3 mapControl)
        {
            InitializeComponent();
            dgvResults.DataSource = data;
            _layer = layer;
            _mapControl = mapControl;
        }

        private void dgvResults_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // 1. 获取选中的 FID
            int fid = Convert.ToInt32(dgvResults.Rows[e.RowIndex].Cells["FID"].Value);

            // 2. 从图层中直接获取该要素
            IFeature pFeature = _layer.FeatureClass.GetFeature(fid);

            // 3. 地图联动：居中并闪烁
            IEnvelope pEnv = pFeature.Shape.Envelope;
            pEnv.Expand(2, 2, true); // 稍微放大一点视野
            _mapControl.Extent = pEnv;

            _mapControl.ActiveView.Refresh();
            _mapControl.FlashShape(pFeature.Shape, 3, 200, null); // 闪烁三次
        }

        private void FormQueryResult_Load(object sender, EventArgs e)
        {
            // 2. 记录初始尺寸
            _initialWidth = this.Width;
            _initialHeight = this.Height;

            // 3. 记录所有控件（如 DataGridView）的初始状态
            AddControls(this);
        }

        private void AddControls(Control container)
        {
            foreach (Control c in container.Controls)
            {
                ControlRect rect = new ControlRect();
                rect.Left = c.Left;
                rect.Top = c.Top;
                rect.Width = c.Width;
                rect.Height = c.Height;
                _oldControls.Add(rect);

                if (c.Controls.Count > 0)
                    this.AddControls(c);
            }
        }

        // 4. 在窗体大小改变时计算比例并更新
        private void FormQueryResult_Resize(object sender, EventArgs e)
        {
            if (_oldControls.Count > 0)
            {
                float xRatio = (float)this.Width / _initialWidth;
                float yRatio = (float)this.Height / _initialHeight;

                int index = 0;
                UpdateControls(this, xRatio, yRatio, ref index);
            }
        }

        private void UpdateControls(Control container, float xRatio, float yRatio, ref int index)
        {
            foreach (Control c in container.Controls)
            {
                ControlRect rect = _oldControls[index];
                c.Left = (int)(rect.Left * xRatio);
                c.Top = (int)(rect.Top * yRatio);
                c.Width = (int)(rect.Width * xRatio);
                c.Height = (int)(rect.Height * yRatio);

                index++;

                if (c.Controls.Count > 0)
                    this.UpdateControls(c, xRatio, yRatio, ref index);
            }
        }

    }
}
