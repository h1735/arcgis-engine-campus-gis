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

    public partial class Form1 : Form
    {
        // 定义一个结构体记录控件的位置和大小
        public struct ControlRect
        {
            public int Left;
            public int Top;
            public int Width;
            public int Height;
        }

        // 存储窗体初始的宽和高
        private float _initialWidth;
        private float _initialHeight;

        // 存储所有控件初始状态的列表
        private List<ControlRect> _oldControls = new List<ControlRect>();

        public Form1()
        {
            InitializeComponent();
        }

        private ILayer pSelectedLayer; // 用于记录当前选中的图层

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
                // 将图层管理器和工具栏的伙伴控件指向地图控件
    axTOCControl2.SetBuddyControl(axMapControl1);
    axToolbarControl1.SetBuddyControl(axMapControl1);

    // 为工具栏添加一些基础工具（如放大、缩小、平移、全图）
    axToolbarControl1.AddItem("esriControls.ControlsMapZoomInTool", -1, -1, false, 0, esriCommandStyles.esriCommandStyleIconOnly);
    axToolbarControl1.AddItem("esriControls.ControlsMapZoomOutTool", -1, -1, false, 0, esriCommandStyles.esriCommandStyleIconOnly);
    axToolbarControl1.AddItem("esriControls.ControlsMapPanTool", -1, -1, false, 0, esriCommandStyles.esriCommandStyleIconOnly);
    axToolbarControl1.AddItem("esriControls.ControlsMapFullExtentCommand", -1, -1, false, 0, esriCommandStyles.esriCommandStyleIconOnly);
    // 添加 AE 内置的选择工具，ID 为索引或特定的 Command 字符串
    axToolbarControl1.AddItem("esriControls.ControlsSelectFeaturesTool", -1, -1, false, 0, esriCommandStyles.esriCommandStyleIconOnly);

    _initialWidth = this.Width;
    _initialHeight = this.Height;

    // 记录所有控件的初始位置和大小
    AddControls(this);

        }

        // 1. 记录初始状态的函数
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

                // 如果控件内还有子控件，递归调用
                if (c.Controls.Count > 0)
                {
                    // 明确指定调用当前这个接收 Control 参数的函数
                    this.AddControls(c);
                }
            }
        }

        // 2. 更新位置的函数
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
                {
                    // 同样明确使用 this 指向当前方法
                    this.UpdateControls(c, xRatio, yRatio, ref index);
                }
            }
        }
        //3.根据比例重新定义窗口大小
        private void Form1_Resize(object sender, EventArgs e)
        {
            if (_oldControls.Count > 0)
            {
                // 计算当前窗体相对于初始窗体的比例
                float xRatio = (float)this.Width / _initialWidth;
                float yRatio = (float)this.Height / _initialHeight;

                int index = 0;
                UpdateControls(this, xRatio, yRatio, ref index);
            }
        }

        private void axToolbarControl1_OnMouseDown(object sender, IToolbarControlEvents_OnMouseDownEvent e)
        {

        }

        private void axTOCControl2_OnMouseDown(object sender, ITOCControlEvents_OnMouseDownEvent e)
        {

            //弹出菜单
            if (e.button == 2) // 右键点击
            {
                esriTOCControlItem item = esriTOCControlItem.esriTOCControlItemNone;
                IBasicMap pMap = null;
                ILayer pLayer = null;
                object pOther = null;
                object pIndex = null;

                // 自动识别点击的是哪一项
                axTOCControl2.HitTest(e.x, e.y, ref item, ref pMap, ref pLayer, ref pOther, ref pIndex);

                if (item == esriTOCControlItem.esriTOCControlItemLayer)
                {
                    pSelectedLayer = pLayer; // 存起来供菜单功能使用
                    contextMenuLayer.Show(Control.MousePosition);
                }
            }

        }

        private void axMapControl1_OnMouseDown(object sender, IMapControlEvents2_OnMouseDownEvent e)
        {
           //点击查询
            // 1. 检查当前工具是否存在
            if (axMapControl1.CurrentTool == null) return;
            ESRI.ArcGIS.SystemUI.ICommand pCommand = axMapControl1.CurrentTool as ESRI.ArcGIS.SystemUI.ICommand;

            // 只要名字里包含 SelectFeatures 关键字就通过，这样鲁棒性更高
            if (pCommand == null || !pCommand.Name.Contains("SelectFeatures"))
            {
                return;
            }

            axMapControl1.Map.ClearSelection();

            IPoint pPoint = axMapControl1.ToMapPoint(e.x, e.y);

            // 2. 准备一个 DataTable 用于存放属性
            System.Data.DataTable dt = new System.Data.DataTable();
            dt.Columns.Add("图层名称");
            dt.Columns.Add("字段名");
            dt.Columns.Add("属性值");

            ISpatialFilter pSpatialFilter = new SpatialFilterClass();
            pSpatialFilter.Geometry = pPoint;
            pSpatialFilter.SpatialRel = esriSpatialRelEnum.esriSpatialRelIntersects;

            // 3. 遍历所有图层
            for (int i = 0; i < axMapControl1.LayerCount; i++)
            {
                IFeatureLayer pFLayer = axMapControl1.get_Layer(i) as IFeatureLayer;
                if (pFLayer == null || !pFLayer.Visible) continue;

                IFeatureCursor pCursor = pFLayer.Search(pSpatialFilter, false) as IFeatureCursor;
                IFeature pFeature = pCursor.NextFeature();

                if (pFeature != null)
                {
                    axMapControl1.Map.SelectFeature(pFLayer, pFeature); // 高亮

                    // 遍历该要素的所有字段，展示完整信息
                    for (int f = 0; f < pFeature.Fields.FieldCount; f++)
                    {
                        IField pField = pFeature.Fields.get_Field(f);
                        // 过滤掉复杂的几何字段，只显示普通的文本和数字
                        if (pField.Type != esriFieldType.esriFieldTypeGeometry)
                        {
                            System.Data.DataRow dr = dt.NewRow();
                            dr["图层名称"] = pFLayer.Name;
                            dr["字段名"] = pField.AliasName; // 使用别名更专业
                            dr["属性值"] = pFeature.get_Value(f).ToString();
                            dt.Rows.Add(dr);
                        }
                    }
                }
            }

            // 4. 绑定数据源
            if (dt.Rows.Count == 0)
            {
                // 如果高亮了却进到这里，说明字段循环逻辑有问题
                System.Data.DataRow dr = dt.NewRow();
                dr["图层名称"] = "系统提示";
                dr["字段名"] = "状态";
                dr["属性值"] = "未找到可显示的非几何属性";
                dt.Rows.Add(dr);
            }

            dgvAttributes.DataSource = dt;
            dgvAttributes.Refresh(); // 强制控件重绘并展示新数据
            // 5. 局部刷新高亮显示
            axMapControl1.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGeoSelection, null, null);

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

       private void 打开地图文件ToolStripMenuItem_Click(object sender, EventArgs e)
{
    // 1. 创建文件打开对话框
    OpenFileDialog openFileDialog = new OpenFileDialog();
    openFileDialog.Title = "请选择武汉大学信息学部地图文档";
    openFileDialog.Filter = "ArcGIS地图文档(*.mxd)|*.mxd";
    openFileDialog.Multiselect = false;

    // 2. 如果用户点击了“确定”
    if (openFileDialog.ShowDialog() == DialogResult.OK)
    {
        string filePath = openFileDialog.FileName;

        // 3. 使用 AE 接口加载地图
        if (axMapControl1.CheckMxFile(filePath)) 
        {
            axMapControl1.ClearLayers();
            axMapControl1.LoadMxFile(filePath);
            
            // 刷新地图和左侧的 TOC 图层列表
            axMapControl1.Refresh();
        }
        else
        {
            MessageBox.Show("所选文件不是有效的地图文档！", "提示");
        }
    }

        }

       private void panel1_Paint(object sender, PaintEventArgs e)
       {

       }

       private void richTextBox1_TextChanged(object sender, EventArgs e)
       {

       }
       // 语义查询
       public void ExecuteQuery(string layerName, string fieldName, string value)
       {
           IFeatureLayer pFLayer = null;
           for (int i = 0; i < axMapControl1.LayerCount; i++)
           {
               if (axMapControl1.get_Layer(i).Name == layerName)
               {
                   pFLayer = axMapControl1.get_Layer(i) as IFeatureLayer;
                   break;
               }
           }

           if (pFLayer == null) return;

           // 1. 构造查询逻辑（支持模糊匹配）
           IQueryFilter pFilter = new QueryFilterClass();
           pFilter.WhereClause = string.Format("{0} LIKE '%{1}%'", fieldName, value);

           IFeatureCursor pCursor = pFLayer.Search(pFilter, false);
           IFeature pFeature = pCursor.NextFeature();

           // 2. 准备数据表，用于子窗体显示
           DataTable dt = new DataTable();
           dt.Columns.Add("FID", typeof(int)); // 隐藏列，用于定位
           dt.Columns.Add("名称");
           dt.Columns.Add("匹配度"); // 这里可以根据你的语义算法计算权重

           while (pFeature != null)
           {
               DataRow dr = dt.NewRow();
               dr["FID"] = pFeature.OID;
               dr["名称"] = pFeature.get_Value(pFeature.Fields.FindField(fieldName)).ToString();

               // 简单的匹配度逻辑：完全匹配排在前面
               dr["匹配度"] = dr["名称"].ToString() == value ? "100%" : "80%";

               dt.Rows.Add(dr);
               pFeature = pCursor.NextFeature();
           }

           // 3. 弹出结果窗体并排序
           if (dt.Rows.Count > 0)
           {
               DataView dv = dt.DefaultView;
               dv.Sort = "匹配度 DESC"; // 按匹配度倒序排列
               // 将 axMapControl1 修改为 axMapControl1.GetOcx() 或者直接强转
               FormQueryResult frmResult = new FormQueryResult(dv.ToTable(), pFLayer, (IMapControl3)axMapControl1.Object);
               frmResult.Show();

               // 同时高亮地图上的所有结果
               IFeatureSelection pSelection = pFLayer as IFeatureSelection;
               pSelection.SelectFeatures(pFilter, esriSelectionResultEnum.esriSelectionResultNew, false);
               axMapControl1.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGeoSelection, null, null);
           }
           else
           {
               MessageBox.Show("未找到符合条件的要素。");
           }
       }


       private void 语义查询ToolStripMenuItem_Click(object sender, EventArgs e)
       {
           FormQuery frm = new FormQuery(axMapControl1.Map);
           frm.Owner = this; // 设置所有者，方便子窗体调用主窗体方法
           frm.Show();
       }

       private void 打开矢量文件shpToolStripMenuItem_Click(object sender, EventArgs e)
       {
           // 1. 使用标准文件选择对话框
           OpenFileDialog openFileDialog = new OpenFileDialog();
           openFileDialog.Filter = "Shapefiles (*.shp)|*.shp";
           openFileDialog.Multiselect = true; // 支持多选

           if (openFileDialog.ShowDialog() == DialogResult.OK)
           {
               foreach (string filePath in openFileDialog.FileNames)
               {
                   // 2. 获取文件夹路径和文件名
                   string folderPath = System.IO.Path.GetDirectoryName(filePath);
                   string fileName = System.IO.Path.GetFileName(filePath);

                   // 3. 打开 Shapefile 工作空间
                   IWorkspaceFactory pWorkspaceFactory = new ShapefileWorkspaceFactoryClass();
                   IFeatureWorkspace pFeatureWorkspace = (IFeatureWorkspace)pWorkspaceFactory.OpenFromFile(folderPath, 0);

                   // 4. 打开要素类
                   IFeatureClass pFeatureClass = pFeatureWorkspace.OpenFeatureClass(fileName);

                   // 5. 创建并添加图层
                   IFeatureLayer pFeatureLayer = new FeatureLayerClass();
                   pFeatureLayer.FeatureClass = pFeatureClass;
                   pFeatureLayer.Name = pFeatureClass.AliasName;

                   axMapControl1.AddLayer(pFeatureLayer);
               }

               // 6. 刷新视图
               axMapControl1.ActiveView.Refresh();
           }
       }

       private void 查看属性表ToolStripMenuItem_Click(object sender, EventArgs e)
       {
           if (pSelectedLayer == null) return;

           FormAttribute frmAttr = new FormAttribute();
           frmAttr.LoadAttributeTable(pSelectedLayer); // 传入右键选中的图层
           frmAttr.Show();
       }

        //唯一值着色

       private void 唯一值着色ToolStripMenuItem_Click(object sender, EventArgs e)
       {
           if (pSelectedLayer == null) return;
           IFeatureLayer pFLayer = pSelectedLayer as IFeatureLayer;
           if (pFLayer == null) return;

           // 1. 打开高级渲染窗体
           FormAdvancedRender frmRender = new FormAdvancedRender(pFLayer);

           // 2. 如果用户在弹窗中点击了“应用”
           if (frmRender.ShowDialog() == DialogResult.OK)
           {
               // 3. 从子窗体直接获取构造好的渲染器并赋值
               IGeoFeatureLayer pGeoLayer = pFLayer as IGeoFeatureLayer;
               pGeoLayer.Renderer = frmRender.GeneratedRenderer as IFeatureRenderer;

               // 4. 刷新视图
               axMapControl1.ActiveView.ContentsChanged();
               axMapControl1.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGeography, null, null);
               axTOCControl2.Update();
           }
       }

        //恢复默认显示

       private void ResetLayerRenderer(ILayer pLayer)
       {
           if (pLayer == null) return;
           IGeoFeatureLayer pGeoLayer = pLayer as IGeoFeatureLayer;
           if (pGeoLayer == null) return;

           // 1. 创建简单渲染器（注意接口名是 ISimpleRenderer）
           ISimpleRenderer pSimpleRenderer = new SimpleRendererClass();

           // 2. 构造一个默认填充符号（灰色填充）
           ISimpleFillSymbol pFillSymbol = new SimpleFillSymbolClass();
           IRgbColor pColor = new RgbColorClass { Red = 200, Green = 200, Blue = 200 };
           pFillSymbol.Color = pColor;

           // 设置边框颜色
           IRgbColor pOutlineColor = new RgbColorClass { Red = 110, Green = 110, Blue = 110 };
           ILineSymbol pOutline = new SimpleLineSymbolClass();
           pOutline.Color = pOutlineColor;
           pOutline.Width = 0.4;
           pFillSymbol.Outline = pOutline;

           // 3. 将符号赋给渲染器并应用到图层
           pSimpleRenderer.Symbol = pFillSymbol as ISymbol;
           pGeoLayer.Renderer = pSimpleRenderer as IFeatureRenderer;

           // 4. 刷新地图视图和左侧 TOC 树
           axMapControl1.ActiveView.ContentsChanged();
           axMapControl1.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGeography, null, null);
           axTOCControl2.Update();
       }


        //标注显示
       private void SetupLabels(IFeatureLayer pFeatureLayer, string fieldName, float fontSize, IRgbColor pColor)
       {
           IGeoFeatureLayer pGeoLayer = pFeatureLayer as IGeoFeatureLayer;

           // 1. 开启标注显示开关
           pGeoLayer.DisplayAnnotation = true;

           // 2. 获取标注属性集
           IAnnotateLayerPropertiesCollection pAnnoProps = pGeoLayer.AnnotationProperties;
           pAnnoProps.Clear();

           // 3. 创建字体样式（Symbol）
           ITextSymbol pTextSymbol = new TextSymbolClass();
           pTextSymbol.Size = fontSize;
           pTextSymbol.Color = pColor;

           // 4. 创建标注引擎
           ILabelEngineLayerProperties pLabelEngine = new LabelEngineLayerPropertiesClass();
           pLabelEngine.Expression = "[" + fieldName + "]"; // 设置标注表达式
           pLabelEngine.Symbol = pTextSymbol;

           // 5. 将配置加入图层
           pAnnoProps.Add(pLabelEngine as IAnnotateLayerProperties);

           // 6. 刷新地图
           axMapControl1.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGraphics, null, null);
       }

       private void 开启关闭标注ToolStripMenuItem_Click(object sender, EventArgs e)
       {
           if (pSelectedLayer == null) return;
           IGeoFeatureLayer pGeoLayer = pSelectedLayer as IGeoFeatureLayer;

           // 如果标注已经开启，则关闭它
           if (pGeoLayer.DisplayAnnotation)
           {
               pGeoLayer.DisplayAnnotation = false;
               axMapControl1.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGraphics, null, null);
           }
           else // 否则弹出设置窗口开启标注
           {
               FormLabelSettings frmLabel = new FormLabelSettings(pSelectedLayer as IFeatureLayer);
               if (frmLabel.ShowDialog() == DialogResult.OK)
               {
                   SetupLabels(pSelectedLayer as IFeatureLayer, frmLabel.SelectedField, frmLabel.FontSize, frmLabel.LabelColor);
               }
           }
       }

       private void 恢复默认渲染ToolStripMenuItem_Click(object sender, EventArgs e)
       {
           // pSelectedLayer 是你在 TOCControl_OnMouseDown 中记录的当前右键图层
           if (pSelectedLayer != null)
           {
               ResetLayerRenderer(pSelectedLayer);
           }
           else
           {
               MessageBox.Show("请先右键点击一个图层");
           }
       }

       private void 修改颜色ToolStripMenuItem_Click(object sender, EventArgs e)
       {
           if (pSelectedLayer == null) return;

           // 弹出颜色/符号设置窗体
           FormSymbolSelector frmSymbol = new FormSymbolSelector(pSelectedLayer as IFeatureLayer);
           if (frmSymbol.ShowDialog() == DialogResult.OK)
           {
               // 刷新地图
               axMapControl1.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGeography, null, null);
               axTOCControl2.Update();
           }
       }

      private void 删除选中要素ToolStripMenuItem_Click(object sender, EventArgs e)
{
    // 1. 获取当前选中的图层
    if (pSelectedLayer == null || !(pSelectedLayer is IFeatureLayer)) return;
    IFeatureLayer pFeatureLayer = pSelectedLayer as IFeatureLayer;

    // 2. 检查工具条是否已经开启了编辑状态
    IDataset pDataset = pFeatureLayer.FeatureClass as IDataset;
    IWorkspaceEdit pWorkspaceEdit = pDataset.Workspace as IWorkspaceEdit;

    // 如果工具条没点“开始编辑”，此处直接拦截
    if (!pWorkspaceEdit.IsBeingEdited())
    {
        MessageBox.Show("请先在工具条点击‘Start Editing’按钮！");
        return;
    }

    // 3. 执行删除逻辑
    try
    {
        // 开启一个原子操作（这样可以支持 Undo/Redo）
        pWorkspaceEdit.StartEditOperation();

        IFeatureSelection pFeatureSelection = pFeatureLayer as IFeatureSelection;
        ISelectionSet pSelectionSet = pFeatureSelection.SelectionSet;

        if (pSelectionSet.Count == 0)
        {
            MessageBox.Show("没有选中任何要素！");
            pWorkspaceEdit.AbortEditOperation();
            return;
        }

        // 使用游标删除
        ICursor pCursor;
        pSelectionSet.Search(null, false, out pCursor);
        IFeatureCursor pFeatureCursor = pCursor as IFeatureCursor;
        
        IFeature pFeature = pFeatureCursor.NextFeature();
        while (pFeature != null)
        {
            pFeature.Delete(); // 物理删除
            pFeature = pFeatureCursor.NextFeature();
        }

        // 结束原子操作
        pWorkspaceEdit.StopEditOperation();

        // 4. 刷新地图视图
        axMapControl1.Map.ClearSelection();
        axMapControl1.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGeography, null, null);
        axMapControl1.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGeoSelection, null, null);

        // 兼容性反馈：直接把信息写在窗体最顶部的标题栏
       
    }
    catch (Exception ex)
    {
        pWorkspaceEdit.AbortEditOperation(); // 出错回滚
        MessageBox.Show("删除过程出现异常：" + ex.Message);
    }
}
      private void contextMenuLayer_Opening(object sender, CancelEventArgs e)
      {
          // 在右键菜单弹出的一瞬间，检查当前地图是否处于编辑状态
          // Engine 的编辑状态可以通过引擎单例获取，或者简单判断

          if (pSelectedLayer == null) return;

          // 获取当前图层的工作空间编辑状态
          IDataset pDataset = (pSelectedLayer as IFeatureLayer).FeatureClass as IDataset;
          IWorkspaceEdit pWSEdit = pDataset.Workspace as IWorkspaceEdit;

          // 自动联动：如果工具条开启了编辑，这里的 IsBeingEdited() 就会返回 true
          删除选择要素ToolStripMenuItem.Enabled = pWSEdit.IsBeingEdited();
      }

        //鹰眼地图
       //private void axMapControl1_OnMapReplaced(object sender, IMapControlEvents2_OnMapReplacedEvent e)
       //{
       //    // 1. 同步图层
       //    if (axMapControl1.LayerCount > 0)
       //    {
       //        for (int i = axMapControl1.LayerCount - 1; i >= 0; i--)
       //        {
       //            axMapControl2.AddLayer(axMapControl1.get_Layer(i));
       //        }
       //        // 2. 设置鹰眼图显示全图范围
       //        axMapControl2.Extent = axMapControl1.FullExtent;
       //        axMapControl2.Refresh();
       //    }
       //}

       //private void axMapControl1_OnExtentUpdated(object sender, IMapControlEvents2_OnExtentUpdatedEvent e)
       //{
       //    // 1. 创建红框几何对象
       //    IEnvelope pEnvelope = (IEnvelope)e.newEnvelope;

       //    // 2. 设置红框样式
       //    IRgbColor pColor = new RgbColorClass();
       //    pColor.Red = 255;

       //    ILineSymbol pLineSymbol = new SimpleLineSymbolClass();
       //    pLineSymbol.Color = pColor;
       //    pLineSymbol.Width = 2;

       //    // 修改变量类型为 ISimpleFillSymbol
       //    ISimpleFillSymbol pFillSymbol = new SimpleFillSymbolClass();
       //    // 设置边框
       //    pFillSymbol.Outline = pLineSymbol;
       //    // 此时就可以访问 Style 属性了
       //    pFillSymbol.Style = esriSimpleFillStyle.esriSFSHollow; // 透明填充

       //    // 3. 在鹰眼图绘制矩形
       //    IGraphicsContainer pGraphicsContainer = axMapControl2.Map as IGraphicsContainer;
       //    IActiveView pActiveView = pGraphicsContainer as IActiveView;

       //    pGraphicsContainer.DeleteAllElements(); // 清除之前的红框
       //    IElement pElement = new RectangleElementClass();
       //    pElement.Geometry = pEnvelope;
       //    (pElement as IFillShapeElement).Symbol = pFillSymbol;

       //    pGraphicsContainer.AddElement(pElement, 0);
       //    pActiveView.PartialRefresh(esriViewDrawPhase.esriViewGraphics, null, null);
       //}

       //private void axMapControl2_OnMouseDown(object sender, IMapControlEvents2_OnMouseDownEvent e)
       //{
       //    if (axMapControl2.Map.LayerCount > 0)
       //    {
       //        // 点击位置即为主地图中心
       //        IPoint pPoint = new PointClass();
       //        pPoint.PutCoords(e.mapX, e.mapY);
       //        axMapControl1.CenterAt(pPoint);
       //    }
       //}
        
    }
}


