namespace AutoComboBox.MyControls
{
	// Token: 0x02000012 RID: 18
	public partial class MyMultiCheckbox : global::System.Windows.Forms.UserControl, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00004D7C File Offset: 0x00003D7C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				if (this.tableLayoutPanel1 != null)
				{
					foreach (object obj in this.tableLayoutPanel1.Controls)
					{
						global::System.Windows.Forms.Control control = (global::System.Windows.Forms.Control)obj;
						control.Dispose();
					}
					this.tableLayoutPanel1.Controls.Clear();
				}
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004E30 File Offset: 0x00003E30
		private void InitializeComponent()
		{
			this.tableLayoutPanel1 = new global::System.Windows.Forms.TableLayoutPanel();
			this.chk = new global::System.Windows.Forms.CheckBox();
			base.SuspendLayout();
			this.tableLayoutPanel1.AutoSize = true;
			this.tableLayoutPanel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new global::System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new global::System.Windows.Forms.Padding(0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 1;
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.Size = new global::System.Drawing.Size(565, 28);
			this.tableLayoutPanel1.TabIndex = 4;
			this.chk.AutoSize = true;
			this.chk.BackColor = global::System.Drawing.SystemColors.ActiveCaption;
			this.chk.Location = new global::System.Drawing.Point(3, 6);
			this.chk.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chk.Name = "chk";
			this.chk.Size = new global::System.Drawing.Size(15, 14);
			this.chk.TabIndex = 5;
			this.chk.UseVisualStyleBackColor = false;
			this.chk.Visible = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.tableLayoutPanel1);
			base.Controls.Add(this.chk);
			this.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "MyMultiCheckbox";
			base.Size = new global::System.Drawing.Size(565, 28);
			base.SizeChanged += new global::System.EventHandler(this.MyMultiCheckbox_SizeChanged);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000078 RID: 120
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000079 RID: 121
		private global::System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

		// Token: 0x0400007A RID: 122
		private global::System.Windows.Forms.CheckBox chk;
	}
}
