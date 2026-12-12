namespace DynamicScreens.CustomControls
{
	// Token: 0x02000019 RID: 25
	public partial class DynamicControlChooser : global::System.Windows.Forms.UserControl, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x0600019E RID: 414 RVA: 0x000162F8 File Offset: 0x000152F8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00016330 File Offset: 0x00015330
		private void InitializeComponent()
		{
			this.tv = new global::System.Windows.Forms.TreeView();
			this.expandableSplitter1 = new global::DevComponents.DotNetBar.ExpandableSplitter();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.txt_selected = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.tv.CheckBoxes = true;
			this.tv.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tv.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tv.Location = new global::System.Drawing.Point(0, 0);
			this.tv.Name = "tv";
			this.tv.Size = new global::System.Drawing.Size(214, 193);
			this.tv.TabIndex = 0;
			this.tv.AfterCheck += new global::System.Windows.Forms.TreeViewEventHandler(this.tv_AfterCheck);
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
			this.expandableSplitter1.Location = new global::System.Drawing.Point(214, 0);
			this.expandableSplitter1.Name = "expandableSplitter1";
			this.expandableSplitter1.Size = new global::System.Drawing.Size(10, 193);
			this.expandableSplitter1.TabIndex = 1;
			this.expandableSplitter1.TabStop = false;
			this.panel1.Controls.Add(this.txt_selected);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel1.Location = new global::System.Drawing.Point(224, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(89, 193);
			this.panel1.TabIndex = 2;
			this.txt_selected.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_selected.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txt_selected.Location = new global::System.Drawing.Point(0, 14);
			this.txt_selected.Multiline = true;
			this.txt_selected.Name = "txt_selected";
			this.txt_selected.ReadOnly = true;
			this.txt_selected.ScrollBars = global::System.Windows.Forms.ScrollBars.Both;
			this.txt_selected.Size = new global::System.Drawing.Size(89, 179);
			this.txt_selected.TabIndex = 2;
			this.txt_selected.WordWrap = false;
			this.label1.AutoSize = true;
			this.label1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label1.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(0, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(55, 14);
			this.label1.TabIndex = 3;
			this.label1.Text = "Selected";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.tv);
			base.Controls.Add(this.expandableSplitter1);
			base.Controls.Add(this.panel1);
			base.Name = "DynamicControlChooser";
			base.Size = new global::System.Drawing.Size(313, 193);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0400012C RID: 300
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400012D RID: 301
		private global::System.Windows.Forms.TreeView tv;

		// Token: 0x0400012E RID: 302
		private global::DevComponents.DotNetBar.ExpandableSplitter expandableSplitter1;

		// Token: 0x0400012F RID: 303
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000130 RID: 304
		private global::System.Windows.Forms.TextBox txt_selected;

		// Token: 0x04000131 RID: 305
		private global::System.Windows.Forms.Label label1;
	}
}
