namespace AutoComboBox.MyControls
{
	// Token: 0x0200008A RID: 138
	public partial class MyTimePickerAcc : global::System.Windows.Forms.UserControl
	{
		// Token: 0x0600057C RID: 1404 RVA: 0x0002E094 File Offset: 0x0002D094
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0002E0CC File Offset: 0x0002D0CC
		private void InitializeComponent()
		{
			this.tableLayoutPanel1 = new global::System.Windows.Forms.TableLayoutPanel();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txt_ampm = new global::System.Windows.Forms.TextBox();
			this.txt_minute = new global::System.Windows.Forms.TextBox();
			this.txt_hour = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.tableLayoutPanel1.ColumnCount = 4;
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Absolute, 83f));
			this.tableLayoutPanel1.Controls.Add(this.label5, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.label4, 3, 1);
			this.tableLayoutPanel1.Controls.Add(this.label3, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.txt_ampm, 3, 0);
			this.tableLayoutPanel1.Controls.Add(this.txt_minute, 2, 0);
			this.tableLayoutPanel1.Controls.Add(this.txt_hour, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.label1, 0, 1);
			this.tableLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.tableLayoutPanel1.Location = new global::System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new global::System.Windows.Forms.Padding(4);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.Size = new global::System.Drawing.Size(241, 55);
			this.tableLayoutPanel1.TabIndex = 2;
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(68, 38);
			this.label5.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(0, 16);
			this.label5.TabIndex = 7;
			this.label4.AutoSize = true;
			this.label4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(162, 38);
			this.label4.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(75, 17);
			this.label4.TabIndex = 6;
			this.label4.Text = "AM / PM";
			this.label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(68, 0);
			this.label3.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(15, 32);
			this.label3.TabIndex = 5;
			this.label3.Text = ":";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(91, 38);
			this.label2.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(57, 16);
			this.label2.TabIndex = 4;
			this.label2.Text = "MINUTE";
			this.txt_ampm.AccessibleDescription = "am / pm";
			this.txt_ampm.AccessibleName = "am / pm";
			this.txt_ampm.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txt_ampm.Location = new global::System.Drawing.Point(164, 6);
			this.txt_ampm.Margin = new global::System.Windows.Forms.Padding(6);
			this.txt_ampm.Name = "txt_ampm";
			this.txt_ampm.Size = new global::System.Drawing.Size(40, 26);
			this.txt_ampm.TabIndex = 3;
			this.txt_ampm.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.txt_year_KeyPress);
			this.txt_minute.AccessibleDescription = "Minute";
			this.txt_minute.AccessibleName = "Minute";
			this.txt_minute.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txt_minute.Location = new global::System.Drawing.Point(93, 6);
			this.txt_minute.Margin = new global::System.Windows.Forms.Padding(6);
			this.txt_minute.Name = "txt_minute";
			this.txt_minute.Size = new global::System.Drawing.Size(59, 26);
			this.txt_minute.TabIndex = 2;
			this.txt_minute.Leave += new global::System.EventHandler(this.txt_minute_Leave);
			this.txt_hour.AccessibleDescription = "Hour";
			this.txt_hour.AccessibleName = "Hour";
			this.txt_hour.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txt_hour.Location = new global::System.Drawing.Point(6, 6);
			this.txt_hour.Margin = new global::System.Windows.Forms.Padding(6);
			this.txt_hour.Name = "txt_hour";
			this.txt_hour.Size = new global::System.Drawing.Size(52, 26);
			this.txt_hour.TabIndex = 0;
			this.txt_hour.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txt_hour.Leave += new global::System.EventHandler(this.txt_hour_Leave);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(4, 38);
			this.label1.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(45, 16);
			this.label1.TabIndex = 1;
			this.label1.Text = "HOUR";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(9f, 18f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.tableLayoutPanel1);
			this.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(4);
			base.Name = "MyTimePickerAcc";
			base.Size = new global::System.Drawing.Size(292, 55);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000493 RID: 1171
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000494 RID: 1172
		private global::System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

		// Token: 0x04000495 RID: 1173
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000496 RID: 1174
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000497 RID: 1175
		private global::System.Windows.Forms.TextBox txt_ampm;

		// Token: 0x04000498 RID: 1176
		private global::System.Windows.Forms.TextBox txt_minute;

		// Token: 0x04000499 RID: 1177
		private global::System.Windows.Forms.TextBox txt_hour;

		// Token: 0x0400049A RID: 1178
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400049B RID: 1179
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400049C RID: 1180
		private global::System.Windows.Forms.Label label5;
	}
}
