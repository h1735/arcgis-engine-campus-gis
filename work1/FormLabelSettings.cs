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
    public partial class FormLabelSettings : Form
{
    public string SelectedField { get; private set; }
    public float FontSize { get; private set; }
    public IRgbColor LabelColor { get; private set; }

    public FormLabelSettings(IFeatureLayer pLayer)
    {
        InitializeComponent();
        // 1. 初始化字段列表
        IFields pFields = pLayer.FeatureClass.Fields;
        for (int i = 0; i < pFields.FieldCount; i++)
        {
            IField pField = pFields.get_Field(i);
            if (pField.Type != esriFieldType.esriFieldTypeGeometry)
                cbFields.Items.Add(pField.Name);
        }
        cbFields.SelectedIndex = 0;

        // 2. 默认颜色设置为黑色
        LabelColor = new RgbColorClass { Red = 0, Green = 0, Blue = 0 };
    }

    private void btnColor_Click(object sender, EventArgs e)
    {
        ColorDialog cd = new ColorDialog();
        if (cd.ShowDialog() == DialogResult.OK)
        {
            LabelColor = new RgbColorClass { 
                Red = cd.Color.R, 
                Green = cd.Color.G, 
                Blue = cd.Color.B 
            };
            btnColor.BackColor = cd.Color; // 按钮背景色同步，方便预览
        }
    }

    private void btnConfirm_Click(object sender, EventArgs e)
    {
        SelectedField = cbFields.Text;
        FontSize = (float)numFontSize.Value;
        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    }
}
