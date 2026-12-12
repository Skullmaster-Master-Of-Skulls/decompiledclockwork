using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.IO;
using System.Net.Configuration;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Allows a control to create e-mail messages from text files or strings. This class cannot be inherited.</summary>
	// Token: 0x02000467 RID: 1127
	[Bindable(false)]
	[TypeConverter(typeof(EmptyStringExpandableObjectConverter))]
	[ParseChildren(true, "")]
	public sealed class MailDefinition : IStateManager
	{
		/// <summary>Gets or sets the name of the file that contains text for the body of the e-mail message.</summary>
		/// <returns>The name of the file that contains the message body text. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x060036C8 RID: 14024 RVA: 0x000B1155 File Offset: 0x000AF355
		// (set) Token: 0x060036C9 RID: 14025 RVA: 0x000B116B File Offset: 0x000AF36B
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("MailDefinition_BodyFileName")]
		[Editor("System.Web.UI.Design.WebControls.MailDefinitionBodyFileNameEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty("*.*")]
		[NotifyParentProperty(true)]
		public string BodyFileName
		{
			get
			{
				if (this._bodyFileName != null)
				{
					return this._bodyFileName;
				}
				return string.Empty;
			}
			set
			{
				this._bodyFileName = value;
			}
		}

		/// <summary>Gets or sets a comma-separated list of e-mail addresses to send a copy (CC) of the message to.</summary>
		/// <returns>A comma-separated list of e-mail addresses to send a copy (CC) of the message to. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x060036CA RID: 14026 RVA: 0x000B1174 File Offset: 0x000AF374
		// (set) Token: 0x060036CB RID: 14027 RVA: 0x000B11A1 File Offset: 0x000AF3A1
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("MailDefinition_CC")]
		[NotifyParentProperty(true)]
		public string CC
		{
			get
			{
				object obj = this.ViewState["CC"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["CC"] = value;
			}
		}

		/// <summary>Gets or sets the e-mail address of the message sender.</summary>
		/// <returns>The e-mail address of the message sender. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x060036CC RID: 14028 RVA: 0x000B11B4 File Offset: 0x000AF3B4
		// (set) Token: 0x060036CD RID: 14029 RVA: 0x000B11E1 File Offset: 0x000AF3E1
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("MailDefinition_From")]
		[NotifyParentProperty(true)]
		public string From
		{
			get
			{
				object obj = this.ViewState["From"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["From"] = value;
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> instances, typically used to embed images in a <see cref="T:System.Web.UI.WebControls.MailDefinition" /> object before sending an e-mail to a user.</summary>
		/// <returns>An <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" /> instances used to embed images in a <see cref="T:System.Web.UI.WebControls.MailDefinition" /> object before sending an e-mail to a user.</returns>
		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x060036CE RID: 14030 RVA: 0x000B11F4 File Offset: 0x000AF3F4
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Behavior")]
		[WebSysDescription("MailDefinition_EmbeddedObjects")]
		public EmbeddedMailObjectsCollection EmbeddedObjects
		{
			get
			{
				if (this._embeddedObjects == null)
				{
					this._embeddedObjects = new EmbeddedMailObjectsCollection();
				}
				return this._embeddedObjects;
			}
		}

		/// <summary>Gets or sets a value indicating whether the body of the e-mail is HTML.</summary>
		/// <returns>
		///     <see langword="true" /> if the body of the e-mail is HTML; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x060036CF RID: 14031 RVA: 0x000B1210 File Offset: 0x000AF410
		// (set) Token: 0x060036D0 RID: 14032 RVA: 0x000B1239 File Offset: 0x000AF439
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("MailDefinition_IsBodyHtml")]
		[NotifyParentProperty(true)]
		public bool IsBodyHtml
		{
			get
			{
				object obj = this.ViewState["IsBodyHtml"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["IsBodyHtml"] = value;
			}
		}

		/// <summary>Gets or sets the priority of the e-mail message.</summary>
		/// <returns>One of the <see cref="T:System.Net.Mail.MailPriority" /> values. The default is <see cref="F:System.Net.Mail.MailPriority.Normal" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is not one of the <see cref="T:System.Net.Mail.MailPriority" /> values.</exception>
		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x060036D1 RID: 14033 RVA: 0x000B1254 File Offset: 0x000AF454
		// (set) Token: 0x060036D2 RID: 14034 RVA: 0x000B127D File Offset: 0x000AF47D
		[WebCategory("Behavior")]
		[DefaultValue(MailPriority.Normal)]
		[WebSysDescription("MailDefinition_Priority")]
		[NotifyParentProperty(true)]
		public MailPriority Priority
		{
			get
			{
				object obj = this.ViewState["Priority"];
				if (obj != null)
				{
					return (MailPriority)obj;
				}
				return MailPriority.Normal;
			}
			set
			{
				if (value < MailPriority.Normal || value > MailPriority.High)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["Priority"] = value;
			}
		}

		/// <summary>Gets or sets the subject line of the e-mail message.</summary>
		/// <returns>The subject line of the e-mail message. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x060036D3 RID: 14035 RVA: 0x000B12A8 File Offset: 0x000AF4A8
		// (set) Token: 0x060036D4 RID: 14036 RVA: 0x000B12D5 File Offset: 0x000AF4D5
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("MailDefinition_Subject")]
		[NotifyParentProperty(true)]
		public string Subject
		{
			get
			{
				object obj = this.ViewState["Subject"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Subject"] = value;
			}
		}

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x060036D5 RID: 14037 RVA: 0x000B12E8 File Offset: 0x000AF4E8
		internal string SubjectInternal
		{
			get
			{
				return (string)this.ViewState["Subject"];
			}
		}

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x060036D6 RID: 14038 RVA: 0x000B12FF File Offset: 0x000AF4FF
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		private StateBag ViewState
		{
			get
			{
				if (this._viewState == null)
				{
					this._viewState = new StateBag(false);
					if (this._isTrackingViewState)
					{
						((IStateManager)this._viewState).TrackViewState();
					}
				}
				return this._viewState;
			}
		}

		/// <summary>Creates an e-mail message from a text file to send by means of SMTP (Simple Mail Transfer Protocol).</summary>
		/// <param name="recipients">A comma-separated list of message recipients.</param>
		/// <param name="replacements">An <see cref="T:System.Collections.IDictionary" /> containing a list of strings and their replacement strings.</param>
		/// <param name="owner">The <see cref="T:System.Web.UI.Control" /> that owns this <see cref="T:System.Web.UI.WebControls.MailDefinition" />.</param>
		/// <returns>The e-mail message from a text file.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="replacements" /> does not contain strings.</exception>
		/// <exception cref="T:System.Web.HttpException">The <see langword="From" /> value in the SMTP section of the configuration file is <see langword="null" /> or the empty string- or -
		///         <paramref name="recipients" /> contains an incorrect e-mail address.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="owner" /> is <see langword="null" />.</exception>
		// Token: 0x060036D7 RID: 14039 RVA: 0x000B1330 File Offset: 0x000AF530
		public MailMessage CreateMailMessage(string recipients, IDictionary replacements, Control owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			string text = string.Empty;
			string bodyFileName = this.BodyFileName;
			if (!string.IsNullOrEmpty(bodyFileName))
			{
				string text2 = bodyFileName;
				if (!UrlPath.IsAbsolutePhysicalPath(text2))
				{
					text2 = UrlPath.Combine(owner.AppRelativeTemplateSourceDirectory, text2);
				}
				TextReader textReader = new StreamReader(owner.OpenFile(text2));
				try
				{
					text = textReader.ReadToEnd();
				}
				finally
				{
					textReader.Close();
				}
			}
			return this.CreateMailMessage(recipients, replacements, text, owner);
		}

		/// <summary>Creates an e-mail message with replacements from a text file to send by means of SMTP (Simple Mail Transfer Protocol).</summary>
		/// <param name="recipients">The comma-separated list of recipients.</param>
		/// <param name="replacements">An <see cref="T:System.Collections.IDictionary" /> containing a list of strings and their replacement strings.</param>
		/// <param name="body">The text of the e-mail message.</param>
		/// <param name="owner">The <see cref="T:System.Web.UI.Control" /> that owns this <see cref="T:System.Web.UI.WebControls.MailDefinition" />.</param>
		/// <returns>The e-mail message with replacements from a text file.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="replacements" /> does not contain strings.</exception>
		/// <exception cref="T:System.Web.HttpException">The <see langword="From" /> value in the SMTP section of the configuration file is <see langword="null" /> or an empty string ("").- or -
		///         <paramref name="recipients" /> contains an incorrect e-mail address.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="owner" /> is <see langword="null" />.</exception>
		// Token: 0x060036D8 RID: 14040 RVA: 0x000B13B0 File Offset: 0x000AF5B0
		public MailMessage CreateMailMessage(string recipients, IDictionary replacements, string body, Control owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			string text = this.From;
			if (string.IsNullOrEmpty(text))
			{
				SmtpSection smtp = RuntimeConfig.GetConfig().Smtp;
				if (smtp == null || smtp.Network == null || string.IsNullOrEmpty(smtp.From))
				{
					throw new HttpException(SR.GetString("MailDefinition_NoFromAddressSpecified"));
				}
				text = smtp.From;
			}
			MailMessage mailMessage = null;
			MailMessage mailMessage2;
			try
			{
				mailMessage = new MailMessage(text, recipients);
				if (!string.IsNullOrEmpty(this.CC))
				{
					mailMessage.CC.Add(this.CC);
				}
				if (!string.IsNullOrEmpty(this.Subject))
				{
					mailMessage.Subject = this.Subject;
				}
				mailMessage.Priority = this.Priority;
				if (replacements != null && !string.IsNullOrEmpty(body))
				{
					foreach (object obj in replacements.Keys)
					{
						string text2 = obj as string;
						string text3 = replacements[obj] as string;
						if (text2 == null || text3 == null)
						{
							throw new ArgumentException(SR.GetString("MailDefinition_InvalidReplacements"));
						}
						text3 = text3.Replace("$", "$$");
						body = Regex.Replace(body, text2, text3, RegexOptions.IgnoreCase);
					}
				}
				if (this.EmbeddedObjects.Count > 0)
				{
					string text4 = (this.IsBodyHtml ? "text/html" : "text/plain");
					AlternateView alternateView = AlternateView.CreateAlternateViewFromString(body, null, text4);
					foreach (object obj2 in this.EmbeddedObjects)
					{
						EmbeddedMailObject embeddedMailObject = (EmbeddedMailObject)obj2;
						string text5 = embeddedMailObject.Path;
						if (string.IsNullOrEmpty(text5))
						{
							throw ExceptionUtil.PropertyNullOrEmpty("EmbeddedMailObject.Path");
						}
						if (!UrlPath.IsAbsolutePhysicalPath(text5))
						{
							VirtualPath virtualPath = VirtualPath.Combine(owner.TemplateControlVirtualDirectory, VirtualPath.Create(text5));
							text5 = virtualPath.AppRelativeVirtualPathString;
						}
						LinkedResource linkedResource = null;
						try
						{
							Stream stream = null;
							try
							{
								stream = owner.OpenFile(text5);
								linkedResource = new LinkedResource(stream);
							}
							catch
							{
								if (stream != null)
								{
									((IDisposable)stream).Dispose();
								}
								throw;
							}
							linkedResource.ContentId = embeddedMailObject.Name;
							linkedResource.ContentType.Name = UrlPath.GetFileName(text5);
							alternateView.LinkedResources.Add(linkedResource);
						}
						catch
						{
							if (linkedResource != null)
							{
								linkedResource.Dispose();
							}
							throw;
						}
					}
					mailMessage.AlternateViews.Add(alternateView);
				}
				else if (!string.IsNullOrEmpty(body))
				{
					mailMessage.Body = body;
				}
				mailMessage.IsBodyHtml = this.IsBodyHtml;
				mailMessage2 = mailMessage;
			}
			catch
			{
				if (mailMessage != null)
				{
					mailMessage.Dispose();
				}
				throw;
			}
			return mailMessage2;
		}

		/// <summary>Gets a value that indicates whether the server control is saving changes to its view state.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is marked to save its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x060036D9 RID: 14041 RVA: 0x000B16D4 File Offset: 0x000AF8D4
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._isTrackingViewState;
			}
		}

		/// <summary>Restores view-state information from a previous page request that was saved by the <see cref="M:System.Web.UI.IStateManager.SaveViewState" /> method.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the control state to be restored.</param>
		// Token: 0x060036DA RID: 14042 RVA: 0x000B16DC File Offset: 0x000AF8DC
		void IStateManager.LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				((IStateManager)this.ViewState).LoadViewState(savedState);
			}
		}

		/// <summary>Saves any server control view-state changes that have occurred since the time the page was posted back to the server.</summary>
		/// <returns>The server control's current view state.</returns>
		// Token: 0x060036DB RID: 14043 RVA: 0x000B16ED File Offset: 0x000AF8ED
		object IStateManager.SaveViewState()
		{
			if (this._viewState != null)
			{
				return ((IStateManager)this._viewState).SaveViewState();
			}
			return null;
		}

		/// <summary>Causes tracking of view-state changes to the server control so they can be stored in the server control's <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		// Token: 0x060036DC RID: 14044 RVA: 0x000B1704 File Offset: 0x000AF904
		void IStateManager.TrackViewState()
		{
			this._isTrackingViewState = true;
			if (this._viewState != null)
			{
				((IStateManager)this._viewState).TrackViewState();
			}
		}

		// Token: 0x04002221 RID: 8737
		private bool _isTrackingViewState;

		// Token: 0x04002222 RID: 8738
		private StateBag _viewState;

		// Token: 0x04002223 RID: 8739
		private EmbeddedMailObjectsCollection _embeddedObjects;

		// Token: 0x04002224 RID: 8740
		private string _bodyFileName;
	}
}
