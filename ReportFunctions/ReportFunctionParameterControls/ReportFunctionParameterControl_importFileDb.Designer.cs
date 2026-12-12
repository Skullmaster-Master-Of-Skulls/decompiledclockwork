namespace ReportFunctions.ReportFunctionParameterControls
{
	// Token: 0x0200002D RID: 45
	public partial class ReportFunctionParameterControl_importFileDb : global::System.Windows.Forms.UserControl, global::ReportFunctions.iReportFunctionParameter
	{
		// Token: 0x060002F1 RID: 753 RVA: 0x0003BA7C File Offset: 0x0003AA7C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0003BAB4 File Offset: 0x0003AAB4
		private void InitializeComponent()
		{
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.txt_filename = new global::System.Windows.Forms.TextBox();
			this.btn_chooseFile = new global::System.Windows.Forms.Button();
			this.label1 = new global::System.Windows.Forms.Label();
			this.ofd = new global::System.Windows.Forms.OpenFileDialog();
			this.chk_1stRowHoldsColumnNames = new global::System.Windows.Forms.CheckBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txt_columnsToEncrypt = new global::System.Windows.Forms.TextBox();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.txt_clockWorkTableToStore = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.p_optionalDelimiter = new global::System.Windows.Forms.Panel();
			this.txt_delimiter = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel3.SuspendLayout();
			this.p_optionalDelimiter.SuspendLayout();
			base.SuspendLayout();
			this.panel1.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			this.panel1.Controls.Add(this.txt_filename);
			this.panel1.Controls.Add(this.btn_chooseFile);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.panel1.Name = "panel1";
			this.panel1.Padding = new global::System.Windows.Forms.Padding(8);
			this.panel1.Size = new global::System.Drawing.Size(438, 44);
			this.panel1.TabIndex = 0;
			this.txt_filename.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_filename.Location = new global::System.Drawing.Point(73, 8);
			this.txt_filename.Name = "txt_filename";
			this.txt_filename.Size = new global::System.Drawing.Size(310, 22);
			this.txt_filename.TabIndex = 0;
			this.btn_chooseFile.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_chooseFile.Location = new global::System.Drawing.Point(383, 8);
			this.btn_chooseFile.Name = "btn_chooseFile";
			this.btn_chooseFile.Size = new global::System.Drawing.Size(43, 24);
			this.btn_chooseFile.TabIndex = 2;
			this.btn_chooseFile.Text = "...";
			this.btn_chooseFile.UseVisualStyleBackColor = true;
			this.btn_chooseFile.Click += new global::System.EventHandler(this.btn_chooseFile_Click);
			this.label1.AutoSize = true;
			this.label1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label1.Location = new global::System.Drawing.Point(8, 8);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(65, 16);
			this.label1.TabIndex = 1;
			this.label1.Text = "Filename:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.ofd.FileName = "openFileDialog1";
			this.chk_1stRowHoldsColumnNames.AutoSize = true;
			this.chk_1stRowHoldsColumnNames.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.chk_1stRowHoldsColumnNames.Location = new global::System.Drawing.Point(0, 44);
			this.chk_1stRowHoldsColumnNames.Name = "chk_1stRowHoldsColumnNames";
			this.chk_1stRowHoldsColumnNames.Padding = new global::System.Windows.Forms.Padding(8);
			this.chk_1stRowHoldsColumnNames.Size = new global::System.Drawing.Size(438, 36);
			this.chk_1stRowHoldsColumnNames.TabIndex = 1;
			this.chk_1stRowHoldsColumnNames.Text = "First row holds column names";
			this.chk_1stRowHoldsColumnNames.UseVisualStyleBackColor = true;
			this.label2.AutoSize = true;
			this.label2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label2.Location = new global::System.Drawing.Point(4, 4);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(125, 16);
			this.label2.TabIndex = 2;
			this.label2.Text = "Columns to encrypt:";
			this.txt_columnsToEncrypt.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_columnsToEncrypt.Location = new global::System.Drawing.Point(129, 4);
			this.txt_columnsToEncrypt.Name = "txt_columnsToEncrypt";
			this.txt_columnsToEncrypt.Size = new global::System.Drawing.Size(305, 22);
			this.txt_columnsToEncrypt.TabIndex = 3;
			this.panel2.Controls.Add(this.txt_columnsToEncrypt);
			this.panel2.Controls.Add(this.label2);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel2.Location = new global::System.Drawing.Point(0, 80);
			this.panel2.Name = "panel2";
			this.panel2.Padding = new global::System.Windows.Forms.Padding(4);
			this.panel2.Size = new global::System.Drawing.Size(438, 38);
			this.panel2.TabIndex = 4;
			this.panel3.Controls.Add(this.txt_clockWorkTableToStore);
			this.panel3.Controls.Add(this.label3);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel3.Location = new global::System.Drawing.Point(0, 118);
			this.panel3.Name = "panel3";
			this.panel3.Padding = new global::System.Windows.Forms.Padding(4);
			this.panel3.Size = new global::System.Drawing.Size(438, 38);
			this.panel3.TabIndex = 5;
			this.txt_clockWorkTableToStore.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_clockWorkTableToStore.Location = new global::System.Drawing.Point(160, 4);
			this.txt_clockWorkTableToStore.Name = "txt_clockWorkTableToStore";
			this.txt_clockWorkTableToStore.Size = new global::System.Drawing.Size(274, 22);
			this.txt_clockWorkTableToStore.TabIndex = 3;
			this.label3.AutoSize = true;
			this.label3.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label3.Location = new global::System.Drawing.Point(4, 4);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(156, 16);
			this.label3.TabIndex = 2;
			this.label3.Text = "ClockWork table to store:";
			this.p_optionalDelimiter.Controls.Add(this.txt_delimiter);
			this.p_optionalDelimiter.Controls.Add(this.label4);
			this.p_optionalDelimiter.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.p_optionalDelimiter.Location = new global::System.Drawing.Point(0, 156);
			this.p_optionalDelimiter.Name = "p_optionalDelimiter";
			this.p_optionalDelimiter.Padding = new global::System.Windows.Forms.Padding(4);
			this.p_optionalDelimiter.Size = new global::System.Drawing.Size(438, 36);
			this.p_optionalDelimiter.TabIndex = 6;
			this.txt_delimiter.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.txt_delimiter.Location = new global::System.Drawing.Point(117, 4);
			this.txt_delimiter.Name = "txt_delimiter";
			this.txt_delimiter.Size = new global::System.Drawing.Size(43, 22);
			this.txt_delimiter.TabIndex = 3;
			this.label4.AutoSize = true;
			this.label4.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label4.Location = new global::System.Drawing.Point(4, 4);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(113, 16);
			this.label4.TabIndex = 2;
			this.label4.Text = "Optional delimiter:";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.p_optionalDelimiter);
			base.Controls.Add(this.panel3);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.chk_1stRowHoldsColumnNames);
			base.Controls.Add(this.panel1);
			this.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "ReportFunctionParameterControl_importFileDb";
			base.Size = new global::System.Drawing.Size(438, 192);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.p_optionalDelimiter.ResumeLayout(false);
			this.p_optionalDelimiter.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000157 RID: 343
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000158 RID: 344
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000159 RID: 345
		private global::System.Windows.Forms.TextBox txt_filename;

		// Token: 0x0400015A RID: 346
		private global::System.Windows.Forms.Button btn_chooseFile;

		// Token: 0x0400015B RID: 347
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400015C RID: 348
		private global::System.Windows.Forms.OpenFileDialog ofd;

		// Token: 0x0400015D RID: 349
		private global::System.Windows.Forms.CheckBox chk_1stRowHoldsColumnNames;

		// Token: 0x0400015E RID: 350
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400015F RID: 351
		private global::System.Windows.Forms.TextBox txt_columnsToEncrypt;

		// Token: 0x04000160 RID: 352
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04000161 RID: 353
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04000162 RID: 354
		private global::System.Windows.Forms.TextBox txt_clockWorkTableToStore;

		// Token: 0x04000163 RID: 355
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000164 RID: 356
		private global::System.Windows.Forms.Panel p_optionalDelimiter;

		// Token: 0x04000165 RID: 357
		private global::System.Windows.Forms.TextBox txt_delimiter;

		// Token: 0x04000166 RID: 358
		private global::System.Windows.Forms.Label label4;
	}
}
