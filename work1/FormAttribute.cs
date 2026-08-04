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
    public partial class FormAttribute : Form
    {
        public FormAttribute()
        {
            InitializeComponent();
        }
        //自适应缩放
      
            // 定义结构体记录控件位置和大小
         public struct ControlRect
            {
                public int Left;
                public int Top;
                public int Width;
                public int Height;
            }

         private float _initialWidth;  // 初始宽度
         private float _initialHeight; // 初始高度
         private List<ControlRect> _oldControls = new List<ControlRect>(); // 初始控件状态列表
        

        // 递归记录所有控件的初始位置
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
                {
                    AddControls(c); // 递归处理容器内的控件（如 Panel）
                }
            }
        }

        private void FormAttribute_Load(object sender, EventArgs e)
        {
            _initialWidth = this.Width;
            _initialHeight = this.Height;

            _oldControls.Clear();
            AddControls(this); // 启动时记录状态
        }

        // 根据缩放比例更新控件位置
        private void UpdateControls(Control container, float xRatio, float yRatio, ref int index)
        {
            foreach (Control c in container.Controls)
            {
                if (index < _oldControls.Count)
                {
                    ControlRect rect = _oldControls[index];
                    c.Left = (int)(rect.Left * xRatio);
                    c.Top = (int)(rect.Top * yRatio);
                    c.Width = (int)(rect.Width * xRatio);
                    c.Height = (int)(rect.Height * yRatio);
                    index++;

                    if (c.Controls.Count > 0)
                    {
                        UpdateControls(c, xRatio, yRatio, ref index);
                    }
                }
            }
        }


        private void FormAttribute_Resize(object sender, EventArgs e)
        {
            if (_oldControls.Count > 0)
            {
                float xRatio = (float)this.Width / _initialWidth;
                float yRatio = (float)this.Height / _initialHeight;
                int index = 0;
                UpdateControls(this, xRatio, yRatio, ref index);
            }
        }




        //表头
        public void LoadAttributeTable(ILayer pLayer)
        {
            IFeatureLayer pFeatureLayer = pLayer as IFeatureLayer;
            IFeatureClass pFeatureClass = pFeatureLayer.FeatureClass;

            DataTable dt = new DataTable();
            // 1. 创建表头
            for (int i = 0; i < pFeatureClass.Fields.FieldCount; i++)
            {
                IField pField = pFeatureClass.Fields.get_Field(i);
                dt.Columns.Add(pField.AliasName); // 使用别名作为列名
            }

            // 2. 填充数据（建议只取前100条或做分页，防止大数据量卡顿）
            IFeatureCursor pCursor = pFeatureClass.Search(null, true);
            IFeature pFeature = pCursor.NextFeature();
            while (pFeature != null)
            {
                DataRow dr = dt.NewRow();
                for (int i = 0; i < pFeatureClass.Fields.FieldCount; i++)
                {
                    // 处理 Shape 字段显示
                    if (pFeatureClass.Fields.get_Field(i).Type == esriFieldType.esriFieldTypeGeometry)
                        dr[i] = "[几何图形]";
                    else
                        dr[i] = pFeature.get_Value(i).ToString();
                }
                dt.Rows.Add(dr);
                pFeature = pCursor.NextFeature();
            }

            dataGridView1.DataSource = dt;
            this.Text = pLayer.Name + " 属性表";
        }

  

      
    }
}
