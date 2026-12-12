namespace ReportFunctions.ReportFunctionParameterControls
{
	// Token: 0x0200002E RID: 46
	public partial class ReportFunctionParameterControl_CommaSeparatedWithColumnChooser : global::System.Windows.Forms.UserControl, global::ReportFunctions.iReportFunctionParameter
	{
		// Token: 0x060002F8 RID: 760 RVA: 0x0003C5D8 File Offset: 0x0003B5D8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0003C610 File Offset: 0x0003B610
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.txt = new global::System.Windows.Forms.TextBox();
			this.expandableSplitter1 = new global::DevComponents.DotNetBar.ExpandableSplitter();
			this.lv = new global::AutoComboBox.ListViewEx();
			this.label1 = new global::System.Windows.Forms.Label();
			this.columnHeader1 = new global::System.Windows.Forms.ColumnHeader();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			base.SuspendLayout();
			this.panel1.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			this.panel1.Controls.Add(this.txt);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Padding = new global::System.Windows.Forms.Padding(2);
			this.panel1.Size = new global::System.Drawing.Size(281, 316);
			this.panel1.TabIndex = 0;
			this.panel2.Controls.Add(this.lv);
			this.panel2.Controls.Add(this.label1);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel2.Location = new global::System.Drawing.Point(291, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(200, 316);
			this.panel2.TabIndex = 1;
			this.txt.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt.Location = new global::System.Drawing.Point(2, 2);
			this.txt.Multiline = true;
			this.txt.Name = "txt";
			this.txt.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.txt.Size = new global::System.Drawing.Size(273, 308);
			this.txt.TabIndex = 0;
			this.expandableSplitter1.BackColor2 = global::System.Drawing.Color.FromArgb(0, 45, 150);
			this.expandableSplitter1.BackColor2SchemePart = 53;
			this.expandableSplitter1.BackColorSchemePart = 51;
			this.expandableSplitter1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.expandableSplitter1.ExpandFillColor = global::System.Drawing.Color.FromArgb(0, 45, 150);
			this.expandableSplitter1.ExpandFillColorSchemePart = 53;
			this.expandableSplitter1.ExpandLineColor = global::System.Drawing.SystemColors.ControlText;
			this.expandableSplitter1.ExpandLineColorSchemePart = 40;
			this.expandableSplitter1.GripDarkColor = global::System.Drawing.SystemColors.ControlText;
			this.expandableSplitter1.GripDarkColorSchemePart = 40;
			this.expandableSplitter1.GripLightColor = global::System.Drawing.Color.FromArgb(223, 237, 254);
			this.expandableSplitter1.GripLightColorSchemePart = 0;
			this.expandableSplitter1.HotBackColor = global::System.Drawing.Color.FromArgb(254, 142, 75);
			this.expandableSplitter1.HotBackColor2 = global::System.Drawing.Color.FromArgb(255, 207, 139);
			this.expandableSplitter1.HotBackColor2SchemePart = 35;
			this.expandableSplitter1.HotBackColorSchemePart = 34;
			this.expandableSplitter1.HotExpandFillColor = global::System.Drawing.Color.FromArgb(0, 45, 150);
			this.expandableSplitter1.HotExpandFillColorSchemePart = 53;
			this.expandableSplitter1.HotExpandLineColor = global::System.Drawing.SystemColors.ControlText;
			this.expandableSplitter1.HotExpandLineColorSchemePart = 40;
			this.expandableSplitter1.HotGripDarkColor = global::System.Drawing.Color.FromArgb(0, 45, 150);
			this.expandableSplitter1.HotGripDarkColorSchemePart = 53;
			this.expandableSplitter1.HotGripLightColor = global::System.Drawing.Color.FromArgb(223, 237, 254);
			this.expandableSplitter1.HotGripLightColorSchemePart = 0;
			this.expandableSplitter1.Location = new global::System.Drawing.Point(281, 0);
			this.expandableSplitter1.Name = "expandableSplitter1";
			this.expandableSplitter1.Size = new global::System.Drawing.Size(10, 316);
			this.expandableSplitter1.TabIndex = 2;
			this.expandableSplitter1.TabStop = false;
			this.lv.AutoSortingEnabled = false;
			this.lv.BackColourSelected = global::System.Drawing.Color.LightBlue;
			this.lv.CalcButtonCid = 0;
			this.lv.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[] { this.columnHeader1 });
			this.lv.DefaultSortByAsc = true;
			this.lv.DefaultSortByColInd = -1;
			this.lv.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lv.DrawMode = global::System.Windows.Forms.DrawMode.Normal;
			this.lv.EnterTriggersDoubleClickEvent = false;
			this.lv.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lv.IsFileList = false;
			this.lv.ItemHeight = 16;
			this.lv.Location = new global::System.Drawing.Point(0, 60);
			this.lv.Name = "lv";
			this.lv.NoDeleting = false;
			this.lv.NoEditing = false;
			this.lv.Size = new global::System.Drawing.Size(200, 256);
			this.lv.TabIndex = 0;
			this.lv.Tag2 = null;
			this.lv.UseCompatibleStateImageBehavior = false;
			this.lv.View = global::System.Windows.Forms.View.Details;
			this.lv.DoubleClick += new global::System.EventHandler(this.lv_DoubleClick);
			this.label1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(0, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(200, 60);
			this.label1.TabIndex = 1;
			this.label1.Text = "Double-click on a column name to add to the list on the left.";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.columnHeader1.Text = "Column name";
			this.columnHeader1.Width = 170;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.expandableSplitter1);
			base.Controls.Add(this.panel2);
			base.Name = "ReportFunctionParameterControl_CommaSeparatedWithColumnChooser";
			base.Size = new global::System.Drawing.Size(491, 316);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.panel2.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000167 RID: 359
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000168 RID: 360
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000169 RID: 361
		private global::System.Windows.Forms.TextBox txt;

		// Token: 0x0400016A RID: 362
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x0400016B RID: 363
		private global::DevComponents.DotNetBar.ExpandableSplitter expandableSplitter1;

		// Token: 0x0400016C RID: 364
		private global::AutoComboBox.ListViewEx lv;

		// Token: 0x0400016D RID: 365
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400016E RID: 366
		private global::System.Windows.Forms.ColumnHeader columnHeader1;
	}
}
