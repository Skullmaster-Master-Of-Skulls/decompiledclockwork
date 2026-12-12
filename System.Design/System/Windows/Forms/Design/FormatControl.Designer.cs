namespace System.Windows.Forms.Design
{
	// Token: 0x020002E5 RID: 741
	internal partial class FormatControl : global::System.Windows.Forms.UserControl
	{
		// Token: 0x06001DB9 RID: 7609 RVA: 0x000B44BA File Offset: 0x000B26BA
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001DBA RID: 7610 RVA: 0x000B44DC File Offset: 0x000B26DC
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::System.Windows.Forms.Design.FormatControl));
			this.formatGroupBox = new global::System.Windows.Forms.GroupBox();
			this.tableLayoutPanel3 = new global::System.Windows.Forms.TableLayoutPanel();
			this.explanationLabel = new global::System.Windows.Forms.Label();
			this.tableLayoutPanel2 = new global::System.Windows.Forms.TableLayoutPanel();
			this.sampleGroupBox = new global::System.Windows.Forms.GroupBox();
			this.sampleLabel = new global::System.Windows.Forms.Label();
			this.tableLayoutPanel1 = new global::System.Windows.Forms.TableLayoutPanel();
			this.secondRowLabel = new global::System.Windows.Forms.Label();
			this.nullValueLabel = new global::System.Windows.Forms.Label();
			this.nullValueTextBox = new global::System.Windows.Forms.TextBox();
			this.decimalPlacesUpDown = new global::System.Windows.Forms.NumericUpDown();
			this.thirdRowLabel = new global::System.Windows.Forms.Label();
			this.dateTimeFormatsListBox = new global::System.Windows.Forms.ListBox();
			this.formatTypeLabel = new global::System.Windows.Forms.Label();
			this.formatTypeListBox = new global::System.Windows.Forms.ListBox();
			this.formatGroupBox.SuspendLayout();
			this.tableLayoutPanel3.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			this.sampleGroupBox.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.decimalPlacesUpDown).BeginInit();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.formatGroupBox, "formatGroupBox");
			this.formatGroupBox.Controls.Add(this.tableLayoutPanel3);
			this.formatGroupBox.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.formatGroupBox.Name = "formatGroupBox";
			this.formatGroupBox.TabStop = false;
			this.formatGroupBox.Enter += new global::System.EventHandler(this.formatGroupBox_Enter);
			componentResourceManager.ApplyResources(this.tableLayoutPanel3, "tableLayoutPanel3");
			this.tableLayoutPanel3.Controls.Add(this.explanationLabel, 0, 0);
			this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel2, 1, 1);
			this.tableLayoutPanel3.Controls.Add(this.formatTypeLabel, 0, 1);
			this.tableLayoutPanel3.Controls.Add(this.formatTypeListBox, 0, 2);
			this.tableLayoutPanel3.Name = "tableLayoutPanel3";
			componentResourceManager.ApplyResources(this.explanationLabel, "explanationLabel");
			this.tableLayoutPanel3.SetColumnSpan(this.explanationLabel, 2);
			this.explanationLabel.Name = "explanationLabel";
			componentResourceManager.ApplyResources(this.tableLayoutPanel2, "tableLayoutPanel2");
			this.tableLayoutPanel2.Controls.Add(this.sampleGroupBox, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel1, 0, 1);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel3.SetRowSpan(this.tableLayoutPanel2, 2);
			componentResourceManager.ApplyResources(this.sampleGroupBox, "sampleGroupBox");
			this.sampleGroupBox.Controls.Add(this.sampleLabel);
			this.sampleGroupBox.MinimumSize = new global::System.Drawing.Size(250, 38);
			this.sampleGroupBox.Name = "sampleGroupBox";
			this.sampleGroupBox.TabStop = false;
			componentResourceManager.ApplyResources(this.sampleLabel, "sampleLabel");
			this.sampleLabel.Name = "sampleLabel";
			componentResourceManager.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
			this.tableLayoutPanel1.Controls.Add(this.secondRowLabel, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.nullValueLabel, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.nullValueTextBox, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.decimalPlacesUpDown, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.thirdRowLabel, 1, 2);
			this.tableLayoutPanel1.Controls.Add(this.dateTimeFormatsListBox, 0, 2);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			componentResourceManager.ApplyResources(this.secondRowLabel, "secondRowLabel");
			this.secondRowLabel.MinimumSize = new global::System.Drawing.Size(81, 14);
			this.secondRowLabel.Name = "secondRowLabel";
			componentResourceManager.ApplyResources(this.nullValueLabel, "nullValueLabel");
			this.nullValueLabel.MinimumSize = new global::System.Drawing.Size(81, 14);
			this.nullValueLabel.Name = "nullValueLabel";
			componentResourceManager.ApplyResources(this.nullValueTextBox, "nullValueTextBox");
			this.nullValueTextBox.Name = "nullValueTextBox";
			this.nullValueTextBox.TextChanged += new global::System.EventHandler(this.nullValueTextBox_TextChanged);
			componentResourceManager.ApplyResources(this.decimalPlacesUpDown, "decimalPlacesUpDown");
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.decimalPlacesUpDown;
			int[] array = new int[4];
			array[0] = 6;
			numericUpDown.Maximum = new decimal(array);
			this.decimalPlacesUpDown.Name = "decimalPlacesUpDown";
			global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.decimalPlacesUpDown;
			int[] array2 = new int[4];
			array2[0] = 2;
			numericUpDown2.Value = new decimal(array2);
			this.decimalPlacesUpDown.ValueChanged += new global::System.EventHandler(this.decimalPlacesUpDown_ValueChanged);
			componentResourceManager.ApplyResources(this.thirdRowLabel, "thirdRowLabel");
			this.thirdRowLabel.Name = "thirdRowLabel";
			componentResourceManager.ApplyResources(this.dateTimeFormatsListBox, "dateTimeFormatsListBox");
			this.dateTimeFormatsListBox.FormattingEnabled = true;
			this.dateTimeFormatsListBox.Name = "dateTimeFormatsListBox";
			componentResourceManager.ApplyResources(this.formatTypeLabel, "formatTypeLabel");
			this.formatTypeLabel.Name = "formatTypeLabel";
			componentResourceManager.ApplyResources(this.formatTypeListBox, "formatTypeListBox");
			this.formatTypeListBox.FormattingEnabled = true;
			this.formatTypeListBox.Name = "formatTypeListBox";
			this.formatTypeListBox.SelectedIndexChanged += new global::System.EventHandler(this.formatTypeListBox_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.formatGroupBox);
			this.MinimumSize = new global::System.Drawing.Size(390, 237);
			base.Name = "FormatControl";
			base.Load += new global::System.EventHandler(this.FormatControl_Load);
			this.formatGroupBox.ResumeLayout(false);
			this.tableLayoutPanel3.ResumeLayout(false);
			this.tableLayoutPanel3.PerformLayout();
			this.tableLayoutPanel2.ResumeLayout(false);
			this.tableLayoutPanel2.PerformLayout();
			this.sampleGroupBox.ResumeLayout(false);
			this.sampleGroupBox.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.decimalPlacesUpDown).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04001790 RID: 6032
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04001791 RID: 6033
		private global::System.Windows.Forms.GroupBox formatGroupBox;

		// Token: 0x04001792 RID: 6034
		private global::System.Windows.Forms.Label explanationLabel;

		// Token: 0x04001793 RID: 6035
		private global::System.Windows.Forms.Label formatTypeLabel;

		// Token: 0x04001794 RID: 6036
		private global::System.Windows.Forms.ListBox formatTypeListBox;

		// Token: 0x04001795 RID: 6037
		private global::System.Windows.Forms.GroupBox sampleGroupBox;

		// Token: 0x04001796 RID: 6038
		private global::System.Windows.Forms.Label sampleLabel;

		// Token: 0x04001797 RID: 6039
		private global::System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

		// Token: 0x04001798 RID: 6040
		private global::System.Windows.Forms.Label nullValueLabel;

		// Token: 0x04001799 RID: 6041
		private global::System.Windows.Forms.Label secondRowLabel;

		// Token: 0x0400179A RID: 6042
		private global::System.Windows.Forms.TextBox nullValueTextBox;

		// Token: 0x0400179B RID: 6043
		private global::System.Windows.Forms.Label thirdRowLabel;

		// Token: 0x0400179C RID: 6044
		private global::System.Windows.Forms.ListBox dateTimeFormatsListBox;

		// Token: 0x0400179D RID: 6045
		private global::System.Windows.Forms.NumericUpDown decimalPlacesUpDown;

		// Token: 0x0400179E RID: 6046
		private global::System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;

		// Token: 0x0400179F RID: 6047
		private global::System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
	}
}
