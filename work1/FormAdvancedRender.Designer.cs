namespace work1
{
    partial class FormAdvancedRender
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cbFields = new System.Windows.Forms.ComboBox();
            this.cbColorSchemes = new System.Windows.Forms.ComboBox();
            this.dgvPreview = new System.Windows.Forms.DataGridView();
            this.btnApply = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // cbFields
            // 
            this.cbFields.FormattingEnabled = true;
            this.cbFields.Location = new System.Drawing.Point(287, 42);
            this.cbFields.Name = "cbFields";
            this.cbFields.Size = new System.Drawing.Size(121, 23);
            this.cbFields.TabIndex = 0;
            this.cbFields.SelectedIndexChanged += new System.EventHandler(this.cbFields_SelectedIndexChanged);
            // 
            // cbColorSchemes
            // 
            this.cbColorSchemes.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbColorSchemes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbColorSchemes.FormattingEnabled = true;
            this.cbColorSchemes.Location = new System.Drawing.Point(287, 96);
            this.cbColorSchemes.Name = "cbColorSchemes";
            this.cbColorSchemes.Size = new System.Drawing.Size(121, 26);
            this.cbColorSchemes.TabIndex = 1;
            this.cbColorSchemes.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.cbColorSchemes_DrawItem);
            this.cbColorSchemes.SelectedIndexChanged += new System.EventHandler(this.cbColorSchemes_SelectedIndexChanged);
            // 
            // dgvPreview
            // 
            this.dgvPreview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPreview.Location = new System.Drawing.Point(47, 171);
            this.dgvPreview.Name = "dgvPreview";
            this.dgvPreview.RowTemplate.Height = 27;
            this.dgvPreview.Size = new System.Drawing.Size(405, 150);
            this.dgvPreview.TabIndex = 2;
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(377, 347);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(75, 27);
            this.btnApply.TabIndex = 3;
            this.btnApply.Text = "确定";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(100, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 15);
            this.label1.TabIndex = 4;
            this.label1.Text = "选择字段";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(103, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 15);
            this.label2.TabIndex = 5;
            this.label2.Text = "选择色带";
            // 
            // FormAdvancedRender
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 398);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.dgvPreview);
            this.Controls.Add(this.cbColorSchemes);
            this.Controls.Add(this.cbFields);
            this.Name = "FormAdvancedRender";
            this.Text = "唯一值着色";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbFields;
        private System.Windows.Forms.ComboBox cbColorSchemes;
        private System.Windows.Forms.DataGridView dgvPreview;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}