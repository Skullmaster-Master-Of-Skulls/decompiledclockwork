using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI.WebControls;
using System.Web.Util;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Provides programmatic access to the HTML <see langword="&lt;form&gt;" /> element on the server.</summary>
	// Token: 0x02000361 RID: 865
	public class HtmlForm : HtmlContainerControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> class.</summary>
		// Token: 0x0600280E RID: 10254 RVA: 0x00081644 File Offset: 0x0007F844
		public HtmlForm()
			: base("form")
		{
		}

		/// <summary>Gets or sets the action attribute of the HTML form.</summary>
		/// <returns>The action attribute of the HTML form. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x0600280F RID: 10255 RVA: 0x00081654 File Offset: 0x0007F854
		// (set) Token: 0x06002810 RID: 10256 RVA: 0x0008167C File Offset: 0x0007F87C
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Action
		{
			get
			{
				string text = base.Attributes["action"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["action"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the child control of the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control that causes postback when the ENTER key is pressed.</summary>
		/// <returns>The <see cref="P:System.Web.UI.Control.ID" /> of the button control to display as the default button when the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> is loaded. The default value is an empty string ("").</returns>
		/// <exception cref="T:System.InvalidOperationException">The control referenced as the default button is not of the type <see cref="T:System.Web.UI.WebControls.IButtonControl" />.</exception>
		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06002811 RID: 10257 RVA: 0x00081694 File Offset: 0x0007F894
		// (set) Token: 0x06002812 RID: 10258 RVA: 0x000816AA File Offset: 0x0007F8AA
		[WebCategory("Behavior")]
		[DefaultValue("")]
		public string DefaultButton
		{
			get
			{
				if (this._defaultButton == null)
				{
					return string.Empty;
				}
				return this._defaultButton;
			}
			set
			{
				this._defaultButton = value;
			}
		}

		/// <summary>Gets or sets the control on the form to display as the control with input focus when the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control is loaded.</summary>
		/// <returns>The <see cref="P:System.Web.UI.Control.ClientID" /> of the control on the form to display as the control with input focus when the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> is loaded. The default value is an empty string ("").</returns>
		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06002813 RID: 10259 RVA: 0x000816B3 File Offset: 0x0007F8B3
		// (set) Token: 0x06002814 RID: 10260 RVA: 0x000816C9 File Offset: 0x0007F8C9
		[WebCategory("Behavior")]
		[DefaultValue("")]
		public string DefaultFocus
		{
			get
			{
				if (this._defaultFocus == null)
				{
					return string.Empty;
				}
				return this._defaultFocus;
			}
			set
			{
				this._defaultFocus = value;
			}
		}

		/// <summary>Gets or sets the encoding type a browser uses when posting the form's data to the server.</summary>
		/// <returns>A string that contains the encoding type. The default value is an empty string (""), indicating that the browser's default content type is used.</returns>
		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06002815 RID: 10261 RVA: 0x000816D4 File Offset: 0x0007F8D4
		// (set) Token: 0x06002816 RID: 10262 RVA: 0x000816FC File Offset: 0x0007F8FC
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Enctype
		{
			get
			{
				string text = base.Attributes["enctype"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["enctype"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets a value that indicates how a browser posts form data to the server for processing.</summary>
		/// <returns>A string that indicates how a browser posts form data to the server. The default value is <see langword="POST" />.</returns>
		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06002817 RID: 10263 RVA: 0x00081714 File Offset: 0x0007F914
		// (set) Token: 0x06002818 RID: 10264 RVA: 0x0008173C File Offset: 0x0007F93C
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Method
		{
			get
			{
				string text = base.Attributes["method"];
				if (text == null)
				{
					return "post";
				}
				return text;
			}
			set
			{
				base.Attributes["method"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets the identifier name for the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control.</summary>
		/// <returns>A string that contains the identifier name for the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" />.</returns>
		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06002819 RID: 10265 RVA: 0x0007F01B File Offset: 0x0007D21B
		// (set) Token: 0x0600281A RID: 10266 RVA: 0x00006164 File Offset: 0x00004364
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Name
		{
			get
			{
				return this.UniqueID;
			}
			set
			{
			}
		}

		/// <summary>Gets or sets a Boolean value indicating whether to force controls disabled on the client to submit their values, allowing them to preserve their values after the page posts back to the server. </summary>
		/// <returns>
		///     <see langword="true" /> if controls disabled on the client are forced to submit their values; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x0600281B RID: 10267 RVA: 0x00081754 File Offset: 0x0007F954
		// (set) Token: 0x0600281C RID: 10268 RVA: 0x0008175C File Offset: 0x0007F95C
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		public virtual bool SubmitDisabledControls
		{
			get
			{
				return this._submitDisabledControls;
			}
			set
			{
				this._submitDisabledControls = value;
			}
		}

		/// <summary>Gets or sets the frame or window in which to render the results of information that is posted to the server.</summary>
		/// <returns>The browser window or frame that displays the results of the information posted to the server. The default is an empty string (""), which refreshes the window or frame with focus. </returns>
		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x0600281D RID: 10269 RVA: 0x00081768 File Offset: 0x0007F968
		// (set) Token: 0x0600281E RID: 10270 RVA: 0x0007DFA8 File Offset: 0x0007C1A8
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Target
		{
			get
			{
				string text = base.Attributes["target"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["target"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets the unique programmatic identifier assigned to the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control.</summary>
		/// <returns>The unique programmatic identifier assigned to the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control.</returns>
		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x0600281F RID: 10271 RVA: 0x00081790 File Offset: 0x0007F990
		public override string UniqueID
		{
			get
			{
				if (this.NamingContainer == this.Page)
				{
					return base.UniqueID;
				}
				if (this.EffectiveClientIDMode != ClientIDMode.AutoID)
				{
					return this.ID ?? "aspnetForm";
				}
				return "aspnetForm";
			}
		}

		/// <summary>Gets the control identifier that is generated by ASP.NET for the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control </summary>
		/// <returns>The control identifier generated by ASP.NET for the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control.</returns>
		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06002820 RID: 10272 RVA: 0x000817C5 File Offset: 0x0007F9C5
		public override string ClientID
		{
			get
			{
				if (this.EffectiveClientIDMode != ClientIDMode.AutoID)
				{
					return this.ID;
				}
				return base.ClientID;
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="output">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content.</param>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control is not rendered without a reference to the <see cref="T:System.Web.UI.Page" /> instance.</exception>
		// Token: 0x06002821 RID: 10273 RVA: 0x000817E0 File Offset: 0x0007F9E0
		protected internal override void Render(HtmlTextWriter output)
		{
			Page page = this.Page;
			if (page == null)
			{
				throw new HttpException(SR.GetString("Form_Needs_Page"));
			}
			if (page.SmartNavigation)
			{
				((IAttributeAccessor)this).SetAttribute("__smartNavEnabled", "true");
				StringBuilder stringBuilder = new StringBuilder("<IFRAME id=\"__hifSmartNav\" name=\"__hifSmartNav\" style=\"display:none\" src=\"");
				stringBuilder.Append(HttpEncoderUtility.UrlEncodeSpaces(HttpUtility.HtmlAttributeEncode(this.Page.ClientScript.GetWebResourceUrl(typeof(HtmlForm), "SmartNav.htm"))));
				stringBuilder.Append("\"></IFRAME>");
				output.WriteLine(stringBuilder.ToString());
			}
			base.Render(output);
		}

		// Token: 0x06002822 RID: 10274 RVA: 0x0008187C File Offset: 0x0007FA7C
		private string GetActionAttribute()
		{
			string action = this.Action;
			if (!string.IsNullOrEmpty(action))
			{
				return action;
			}
			VirtualPath clientFilePath = this.Context.Request.ClientFilePath;
			string text;
			if (this.Context.ServerExecuteDepth == 0)
			{
				text = clientFilePath.VirtualPathString;
				int num = text.LastIndexOf('/');
				if (num >= 0)
				{
					text = "./" + text.Substring(num + 1);
				}
			}
			else
			{
				VirtualPath virtualPath = this.Context.Request.CurrentExecutionFilePathObject;
				virtualPath = clientFilePath.MakeRelative(virtualPath);
				text = virtualPath.VirtualPathString;
			}
			bool flag = CookielessHelperClass.UseCookieless(this.Context, false, FormsAuthentication.CookieMode);
			if (flag && this.Context.Request != null && this.Context.Response != null)
			{
				text = this.Context.Response.ApplyAppPathModifier(text);
			}
			if (string.IsNullOrEmpty(text) && this.RenderingCompatibility >= VersionUtil.Framework45)
			{
				text = "./";
			}
			string clientQueryString = this.Page.ClientQueryString;
			if (!string.IsNullOrEmpty(clientQueryString))
			{
				text = text + "?" + clientQueryString;
			}
			return text;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event for the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains event data.</param>
		// Token: 0x06002823 RID: 10275 RVA: 0x0008198F File Offset: 0x0007FB8F
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.SetForm(this);
			this.Page.RegisterViewStateHandler();
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event for the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002824 RID: 10276 RVA: 0x000819AF File Offset: 0x0007FBAF
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page.SmartNavigation)
			{
				this.Page.ClientScript.RegisterClientScriptResource(typeof(HtmlForm), "SmartNav.js");
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control's attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content. </param>
		/// <exception cref="T:System.InvalidOperationException">The control ID set in the <see cref="P:System.Web.UI.HtmlControls.HtmlForm.DefaultButton" /> property is not of the type <see cref="T:System.Web.UI.WebControls.IButtonControl" />.</exception>
		// Token: 0x06002825 RID: 10277 RVA: 0x000819E4 File Offset: 0x0007FBE4
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in base.Attributes.Keys)
			{
				string text = (string)obj;
				if (!writer.IsValidFormAttribute(text))
				{
					arrayList.Add(text);
				}
			}
			foreach (object obj2 in arrayList)
			{
				string text2 = (string)obj2;
				base.Attributes.Remove(text2);
			}
			bool enableLegacyRendering = base.EnableLegacyRendering;
			Page page = this.Page;
			if (writer.IsValidFormAttribute("name"))
			{
				if (page != null && page.RequestInternal != null && this.RenderingCompatibility < VersionUtil.Framework40 && (page.RequestInternal.Browser.W3CDomVersion.Major == 0 || page.XhtmlConformanceMode != XhtmlConformanceMode.Strict))
				{
					writer.WriteAttribute("name", this.Name);
				}
				base.Attributes.Remove("name");
			}
			writer.WriteAttribute("method", this.Method);
			base.Attributes.Remove("method");
			writer.WriteAttribute("action", this.GetActionAttribute(), true);
			base.Attributes.Remove("action");
			if (page != null)
			{
				string clientOnSubmitEvent = page.ClientOnSubmitEvent;
				if (!string.IsNullOrEmpty(clientOnSubmitEvent))
				{
					if (base.Attributes["onsubmit"] != null)
					{
						string text3 = base.Attributes["onsubmit"];
						if (text3.Length > 0)
						{
							if (!StringUtil.StringEndsWith(text3, ';'))
							{
								text3 += ";";
							}
							if (page.ClientSupportsJavaScript || !text3.ToLower(CultureInfo.CurrentCulture).Contains("javascript"))
							{
								page.ClientScript.RegisterOnSubmitStatement(typeof(HtmlForm), "OnSubmitScript", text3);
							}
							base.Attributes.Remove("onsubmit");
						}
					}
					if (page.ClientSupportsJavaScript || !clientOnSubmitEvent.ToLower(CultureInfo.CurrentCulture).Contains("javascript"))
					{
						if (enableLegacyRendering)
						{
							writer.WriteAttribute("language", "javascript", false);
						}
						writer.WriteAttribute("onsubmit", clientOnSubmitEvent);
					}
				}
				if (page.RequestInternal != null && page.RequestInternal.Browser.EcmaScriptVersion.Major > 0 && page.RequestInternal.Browser.W3CDomVersion.Major > 0 && this.DefaultButton.Length > 0)
				{
					Control control = base.FindControlFromPageIfNecessary(this.DefaultButton);
					if (!(control is IButtonControl))
					{
						throw new InvalidOperationException(SR.GetString("HtmlForm_OnlyIButtonControlCanBeDefaultButton", new object[] { this.ID }));
					}
					page.ClientScript.RegisterDefaultButtonScript(control, writer, false);
				}
			}
			base.EnsureID();
			base.RenderAttributes(writer);
		}

		/// <summary>Renders the child controls of the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content.</param>
		/// <exception cref="T:System.Web.HttpException">The Web page has more than one server-side <see langword="&lt;form&gt;" /> tag.</exception>
		// Token: 0x06002826 RID: 10278 RVA: 0x00081CF4 File Offset: 0x0007FEF4
		protected internal override void RenderChildren(HtmlTextWriter writer)
		{
			Page page = this.Page;
			if (page != null)
			{
				page.OnFormRender();
				page.BeginFormRender(writer, this.UniqueID);
			}
			HttpWriter httpWriter = writer.InnerWriter as HttpWriter;
			if (page != null && httpWriter != null && RuntimeConfig.GetConfig(this.Context).Pages.RenderAllHiddenFieldsAtTopOfForm)
			{
				httpWriter.HasBeenClearedRecently = false;
				int responseBufferCountAfterFlush = httpWriter.GetResponseBufferCountAfterFlush();
				base.RenderChildren(writer);
				int responseBufferCountAfterFlush2 = httpWriter.GetResponseBufferCountAfterFlush();
				page.EndFormRenderHiddenFields(writer, this.UniqueID);
				if (!httpWriter.HasBeenClearedRecently)
				{
					int responseBufferCountAfterFlush3 = httpWriter.GetResponseBufferCountAfterFlush();
					httpWriter.MoveResponseBufferRangeForward(responseBufferCountAfterFlush2, responseBufferCountAfterFlush3 - responseBufferCountAfterFlush2, responseBufferCountAfterFlush);
				}
				page.EndFormRenderArrayAndExpandoAttribute(writer, this.UniqueID);
				page.EndFormRenderPostBackAndWebFormsScript(writer, this.UniqueID);
				page.OnFormPostRender(writer);
				return;
			}
			base.RenderChildren(writer);
			if (page != null)
			{
				page.EndFormRender(writer, this.UniqueID);
				page.OnFormPostRender(writer);
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the form control content.</param>
		// Token: 0x06002827 RID: 10279 RVA: 0x00081DCF File Offset: 0x0007FFCF
		public override void RenderControl(HtmlTextWriter writer)
		{
			if (base.DesignMode)
			{
				base.RenderChildren(writer);
				return;
			}
			base.RenderControl(writer);
		}

		/// <summary>Creates a new <see cref="T:System.Web.UI.ControlCollection" /> collection for the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCollection" /> that contains the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control's child server controls.</returns>
		// Token: 0x06002828 RID: 10280 RVA: 0x00081DE8 File Offset: 0x0007FFE8
		protected override ControlCollection CreateControlCollection()
		{
			return new ControlCollection(this, 100, 2);
		}

		// Token: 0x04001DDE RID: 7646
		private string _defaultFocus;

		// Token: 0x04001DDF RID: 7647
		private string _defaultButton;

		// Token: 0x04001DE0 RID: 7648
		private bool _submitDisabledControls;

		// Token: 0x04001DE1 RID: 7649
		private const string _aspnetFormID = "aspnetForm";
	}
}
