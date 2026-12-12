namespace AutoComboBox.MyControls
{
	// Token: 0x02000038 RID: 56
	public partial class MyDateTimePickerAcc : global::System.Windows.Forms.UserControl, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x060001D6 RID: 470 RVA: 0x00010D98 File Offset: 0x0000FD98
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00010DD0 File Offset: 0x0000FDD0
		private void InitializeComponent()
		{
			this.txt_day = new global::System.Windows.Forms.TextBox();
			this.tableLayoutPanel1 = new global::System.Windows.Forms.TableLayoutPanel();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txt_year = new global::System.Windows.Forms.TextBox();
			this.txt_month = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.txt_day.AccessibleDescription = "Day";
			this.txt_day.AccessibleName = "Day";
			this.txt_day.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_day.Location = new global::System.Drawing.Point(4, 4);
			this.txt_day.Margin = new global::System.Windows.Forms.Padding(4);
			this.txt_day.Name = "txt_day";
			this.txt_day.Size = new global::System.Drawing.Size(48, 26);
			this.txt_day.TabIndex = 0;
			this.txt_day.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.txt_day_KeyPress);
			this.txt_day.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.txt_day_KeyUp);
			this.txt_day.Leave += new global::System.EventHandler(this.txt_day_Leave);
			this.tableLayoutPanel1.AccessibleRole = global::System.Windows.Forms.AccessibleRole.Pane;
			this.tableLayoutPanel1.ColumnCount = 3;
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.Controls.Add(this.label3, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.txt_year, 2, 0);
			this.tableLayoutPanel1.Controls.Add(this.txt_month, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.txt_day, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.label1, 0, 1);
			this.tableLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.tableLayoutPanel1.Location = new global::System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.Size = new global::System.Drawing.Size(312, 55);
			this.tableLayoutPanel1.TabIndex = 1;
			this.label3.AutoSize = true;
			this.label3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(224, 34);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(85, 21);
			this.label3.TabIndex = 5;
			this.label3.Text = "YEAR";
			this.label2.AutoSize = true;
			this.label2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(59, 34);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(159, 21);
			this.label2.TabIndex = 4;
			this.label2.Text = "MONTH";
			this.txt_year.AccessibleDescription = "Year";
			this.txt_year.AccessibleName = "Year";
			this.txt_year.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_year.Location = new global::System.Drawing.Point(225, 4);
			this.txt_year.Margin = new global::System.Windows.Forms.Padding(4);
			this.txt_year.Name = "txt_year";
			this.txt_year.Size = new global::System.Drawing.Size(83, 26);
			this.txt_year.TabIndex = 3;
			this.txt_year.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.txt_year_KeyPress);
			this.txt_year.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.txt_year_KeyUp);
			this.txt_year.Leave += new global::System.EventHandler(this.txt_year_Leave);
			this.txt_month.AccessibleDescription = "Month";
			this.txt_month.AccessibleName = "Month";
			this.txt_month.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_month.Location = new global::System.Drawing.Point(60, 4);
			this.txt_month.Margin = new global::System.Windows.Forms.Padding(4);
			this.txt_month.Name = "txt_month";
			this.txt_month.Size = new global::System.Drawing.Size(157, 26);
			this.txt_month.TabIndex = 2;
			this.txt_month.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.txt_month_KeyPress);
			this.txt_month.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.txt_month_KeyUp);
			this.txt_month.Leave += new global::System.EventHandler(this.txt_month_Leave);
			this.label1.AutoSize = true;
			this.label1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(3, 34);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(50, 21);
			this.label1.TabIndex = 1;
			this.label1.Text = "DAY";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(9f, 18f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.tableLayoutPanel1);
			this.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(4);
			base.Name = "MyDateTimePickerAcc";
			base.Size = new global::System.Drawing.Size(336, 55);
			base.Validating += new global::System.ComponentModel.CancelEventHandler(this.MyDateTimePickerAcc_Validating);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040001C3 RID: 451
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040001C4 RID: 452
		private global::System.Windows.Forms.TextBox txt_day;

		// Token: 0x040001C5 RID: 453
		private global::System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

		// Token: 0x040001C6 RID: 454
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040001C7 RID: 455
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040001C8 RID: 456
		private global::System.Windows.Forms.TextBox txt_year;

		// Token: 0x040001C9 RID: 457
		private global::System.Windows.Forms.TextBox txt_month;

		// Token: 0x040001CA RID: 458
		private global::System.Windows.Forms.Label label1;
	}
}
