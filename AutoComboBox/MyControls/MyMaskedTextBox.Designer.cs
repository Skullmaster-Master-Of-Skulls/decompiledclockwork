namespace AutoComboBox.MyControls
{
	// Token: 0x0200008B RID: 139
	public partial class MyMaskedTextBox : global::System.Windows.Forms.UserControl, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x06000587 RID: 1415 RVA: 0x0002EC70 File Offset: 0x0002DC70
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0002ECA8 File Offset: 0x0002DCA8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::AutoComboBox.MyControls.MyMaskedTextBox));
			this.txt = new global::System.Windows.Forms.MaskedTextBox();
			this.btn = new global::System.Windows.Forms.Button();
			this.lv = new global::DevComponents.DotNetBar.Controls.ListViewEx();
			this.columnHeader1 = new global::System.Windows.Forms.ColumnHeader();
			this.imageList1 = new global::System.Windows.Forms.ImageList(this.components);
			base.SuspendLayout();
			this.txt.BeepOnError = true;
			this.txt.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt.HidePromptOnLeave = true;
			this.txt.Location = new global::System.Drawing.Point(1, 1);
			this.txt.Name = "txt";
			this.txt.PromptChar = ' ';
			this.txt.Size = new global::System.Drawing.Size(355, 20);
			this.txt.TabIndex = 0;
			this.btn.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn.Image = global::AutoComboBox.Properties.Resources.navigate_down;
			this.btn.Location = new global::System.Drawing.Point(356, 1);
			this.btn.Name = "btn";
			this.btn.Size = new global::System.Drawing.Size(24, 22);
			this.btn.TabIndex = 1;
			this.btn.UseVisualStyleBackColor = true;
			this.btn.Visible = false;
			this.btn.Click += new global::System.EventHandler(this.btn_Click);
			this.lv.Border.Class = "ListViewBorder";
			this.lv.CheckBoxes = true;
			this.lv.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[] { this.columnHeader1 });
			this.lv.FullRowSelect = true;
			this.lv.HeaderStyle = global::System.Windows.Forms.ColumnHeaderStyle.None;
			this.lv.Location = new global::System.Drawing.Point(150, 4);
			this.lv.MultiSelect = false;
			this.lv.Name = "lv";
			this.lv.Size = new global::System.Drawing.Size(200, 140);
			this.lv.SmallImageList = this.imageList1;
			this.lv.TabIndex = 2;
			this.lv.UseCompatibleStateImageBehavior = false;
			this.lv.View = global::System.Windows.Forms.View.Details;
			this.lv.Visible = false;
			this.lv.ItemChecked += new global::System.Windows.Forms.ItemCheckedEventHandler(this.lv_ItemChecked);
			this.lv.SizeChanged += new global::System.EventHandler(this.lv_SizeChanged);
			this.lv.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.lv_KeyDown);
			this.lv.Click += new global::System.EventHandler(this.lv_Click);
			this.imageList1.ImageStream = (global::System.Windows.Forms.ImageListStreamer)componentResourceManager.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = global::System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "delete.png");
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.lv);
			base.Controls.Add(this.txt);
			base.Controls.Add(this.btn);
			base.Name = "MyMaskedTextBox";
			base.Padding = new global::System.Windows.Forms.Padding(1);
			base.Size = new global::System.Drawing.Size(381, 24);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400049D RID: 1181
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400049E RID: 1182
		private global::System.Windows.Forms.MaskedTextBox txt;

		// Token: 0x0400049F RID: 1183
		private global::System.Windows.Forms.Button btn;

		// Token: 0x040004A0 RID: 1184
		private global::DevComponents.DotNetBar.Controls.ListViewEx lv;

		// Token: 0x040004A1 RID: 1185
		private global::System.Windows.Forms.ColumnHeader columnHeader1;

		// Token: 0x040004A2 RID: 1186
		private global::System.Windows.Forms.ImageList imageList1;
	}
}
