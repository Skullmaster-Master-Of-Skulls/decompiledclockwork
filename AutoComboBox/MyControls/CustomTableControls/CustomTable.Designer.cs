namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x0200009F RID: 159
	public partial class CustomTable : global::System.Windows.Forms.UserControl
	{
		// Token: 0x0600061D RID: 1565 RVA: 0x000317B4 File Offset: 0x000307B4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x000317EC File Offset: 0x000307EC
		private void InitializeComponent()
		{
			this.dg_Table = new global::System.Windows.Forms.DataGridView();
			this.btn_Add = new global::System.Windows.Forms.Button();
			this.btn_Edit = new global::System.Windows.Forms.Button();
			this.btn_Remove = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.dg_Table).BeginInit();
			base.SuspendLayout();
			this.dg_Table.AllowUserToAddRows = false;
			this.dg_Table.AllowUserToDeleteRows = false;
			this.dg_Table.AllowUserToOrderColumns = true;
			this.dg_Table.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.dg_Table.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dg_Table.EditMode = global::System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dg_Table.Location = new global::System.Drawing.Point(0, 0);
			this.dg_Table.Name = "dg_Table";
			this.dg_Table.RowHeadersVisible = false;
			this.dg_Table.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dg_Table.Size = new global::System.Drawing.Size(475, 143);
			this.dg_Table.TabIndex = 0;
			this.dg_Table.DoubleClick += new global::System.EventHandler(this.dg_Table_DoubleClick);
			this.dg_Table.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.dg_Table_KeyDown);
			this.btn_Add.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
			this.btn_Add.Location = new global::System.Drawing.Point(3, 148);
			this.btn_Add.Name = "btn_Add";
			this.btn_Add.Size = new global::System.Drawing.Size(79, 25);
			this.btn_Add.TabIndex = 1;
			this.btn_Add.Text = "Add Row";
			this.btn_Add.UseVisualStyleBackColor = true;
			this.btn_Add.Click += new global::System.EventHandler(this.btn_Add_Click);
			this.btn_Edit.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
			this.btn_Edit.Location = new global::System.Drawing.Point(88, 148);
			this.btn_Edit.Name = "btn_Edit";
			this.btn_Edit.Size = new global::System.Drawing.Size(82, 25);
			this.btn_Edit.TabIndex = 2;
			this.btn_Edit.Text = "Edit Row";
			this.btn_Edit.UseVisualStyleBackColor = true;
			this.btn_Edit.Click += new global::System.EventHandler(this.btn_Edit_Click);
			this.btn_Remove.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
			this.btn_Remove.Location = new global::System.Drawing.Point(176, 148);
			this.btn_Remove.Name = "btn_Remove";
			this.btn_Remove.Size = new global::System.Drawing.Size(90, 25);
			this.btn_Remove.TabIndex = 3;
			this.btn_Remove.Text = "Remove Rows";
			this.btn_Remove.UseVisualStyleBackColor = true;
			this.btn_Remove.Click += new global::System.EventHandler(this.btn_Remove_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 14f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.btn_Remove);
			base.Controls.Add(this.btn_Edit);
			base.Controls.Add(this.btn_Add);
			base.Controls.Add(this.dg_Table);
			this.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Name = "CustomTable";
			base.Size = new global::System.Drawing.Size(476, 176);
			base.Load += new global::System.EventHandler(this.CustomTable_Load);
			((global::System.ComponentModel.ISupportInitialize)this.dg_Table).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040004DB RID: 1243
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040004DC RID: 1244
		private global::System.Windows.Forms.DataGridView dg_Table;

		// Token: 0x040004DD RID: 1245
		private global::System.Windows.Forms.Button btn_Add;

		// Token: 0x040004DE RID: 1246
		private global::System.Windows.Forms.Button btn_Edit;

		// Token: 0x040004DF RID: 1247
		private global::System.Windows.Forms.Button btn_Remove;
	}
}
