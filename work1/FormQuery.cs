using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// ArcGIS Engine 核心引用
using ESRI.ArcGIS.Carto;        // 提供 IMap, ILayer, IFeatureLayer 等接口
using ESRI.ArcGIS.Geodatabase;  // 提供 IFeatureClass, IField, IQueryFilter 等接口
using ESRI.ArcGIS.Geometry;     // 如果涉及查询几何范围或缩放定位

namespace work1
{
    public partial class FormQuery : Form
    {
        private IMap _map;

        public FormQuery(IMap map)
        {
            InitializeComponent();
            _map = map;
        }

        private void FormQuery_Load(object sender, EventArgs e)
        {
            // 1. 初始化图层列表
            for (int i = 0; i < _map.LayerCount; i++)
            {
                if (_map.get_Layer(i) is IFeatureLayer)
                    cbLayers.Items.Add(_map.get_Layer(i).Name);
            }
          
        }

        private void cbLayers_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbFields.Items.Clear(); // 清空旧字段
            IFeatureLayer pFLayer = GetLayerByName(cbLayers.Text);

            if (pFLayer != null && pFLayer.FeatureClass != null)
            {
                // 遍历字段
                for (int i = 0; i < pFLayer.FeatureClass.Fields.FieldCount; i++)
                {
                    IField pField = pFLayer.FeatureClass.Fields.get_Field(i);
                    // 建议只添加字符串或数字字段，过滤掉形状字段
                    if (pField.Type != esriFieldType.esriFieldTypeGeometry)
                    {
                        cbFields.Items.Add(pField.Name);
                    }
                }
                if (cbFields.Items.Count > 0) cbFields.SelectedIndex = 0;
            }
        }

        private IFeatureLayer GetLayerByName(string name)
        {
            for (int i = 0; i < _map.LayerCount; i++)
            {
                if (_map.get_Layer(i).Name == name) return _map.get_Layer(i) as IFeatureLayer;
            }
            return null;
        }

        // 点击查询按钮
        private void btnSearch_Click(object sender, EventArgs e)
        {
            // 这里触发查询逻辑，我们通过事件或直接调用主窗体方法来实现
            string layerName = cbLayers.Text;
            string fieldName = cbFields.Text;
            string value = txtValue.Text;

            // 调用主窗体的执行函数
            ((Form1)this.Owner).ExecuteQuery(layerName, fieldName, value);
        }

       

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
