namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x0200001D RID: 29
	public partial class TablePropertyEditor : global::System.Windows.Forms.UserControl
	{
		// Token: 0x060000AD RID: 173 RVA: 0x0000850C File Offset: 0x0000750C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00008544 File Offset: 0x00007544
		private void InitializeComponent()
		{
			this.list_Columns = new global::System.Windows.Forms.ListBox();
			this.btn_Add = new global::System.Windows.Forms.Button();
			this.btn_Remove = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.list_Columns.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.list_Columns.FormattingEnabled = true;
			this.list_Columns.Location = new global::System.Drawing.Point(0, 0);
			this.list_Columns.Name = "list_Columns";
			this.list_Columns.SelectionMode = global::System.Windows.Forms.SelectionMode.MultiExtended;
			this.list_Columns.Size = new global::System.Drawing.Size(207, 355);
			this.list_Columns.TabIndex = 0;
			this.list_Columns.DoubleClick += new global::System.EventHandler(this.list_DoubleClicked);
			this.list_Columns.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.list_KeyDown);
			this.list_Columns.MouseHover += new global::System.EventHandler(this.list_MouseHover);
			this.btn_Add.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
			this.btn_Add.Location = new global::System.Drawing.Point(3, 361);
			this.btn_Add.Name = "btn_Add";
			this.btn_Add.Size = new global::System.Drawing.Size(90, 23);
			this.btn_Add.TabIndex = 2;
			this.btn_Add.Text = "Add Column";
			this.btn_Add.UseVisualStyleBackColor = true;
			this.btn_Add.Click += new global::System.EventHandler(this.btn_Add_Click);
			this.btn_Remove.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
			this.btn_Remove.Location = new global::System.Drawing.Point(99, 361);
			this.btn_Remove.Name = "btn_Remove";
			this.btn_Remove.Size = new global::System.Drawing.Size(106, 23);
			this.btn_Remove.TabIndex = 3;
			this.btn_Remove.Text = "Remove Columns";
			this.btn_Remove.UseVisualStyleBackColor = true;
			this.btn_Remove.Click += new global::System.EventHandler(this.btn_Remove_Click);
			base.MouseClick += new global::System.Windows.Forms.MouseEventHandler(this.list_MouseClick);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.SystemColors.Control;
			base.Controls.Add(this.btn_Remove);
			base.Controls.Add(this.btn_Add);
			base.Controls.Add(this.list_Columns);
			base.Name = "TablePropertyEditor";
			base.Size = new global::System.Drawing.Size(207, 384);
			base.ResumeLayout(false);
		}

		// Token: 0x04000127 RID: 295
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000128 RID: 296
		private global::System.Windows.Forms.ListBox list_Columns;

		// Token: 0x04000129 RID: 297
		private global::System.Windows.Forms.Button btn_Add;

		// Token: 0x0400012A RID: 298
		private global::System.Windows.Forms.Button btn_Remove;
	}
}
