namespace ReportFunctions.ReportFunctionParameterControls
{
	// Token: 0x02000045 RID: 69
	public partial class ReportFunctionParameterControl_DataSyncDataMap : global::System.Windows.Forms.UserControl, global::ReportFunctions.iReportFunctionParameter
	{
		// Token: 0x0600042B RID: 1067 RVA: 0x00049A8C File Offset: 0x00048A8C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00049AC4 File Offset: 0x00048AC4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.listViewEx1 = new global::AutoComboBox.ListViewEx();
			this.columnHeader1 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader2 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader3 = new global::System.Windows.Forms.ColumnHeader();
			this.clockWorkFieldChooser1 = new global::TechnoPro.ClockWork.ClockWorkMigration.ctrls.ClockWorkFieldChooser();
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.toolStripButton1 = new global::System.Windows.Forms.ToolStripButton();
			this.expandableSplitter1 = new global::DevComponents.DotNetBar.ExpandableSplitter();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.lv = new global::AutoComboBox.ListViewEx();
			this.columnHeader4 = new global::System.Windows.Forms.ColumnHeader();
			this.label1 = new global::System.Windows.Forms.Label();
			this.toolStrip1.SuspendLayout();
			this.panel2.SuspendLayout();
			base.SuspendLayout();
			this.listViewEx1.AutoSortingEnabled = false;
			this.listViewEx1.BackColourSelected = global::System.Drawing.Color.LightBlue;
			this.listViewEx1.CalcButtonCid = 0;
			this.listViewEx1.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[] { this.columnHeader1, this.columnHeader2, this.columnHeader3 });
			this.listViewEx1.DefaultSortByAsc = true;
			this.listViewEx1.DefaultSortByColInd = -1;
			this.listViewEx1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.listViewEx1.DrawMode = global::System.Windows.Forms.DrawMode.Normal;
			this.listViewEx1.EnterTriggersDoubleClickEvent = false;
			this.listViewEx1.FullRowSelect = true;
			this.listViewEx1.IsFileList = false;
			this.listViewEx1.ItemHeight = 16;
			this.listViewEx1.Location = new global::System.Drawing.Point(0, 25);
			this.listViewEx1.Name = "listViewEx1";
			this.listViewEx1.NoDeleting = false;
			this.listViewEx1.NoEditing = false;
			this.listViewEx1.Size = new global::System.Drawing.Size(281, 291);
			this.listViewEx1.TabIndex = 0;
			this.listViewEx1.Tag2 = null;
			this.listViewEx1.UseCompatibleStateImageBehavior = false;
			this.listViewEx1.View = global::System.Windows.Forms.View.Details;
			this.listViewEx1.SelectedIndexChanged += new global::System.EventHandler(this.listViewEx1_SelectedIndexChanged);
			this.listViewEx1.SubItemEndEditing += new global::AutoComboBox.SubItemClickEventHandler(this.listViewEx1_SubItemEndEditing);
			this.listViewEx1.SubItemClicked += new global::AutoComboBox.SubItemClickEventHandler(this.listViewEx1_SubItemClicked);
			this.columnHeader1.Text = "Report column";
			this.columnHeader1.Width = 180;
			this.columnHeader2.Text = "ClockWork field";
			this.columnHeader2.Width = 217;
			this.columnHeader3.Text = "controlid";
			this.clockWorkFieldChooser1.Location = new global::System.Drawing.Point(3, 163);
			this.clockWorkFieldChooser1.Name = "clockWorkFieldChooser1";
			this.clockWorkFieldChooser1.Size = new global::System.Drawing.Size(569, 233);
			this.clockWorkFieldChooser1.TabIndex = 1;
			this.clockWorkFieldChooser1.Visible = false;
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.toolStripButton1 });
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(491, 25);
			this.toolStrip1.TabIndex = 2;
			this.toolStrip1.Text = "toolStrip1";
			this.toolStripButton1.Image = global::ReportFunctions.Properties.Resources.star_yellow_new;
			this.toolStripButton1.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripButton1.Name = "toolStripButton1";
			this.toolStripButton1.Size = new global::System.Drawing.Size(153, 22);
			this.toolStripButton1.Text = "&Add new report column";
			this.toolStripButton1.Click += new global::System.EventHandler(this.toolStripButton1_Click);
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
			this.expandableSplitter1.Location = new global::System.Drawing.Point(281, 25);
			this.expandableSplitter1.Name = "expandableSplitter1";
			this.expandableSplitter1.Size = new global::System.Drawing.Size(10, 291);
			this.expandableSplitter1.TabIndex = 4;
			this.expandableSplitter1.TabStop = false;
			this.panel2.Controls.Add(this.lv);
			this.panel2.Controls.Add(this.label1);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel2.Location = new global::System.Drawing.Point(291, 25);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(200, 291);
			this.panel2.TabIndex = 3;
			this.lv.AutoSortingEnabled = false;
			this.lv.BackColourSelected = global::System.Drawing.Color.LightBlue;
			this.lv.CalcButtonCid = 0;
			this.lv.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[] { this.columnHeader4 });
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
			this.lv.Size = new global::System.Drawing.Size(200, 231);
			this.lv.TabIndex = 0;
			this.lv.Tag2 = null;
			this.lv.UseCompatibleStateImageBehavior = false;
			this.lv.View = global::System.Windows.Forms.View.Details;
			this.lv.DoubleClick += new global::System.EventHandler(this.lv_DoubleClick);
			this.columnHeader4.Text = "Column name";
			this.columnHeader4.Width = 170;
			this.label1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(0, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(200, 60);
			this.label1.TabIndex = 1;
			this.label1.Text = "Double-click on a column name to add to the list on the left.";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.listViewEx1);
			base.Controls.Add(this.expandableSplitter1);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.clockWorkFieldChooser1);
			base.Name = "ReportFunctionParameterControl_DataSyncDataMap";
			base.Size = new global::System.Drawing.Size(491, 316);
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			this.panel2.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400022B RID: 555
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400022C RID: 556
		private global::AutoComboBox.ListViewEx listViewEx1;

		// Token: 0x0400022D RID: 557
		private global::System.Windows.Forms.ColumnHeader columnHeader1;

		// Token: 0x0400022E RID: 558
		private global::System.Windows.Forms.ColumnHeader columnHeader2;

		// Token: 0x0400022F RID: 559
		private global::TechnoPro.ClockWork.ClockWorkMigration.ctrls.ClockWorkFieldChooser clockWorkFieldChooser1;

		// Token: 0x04000230 RID: 560
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x04000231 RID: 561
		private global::System.Windows.Forms.ToolStripButton toolStripButton1;

		// Token: 0x04000232 RID: 562
		private global::System.Windows.Forms.ColumnHeader columnHeader3;

		// Token: 0x04000233 RID: 563
		private global::DevComponents.DotNetBar.ExpandableSplitter expandableSplitter1;

		// Token: 0x04000234 RID: 564
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04000235 RID: 565
		private global::AutoComboBox.ListViewEx lv;

		// Token: 0x04000236 RID: 566
		private global::System.Windows.Forms.ColumnHeader columnHeader4;

		// Token: 0x04000237 RID: 567
		private global::System.Windows.Forms.Label label1;
	}
}
