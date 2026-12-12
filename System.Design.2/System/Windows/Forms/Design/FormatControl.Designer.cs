namespace System.Windows.Forms.Design
{
	// Token: 0x0200023C RID: 572
	internal partial class FormatControl : global::System.Windows.Forms.UserControl
	{
		// Token: 0x060015B8 RID: 5560 RVA: 0x00071D62 File Offset: 0x00070D62
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x00071D84 File Offset: 0x00070D84
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::System.Windows.Forms.Design.FormatControl));
			this.formatGroupBox = new global::System.Windows.Forms.GroupBox();
			this.tableLayoutPanel1 = new global::System.Windows.Forms.TableLayoutPanel();
			this.secondRowLabel = new global::System.Windows.Forms.Label();
			this.nullValueLabel = new global::System.Windows.Forms.Label();
			this.nullValueTextBox = new global::System.Windows.Forms.TextBox();
			this.decimalPlacesUpDown = new global::System.Windows.Forms.NumericUpDown();
			this.thirdRowLabel = new global::System.Windows.Forms.Label();
			this.dateTimeFormatsListBox = new global::System.Windows.Forms.ListBox();
			this.sampleGroupBox = new global::System.Windows.Forms.GroupBox();
			this.sampleLabel = new global::System.Windows.Forms.Label();
			this.formatTypeListBox = new global::System.Windows.Forms.ListBox();
			this.formatTypeLabel = new global::System.Windows.Forms.Label();
			this.explanationLabel = new global::System.Windows.Forms.Label();
			this.formatGroupBox.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.decimalPlacesUpDown).BeginInit();
			this.sampleGroupBox.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.formatGroupBox, "formatGroupBox");
			this.formatGroupBox.Margin = new global::System.Windows.Forms.Padding(0);
			this.formatGroupBox.Controls.Add(this.tableLayoutPanel1);
			this.formatGroupBox.Controls.Add(this.sampleGroupBox);
			this.formatGroupBox.Controls.Add(this.formatTypeListBox);
			this.formatGroupBox.Controls.Add(this.formatTypeLabel);
			this.formatGroupBox.Controls.Add(this.explanationLabel);
			this.formatGroupBox.Name = "formatGroupBox";
			this.formatGroupBox.TabStop = false;
			this.formatGroupBox.Enter += new global::System.EventHandler(this.formatGroupBox_Enter);
			componentResourceManager.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.secondRowLabel, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.nullValueLabel, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.nullValueTextBox, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.decimalPlacesUpDown, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.thirdRowLabel, 1, 2);
			this.tableLayoutPanel1.Controls.Add(this.dateTimeFormatsListBox, 0, 2);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			componentResourceManager.ApplyResources(this.secondRowLabel, "secondRowLabel");
			this.secondRowLabel.MinimumSize = new global::System.Drawing.Size(81, 14);
			this.secondRowLabel.Name = "secondRowLabel";
			componentResourceManager.ApplyResources(this.nullValueLabel, "nullValueLabel");
			this.nullValueLabel.MinimumSize = new global::System.Drawing.Size(81, 14);
			this.nullValueLabel.Name = "nullValueLabel";
			componentResourceManager.ApplyResources(this.nullValueTextBox, "nullValueTextBox");
			this.nullValueTextBox.Margin = new global::System.Windows.Forms.Padding(0, 3, 0, 3);
			this.nullValueTextBox.Name = "nullValueTextBox";
			this.nullValueTextBox.TextChanged += new global::System.EventHandler(this.nullValueTextBox_TextChanged);
			componentResourceManager.ApplyResources(this.decimalPlacesUpDown, "decimalPlacesUpDown");
			this.decimalPlacesUpDown.Margin = new global::System.Windows.Forms.Padding(0, 3, 0, 3);
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.decimalPlacesUpDown;
			int[] array = new int[4];
			array[0] = 6;
			numericUpDown.Maximum = new decimal(array);
			global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.decimalPlacesUpDown;
			int[] array2 = new int[4];
			array2[0] = 2;
			numericUpDown2.Value = new decimal(array2);
			this.decimalPlacesUpDown.Name = "decimalPlacesUpDown";
			this.decimalPlacesUpDown.ValueChanged += new global::System.EventHandler(this.decimalPlacesUpDown_ValueChanged);
			componentResourceManager.ApplyResources(this.thirdRowLabel, "thirdRowLabel");
			this.thirdRowLabel.Name = "thirdRowLabel";
			componentResourceManager.ApplyResources(this.dateTimeFormatsListBox, "dateTimeFormatsListBox");
			this.dateTimeFormatsListBox.FormattingEnabled = true;
			this.dateTimeFormatsListBox.Margin = new global::System.Windows.Forms.Padding(3, 0, 0, 0);
			this.dateTimeFormatsListBox.Name = "dateTimeFormatsListBox";
			componentResourceManager.ApplyResources(this.sampleGroupBox, "sampleGroupBox");
			this.sampleGroupBox.Controls.Add(this.sampleLabel);
			this.sampleGroupBox.MinimumSize = new global::System.Drawing.Size(250, 38);
			this.sampleGroupBox.Name = "sampleGroupBox";
			this.sampleGroupBox.Padding = new global::System.Windows.Forms.Padding(0);
			this.sampleGroupBox.TabStop = false;
			componentResourceManager.ApplyResources(this.sampleLabel, "sampleLabel");
			this.sampleLabel.Name = "sampleLabel";
			componentResourceManager.ApplyResources(this.formatTypeListBox, "formatTypeListBox");
			this.formatTypeListBox.FormattingEnabled = true;
			this.formatTypeListBox.Name = "formatTypeListBox";
			this.formatTypeListBox.SelectedIndexChanged += new global::System.EventHandler(this.formatTypeListBox_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.formatTypeLabel, "formatTypeLabel");
			this.formatTypeLabel.Name = "formatTypeLabel";
			componentResourceManager.ApplyResources(this.explanationLabel, "explanationLabel");
			this.explanationLabel.MinimumSize = new global::System.Drawing.Size(0, 30);
			this.explanationLabel.Name = "explanationLabel";
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.formatGroupBox);
			this.MinimumSize = new global::System.Drawing.Size(390, 237);
			base.Name = "FormatControl";
			base.Load += new global::System.EventHandler(this.FormatControl_Load);
			this.formatGroupBox.ResumeLayout(false);
			this.formatGroupBox.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.decimalPlacesUpDown).EndInit();
			this.sampleGroupBox.ResumeLayout(false);
			this.sampleGroupBox.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040012C2 RID: 4802
		private global::System.ComponentModel.IContainer components;

		// Token: 0x040012C3 RID: 4803
		private global::System.Windows.Forms.GroupBox formatGroupBox;

		// Token: 0x040012C4 RID: 4804
		private global::System.Windows.Forms.Label explanationLabel;

		// Token: 0x040012C5 RID: 4805
		private global::System.Windows.Forms.Label formatTypeLabel;

		// Token: 0x040012C6 RID: 4806
		private global::System.Windows.Forms.ListBox formatTypeListBox;

		// Token: 0x040012C7 RID: 4807
		private global::System.Windows.Forms.GroupBox sampleGroupBox;

		// Token: 0x040012C8 RID: 4808
		private global::System.Windows.Forms.Label sampleLabel;

		// Token: 0x040012C9 RID: 4809
		private global::System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

		// Token: 0x040012CA RID: 4810
		private global::System.Windows.Forms.Label nullValueLabel;

		// Token: 0x040012CB RID: 4811
		private global::System.Windows.Forms.Label secondRowLabel;

		// Token: 0x040012CC RID: 4812
		private global::System.Windows.Forms.TextBox nullValueTextBox;

		// Token: 0x040012CD RID: 4813
		private global::System.Windows.Forms.Label thirdRowLabel;

		// Token: 0x040012CE RID: 4814
		private global::System.Windows.Forms.ListBox dateTimeFormatsListBox;

		// Token: 0x040012CF RID: 4815
		private global::System.Windows.Forms.NumericUpDown decimalPlacesUpDown;
	}
}
