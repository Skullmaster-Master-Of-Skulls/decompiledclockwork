namespace AutoComboBox.MyControls
{
	// Token: 0x02000015 RID: 21
	public partial class MultiDatabaseItemSelect : global::System.Windows.Forms.UserControl, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x0600008C RID: 140 RVA: 0x00005A7C File Offset: 0x00004A7C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00005AB4 File Offset: 0x00004AB4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.lbl = new global::System.Windows.Forms.Label();
			this.lv = new global::System.Windows.Forms.ListView();
			this.columnHeader1 = new global::System.Windows.Forms.ColumnHeader();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.selectAllToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.selectnonToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.txt_selected = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.expandableSplitter1 = new global::DevComponents.DotNetBar.ExpandableSplitter();
			this.contextMenuStrip1.SuspendLayout();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.lbl.AutoSize = true;
			this.lbl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.lbl.Location = new global::System.Drawing.Point(0, 0);
			this.lbl.Name = "lbl";
			this.lbl.Size = new global::System.Drawing.Size(42, 16);
			this.lbl.TabIndex = 0;
			this.lbl.Text = "label1";
			this.lv.CheckBoxes = true;
			this.lv.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[] { this.columnHeader1 });
			this.lv.ContextMenuStrip = this.contextMenuStrip1;
			this.lv.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lv.FullRowSelect = true;
			this.lv.GridLines = true;
			this.lv.HeaderStyle = global::System.Windows.Forms.ColumnHeaderStyle.None;
			this.lv.Location = new global::System.Drawing.Point(0, 16);
			this.lv.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lv.Name = "lv";
			this.lv.Size = new global::System.Drawing.Size(282, 259);
			this.lv.TabIndex = 1;
			this.lv.UseCompatibleStateImageBehavior = false;
			this.lv.View = global::System.Windows.Forms.View.Details;
			this.lv.ItemChecked += new global::System.Windows.Forms.ItemCheckedEventHandler(this.lv_ItemChecked);
			this.lv.SizeChanged += new global::System.EventHandler(this.lv_SizeChanged);
			this.columnHeader1.Width = 328;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.selectAllToolStripMenuItem, this.selectnonToolStripMenuItem });
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(153, 70);
			this.selectAllToolStripMenuItem.Name = "selectAllToolStripMenuItem";
			this.selectAllToolStripMenuItem.Size = new global::System.Drawing.Size(152, 22);
			this.selectAllToolStripMenuItem.Text = "Select &all";
			this.selectAllToolStripMenuItem.Click += new global::System.EventHandler(this.selectAllToolStripMenuItem_Click);
			this.selectnonToolStripMenuItem.Name = "selectnonToolStripMenuItem";
			this.selectnonToolStripMenuItem.Size = new global::System.Drawing.Size(152, 22);
			this.selectnonToolStripMenuItem.Text = "Select &none";
			this.selectnonToolStripMenuItem.Click += new global::System.EventHandler(this.selectnonToolStripMenuItem_Click);
			this.panel1.Controls.Add(this.txt_selected);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel1.Location = new global::System.Drawing.Point(292, 16);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(77, 259);
			this.panel1.TabIndex = 2;
			this.txt_selected.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_selected.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txt_selected.Location = new global::System.Drawing.Point(0, 16);
			this.txt_selected.Multiline = true;
			this.txt_selected.Name = "txt_selected";
			this.txt_selected.ReadOnly = true;
			this.txt_selected.ScrollBars = global::System.Windows.Forms.ScrollBars.Both;
			this.txt_selected.Size = new global::System.Drawing.Size(77, 243);
			this.txt_selected.TabIndex = 0;
			this.txt_selected.WordWrap = false;
			this.label1.AutoSize = true;
			this.label1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label1.Location = new global::System.Drawing.Point(0, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(59, 16);
			this.label1.TabIndex = 1;
			this.label1.Text = "Selected";
			this.expandableSplitter1.BackColor2 = global::System.Drawing.Color.FromArgb(0, 45, 150);
			this.expandableSplitter1.BackColor2SchemePart = 53;
			this.expandableSplitter1.BackColorSchemePart = 51;
			this.expandableSplitter1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.expandableSplitter1.ExpandableControl = this.panel1;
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
			this.expandableSplitter1.Location = new global::System.Drawing.Point(282, 16);
			this.expandableSplitter1.Name = "expandableSplitter1";
			this.expandableSplitter1.Size = new global::System.Drawing.Size(10, 259);
			this.expandableSplitter1.TabIndex = 3;
			this.expandableSplitter1.TabStop = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.lv);
			base.Controls.Add(this.expandableSplitter1);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.lbl);
			this.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "MultiDatabaseItemSelect";
			base.Size = new global::System.Drawing.Size(369, 275);
			this.contextMenuStrip1.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000081 RID: 129
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000082 RID: 130
		private global::System.Windows.Forms.Label lbl;

		// Token: 0x04000083 RID: 131
		private global::System.Windows.Forms.ListView lv;

		// Token: 0x04000084 RID: 132
		private global::System.Windows.Forms.ColumnHeader columnHeader1;

		// Token: 0x04000085 RID: 133
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04000086 RID: 134
		private global::System.Windows.Forms.ToolStripMenuItem selectAllToolStripMenuItem;

		// Token: 0x04000087 RID: 135
		private global::System.Windows.Forms.ToolStripMenuItem selectnonToolStripMenuItem;

		// Token: 0x04000088 RID: 136
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000089 RID: 137
		private global::System.Windows.Forms.TextBox txt_selected;

		// Token: 0x0400008A RID: 138
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400008B RID: 139
		private global::DevComponents.DotNetBar.ExpandableSplitter expandableSplitter1;
	}
}
