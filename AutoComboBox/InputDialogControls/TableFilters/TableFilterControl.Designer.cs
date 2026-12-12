namespace AutoComboBox.InputDialogControls.TableFilters
{
	// Token: 0x020000AE RID: 174
	public partial class TableFilterControl : global::System.Windows.Forms.UserControl
	{
		// Token: 0x0600068A RID: 1674 RVA: 0x000348A0 File Offset: 0x000338A0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x000348D8 File Offset: 0x000338D8
		private void InitializeComponent()
		{
			this.cmb_cols = new global::DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_comparerType = new global::DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txt_val = new global::DevComponents.DotNetBar.Controls.TextBoxX();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.btn_remove = new global::DevComponents.DotNetBar.ButtonX();
			this.btn_add = new global::DevComponents.DotNetBar.ButtonX();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.cmb_cols.DisplayMember = "Text";
			this.cmb_cols.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.cmb_cols.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_cols.FormattingEnabled = true;
			this.cmb_cols.ItemHeight = 16;
			this.cmb_cols.Location = new global::System.Drawing.Point(5, 5);
			this.cmb_cols.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_cols.Name = "cmb_cols";
			this.cmb_cols.Size = new global::System.Drawing.Size(220, 22);
			this.cmb_cols.TabIndex = 0;
			this.cmb_comparerType.DisplayMember = "Text";
			this.cmb_comparerType.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.cmb_comparerType.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_comparerType.FormattingEnabled = true;
			this.cmb_comparerType.ItemHeight = 16;
			this.cmb_comparerType.Location = new global::System.Drawing.Point(259, 5);
			this.cmb_comparerType.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmb_comparerType.Name = "cmb_comparerType";
			this.cmb_comparerType.Size = new global::System.Drawing.Size(140, 22);
			this.cmb_comparerType.TabIndex = 1;
			this.txt_val.Border.Class = "TextBoxBorder";
			this.txt_val.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_val.Location = new global::System.Drawing.Point(433, 5);
			this.txt_val.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_val.Name = "txt_val";
			this.txt_val.Size = new global::System.Drawing.Size(170, 22);
			this.txt_val.TabIndex = 2;
			this.label1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label1.Location = new global::System.Drawing.Point(225, 5);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(34, 22);
			this.label1.TabIndex = 3;
			this.label2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label2.Location = new global::System.Drawing.Point(399, 5);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(34, 22);
			this.label2.TabIndex = 4;
			this.btn_remove.AccessibleRole = global::System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_remove.ColorTable = 3;
			this.btn_remove.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_remove.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btn_remove.Location = new global::System.Drawing.Point(658, 5);
			this.btn_remove.Name = "btn_remove";
			this.btn_remove.Size = new global::System.Drawing.Size(32, 22);
			this.btn_remove.TabIndex = 6;
			this.btn_remove.Text = "-";
			this.btn_remove.Click += new global::System.EventHandler(this.btn_remove_Click);
			this.btn_add.AccessibleRole = global::System.Windows.Forms.AccessibleRole.PushButton;
			this.btn_add.ColorTable = 3;
			this.btn_add.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_add.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btn_add.Location = new global::System.Drawing.Point(620, 5);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new global::System.Drawing.Size(32, 22);
			this.btn_add.TabIndex = 7;
			this.btn_add.Text = "+";
			this.btn_add.Click += new global::System.EventHandler(this.btn_add_Click);
			this.label3.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.label3.Location = new global::System.Drawing.Point(652, 5);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(6, 22);
			this.label3.TabIndex = 8;
			this.label4.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.label4.Location = new global::System.Drawing.Point(603, 5);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(17, 22);
			this.label4.TabIndex = 9;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			base.Controls.Add(this.txt_val);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.btn_add);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.cmb_comparerType);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.cmb_cols);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.btn_remove);
			this.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "TableFilterControl";
			base.Padding = new global::System.Windows.Forms.Padding(5, 5, 5, 5);
			base.Size = new global::System.Drawing.Size(695, 32);
			base.Load += new global::System.EventHandler(this.TableFilterControl_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x04000521 RID: 1313
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000522 RID: 1314
		private global::DevComponents.DotNetBar.Controls.ComboBoxEx cmb_cols;

		// Token: 0x04000523 RID: 1315
		private global::DevComponents.DotNetBar.Controls.ComboBoxEx cmb_comparerType;

		// Token: 0x04000524 RID: 1316
		private global::DevComponents.DotNetBar.Controls.TextBoxX txt_val;

		// Token: 0x04000525 RID: 1317
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000526 RID: 1318
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000527 RID: 1319
		private global::DevComponents.DotNetBar.ButtonX btn_remove;

		// Token: 0x04000528 RID: 1320
		private global::DevComponents.DotNetBar.ButtonX btn_add;

		// Token: 0x04000529 RID: 1321
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400052A RID: 1322
		private global::System.Windows.Forms.Label label4;
	}
}
