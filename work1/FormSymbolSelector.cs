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
    public partial class FormSymbolSelector : Form
    {
        private IFeatureLayer _layer;
        private Color _fillColor = Color.LightGray; // 默认填充色
        private Color _outlineColor = Color.Black;   // 默认边框/线条色

        public FormSymbolSelector(IFeatureLayer layer)
        {
            InitializeComponent();
            _layer = layer;

            // 界面初始化：如果是线图层，禁用填充色按钮
            if (_layer.FeatureClass.ShapeType == esriGeometryType.esriGeometryPolyline)
            {
                btnFillColor.Enabled = false;
            }
        }

        // 填充颜色按钮点击
        private void btnFillColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                _fillColor = cd.Color;
                btnFillColor.BackColor = _fillColor; // 按钮背景同步显示选中的颜色
            }
        }

        // 边框/线条颜色按钮点击
        private void btnOutlineColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                _outlineColor = cd.Color;
                btnOutlineColor.BackColor = _outlineColor;
            }
        }

        // --- 关键：确定按钮点击事件 ---
        private void btnOK_Click(object sender, EventArgs e)
        {
            IGeoFeatureLayer pGeoLayer = _layer as IGeoFeatureLayer;
            ISimpleRenderer pRenderer = new SimpleRendererClass(); // 使用简单渲染器
            ISymbol pSymbol = null;

            // 1. 根据几何类型构造符号
            switch (_layer.FeatureClass.ShapeType)
            {
                case esriGeometryType.esriGeometryPoint:
                    ISimpleMarkerSymbol pMarker = new SimpleMarkerSymbolClass();
                    pMarker.Color = ConvertColor(_fillColor);
                    pMarker.Size = 8;
                    pSymbol = pMarker as ISymbol;
                    break;

                case esriGeometryType.esriGeometryPolyline:
                    ISimpleLineSymbol pLine = new SimpleLineSymbolClass();
                    pLine.Color = ConvertColor(_outlineColor);
                    pLine.Width = 2;
                    pSymbol = pLine as ISymbol;
                    break;

                case esriGeometryType.esriGeometryPolygon:
                    ISimpleFillSymbol pFill = new SimpleFillSymbolClass();
                    pFill.Color = ConvertColor(_fillColor); // 设置面填充

                    // 设置面边框
                    ISimpleLineSymbol pOutLine = new SimpleLineSymbolClass();
                    pOutLine.Color = ConvertColor(_outlineColor);
                    pOutLine.Width = 1;
                    pFill.Outline = pOutLine;

                    pSymbol = pFill as ISymbol;
                    break;
            }

            // 2. 更新渲染器并关闭窗口
            pRenderer.Symbol = pSymbol;
            pGeoLayer.Renderer = pRenderer as IFeatureRenderer;

            this.DialogResult = DialogResult.OK; // 这会触发主窗体的刷新逻辑
            this.Close();
        }

        private IColor ConvertColor(Color color)
        {
            IRgbColor pRgb = new RgbColorClass();
            pRgb.RGB = ColorTranslator.ToOle(color); // 颜色转换工具
            return pRgb as IColor;
        }

      
    }
}
