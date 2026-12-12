namespace AutoComboBox.MyControls
{
	// Token: 0x020000B4 RID: 180
	public partial class ListSelect : global::System.Windows.Forms.UserControl
	{
		// Token: 0x060006D4 RID: 1748 RVA: 0x000366A8 File Offset: 0x000356A8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x000366E0 File Offset: 0x000356E0
		private void InitializeComponent()
		{
			this.listBox1 = new global::System.Windows.Forms.ListBox();
			this.listBox2 = new global::System.Windows.Forms.ListBox();
			this.btm_RemoveFromList1 = new global::System.Windows.Forms.Button();
			this.btm_AddToList1 = new global::System.Windows.Forms.Button();
			this.btm_panel = new global::System.Windows.Forms.Panel();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.label2 = new global::System.Windows.Forms.Label();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cmb = new global::AutoComboBox.MyControls.MyMultiCheckBox2();
			this.btm_panel.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.listBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.listBox1.FormattingEnabled = true;
			this.listBox1.Location = new global::System.Drawing.Point(0, 13);
			this.listBox1.Name = "listBox1";
			this.listBox1.SelectionMode = global::System.Windows.Forms.SelectionMode.MultiSimple;
			this.listBox1.Size = new global::System.Drawing.Size(101, 197);
			this.listBox1.TabIndex = 0;
			this.listBox1.DoubleClick += new global::System.EventHandler(this.listBox1_DoubleClick);
			this.listBox1.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.listBox1_KeyUp);
			this.listBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.listBox2.FormattingEnabled = true;
			this.listBox2.Location = new global::System.Drawing.Point(0, 13);
			this.listBox2.Name = "listBox2";
			this.listBox2.SelectionMode = global::System.Windows.Forms.SelectionMode.MultiSimple;
			this.listBox2.Size = new global::System.Drawing.Size(101, 197);
			this.listBox2.TabIndex = 1;
			this.listBox2.DoubleClick += new global::System.EventHandler(this.listBox2_DoubleClick);
			this.listBox2.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.listBox1_KeyUp);
			this.btm_RemoveFromList1.AccessibleDescription = "Remove from list";
			this.btm_RemoveFromList1.AccessibleName = "Remove from list";
			this.btm_RemoveFromList1.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.btm_RemoveFromList1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btm_RemoveFromList1.Location = new global::System.Drawing.Point(5, 163);
			this.btm_RemoveFromList1.Name = "btm_RemoveFromList1";
			this.btm_RemoveFromList1.Size = new global::System.Drawing.Size(28, 32);
			this.btm_RemoveFromList1.TabIndex = 2;
			this.btm_RemoveFromList1.Text = ">";
			this.btm_RemoveFromList1.UseVisualStyleBackColor = true;
			this.btm_RemoveFromList1.Click += new global::System.EventHandler(this.btm_RemoveFromList1_Click_1);
			this.btm_AddToList1.AccessibleDescription = "Add to list";
			this.btm_AddToList1.AccessibleName = "Add to list";
			this.btm_AddToList1.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.btm_AddToList1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btm_AddToList1.Location = new global::System.Drawing.Point(5, 110);
			this.btm_AddToList1.Name = "btm_AddToList1";
			this.btm_AddToList1.Size = new global::System.Drawing.Size(28, 32);
			this.btm_AddToList1.TabIndex = 3;
			this.btm_AddToList1.Text = "<";
			this.btm_AddToList1.UseVisualStyleBackColor = true;
			this.btm_AddToList1.Click += new global::System.EventHandler(this.btm_AddToList1_Click);
			this.btm_panel.Controls.Add(this.btm_AddToList1);
			this.btm_panel.Controls.Add(this.btm_RemoveFromList1);
			this.btm_panel.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btm_panel.Location = new global::System.Drawing.Point(101, 0);
			this.btm_panel.Name = "btm_panel";
			this.btm_panel.Size = new global::System.Drawing.Size(38, 210);
			this.btm_panel.TabIndex = 4;
			this.panel2.Controls.Add(this.listBox2);
			this.panel2.Controls.Add(this.label2);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new global::System.Drawing.Point(139, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(101, 210);
			this.panel2.TabIndex = 5;
			this.label2.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label2.Location = new global::System.Drawing.Point(0, 0);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(101, 13);
			this.label2.TabIndex = 2;
			this.panel1.Controls.Add(this.listBox1);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(101, 210);
			this.panel1.TabIndex = 6;
			this.label1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label1.Location = new global::System.Drawing.Point(0, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(101, 13);
			this.label1.TabIndex = 1;
			this.cmb.CheckOnClick = true;
			this.cmb.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.cmb.DropDownHeight = 1;
			this.cmb.FormattingEnabled = true;
			this.cmb.IntegralHeight = false;
			this.cmb.Location = new global::System.Drawing.Point(247, 120);
			this.cmb.Name = "cmb";
			this.cmb.Size = new global::System.Drawing.Size(121, 21);
			this.cmb.TabIndex = 7;
			this.cmb.ValueSeparator = ", ";
			this.cmb.Visible = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.cmb);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.btm_panel);
			base.Controls.Add(this.panel1);
			base.Name = "ListSelect";
			base.Size = new global::System.Drawing.Size(269, 210);
			base.SizeChanged += new global::System.EventHandler(this.ListSelect_SizeChanged);
			this.btm_panel.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000554 RID: 1364
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000555 RID: 1365
		private global::System.Windows.Forms.ListBox listBox1;

		// Token: 0x04000556 RID: 1366
		private global::System.Windows.Forms.ListBox listBox2;

		// Token: 0x04000557 RID: 1367
		private global::System.Windows.Forms.Button btm_RemoveFromList1;

		// Token: 0x04000558 RID: 1368
		private global::System.Windows.Forms.Button btm_AddToList1;

		// Token: 0x04000559 RID: 1369
		private global::System.Windows.Forms.Panel btm_panel;

		// Token: 0x0400055A RID: 1370
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x0400055B RID: 1371
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400055C RID: 1372
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400055D RID: 1373
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400055E RID: 1374
		private global::AutoComboBox.MyControls.MyMultiCheckBox2 cmb;
	}
}
