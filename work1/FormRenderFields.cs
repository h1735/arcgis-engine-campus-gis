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
    public partial class FormRenderFields : Form
    {
        public string SelectedFieldName { get; private set; } // 传回主窗体的结果

        public FormRenderFields(IFeatureLayer pFeatureLayer)
        {
            InitializeComponent();
            LoadFields(pFeatureLayer);
        }

        private void LoadFields(IFeatureLayer pFeatureLayer)
        {
            cbFields.Items.Clear();
            IFields pFields = pFeatureLayer.FeatureClass.Fields;
            for (int i = 0; i < pFields.FieldCount; i++)
            {
                IField pField = pFields.get_Field(i);
                // 过滤掉几何字段和不适合着色的字段
                if (pField.Type != esriFieldType.esriFieldTypeGeometry &&
                    pField.Type != esriFieldType.esriFieldTypeBlob)
                {
                    cbFields.Items.Add(pField.Name);
                }
            }
            if (cbFields.Items.Count > 0) cbFields.SelectedIndex = 0;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            SelectedFieldName = cbFields.Text;
            this.DialogResult = DialogResult.OK; // 设置对话框结果为OK
            this.Close();
        }
    }
}
