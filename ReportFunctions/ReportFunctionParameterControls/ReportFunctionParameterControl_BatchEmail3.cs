using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using AutoComboBox;
using AutoComboBox.InputDialogControls;
using AutoComboBox.MyControls;
using EmailClassLibrary;
using EncryptionClassLibrary;
using TechnoPro.Common.Core;
using TechnoPro.Common.ICore;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.TPMailMan;
using UnivOleDb;

namespace ReportFunctions.ReportFunctionParameterControls
{
	// Token: 0x02000009 RID: 9
	public partial class ReportFunctionParameterControl_BatchEmail3 : UserControl, iReportFunctionParameter
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00004B96 File Offset: 0x00003B96
		public ReportFunctionParameterControl_BatchEmail3()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00004BAF File Offset: 0x00003BAF
		public void Initialize(UnivDataAdapter da, TripleDESEncryptionClass tripleDES)
		{
			this.da = da;
			this.tripleDES = tripleDES;
			this.browser_bodyPreview.HideRefreshButton();
			this.browser_bodyPreview.HideTitle();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00004BD8 File Offset: 0x00003BD8
		private void AppendXmlAttribute(XmlDocument doc, ref XmlNode node, string attributeTitle, string attributeValue)
		{
			XmlAttribute xmlAttribute = doc.CreateAttribute(attributeTitle);
			xmlAttribute.Value = attributeValue;
			node.Attributes.Append(xmlAttribute);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00004C08 File Offset: 0x00003C08
		private string GetEmailAttributeText(TextBox txt)
		{
			return txt.Text.Trim().Replace("#<", "#~").Replace(">#", "~#");
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00004C44 File Offset: 0x00003C44
		private string GetEmailAttributeDisplayText(string textFromXml)
		{
			return (textFromXml == null) ? "" : textFromXml.Replace("#~", "#<").Replace("~#", ">#");
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00004C80 File Offset: 0x00003C80
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00004F3F File Offset: 0x00003F3F
		public string Parameter
		{
			get
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml("<batchemails></batchemails>");
				XmlNode xmlNode = xmlDocument.CreateElement("batchemail");
				xmlDocument.DocumentElement.AppendChild(xmlNode);
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "emailhistorytypecode", this.txt_emailHistoryTypeCode.Text.Trim());
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "title", this.txt_title.Text.Trim());
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "to", this.GetEmailAttributeText(this.txt_to));
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "from", this.GetEmailAttributeText(this.txt_from));
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "cc", this.GetEmailAttributeText(this.txt_cc));
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "bcc", this.GetEmailAttributeText(this.txt_bcc));
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "subject", this.GetEmailAttributeText(this.txt_subject));
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "attachments", this.GetEmailAttributeText(this.txt_attach));
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "body", this.GetEmailAttributeText(this.txt_body));
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "bodyishtml", this.chk_sendAsHtml.Checked.ToString());
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "isactive", this.chk_enabled.Checked.ToString());
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "testmode", this.chk_testMode.Checked.ToString());
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "adminemail", this.txt_adminEmail.Text.Trim());
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "sendreport", this.chk_sendReport.Checked.ToString());
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "templateid", "0");
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "iconnum", this.GetIconNum().ToString());
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "delaybetweenemails", this.txt_delayBetweenSendingEmails.Value.ToString());
				this.AppendXmlAttribute(xmlDocument, ref xmlNode, "promptuser", this.chk_promptUser.Checked.ToString());
				string text = this.txt_priority.Text.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					this.AppendXmlAttribute(xmlDocument, ref xmlNode, "priority", text);
				}
				StringBuilder stringBuilder = new StringBuilder();
				XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
				xmlTextWriter.Formatting = Formatting.Indented;
				xmlDocument.WriteTo(xmlTextWriter);
				xmlTextWriter.Flush();
				return stringBuilder.ToString();
			}
			set
			{
				this.SettingsToScreen(value);
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00004F4C File Offset: 0x00003F4C
		private void SettingsToScreen(string xml)
		{
			BatchEmail batchEmail = new BatchEmail(this.da, this.tripleDES, xml);
			this.txt_emailHistoryTypeCode.Text = batchEmail.EmailHistoryTypeCode;
			this.txt_title.Text = batchEmail.Title;
			this.txt_to.Text = this.GetEmailAttributeDisplayText(batchEmail.To);
			this.txt_from.Text = this.GetEmailAttributeDisplayText(batchEmail.From);
			this.txt_cc.Text = this.GetEmailAttributeDisplayText(batchEmail.Cc);
			this.txt_bcc.Text = this.GetEmailAttributeDisplayText(batchEmail.Bcc);
			this.txt_subject.Text = this.GetEmailAttributeDisplayText(batchEmail.Subject);
			this.txt_attach.Text = this.GetEmailAttributeDisplayText(batchEmail.Attachments);
			this.txt_body.Text = this.GetEmailAttributeDisplayText(batchEmail.Body);
			this.txt_delayBetweenSendingEmails.Value = batchEmail.DelayBetweenEmails;
			if (batchEmail.EmailArgs.ContainsKey("priority"))
			{
				string text = batchEmail.EmailArgs["priority"];
				if (!string.IsNullOrEmpty(text))
				{
					this.txt_priority.Text = text;
				}
			}
			this.chk_enabled.Checked = batchEmail.IsActive;
			this.chk_testMode.Checked = batchEmail.TestMode;
			this.chk_sendReport.Checked = batchEmail.SendReport;
			this.SetIcon(batchEmail.IconNum);
			this.txt_adminEmail.Text = batchEmail.AdminEmail;
			this.chk_promptUser.Checked = batchEmail.PromptUser;
			this.chk_sendAsHtml.Checked = batchEmail.BodyIsHtml;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000510C File Offset: 0x0000410C
		private void SetIcon(int iconNum)
		{
			if (iconNum >= 0)
			{
				using (IconPicker iconPicker = new IconPicker(this.da))
				{
					this.btn_icon.Tag = iconNum;
					this.btn_icon.Image = iconPicker.GetIconImage(iconNum);
				}
			}
			else
			{
				this.btn_icon.Tag = -1;
				this.btn_icon.Image = null;
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000051A0 File Offset: 0x000041A0
		private int GetIconNum()
		{
			int num;
			if (this.btn_icon.Tag == null)
			{
				num = -1;
			}
			else
			{
				num = Convert.ToInt32(this.btn_icon.Tag);
			}
			return num;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000051DC File Offset: 0x000041DC
		private void btn_icon_Click(object sender, EventArgs e)
		{
			IconPicker iconPicker = new IconPicker(this.da);
			DialogResult dialogResult = iconPicker.ShowDialog(this);
			if (dialogResult == DialogResult.OK)
			{
				this.btn_icon.Tag = iconPicker.selectedImageIndex;
				this.btn_icon.Image = iconPicker.GetIconImage(iconPicker.selectedImageIndex);
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000523C File Offset: 0x0000423C
		private void btn_testSettings_Click(object sender, EventArgs e)
		{
			SmtpSettings smtpSettings = ReportFunction.GetSmtpSettings(this.da);
			DialogResult dialogResult = MessageBox.Show(string.Format("Here are the settings: \n{0}\nWould you like to send a test email?", smtpSettings.ToString()), "Test Smtp", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dialogResult == DialogResult.Yes)
			{
				string text = this.txt_adminEmail.Text.Trim();
				if (string.IsNullOrEmpty(text))
				{
					text = InputBox.GetUserInput(this, "Admin email", "The admin email address is missing.  Please enter the admin email address:", (smtpSettings.DefaultFrom == null) ? "" : smtpSettings.DefaultFrom);
					if (string.IsNullOrEmpty(text))
					{
						return;
					}
					this.txt_adminEmail.Text = text;
				}
				if (!string.IsNullOrEmpty(text))
				{
					this.Cursor = Cursors.WaitCursor;
					try
					{
						IEmailManager emailManager = new EmailManager(new OperationContext
						{
							WhoAmI = 0
						});
						TPMailResult tpmailResult = emailManager.SendEmail(text, text, "ClockWork Smtp Test", "This is a test.", null, null, null, null);
						string errorMessage = tpmailResult.ErrorMessage;
						if (string.IsNullOrEmpty(errorMessage))
						{
							MessageBox.Show("It appears the send test email was successful.  Please check your email address to verify.");
						}
						else
						{
							MessageBox.Show("Send email failed: " + errorMessage);
						}
					}
					catch (Exception ex)
					{
						MessageBox.Show("Something went wrong: " + ex.ToString());
					}
					finally
					{
						this.Cursor = Cursors.Default;
					}
				}
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000053CC File Offset: 0x000043CC
		private void tabControl2_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.tabControl2.SelectedIndex == 1)
			{
				this.browser_bodyPreview.Css = "body { font-family: Arial } ";
				string text = this.txt_body.Text.Replace("#<", "<b><i> #&lt;").Replace(">#", "&gt;# </i></b>");
				if (this.chk_sendAsHtml.Checked && text.IndexOf("<br />") < 0 && text.IndexOf("<br>") < 0)
				{
					text = text.Replace(Environment.NewLine, "<br />");
				}
				this.browser_bodyPreview.ShowHtml(text);
			}
		}

		// Token: 0x040000CE RID: 206
		private UnivDataAdapter da;

		// Token: 0x040000CF RID: 207
		private TripleDESEncryptionClass tripleDES;
	}
}
