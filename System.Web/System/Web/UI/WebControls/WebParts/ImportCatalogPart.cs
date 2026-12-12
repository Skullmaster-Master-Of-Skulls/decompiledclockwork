using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Web.Util;
using System.Xml;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Imports a description file for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control (or other ASP.NET server control used as a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control), so that users can add the control to a Web page with pre-defined settings. This class cannot be inherited.</summary>
	// Token: 0x0200053F RID: 1343
	public sealed class ImportCatalogPart : CatalogPart
	{
		/// <summary>Gets or sets a text message that instructs users to browse to the location of a description file.</summary>
		/// <returns>A string that contains the text of the message. The default value is a culture-specific message supplied by the .NET Framework.</returns>
		// Token: 0x1700142B RID: 5163
		// (get) Token: 0x0600449F RID: 17567 RVA: 0x000E32E4 File Offset: 0x000E14E4
		// (set) Token: 0x060044A0 RID: 17568 RVA: 0x000E3316 File Offset: 0x000E1516
		[WebCategory("Appearance")]
		[WebSysDefaultValue("ImportCatalogPart_Browse")]
		[WebSysDescription("ImportCatalogPart_BrowseHelpText")]
		public string BrowseHelpText
		{
			get
			{
				object obj = this.ViewState["BrowseHelpText"];
				if (obj == null)
				{
					return SR.GetString("ImportCatalogPart_Browse");
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["BrowseHelpText"] = value;
			}
		}

		/// <summary>Gets or sets what button in the user interface (UI) is treated as the default button that receives the focus when form that contains the button is rendered. This property is not intended to be called from page developer code.</summary>
		/// <returns>A string that contains the ID of the <see cref="T:System.Web.UI.WebControls.Button" /> that receives the default focus in a <see cref="T:System.Web.UI.WebControls.Panel" /> control.</returns>
		// Token: 0x1700142C RID: 5164
		// (get) Token: 0x060044A1 RID: 17569 RVA: 0x000D9AE6 File Offset: 0x000D7CE6
		// (set) Token: 0x060044A2 RID: 17570 RVA: 0x000D9AEE File Offset: 0x000D7CEE
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string DefaultButton
		{
			get
			{
				return base.DefaultButton;
			}
			set
			{
				base.DefaultButton = value;
			}
		}

		/// <summary>Gets or sets text displayed after a user imports a description file to represent or describe the imported control within the catalog of imported controls.</summary>
		/// <returns>A string that contains the text of the label. The default value is a culture-specific message supplied by the .NET Framework.</returns>
		// Token: 0x1700142D RID: 5165
		// (get) Token: 0x060044A3 RID: 17571 RVA: 0x000E332C File Offset: 0x000E152C
		// (set) Token: 0x060044A4 RID: 17572 RVA: 0x000E335E File Offset: 0x000E155E
		[WebCategory("Appearance")]
		[WebSysDefaultValue("ImportCatalogPart_ImportedPartLabel")]
		[WebSysDescription("ImportCatalogPart_ImportedPartLabelText")]
		public string ImportedPartLabelText
		{
			get
			{
				object obj = this.ViewState["ImportedPartLabelText"];
				if (obj == null)
				{
					return SR.GetString("ImportCatalogPart_ImportedPartLabel");
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["ImportedPartLabelText"] = value;
			}
		}

		/// <summary>Gets or sets an error message that is displayed if an error occurs during the import process.</summary>
		/// <returns>A string that contains the text of the label. The default value is a culture-specific message supplied by the .NET Framework.</returns>
		// Token: 0x1700142E RID: 5166
		// (get) Token: 0x060044A5 RID: 17573 RVA: 0x000E3374 File Offset: 0x000E1574
		// (set) Token: 0x060044A6 RID: 17574 RVA: 0x000E33A6 File Offset: 0x000E15A6
		[WebCategory("Appearance")]
		[WebSysDefaultValue("ImportCatalogPart_ImportedPartErrorLabel")]
		[WebSysDescription("ImportCatalogPart_PartImportErrorLabelText")]
		public string PartImportErrorLabelText
		{
			get
			{
				object obj = this.ViewState["PartImportErrorLabelText"];
				if (obj == null)
				{
					return SR.GetString("ImportCatalogPart_ImportedPartErrorLabel");
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["PartImportErrorLabelText"] = value;
			}
		}

		/// <summary>Gets or sets the title that appears in the title bar of an <see cref="T:System.Web.UI.WebControls.WebParts.ImportCatalogPart" /> control.</summary>
		/// <returns>A string that is used as the title of the control. The default value is a calculated control name supplied by the Web Parts control set.</returns>
		// Token: 0x1700142F RID: 5167
		// (get) Token: 0x060044A7 RID: 17575 RVA: 0x000E33BC File Offset: 0x000E15BC
		// (set) Token: 0x060044A8 RID: 17576 RVA: 0x000D9B5E File Offset: 0x000D7D5E
		[WebSysDefaultValue("ImportCatalogPart_PartTitle")]
		public override string Title
		{
			get
			{
				string text = (string)this.ViewState["Title"];
				if (text == null)
				{
					return SR.GetString("ImportCatalogPart_PartTitle");
				}
				return text;
			}
			set
			{
				this.ViewState["Title"] = value;
			}
		}

		/// <summary>Gets or sets the text for the <see cref="T:System.Web.UI.WebControls.Button" /> control that initiates the upload of a description file.</summary>
		/// <returns>A string that is used as the text for a <see cref="T:System.Web.UI.WebControls.Button" />. The default value is a culture-specific string supplied by the Web Parts control set.</returns>
		// Token: 0x17001430 RID: 5168
		// (get) Token: 0x060044A9 RID: 17577 RVA: 0x000E33F0 File Offset: 0x000E15F0
		// (set) Token: 0x060044AA RID: 17578 RVA: 0x000E3422 File Offset: 0x000E1622
		[WebCategory("Appearance")]
		[WebSysDefaultValue("ImportCatalogPart_UploadButton")]
		[WebSysDescription("ImportCatalogPart_UploadButtonText")]
		public string UploadButtonText
		{
			get
			{
				object obj = this.ViewState["UploadButtonText"];
				if (obj == null)
				{
					return SR.GetString("ImportCatalogPart_UploadButton");
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["UploadButtonText"] = value;
			}
		}

		/// <summary>Gets or sets the text of the message that tells the user how to upload a description file.</summary>
		/// <returns>A string that is used as instructions for the user to upload a description file. The default value is a culture-specific string supplied by the Web Parts control set.</returns>
		// Token: 0x17001431 RID: 5169
		// (get) Token: 0x060044AB RID: 17579 RVA: 0x000E3438 File Offset: 0x000E1638
		// (set) Token: 0x060044AC RID: 17580 RVA: 0x000E346A File Offset: 0x000E166A
		[WebCategory("Appearance")]
		[WebSysDefaultValue("ImportCatalogPart_Upload")]
		[WebSysDescription("ImportCatalogPart_UploadHelpText")]
		public string UploadHelpText
		{
			get
			{
				object obj = this.ViewState["UploadHelpText"];
				if (obj == null)
				{
					return SR.GetString("ImportCatalogPart_Upload");
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["UploadHelpText"] = value;
			}
		}

		// Token: 0x060044AD RID: 17581 RVA: 0x000E3480 File Offset: 0x000E1680
		protected internal override void CreateChildControls()
		{
			this.Controls.Clear();
			this._upload = new FileUpload();
			this.Controls.Add(this._upload);
			this._uploadButton = new Button();
			this._uploadButton.ID = "Upload";
			this._uploadButton.CommandName = "upload";
			this._uploadButton.Click += this.OnUpload;
			this.Controls.Add(this._uploadButton);
			if (!base.DesignMode && this.Page != null)
			{
				IScriptManager scriptManager = this.Page.ScriptManager;
				if (scriptManager != null)
				{
					scriptManager.RegisterPostBackControl(this._uploadButton);
				}
			}
		}

		/// <summary>Returns a collection of descriptions of the available <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a catalog.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescriptionCollection" /> that contains a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> for each control in a catalog.</returns>
		// Token: 0x060044AE RID: 17582 RVA: 0x000E3532 File Offset: 0x000E1732
		public override WebPartDescriptionCollection GetAvailableWebPartDescriptions()
		{
			if (base.DesignMode)
			{
				return ImportCatalogPart.DesignModeAvailableWebPart;
			}
			this.CreateAvailableWebPartDescriptions();
			return this._availableWebPartDescriptions;
		}

		// Token: 0x060044AF RID: 17583 RVA: 0x000E3550 File Offset: 0x000E1750
		private void CreateAvailableWebPartDescriptions()
		{
			if (this._availableWebPartDescriptions != null)
			{
				return;
			}
			if (base.WebPartManager == null || string.IsNullOrEmpty(this._importedPartDescription))
			{
				this._availableWebPartDescriptions = new WebPartDescriptionCollection();
				return;
			}
			PermissionSet permissionSet = new PermissionSet(PermissionState.None);
			permissionSet.AddPermission(new SecurityPermission(SecurityPermissionFlag.Execution));
			permissionSet.AddPermission(new AspNetHostingPermission(AspNetHostingPermissionLevel.Minimal));
			permissionSet.PermitOnly();
			bool flag = true;
			string text = null;
			string text2 = null;
			string text3 = null;
			try
			{
				try
				{
					using (StringReader stringReader = new StringReader(this._importedPartDescription))
					{
						using (XmlReader xmlReader = XmlUtils.CreateXmlReader(stringReader))
						{
							if (xmlReader != null)
							{
								xmlReader.MoveToContent();
								xmlReader.MoveToContent();
								xmlReader.ReadStartElement("webParts");
								xmlReader.ReadStartElement("webPart");
								xmlReader.ReadStartElement("metaData");
								string text4 = null;
								string text5 = null;
								while (xmlReader.Name != "type")
								{
									xmlReader.Skip();
									if (xmlReader.EOF)
									{
										throw new EndOfStreamException();
									}
								}
								if (xmlReader.Name == "type")
								{
									text4 = xmlReader.GetAttribute("name");
									text5 = xmlReader.GetAttribute("src");
								}
								bool flag2 = base.WebPartManager.Personalization.Scope == PersonalizationScope.Shared;
								if (!string.IsNullOrEmpty(text4))
								{
									PermissionSet permissionSet2 = new PermissionSet(PermissionState.None);
									permissionSet2.AddPermission(new SecurityPermission(SecurityPermissionFlag.Execution));
									permissionSet2.AddPermission(new AspNetHostingPermission(AspNetHostingPermissionLevel.Medium));
									CodeAccessPermission.RevertPermitOnly();
									flag = false;
									permissionSet2.PermitOnly();
									flag = true;
									Type type = WebPartUtil.DeserializeType(text4, true);
									CodeAccessPermission.RevertPermitOnly();
									flag = false;
									permissionSet.PermitOnly();
									flag = true;
									if (!base.WebPartManager.IsAuthorized(type, null, null, flag2))
									{
										this._importErrorMessage = SR.GetString("WebPartManager_ForbiddenType");
										return;
									}
									if (!type.IsSubclassOf(typeof(WebPart)) && !type.IsSubclassOf(typeof(Control)))
									{
										this._importErrorMessage = SR.GetString("WebPartManager_TypeMustDeriveFromControl");
										return;
									}
								}
								else if (!base.WebPartManager.IsAuthorized(typeof(UserControl), text5, null, flag2))
								{
									this._importErrorMessage = SR.GetString("WebPartManager_ForbiddenType");
									return;
								}
								while (!xmlReader.EOF)
								{
									while (!xmlReader.EOF && (xmlReader.NodeType != XmlNodeType.Element || !(xmlReader.Name == "property")))
									{
										xmlReader.Read();
									}
									if (xmlReader.EOF)
									{
										break;
									}
									string attribute = xmlReader.GetAttribute("name");
									if (attribute == "Title")
									{
										text = xmlReader.ReadElementString();
									}
									else if (attribute == "Description")
									{
										text2 = xmlReader.ReadElementString();
									}
									else
									{
										if (!(attribute == "CatalogIconImageUrl"))
										{
											xmlReader.Read();
											continue;
										}
										string text6 = xmlReader.ReadElementString().Trim();
										if (!CrossSiteScriptingValidation.IsDangerousUrl(text6))
										{
											text3 = text6;
										}
									}
									if (text != null && text2 != null && text3 != null)
									{
										break;
									}
									xmlReader.Read();
								}
							}
						}
						if (string.IsNullOrEmpty(text))
						{
							text = SR.GetString("Part_Untitled");
						}
						this._availableWebPartDescriptions = new WebPartDescriptionCollection(new WebPartDescription[]
						{
							new WebPartDescription("ImportedWebPart", text, text2, text3)
						});
					}
				}
				catch (XmlException)
				{
					this._importErrorMessage = SR.GetString("WebPartManager_ImportInvalidFormat");
				}
				catch
				{
					this._importErrorMessage = ((!string.IsNullOrEmpty(this._importErrorMessage)) ? this._importErrorMessage : SR.GetString("WebPart_DefaultImportErrorMessage"));
				}
				finally
				{
					if (flag)
					{
						CodeAccessPermission.RevertPermitOnly();
					}
				}
			}
			catch
			{
				throw;
			}
		}

		/// <summary>Returns a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control based on the values in the description passed into the method.</summary>
		/// <param name="description">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> that contains details about the control. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control whose description matches the values in <paramref name="description" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="description" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="description" /> is not an available <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> value.</exception>
		// Token: 0x060044B0 RID: 17584 RVA: 0x000E3978 File Offset: 0x000E1B78
		public override WebPart GetWebPart(WebPartDescription description)
		{
			if (description == null)
			{
				throw new ArgumentNullException("description");
			}
			WebPartDescriptionCollection availableWebPartDescriptions = this.GetAvailableWebPartDescriptions();
			if (!availableWebPartDescriptions.Contains(description))
			{
				throw new ArgumentException(SR.GetString("CatalogPart_UnknownDescription"), "description");
			}
			if (this._availableWebPart != null)
			{
				return this._availableWebPart;
			}
			using (XmlReader xmlReader = XmlUtils.CreateXmlReader(new StringReader(this._importedPartDescription)))
			{
				if (xmlReader != null && base.WebPartManager != null)
				{
					this._availableWebPart = base.WebPartManager.ImportWebPart(xmlReader, out this._importErrorMessage);
				}
			}
			if (this._availableWebPart == null)
			{
				this._importedPartDescription = null;
				this._availableWebPartDescriptions = null;
			}
			return this._availableWebPart;
		}

		// Token: 0x060044B1 RID: 17585 RVA: 0x000E3A34 File Offset: 0x000E1C34
		protected internal override void LoadControlState(object savedState)
		{
			if (savedState == null)
			{
				base.LoadControlState(null);
				return;
			}
			object[] array = (object[])savedState;
			if (array.Length != 2)
			{
				throw new ArgumentException(SR.GetString("Invalid_ControlState"));
			}
			base.LoadControlState(array[0]);
			if (array[1] != null)
			{
				this._importedPartDescription = (string)array[1];
				this.GetAvailableWebPartDescriptions();
			}
		}

		// Token: 0x060044B2 RID: 17586 RVA: 0x000E3A8C File Offset: 0x000E1C8C
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.RegisterRequiresControlState(this);
		}

		// Token: 0x060044B3 RID: 17587 RVA: 0x000E3AA4 File Offset: 0x000E1CA4
		internal void OnUpload(object sender, EventArgs e)
		{
			string fileName = this._upload.FileName;
			Stream fileContent = this._upload.FileContent;
			if (!string.IsNullOrEmpty(fileName) && fileContent != null)
			{
				using (StreamReader streamReader = new StreamReader(fileContent, true))
				{
					this._importedPartDescription = streamReader.ReadToEnd();
					this._availableWebPart = null;
					this._availableWebPartDescriptions = null;
					this._importErrorMessage = null;
					if (string.IsNullOrEmpty(this._importedPartDescription))
					{
						this._importErrorMessage = SR.GetString("ImportCatalogPart_NoFileName");
						return;
					}
					this.GetAvailableWebPartDescriptions();
					return;
				}
			}
			this._importErrorMessage = SR.GetString("ImportCatalogPart_NoFileName");
		}

		// Token: 0x060044B4 RID: 17588 RVA: 0x000E3B50 File Offset: 0x000E1D50
		protected internal override object SaveControlState()
		{
			object[] array = new object[]
			{
				base.SaveControlState(),
				this._importedPartDescription
			};
			for (int i = 0; i < 2; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		// Token: 0x060044B5 RID: 17589 RVA: 0x0009EE4B File Offset: 0x0009D04B
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			base.Render(writer);
		}

		// Token: 0x060044B6 RID: 17590 RVA: 0x000E3B8C File Offset: 0x000E1D8C
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			this.EnsureChildControls();
			CatalogZoneBase zone = base.Zone;
			if (zone != null && !zone.LabelStyle.IsEmpty)
			{
				zone.LabelStyle.AddAttributesToRender(writer, this);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.For, this._upload.ClientID);
			writer.RenderBeginTag(HtmlTextWriterTag.Label);
			writer.Write(this.BrowseHelpText);
			writer.RenderEndTag();
			writer.WriteBreak();
			if (zone != null && !zone.EditUIStyle.IsEmpty)
			{
				this._upload.ApplyStyle(zone.EditUIStyle);
			}
			this._upload.RenderControl(writer);
			writer.WriteBreak();
			if (zone != null && !zone.LabelStyle.IsEmpty)
			{
				zone.LabelStyle.AddAttributesToRender(writer, this);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.Write(this.UploadHelpText);
			writer.RenderEndTag();
			writer.WriteBreak();
			if (zone != null && !zone.EditUIStyle.IsEmpty)
			{
				this._uploadButton.ApplyStyle(zone.EditUIStyle);
			}
			this._uploadButton.Text = this.UploadButtonText;
			this._uploadButton.RenderControl(writer);
			if (this._importedPartDescription != null || this._importErrorMessage != null || base.DesignMode)
			{
				writer.WriteBreak();
				if (this._importErrorMessage != null)
				{
					if (zone != null && !zone.ErrorStyle.IsEmpty)
					{
						zone.ErrorStyle.AddAttributesToRender(writer, this);
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
					writer.Write(this.PartImportErrorLabelText);
					writer.RenderEndTag();
					writer.RenderBeginTag(HtmlTextWriterTag.Hr);
					writer.RenderEndTag();
					if (zone != null && !zone.ErrorStyle.IsEmpty)
					{
						zone.ErrorStyle.AddAttributesToRender(writer, this);
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
					writer.WriteEncodedText(this._importErrorMessage);
					writer.RenderEndTag();
					return;
				}
				if (zone != null && !zone.LabelStyle.IsEmpty)
				{
					zone.LabelStyle.AddAttributesToRender(writer, this);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.Write(this.ImportedPartLabelText);
				writer.RenderEndTag();
				writer.RenderBeginTag(HtmlTextWriterTag.Hr);
				writer.RenderEndTag();
			}
		}

		// Token: 0x04002637 RID: 9783
		private WebPart _availableWebPart;

		// Token: 0x04002638 RID: 9784
		private string _importedPartDescription;

		// Token: 0x04002639 RID: 9785
		private WebPartDescriptionCollection _availableWebPartDescriptions;

		// Token: 0x0400263A RID: 9786
		private FileUpload _upload;

		// Token: 0x0400263B RID: 9787
		private Button _uploadButton;

		// Token: 0x0400263C RID: 9788
		private string _importErrorMessage;

		// Token: 0x0400263D RID: 9789
		private const int baseIndex = 0;

		// Token: 0x0400263E RID: 9790
		private const int importedPartDescriptionIndex = 1;

		// Token: 0x0400263F RID: 9791
		private const int controlStateArrayLength = 2;

		// Token: 0x04002640 RID: 9792
		private const string TitlePropertyName = "Title";

		// Token: 0x04002641 RID: 9793
		private const string DescriptionPropertyName = "Description";

		// Token: 0x04002642 RID: 9794
		private const string IconPropertyName = "CatalogIconImageUrl";

		// Token: 0x04002643 RID: 9795
		private const string ImportedWebPartID = "ImportedWebPart";

		// Token: 0x04002644 RID: 9796
		private static readonly WebPartDescriptionCollection DesignModeAvailableWebPart = new WebPartDescriptionCollection(new WebPartDescription[]
		{
			new WebPartDescription("webpart1", string.Format(CultureInfo.CurrentCulture, SR.GetString("CatalogPart_SampleWebPartTitle"), new object[] { "1" }), null, null)
		});
	}
}
