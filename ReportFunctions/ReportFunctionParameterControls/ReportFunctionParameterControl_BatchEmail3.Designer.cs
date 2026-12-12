namespace ReportFunctions.ReportFunctionParameterControls
{
	// Token: 0x02000009 RID: 9
	public partial class ReportFunctionParameterControl_BatchEmail3 : global::System.Windows.Forms.UserControl, global::ReportFunctions.iReportFunctionParameter
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00003064 File Offset: 0x00002064
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000309C File Offset: 0x0000209C
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::ReportFunctions.ReportFunctionParameterControls.ReportFunctionParameterControl_BatchEmail3));
			this.txt_adminEmail = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.chk_sendReport = new global::System.Windows.Forms.CheckBox();
			this.chk_testMode = new global::System.Windows.Forms.CheckBox();
			this.chk_enabled = new global::System.Windows.Forms.CheckBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.btn_icon = new global::System.Windows.Forms.Button();
			this.txt_emailHistoryTypeCode = new global::System.Windows.Forms.TextBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.chk_promptUser = new global::System.Windows.Forms.CheckBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.txt_priority = new global::System.Windows.Forms.TextBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.btn_testSettings = new global::System.Windows.Forms.Button();
			this.txt_delayBetweenSendingEmails = new global::System.Windows.Forms.NumericUpDown();
			this.label13 = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.txt_title = new global::System.Windows.Forms.TextBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.tabPage2 = new global::System.Windows.Forms.TabPage();
			this.tableLayoutPanel1 = new global::System.Windows.Forms.TableLayoutPanel();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txt_attach = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txt_subject = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txt_bcc = new global::System.Windows.Forms.TextBox();
			this.txt_cc = new global::System.Windows.Forms.TextBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txt_to = new global::System.Windows.Forms.TextBox();
			this.txt_from = new global::System.Windows.Forms.TextBox();
			this.tabControl2 = new global::System.Windows.Forms.TabControl();
			this.tabPage3 = new global::System.Windows.Forms.TabPage();
			this.txt_body = new global::System.Windows.Forms.TextBox();
			this.chk_sendAsHtml = new global::System.Windows.Forms.CheckBox();
			this.tabPage4 = new global::System.Windows.Forms.TabPage();
			this.browser_bodyPreview = new global::AutoComboBox.MyControls.MyWebBrowser();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.txt_delayBetweenSendingEmails).BeginInit();
			this.tabPage2.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			this.tabControl2.SuspendLayout();
			this.tabPage3.SuspendLayout();
			this.tabPage4.SuspendLayout();
			base.SuspendLayout();
			this.txt_adminEmail.Location = new global::System.Drawing.Point(174, 197);
			this.txt_adminEmail.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_adminEmail.Name = "txt_adminEmail";
			this.txt_adminEmail.Size = new global::System.Drawing.Size(307, 22);
			this.txt_adminEmail.TabIndex = 9;
			this.label1.Location = new global::System.Drawing.Point(57, 200);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(95, 16);
			this.label1.TabIndex = 8;
			this.label1.Text = "Admin email:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chk_sendReport.AutoSize = true;
			this.chk_sendReport.Checked = true;
			this.chk_sendReport.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chk_sendReport.Location = new global::System.Drawing.Point(9, 38);
			this.chk_sendReport.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chk_sendReport.Name = "chk_sendReport";
			this.chk_sendReport.Size = new global::System.Drawing.Size(94, 20);
			this.chk_sendReport.TabIndex = 10;
			this.chk_sendReport.Text = "Send &report";
			this.chk_sendReport.UseVisualStyleBackColor = true;
			this.chk_testMode.AutoSize = true;
			this.chk_testMode.Checked = true;
			this.chk_testMode.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chk_testMode.Location = new global::System.Drawing.Point(9, 60);
			this.chk_testMode.Margin = new global::System.Windows.Forms.Padding(3, 5, 3, 5);
			this.chk_testMode.Name = "chk_testMode";
			this.chk_testMode.Size = new global::System.Drawing.Size(425, 20);
			this.chk_testMode.TabIndex = 3;
			this.chk_testMode.Text = "Test mode (all emails will be diverted to the admin account for review)";
			this.chk_testMode.UseVisualStyleBackColor = true;
			this.chk_enabled.AutoSize = true;
			this.chk_enabled.Checked = true;
			this.chk_enabled.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chk_enabled.Location = new global::System.Drawing.Point(9, 17);
			this.chk_enabled.Margin = new global::System.Windows.Forms.Padding(3, 5, 3, 5);
			this.chk_enabled.Name = "chk_enabled";
			this.chk_enabled.Size = new global::System.Drawing.Size(74, 20);
			this.chk_enabled.TabIndex = 2;
			this.chk_enabled.Text = "Enabled";
			this.chk_enabled.UseVisualStyleBackColor = true;
			this.label2.Location = new global::System.Drawing.Point(9, 284);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(246, 36);
			this.label2.TabIndex = 10;
			this.label2.Text = "Appointment icon to mark email sent:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_icon.AccessibleDescription = "Icon to be used for marking the email was sent on the appointment";
			this.btn_icon.AccessibleName = "Icon to be used for marking the email was sent on the appointment";
			this.btn_icon.Location = new global::System.Drawing.Point(284, 286);
			this.btn_icon.Name = "btn_icon";
			this.btn_icon.Size = new global::System.Drawing.Size(41, 34);
			this.btn_icon.TabIndex = 11;
			this.btn_icon.UseVisualStyleBackColor = true;
			this.btn_icon.Click += new global::System.EventHandler(this.btn_icon_Click);
			this.txt_emailHistoryTypeCode.Location = new global::System.Drawing.Point(174, 167);
			this.txt_emailHistoryTypeCode.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_emailHistoryTypeCode.Name = "txt_emailHistoryTypeCode";
			this.txt_emailHistoryTypeCode.Size = new global::System.Drawing.Size(307, 22);
			this.txt_emailHistoryTypeCode.TabIndex = 7;
			this.label10.Location = new global::System.Drawing.Point(3, 170);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(149, 16);
			this.label10.TabIndex = 6;
			this.label10.Text = "Email history type code:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Controls.Add(this.tabPage2);
			this.tabControl1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabControl1.Location = new global::System.Drawing.Point(0, 0);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(632, 434);
			this.tabControl1.TabIndex = 0;
			this.tabPage1.Controls.Add(this.chk_promptUser);
			this.tabPage1.Controls.Add(this.label15);
			this.tabPage1.Controls.Add(this.txt_priority);
			this.tabPage1.Controls.Add(this.label14);
			this.tabPage1.Controls.Add(this.btn_testSettings);
			this.tabPage1.Controls.Add(this.txt_delayBetweenSendingEmails);
			this.tabPage1.Controls.Add(this.label13);
			this.tabPage1.Controls.Add(this.label12);
			this.tabPage1.Controls.Add(this.txt_title);
			this.tabPage1.Controls.Add(this.label11);
			this.tabPage1.Controls.Add(this.txt_emailHistoryTypeCode);
			this.tabPage1.Controls.Add(this.chk_enabled);
			this.tabPage1.Controls.Add(this.label10);
			this.tabPage1.Controls.Add(this.label1);
			this.tabPage1.Controls.Add(this.btn_icon);
			this.tabPage1.Controls.Add(this.txt_adminEmail);
			this.tabPage1.Controls.Add(this.chk_sendReport);
			this.tabPage1.Controls.Add(this.chk_testMode);
			this.tabPage1.Controls.Add(this.label2);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 25);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(624, 405);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Main settings";
			this.tabPage1.UseVisualStyleBackColor = true;
			this.chk_promptUser.AutoSize = true;
			this.chk_promptUser.Location = new global::System.Drawing.Point(9, 98);
			this.chk_promptUser.Margin = new global::System.Windows.Forms.Padding(3, 5, 3, 5);
			this.chk_promptUser.Name = "chk_promptUser";
			this.chk_promptUser.Size = new global::System.Drawing.Size(352, 20);
			this.chk_promptUser.TabIndex = 19;
			this.chk_promptUser.Text = "Prompt the user to confirm they want to send the emails";
			this.chk_promptUser.UseVisualStyleBackColor = true;
			this.label15.Location = new global::System.Drawing.Point(259, 226);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(222, 22);
			this.label15.TabIndex = 18;
			this.label15.Text = "(1-5, where 1 is urgent)";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.txt_priority.Location = new global::System.Drawing.Point(174, 226);
			this.txt_priority.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_priority.Name = "txt_priority";
			this.txt_priority.Size = new global::System.Drawing.Size(66, 22);
			this.txt_priority.TabIndex = 17;
			this.txt_priority.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label14.Location = new global::System.Drawing.Point(3, 229);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(149, 16);
			this.label14.TabIndex = 16;
			this.label14.Text = "Priority:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.btn_testSettings.Location = new global::System.Drawing.Point(284, 338);
			this.btn_testSettings.Name = "btn_testSettings";
			this.btn_testSettings.Size = new global::System.Drawing.Size(110, 44);
			this.btn_testSettings.TabIndex = 13;
			this.btn_testSettings.Text = "Test Smtp settings";
			this.btn_testSettings.UseVisualStyleBackColor = true;
			this.btn_testSettings.Click += new global::System.EventHandler(this.btn_testSettings_Click);
			this.txt_delayBetweenSendingEmails.Location = new global::System.Drawing.Point(283, 253);
			this.txt_delayBetweenSendingEmails.Name = "txt_delayBetweenSendingEmails";
			this.txt_delayBetweenSendingEmails.Size = new global::System.Drawing.Size(76, 22);
			this.txt_delayBetweenSendingEmails.TabIndex = 15;
			this.txt_delayBetweenSendingEmails.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label13.Location = new global::System.Drawing.Point(6, 252);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(295, 22);
			this.label13.TabIndex = 14;
			this.label13.Text = "Delay in seconds between sending emails:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label12.Location = new global::System.Drawing.Point(7, 333);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(252, 49);
			this.label12.TabIndex = 12;
			this.label12.Text = "Smtp settings are stored in the 'Everyone settings' section in the ClockWork Admin";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.txt_title.Location = new global::System.Drawing.Point(174, 137);
			this.txt_title.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt_title.Name = "txt_title";
			this.txt_title.Size = new global::System.Drawing.Size(307, 22);
			this.txt_title.TabIndex = 5;
			this.label11.Location = new global::System.Drawing.Point(3, 140);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(149, 16);
			this.label11.TabIndex = 5;
			this.label11.Text = "Title:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.tabPage2.Controls.Add(this.tableLayoutPanel1);
			this.tabPage2.Location = new global::System.Drawing.Point(4, 25);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new global::System.Drawing.Size(624, 405);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "Email Template";
			this.tabPage2.UseVisualStyleBackColor = true;
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 17.50503f));
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 82.49497f));
			this.tableLayoutPanel1.Controls.Add(this.label5, 0, 6);
			this.tableLayoutPanel1.Controls.Add(this.label7, 0, 5);
			this.tableLayoutPanel1.Controls.Add(this.txt_attach, 1, 5);
			this.tableLayoutPanel1.Controls.Add(this.label4, 0, 4);
			this.tableLayoutPanel1.Controls.Add(this.txt_subject, 1, 4);
			this.tableLayoutPanel1.Controls.Add(this.label3, 0, 3);
			this.tableLayoutPanel1.Controls.Add(this.label6, 0, 2);
			this.tableLayoutPanel1.Controls.Add(this.txt_bcc, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.txt_cc, 1, 2);
			this.tableLayoutPanel1.Controls.Add(this.label8, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.label9, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.txt_to, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.txt_from, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.tabControl2, 1, 6);
			this.tableLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new global::System.Drawing.Point(3, 3);
			this.tableLayoutPanel1.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 7;
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.Size = new global::System.Drawing.Size(618, 399);
			this.tableLayoutPanel1.TabIndex = 20;
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(3, 168);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(38, 16);
			this.label5.TabIndex = 33;
			this.label5.Text = "Body";
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(3, 140);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(50, 16);
			this.label7.TabIndex = 31;
			this.label7.Text = "Attach:";
			this.txt_attach.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_attach.Location = new global::System.Drawing.Point(111, 143);
			this.txt_attach.Name = "txt_attach";
			this.txt_attach.Size = new global::System.Drawing.Size(504, 22);
			this.txt_attach.TabIndex = 32;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(3, 112);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(52, 16);
			this.label4.TabIndex = 29;
			this.label4.Text = "Subject";
			this.txt_subject.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_subject.Location = new global::System.Drawing.Point(111, 115);
			this.txt_subject.Name = "txt_subject";
			this.txt_subject.Size = new global::System.Drawing.Size(504, 22);
			this.txt_subject.TabIndex = 30;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(3, 84);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(35, 16);
			this.label3.TabIndex = 27;
			this.label3.Text = "Bcc:";
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(3, 56);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(28, 16);
			this.label6.TabIndex = 25;
			this.label6.Text = "Cc:";
			this.txt_bcc.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_bcc.Location = new global::System.Drawing.Point(111, 87);
			this.txt_bcc.Name = "txt_bcc";
			this.txt_bcc.Size = new global::System.Drawing.Size(504, 22);
			this.txt_bcc.TabIndex = 28;
			this.txt_cc.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_cc.Location = new global::System.Drawing.Point(111, 59);
			this.txt_cc.Name = "txt_cc";
			this.txt_cc.Size = new global::System.Drawing.Size(504, 22);
			this.txt_cc.TabIndex = 26;
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(3, 28);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(25, 16);
			this.label8.TabIndex = 23;
			this.label8.Text = "To:";
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(3, 0);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(42, 16);
			this.label9.TabIndex = 21;
			this.label9.Text = "From:";
			this.txt_to.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_to.Location = new global::System.Drawing.Point(111, 31);
			this.txt_to.Name = "txt_to";
			this.txt_to.Size = new global::System.Drawing.Size(504, 22);
			this.txt_to.TabIndex = 24;
			this.txt_from.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_from.Location = new global::System.Drawing.Point(111, 3);
			this.txt_from.Name = "txt_from";
			this.txt_from.Size = new global::System.Drawing.Size(504, 22);
			this.txt_from.TabIndex = 22;
			this.tabControl2.Controls.Add(this.tabPage3);
			this.tabControl2.Controls.Add(this.tabPage4);
			this.tabControl2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabControl2.Location = new global::System.Drawing.Point(111, 171);
			this.tabControl2.Name = "tabControl2";
			this.tabControl2.SelectedIndex = 0;
			this.tabControl2.Size = new global::System.Drawing.Size(504, 237);
			this.tabControl2.TabIndex = 34;
			this.tabControl2.SelectedIndexChanged += new global::System.EventHandler(this.tabControl2_SelectedIndexChanged);
			this.tabPage3.Controls.Add(this.txt_body);
			this.tabPage3.Controls.Add(this.chk_sendAsHtml);
			this.tabPage3.Location = new global::System.Drawing.Point(4, 25);
			this.tabPage3.Name = "tabPage3";
			this.tabPage3.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage3.Size = new global::System.Drawing.Size(496, 208);
			this.tabPage3.TabIndex = 0;
			this.tabPage3.Text = "Body text";
			this.tabPage3.UseVisualStyleBackColor = true;
			this.txt_body.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt_body.Location = new global::System.Drawing.Point(3, 20);
			this.txt_body.Multiline = true;
			this.txt_body.Name = "txt_body";
			this.txt_body.Size = new global::System.Drawing.Size(490, 188);
			this.txt_body.TabIndex = 35;
			this.chk_sendAsHtml.AutoSize = true;
			this.chk_sendAsHtml.Checked = true;
			this.chk_sendAsHtml.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chk_sendAsHtml.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.chk_sendAsHtml.Location = new global::System.Drawing.Point(3, 3);
			this.chk_sendAsHtml.Name = "chk_sendAsHtml";
			this.chk_sendAsHtml.Size = new global::System.Drawing.Size(490, 17);
			this.chk_sendAsHtml.TabIndex = 36;
			this.chk_sendAsHtml.Text = "Send as Html";
			this.chk_sendAsHtml.UseVisualStyleBackColor = true;
			this.tabPage4.Controls.Add(this.browser_bodyPreview);
			this.tabPage4.Location = new global::System.Drawing.Point(4, 25);
			this.tabPage4.Name = "tabPage4";
			this.tabPage4.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage4.Size = new global::System.Drawing.Size(496, 208);
			this.tabPage4.TabIndex = 1;
			this.tabPage4.Text = "Body html preview";
			this.tabPage4.UseVisualStyleBackColor = true;
			this.browser_bodyPreview.AllowNavigateExternalLink = false;
			this.browser_bodyPreview.Css = componentResourceManager.GetString("browser_bodyPreview.Css");
			this.browser_bodyPreview.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.browser_bodyPreview.Location = new global::System.Drawing.Point(3, 3);
			this.browser_bodyPreview.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.browser_bodyPreview.MyPanel = null;
			this.browser_bodyPreview.Name = "browser_bodyPreview";
			this.browser_bodyPreview.Size = new global::System.Drawing.Size(490, 205);
			this.browser_bodyPreview.TabIndex = 36;
			this.browser_bodyPreview.Title = "Html preview";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.tabControl1);
			this.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "ReportFunctionParameterControl_BatchEmail3";
			base.Size = new global::System.Drawing.Size(632, 434);
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.tabPage1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.txt_delayBetweenSendingEmails).EndInit();
			this.tabPage2.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			this.tabControl2.ResumeLayout(false);
			this.tabPage3.ResumeLayout(false);
			this.tabPage3.PerformLayout();
			this.tabPage4.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040000A3 RID: 163
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000A4 RID: 164
		private global::System.Windows.Forms.TextBox txt_adminEmail;

		// Token: 0x040000A5 RID: 165
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040000A6 RID: 166
		private global::System.Windows.Forms.CheckBox chk_sendReport;

		// Token: 0x040000A7 RID: 167
		private global::System.Windows.Forms.CheckBox chk_testMode;

		// Token: 0x040000A8 RID: 168
		private global::System.Windows.Forms.CheckBox chk_enabled;

		// Token: 0x040000A9 RID: 169
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040000AA RID: 170
		private global::System.Windows.Forms.Button btn_icon;

		// Token: 0x040000AB RID: 171
		private global::System.Windows.Forms.TextBox txt_emailHistoryTypeCode;

		// Token: 0x040000AC RID: 172
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040000AD RID: 173
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x040000AE RID: 174
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x040000AF RID: 175
		private global::System.Windows.Forms.TabPage tabPage2;

		// Token: 0x040000B0 RID: 176
		private global::System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

		// Token: 0x040000B1 RID: 177
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040000B2 RID: 178
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040000B3 RID: 179
		private global::System.Windows.Forms.TextBox txt_attach;

		// Token: 0x040000B4 RID: 180
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040000B5 RID: 181
		private global::System.Windows.Forms.TextBox txt_subject;

		// Token: 0x040000B6 RID: 182
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040000B7 RID: 183
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040000B8 RID: 184
		private global::System.Windows.Forms.TextBox txt_bcc;

		// Token: 0x040000B9 RID: 185
		private global::System.Windows.Forms.TextBox txt_cc;

		// Token: 0x040000BA RID: 186
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040000BB RID: 187
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040000BC RID: 188
		private global::System.Windows.Forms.TextBox txt_to;

		// Token: 0x040000BD RID: 189
		private global::System.Windows.Forms.TextBox txt_from;

		// Token: 0x040000BE RID: 190
		private global::System.Windows.Forms.TabControl tabControl2;

		// Token: 0x040000BF RID: 191
		private global::System.Windows.Forms.TabPage tabPage3;

		// Token: 0x040000C0 RID: 192
		private global::System.Windows.Forms.TextBox txt_body;

		// Token: 0x040000C1 RID: 193
		private global::System.Windows.Forms.TabPage tabPage4;

		// Token: 0x040000C2 RID: 194
		private global::AutoComboBox.MyControls.MyWebBrowser browser_bodyPreview;

		// Token: 0x040000C3 RID: 195
		private global::System.Windows.Forms.TextBox txt_title;

		// Token: 0x040000C4 RID: 196
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040000C5 RID: 197
		private global::System.Windows.Forms.Label label12;

		// Token: 0x040000C6 RID: 198
		private global::System.Windows.Forms.Button btn_testSettings;

		// Token: 0x040000C7 RID: 199
		private global::System.Windows.Forms.CheckBox chk_sendAsHtml;

		// Token: 0x040000C8 RID: 200
		private global::System.Windows.Forms.Label label13;

		// Token: 0x040000C9 RID: 201
		private global::System.Windows.Forms.NumericUpDown txt_delayBetweenSendingEmails;

		// Token: 0x040000CA RID: 202
		private global::System.Windows.Forms.TextBox txt_priority;

		// Token: 0x040000CB RID: 203
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040000CC RID: 204
		private global::System.Windows.Forms.Label label15;

		// Token: 0x040000CD RID: 205
		private global::System.Windows.Forms.CheckBox chk_promptUser;
	}
}
