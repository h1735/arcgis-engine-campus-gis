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
    public partial class FormAdvancedRender : Form
    {
        private IFeatureLayer _layer;
        public IUniqueValueRenderer GeneratedRenderer { get; private set; }

        public FormAdvancedRender(IFeatureLayer layer)
        {
            InitializeComponent();
            _layer = layer;

            // --- 新增：初始化预览表的列结构 ---
            dgvPreview.Columns.Clear();
            dgvPreview.Columns.Add("val", "属性值");
            dgvPreview.Columns.Add("color", "颜色预览"); // 这一列我们将用来画色块
            dgvPreview.Columns[0].Width = 120;
            dgvPreview.Columns[1].Width = 80;

            // 允许自绘单元格（为了显示颜色）
            dgvPreview.CellPainting += dgvPreview_CellPainting;


            // 1. 必须手动设置自绘模式，否则 DrawItem 不会触发
            cbColorSchemes.DrawMode = DrawMode.OwnerDrawFixed;
            cbColorSchemes.DropDownStyle = ComboBoxStyle.DropDownList;

            // 2. 关联绘图事件（如果在设计器里关联过则不需要这行）
            cbColorSchemes.DrawItem += cbColorSchemes_DrawItem;

            // 3. 初始化选项，否则下拉框是空的，当然没反应
            cbColorSchemes.Items.Add("随机颜色");
            cbColorSchemes.Items.Add("暖色调");
            cbColorSchemes.Items.Add("冷色调");
            cbColorSchemes.SelectedIndex = 0;

            // 初始化字段列表
            for (int i = 0; i < _layer.FeatureClass.Fields.FieldCount; i++)
            {
                cbFields.Items.Add(_layer.FeatureClass.Fields.get_Field(i).AliasName);
            }
        }

        // 关键功能：利用数据统计快速获取唯一值
        private List<string> GetUniqueValues(string fieldName)
        {
            List<string> values = new List<string>();
            // 【关键修复】如果字段名为空，直接返回空列表，防止引发 E_FAIL 异常
            if (string.IsNullOrEmpty(fieldName)) return values;

            ITable pTable = _layer.FeatureClass as ITable;
            // 建议只获取不重复值，提高效率
            ICursor pCursor = pTable.Search(null, false);

            IDataStatistics pDataStats = new DataStatisticsClass();
            pDataStats.Cursor = pCursor;
            pDataStats.Field = fieldName;

            try
            {
                System.Collections.IEnumerator pEnumValues = pDataStats.UniqueValues;
                while (pEnumValues.MoveNext())
                {
                    values.Add(pEnumValues.Current.ToString());
                }
            }
            catch (Exception ex)
            {
                // 捕获可能存在的 COM 错误
                System.Diagnostics.Debug.WriteLine("统计唯一值失败: " + ex.Message);
            }
            return values;
        }

        // 当用户选择字段或更改色带时，更新预览表
        private void UpdatePreview()
        {
            if (string.IsNullOrEmpty(cbFields.Text)) return;

            string fieldName = cbFields.Text;
            List<string> uniqueValues = GetUniqueValues(fieldName);

            // 1. 设置色带
            IRandomColorRamp pColorRamp = new RandomColorRampClass();
            pColorRamp.Size = uniqueValues.Count;
            bool bOK;
            pColorRamp.CreateRamp(out bOK);
            IEnumColors pColors = pColorRamp.Colors;

            // 2. 填充预览表
            dgvPreview.Rows.Clear();
            foreach (var val in uniqueValues)
            {
                IColor pColor = pColors.Next();
                Color dotNetColor = ColorTranslator.FromOle(pColor.RGB);

                // 【关键修复】记录行索引并存入 Tag
                int rowIndex = dgvPreview.Rows.Add(val, "");
                dgvPreview.Rows[rowIndex].Tag = dotNetColor;
            }
        }

        private void cbColorSchemes_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            // 1. 绘制背景（处理鼠标悬停高亮）
            e.DrawBackground();

            // 2. 获取当前项的名称（如 "暖色调"）
            string text = cbColorSchemes.Items[e.Index].ToString();

            // 3. 定义绘图区域
            // 文字占左边 60 像素，剩下的右边区域画色带
            Rectangle textRect = new Rectangle(e.Bounds.X, e.Bounds.Y, 60, e.Bounds.Height);
            Rectangle rampRect = new Rectangle(e.Bounds.X + 65, e.Bounds.Y + 2, e.Bounds.Width - 70, e.Bounds.Height - 4);

            // 4. 画文字
            using (Brush textBrush = new SolidBrush(e.ForeColor))
            {
                e.Graphics.DrawString(text, e.Font, textBrush, textRect);
            }

            // 5. 根据名称画色带预览图
            if (text == "暖色调")
            {
                using (System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(rampRect, Color.Yellow, Color.Red, 0f))
                {
                    e.Graphics.FillRectangle(brush, rampRect);
                }
            }
            else if (text == "冷色调")
            {
                using (System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(rampRect, Color.Blue, Color.Cyan, 0f))
                {
                    e.Graphics.FillRectangle(brush, rampRect);
                }
            }
            else // 随机色（画个彩虹色带表示一下）
            {
                // 这里可以简单画个彩色矩形，或者多个小块
                e.Graphics.DrawRectangle(Pens.Gray, rampRect);
                // 示意性填色
            }

            e.Graphics.DrawRectangle(Pens.Black, rampRect); // 给色带加个边框更精致
            e.DrawFocusRectangle();
        }

        private void cbFields_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void cbColorSchemes_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (cbFields.SelectedIndex == -1) return;

            string fieldName = cbFields.Text;
            IUniqueValueRenderer pUniqueRenderer = new UniqueValueRendererClass();
            pUniqueRenderer.FieldCount = 1;
            pUniqueRenderer.set_Field(0, fieldName);

            // 遍历 DataGridView，将预览的颜色真正赋给渲染器
            foreach (DataGridViewRow row in dgvPreview.Rows)
            {
                if (row.Cells[0].Value == null || row.Tag == null) continue; // 【防护】防止读到空行报错

                string val = row.Cells[0].Value.ToString();
                Color dotNetColor = (Color)row.Tag; // 现在 Tag 里有值了，不会报错

                // 转换颜色并添加到渲染器
                IColor pColor = new RgbColorClass();
                pColor.RGB = ColorTranslator.ToOle(dotNetColor);


                ISimpleFillSymbol pSymbol = new SimpleFillSymbolClass();
                pSymbol.Color = pColor;
                pSymbol.Style = esriSimpleFillStyle.esriSFSSolid;

                pUniqueRenderer.AddValue(val, fieldName, pSymbol as ISymbol);
            }

            this.GeneratedRenderer = pUniqueRenderer; // 存入属性供主窗体读取
            this.DialogResult = DialogResult.OK; // 关闭窗口并返回 OK
            this.Close();
        }
        //显色
        private void dgvPreview_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == 1 && e.RowIndex >= 0) // 针对“颜色预览”列
            {
                e.PaintBackground(e.CellBounds, true);
                if (dgvPreview.Rows[e.RowIndex].Tag is Color)
                {
                    Color cellColor = (Color)dgvPreview.Rows[e.RowIndex].Tag;
                    // 绘制色块矩形
                    Rectangle rect = new Rectangle(e.CellBounds.X + 5, e.CellBounds.Y + 2, e.CellBounds.Width - 10, e.CellBounds.Height - 4);
                    using (Brush b = new SolidBrush(cellColor))
                    {
                        e.Graphics.FillRectangle(b, rect);
                        e.Graphics.DrawRectangle(Pens.Black, rect); // 加个黑边更专业
                    }
                }
                e.Handled = true;
            }
        }

    }
}
