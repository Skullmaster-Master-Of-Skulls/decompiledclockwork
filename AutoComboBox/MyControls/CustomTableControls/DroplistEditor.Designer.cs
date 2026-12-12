namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x02000028 RID: 40
	public partial class DroplistEditor : global::AutoComboBox.MyControls.CustomTableControls.ColumnTypeEditorPanel
	{
		// Token: 0x06000123 RID: 291 RVA: 0x0000C25C File Offset: 0x0000B25C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000C294 File Offset: 0x0000B294
		private void InitializeComponent()
		{
			this.list_Selections = new global::System.Windows.Forms.ListBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.tb_Add = new global::System.Windows.Forms.TextBox();
			this.btn_Add = new global::System.Windows.Forms.Button();
			this.btn_Remove = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.list_Selections.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.list_Selections.FormattingEnabled = true;
			this.list_Selections.Location = new global::System.Drawing.Point(3, 25);
			this.list_Selections.Name = "list_Selections";
			this.list_Selections.SelectionMode = global::System.Windows.Forms.SelectionMode.MultiSimple;
			this.list_Selections.Size = new global::System.Drawing.Size(401, 498);
			this.list_Selections.TabIndex = 0;
			this.list_Selections.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.list_Selections_KeyDown);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(3, 9);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(175, 13);
			this.label1.TabIndex = 1;
			this.label1.Text = "Selections available for this column:";
			this.tb_Add.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.tb_Add.Location = new global::System.Drawing.Point(3, 533);
			this.tb_Add.Name = "tb_Add";
			this.tb_Add.Size = new global::System.Drawing.Size(401, 20);
			this.tb_Add.TabIndex = 2;
			this.tb_Add.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.tb_Add_KeyDown);
			this.btn_Add.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right;
			this.btn_Add.Location = new global::System.Drawing.Point(410, 533);
			this.btn_Add.Name = "btn_Add";
			this.btn_Add.Size = new global::System.Drawing.Size(75, 23);
			this.btn_Add.TabIndex = 3;
			this.btn_Add.Text = "Add";
			this.btn_Add.UseVisualStyleBackColor = true;
			this.btn_Add.Click += new global::System.EventHandler(this.btn_Add_Click);
			this.btn_Remove.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right;
			this.btn_Remove.Location = new global::System.Drawing.Point(410, 485);
			this.btn_Remove.Name = "btn_Remove";
			this.btn_Remove.Size = new global::System.Drawing.Size(75, 38);
			this.btn_Remove.TabIndex = 4;
			this.btn_Remove.Text = "Remove Selected";
			this.btn_Remove.UseVisualStyleBackColor = true;
			this.btn_Remove.Click += new global::System.EventHandler(this.btn_Remove_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.btn_Remove);
			base.Controls.Add(this.btn_Add);
			base.Controls.Add(this.tb_Add);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.list_Selections);
			base.Name = "DroplistEditor";
			base.Size = new global::System.Drawing.Size(491, 558);
			base.Load += new global::System.EventHandler(this.DroplistEditor_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400015E RID: 350
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400015F RID: 351
		private global::System.Windows.Forms.ListBox list_Selections;

		// Token: 0x04000160 RID: 352
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000161 RID: 353
		private global::System.Windows.Forms.TextBox tb_Add;

		// Token: 0x04000162 RID: 354
		private global::System.Windows.Forms.Button btn_Add;

		// Token: 0x04000163 RID: 355
		private global::System.Windows.Forms.Button btn_Remove;
	}
}
