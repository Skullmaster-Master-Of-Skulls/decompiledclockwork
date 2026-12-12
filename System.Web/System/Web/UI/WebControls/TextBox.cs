using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays a text box control for user input.</summary>
	// Token: 0x020004F6 RID: 1270
	[ControlBuilder(typeof(TextBoxControlBuilder))]
	[ControlValueProperty("Text")]
	[DataBindingHandler("System.Web.UI.Design.TextDataBindingHandler, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultProperty("Text")]
	[ValidationProperty("Text")]
	[DefaultEvent("TextChanged")]
	[Designer("System.Web.UI.Design.WebControls.PreviewControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true, "Text")]
	[SupportsEventValidation]
	public class TextBox : WebControl, IPostBackDataHandler, IEditableTextControl, ITextControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TextBox" /> class.</summary>
		// Token: 0x06003F2E RID: 16174 RVA: 0x000879A4 File Offset: 0x00085BA4
		public TextBox()
			: base(HtmlTextWriterTag.Input)
		{
		}

		/// <summary>Gets or sets a value that indicates the AutoComplete behavior of the <see cref="T:System.Web.UI.WebControls.TextBox" /> control</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.AutoCompleteType" /> enumeration values, indicating the AutoComplete behavior for the <see cref="T:System.Web.UI.WebControls.TextBox" /> control. The default value is <see cref="F:System.Web.UI.WebControls.AutoCompleteType.None" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is not one of the <see cref="T:System.Web.UI.WebControls.AutoCompleteType" /> enumeration values.</exception>
		// Token: 0x1700126F RID: 4719
		// (get) Token: 0x06003F2F RID: 16175 RVA: 0x000CAC40 File Offset: 0x000C8E40
		// (set) Token: 0x06003F30 RID: 16176 RVA: 0x000CAC69 File Offset: 0x000C8E69
		[DefaultValue(AutoCompleteType.None)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("TextBox_AutoCompleteType")]
		public virtual AutoCompleteType AutoCompleteType
		{
			get
			{
				object obj = this.ViewState["AutoCompleteType"];
				if (obj != null)
				{
					return (AutoCompleteType)obj;
				}
				return AutoCompleteType.None;
			}
			set
			{
				if (value < AutoCompleteType.None || value > AutoCompleteType.Enabled)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["AutoCompleteType"] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether an automatic postback to the server occurs when the <see cref="T:System.Web.UI.WebControls.TextBox" /> control loses focus.</summary>
		/// <returns>
		///     <see langword="true" /> if an automatic postback occurs when the <see cref="T:System.Web.UI.WebControls.TextBox" /> control loses focus; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17001270 RID: 4720
		// (get) Token: 0x06003F31 RID: 16177 RVA: 0x000CAC98 File Offset: 0x000C8E98
		// (set) Token: 0x06003F32 RID: 16178 RVA: 0x0008D52D File Offset: 0x0008B72D
		[DefaultValue(false)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("TextBox_AutoPostBack")]
		public virtual bool AutoPostBack
		{
			get
			{
				object obj = this.ViewState["AutoPostBack"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AutoPostBack"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether validation is performed when the <see cref="T:System.Web.UI.WebControls.TextBox" /> control is set to validate when a postback occurs.</summary>
		/// <returns>
		///     <see langword="true" /> if validation is performed when the <see cref="T:System.Web.UI.WebControls.TextBox" /> control is set to validate when a postback occurs; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17001271 RID: 4721
		// (get) Token: 0x06003F33 RID: 16179 RVA: 0x000CACC4 File Offset: 0x000C8EC4
		// (set) Token: 0x06003F34 RID: 16180 RVA: 0x0007DEFD File Offset: 0x0007C0FD
		[DefaultValue(false)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("AutoPostBackControl_CausesValidation")]
		public virtual bool CausesValidation
		{
			get
			{
				object obj = this.ViewState["CausesValidation"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["CausesValidation"] = value;
			}
		}

		/// <summary>Gets or sets the display width of the text box in characters.</summary>
		/// <returns>The display width, in characters, of the text box. The default is 0, which indicates that the property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified width is less than 0. </exception>
		// Token: 0x17001272 RID: 4722
		// (get) Token: 0x06003F35 RID: 16181 RVA: 0x000CACF0 File Offset: 0x000C8EF0
		// (set) Token: 0x06003F36 RID: 16182 RVA: 0x000CAD19 File Offset: 0x000C8F19
		[WebCategory("Appearance")]
		[DefaultValue(0)]
		[WebSysDescription("TextBox_Columns")]
		public virtual int Columns
		{
			get
			{
				object obj = this.ViewState["Columns"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("Columns", SR.GetString("TextBox_InvalidColumns"));
				}
				this.ViewState["Columns"] = value;
			}
		}

		/// <summary>Gets or sets the maximum number of characters allowed in the text box.</summary>
		/// <returns>The maximum number of characters allowed in the text box. The default is 0, which indicates that the property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified width is less than 0. </exception>
		// Token: 0x17001273 RID: 4723
		// (get) Token: 0x06003F37 RID: 16183 RVA: 0x000CAD4C File Offset: 0x000C8F4C
		// (set) Token: 0x06003F38 RID: 16184 RVA: 0x000CAD75 File Offset: 0x000C8F75
		[DefaultValue(0)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("TextBox_MaxLength")]
		public virtual int MaxLength
		{
			get
			{
				object obj = this.ViewState["MaxLength"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["MaxLength"] = value;
			}
		}

		/// <summary>Gets or sets the behavior mode (such as, single-line, multiline, or password) of the <see cref="T:System.Web.UI.WebControls.TextBox" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.TextBoxMode" /> enumeration values. The default value is <see langword="SingleLine" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified mode is not one of the <see cref="T:System.Web.UI.WebControls.TextBoxMode" /> enumeration values. </exception>
		// Token: 0x17001274 RID: 4724
		// (get) Token: 0x06003F39 RID: 16185 RVA: 0x000CAD9C File Offset: 0x000C8F9C
		// (set) Token: 0x06003F3A RID: 16186 RVA: 0x000CADC5 File Offset: 0x000C8FC5
		[DefaultValue(TextBoxMode.SingleLine)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("TextBox_TextMode")]
		public virtual TextBoxMode TextMode
		{
			get
			{
				object obj = this.ViewState["Mode"];
				if (obj != null)
				{
					return (TextBoxMode)obj;
				}
				return TextBoxMode.SingleLine;
			}
			set
			{
				if (value < TextBoxMode.SingleLine || value > TextBoxMode.Week)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["Mode"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the contents of the <see cref="T:System.Web.UI.WebControls.TextBox" /> control can be changed.</summary>
		/// <returns>
		///     <see langword="true" /> if the contents of the <see cref="T:System.Web.UI.WebControls.TextBox" /> control cannot be changed; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17001275 RID: 4725
		// (get) Token: 0x06003F3B RID: 16187 RVA: 0x000CADF4 File Offset: 0x000C8FF4
		// (set) Token: 0x06003F3C RID: 16188 RVA: 0x000CAE1D File Offset: 0x000C901D
		[Bindable(true)]
		[DefaultValue(false)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("TextBox_ReadOnly")]
		public virtual bool ReadOnly
		{
			get
			{
				object obj = this.ViewState["ReadOnly"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["ReadOnly"] = value;
			}
		}

		/// <summary>Gets or sets the number of rows displayed in a multiline text box.</summary>
		/// <returns>The number of rows in a multiline text box. The default is 0, which displays a two-line text box.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is less than 0.</exception>
		// Token: 0x17001276 RID: 4726
		// (get) Token: 0x06003F3D RID: 16189 RVA: 0x000CAE38 File Offset: 0x000C9038
		// (set) Token: 0x06003F3E RID: 16190 RVA: 0x000CAE61 File Offset: 0x000C9061
		[DefaultValue(0)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("TextBox_Rows")]
		public virtual int Rows
		{
			get
			{
				object obj = this.ViewState["Rows"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("Rows", SR.GetString("TextBox_InvalidRows"));
				}
				this.ViewState["Rows"] = value;
			}
		}

		// Token: 0x17001277 RID: 4727
		// (get) Token: 0x06003F3F RID: 16191 RVA: 0x000CAE94 File Offset: 0x000C9094
		private bool SaveTextViewState
		{
			get
			{
				return this.TextMode != TextBoxMode.Password && (base.Events[TextBox.EventTextChanged] != null || !base.IsEnabled || !this.Visible || this.ReadOnly || base.GetType() != typeof(TextBox));
			}
		}

		/// <summary>Gets the HTML tag for the text box control. This property is protected.</summary>
		/// <returns>
		///     <see cref="F:System.Web.UI.HtmlTextWriterTag.Textarea" /> if the text box is multiline; otherwise, <see cref="F:System.Web.UI.HtmlTextWriterTag.Input" />.</returns>
		// Token: 0x17001278 RID: 4728
		// (get) Token: 0x06003F40 RID: 16192 RVA: 0x000CAEF0 File Offset: 0x000C90F0
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				if (this.TextMode == TextBoxMode.MultiLine)
				{
					return HtmlTextWriterTag.Textarea;
				}
				return HtmlTextWriterTag.Input;
			}
		}

		/// <summary>Gets or sets the text content of the <see cref="T:System.Web.UI.WebControls.TextBox" /> control.</summary>
		/// <returns>The text displayed in the <see cref="T:System.Web.UI.WebControls.TextBox" /> control. The default is an empty string ("").</returns>
		// Token: 0x17001279 RID: 4729
		// (get) Token: 0x06003F41 RID: 16193 RVA: 0x000CAF00 File Offset: 0x000C9100
		// (set) Token: 0x06003F42 RID: 16194 RVA: 0x00087B09 File Offset: 0x00085D09
		[Localizable(true)]
		[Bindable(true, BindingDirection.TwoWay)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("TextBox_Text")]
		[PersistenceMode(PersistenceMode.EncodedInnerDefaultProperty)]
		[Editor("System.ComponentModel.Design.MultilineStringEditor,System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public virtual string Text
		{
			get
			{
				string text = (string)this.ViewState["Text"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Text"] = value;
			}
		}

		/// <summary>Gets or sets the group of controls for which the <see cref="T:System.Web.UI.WebControls.TextBox" /> control causes validation when it posts back to the server. </summary>
		/// <returns>The group of controls for which the <see cref="T:System.Web.UI.WebControls.TextBox" /> control causes validation when it posts back to the server. The default value is an empty string ("").</returns>
		// Token: 0x1700127A RID: 4730
		// (get) Token: 0x06003F43 RID: 16195 RVA: 0x000CAF30 File Offset: 0x000C9130
		// (set) Token: 0x06003F44 RID: 16196 RVA: 0x0007E02D File Offset: 0x0007C22D
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("PostBackControl_ValidationGroup")]
		public virtual string ValidationGroup
		{
			get
			{
				string text = (string)this.ViewState["ValidationGroup"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ValidationGroup"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the text content wraps within a multiline text box.</summary>
		/// <returns>
		///     <see langword="true" /> if the text content wraps within a multiline text box; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700127B RID: 4731
		// (get) Token: 0x06003F45 RID: 16197 RVA: 0x000CAF60 File Offset: 0x000C9160
		// (set) Token: 0x06003F46 RID: 16198 RVA: 0x000CAF89 File Offset: 0x000C9189
		[WebCategory("Layout")]
		[DefaultValue(true)]
		[WebSysDescription("TextBox_Wrap")]
		public virtual bool Wrap
		{
			get
			{
				object obj = this.ViewState["Wrap"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["Wrap"] = value;
			}
		}

		// Token: 0x1700127C RID: 4732
		// (get) Token: 0x06003F47 RID: 16199 RVA: 0x000CAFA1 File Offset: 0x000C91A1
		internal virtual bool SupportsVCard
		{
			get
			{
				return this.Context != null && this.Context.Request.Browser["supportsVCard"] == "true";
			}
		}

		/// <summary>Occurs when the content of the text box changes between posts to the server.</summary>
		// Token: 0x140000FD RID: 253
		// (add) Token: 0x06003F48 RID: 16200 RVA: 0x000CAFD1 File Offset: 0x000C91D1
		// (remove) Token: 0x06003F49 RID: 16201 RVA: 0x000CAFE4 File Offset: 0x000C91E4
		[WebCategory("Action")]
		[WebSysDescription("TextBox_OnTextChanged")]
		public event EventHandler TextChanged
		{
			add
			{
				base.Events.AddHandler(TextBox.EventTextChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(TextBox.EventTextChanged, value);
			}
		}

		/// <summary>Adds HTML attributes and styles that need to be rendered to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> instance.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x06003F4A RID: 16202 RVA: 0x000CAFF8 File Offset: 0x000C91F8
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			Page page = this.Page;
			if (page != null)
			{
				page.VerifyRenderingInServerForm(this);
			}
			string uniqueID = this.UniqueID;
			if (uniqueID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Name, uniqueID);
			}
			TextBoxMode textMode = this.TextMode;
			if (textMode == TextBoxMode.MultiLine)
			{
				int num = this.Rows;
				int num2 = this.Columns;
				bool flag = false;
				if (!base.EnableLegacyRendering)
				{
					if (num == 0)
					{
						num = 2;
					}
					if (num2 == 0)
					{
						num2 = 20;
					}
				}
				if (num > 0 || flag)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Rows, num.ToString(NumberFormatInfo.InvariantInfo));
				}
				if (num2 > 0 || flag)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Cols, num2.ToString(NumberFormatInfo.InvariantInfo));
				}
				if (!this.Wrap)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Wrap, "off");
				}
				if (BinaryCompatibility.Current.TargetsAtLeastFramework472 && this.MaxLength > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Maxlength, this.MaxLength.ToString(NumberFormatInfo.InvariantInfo));
				}
			}
			else
			{
				if (textMode != TextBoxMode.SingleLine || string.IsNullOrEmpty(base.Attributes["type"]))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Type, TextBox.GetTypeAttributeValue(textMode));
				}
				AutoCompleteType autoCompleteType = this.AutoCompleteType;
				if (textMode == TextBoxMode.SingleLine && autoCompleteType != AutoCompleteType.None && autoCompleteType != AutoCompleteType.Enabled && autoCompleteType != AutoCompleteType.Disabled && this.SupportsVCard)
				{
					string vcardAttributeValue = TextBox.GetVCardAttributeValue(autoCompleteType);
					writer.AddAttribute(HtmlTextWriterAttribute.VCardName, vcardAttributeValue);
				}
				if (autoCompleteType == AutoCompleteType.Disabled && (this.RenderingCompatibility >= VersionUtil.Framework45 || textMode >= TextBoxMode.Color || (this.SupportsVCard && textMode == TextBoxMode.SingleLine)))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.AutoComplete, "off");
				}
				if (autoCompleteType == AutoCompleteType.Enabled)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.AutoComplete, "on");
				}
				if (textMode != TextBoxMode.Password)
				{
					string text = this.Text;
					if (text.Length > 0)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Value, text);
					}
				}
				int num3 = this.MaxLength;
				if (num3 > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Maxlength, num3.ToString(NumberFormatInfo.InvariantInfo));
				}
				num3 = this.Columns;
				if (num3 > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Size, num3.ToString(NumberFormatInfo.InvariantInfo));
				}
			}
			if (this.ReadOnly)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.ReadOnly, "readonly");
			}
			if (this.AutoPostBack && page != null && page.ClientSupportsJavaScript)
			{
				string text2 = null;
				if (base.HasAttributes)
				{
					text2 = base.Attributes["onchange"];
					if (text2 != null)
					{
						text2 = Util.EnsureEndWithSemiColon(text2);
						base.Attributes.Remove("onchange");
					}
				}
				PostBackOptions postBackOptions = new PostBackOptions(this, string.Empty);
				if (this.CausesValidation)
				{
					postBackOptions.PerformValidation = true;
					postBackOptions.ValidationGroup = this.ValidationGroup;
				}
				if (page.Form != null)
				{
					postBackOptions.AutoPostBack = true;
				}
				text2 = Util.MergeScript(text2, page.ClientScript.GetPostBackEventReference(postBackOptions, true));
				writer.AddAttribute(HtmlTextWriterAttribute.Onchange, text2);
				if (textMode != TextBoxMode.MultiLine)
				{
					string text3 = "if (WebForm_TextBoxKeyHandler(event) == false) return false;";
					if (base.HasAttributes)
					{
						string text4 = base.Attributes["onkeypress"];
						if (text4 != null)
						{
							text3 += text4;
							base.Attributes.Remove("onkeypress");
						}
					}
					writer.AddAttribute("onkeypress", text3);
				}
				if (base.EnableLegacyRendering)
				{
					writer.AddAttribute("language", "javascript", false);
				}
			}
			else if (page != null)
			{
				page.ClientScript.RegisterForEventValidation(this.UniqueID, string.Empty);
			}
			if (this.Enabled && !base.IsEnabled && this.SupportsDisabledAttribute)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
			}
			base.AddAttributesToRender(writer);
		}

		/// <summary>Overridden to allow only literal controls to be added as the <see cref="P:System.Web.UI.WebControls.TextBox.Text" /> property.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> that represents the parsed element.</param>
		/// <exception cref="T:System.Web.HttpException">
		///         <paramref name="obj" /> is not of type <see cref="T:System.Web.UI.LiteralControl" />.</exception>
		// Token: 0x06003F4B RID: 16203 RVA: 0x000CB368 File Offset: 0x000C9568
		protected override void AddParsedSubObject(object obj)
		{
			if (obj is LiteralControl)
			{
				this.Text = ((LiteralControl)obj).Text;
				return;
			}
			throw new HttpException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
			{
				"TextBox",
				obj.GetType().Name.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x06003F4C RID: 16204 RVA: 0x000CB3C4 File Offset: 0x000C95C4
		internal static string GetTypeAttributeValue(TextBoxMode mode)
		{
			switch (mode)
			{
			case TextBoxMode.SingleLine:
				return "text";
			case TextBoxMode.Password:
				return "password";
			case TextBoxMode.Color:
				return "color";
			case TextBoxMode.Date:
				return "date";
			case TextBoxMode.DateTime:
				return "datetime";
			case TextBoxMode.DateTimeLocal:
				return "datetime-local";
			case TextBoxMode.Email:
				return "email";
			case TextBoxMode.Month:
				return "month";
			case TextBoxMode.Number:
				return "number";
			case TextBoxMode.Range:
				return "range";
			case TextBoxMode.Search:
				return "search";
			case TextBoxMode.Phone:
				return "tel";
			case TextBoxMode.Time:
				return "time";
			case TextBoxMode.Url:
				return "url";
			case TextBoxMode.Week:
				return "week";
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06003F4D RID: 16205 RVA: 0x000CB478 File Offset: 0x000C9678
		internal static string GetVCardAttributeValue(AutoCompleteType type)
		{
			if (type <= AutoCompleteType.HomeCountryRegion)
			{
				if (type > AutoCompleteType.Disabled)
				{
					if (type != AutoCompleteType.HomeCountryRegion)
					{
						goto IL_0037;
					}
					return "HomeCountry";
				}
			}
			else
			{
				if (type == AutoCompleteType.BusinessCountryRegion)
				{
					return "BusinessCountry";
				}
				if (type == AutoCompleteType.Search)
				{
					return "search";
				}
				if (type != AutoCompleteType.Enabled)
				{
					goto IL_0037;
				}
			}
			throw new InvalidOperationException();
			IL_0037:
			string text = Enum.Format(typeof(AutoCompleteType), type, "G");
			if (text.StartsWith("Business", StringComparison.Ordinal))
			{
				text = text.Insert(8, ".");
			}
			else if (text.StartsWith("Home", StringComparison.Ordinal))
			{
				text = text.Insert(4, ".");
			}
			return "vCard." + text;
		}

		/// <summary>Registers client script for generating postback events prior to rendering on the client, if <see cref="P:System.Web.UI.WebControls.TextBox.AutoPostBack" /> is <see langword="true" />.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06003F4E RID: 16206 RVA: 0x000CB51C File Offset: 0x000C971C
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			Page page = this.Page;
			if (page != null && base.IsEnabled)
			{
				if (!this.SaveTextViewState)
				{
					page.RegisterEnabledControl(this);
				}
				if (this.AutoPostBack)
				{
					page.RegisterWebFormsScript();
					page.RegisterPostBackScript();
					page.RegisterFocusScript();
				}
			}
		}

		/// <summary>Loads the posted text box content if it is different from the last posting. </summary>
		/// <param name="postDataKey">The index within the posted collection that references the content to load. </param>
		/// <param name="postCollection">The collection posted to the server. </param>
		/// <returns>
		///     <see langword="true" /> if the posted content is different from the last posting; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003F4F RID: 16207 RVA: 0x000CB56B File Offset: 0x000C976B
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>Processes the postback data for the <see cref="T:System.Web.UI.WebControls.TextBox" /> control.</summary>
		/// <param name="postDataKey">The index within the posted collection that references the content to load. </param>
		/// <param name="postCollection">The collection posted to the server. </param>
		/// <returns>
		///     <see langword="true" /> if the posted content is different from the last posting; otherwise, <see langword="false" />. </returns>
		// Token: 0x06003F50 RID: 16208 RVA: 0x000CB578 File Offset: 0x000C9778
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			base.ValidateEvent(postDataKey);
			string text = this.Text;
			string text2 = postCollection[postDataKey];
			if (!this.ReadOnly && !text.Equals(text2, StringComparison.Ordinal))
			{
				this.Text = text2;
				return true;
			}
			return false;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.TextBox.TextChanged" /> event. This allows you to handle the event directly.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains event information. </param>
		// Token: 0x06003F51 RID: 16209 RVA: 0x000CB5B8 File Offset: 0x000C97B8
		protected virtual void OnTextChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[TextBox.EventTextChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Invokes the <see cref="M:System.Web.UI.WebControls.TextBox.OnTextChanged(System.EventArgs)" /> method whenever posted data for the text box has changed. </summary>
		// Token: 0x06003F52 RID: 16210 RVA: 0x000CB5E6 File Offset: 0x000C97E6
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		/// <summary>Invokes the <see cref="M:System.Web.UI.WebControls.TextBox.OnTextChanged(System.EventArgs)" /> method when the posted data for the <see cref="T:System.Web.UI.WebControls.TextBox" /> control has changed.</summary>
		// Token: 0x06003F53 RID: 16211 RVA: 0x000CB5F0 File Offset: 0x000C97F0
		protected virtual void RaisePostDataChangedEvent()
		{
			if (this.AutoPostBack && !this.Page.IsPostBackEventControlRegistered)
			{
				this.Page.AutoPostBackControl = this;
				if (this.CausesValidation)
				{
					this.Page.Validate(this.ValidationGroup);
				}
			}
			this.OnTextChanged(EventArgs.Empty);
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.WebControls.TextBox" /> control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered output.</param>
		// Token: 0x06003F54 RID: 16212 RVA: 0x000CB644 File Offset: 0x000C9844
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.RenderBeginTag(writer);
			if (this.TextMode == TextBoxMode.MultiLine)
			{
				if (this.RenderingCompatibility >= VersionUtil.Framework45)
				{
					writer.Write(Environment.NewLine);
					HttpUtility.HtmlEncode(this.Text, writer);
				}
				else
				{
					HttpUtility.HtmlEncode(Environment.NewLine + this.Text, writer);
				}
			}
			this.RenderEndTag(writer);
		}

		/// <summary>Saves the changes to the text box view state since the time the page was posted back to the server.</summary>
		/// <returns>The <see cref="T:System.Object" /> that contains the changes to the <see cref="T:System.Web.UI.WebControls.TextBox" /> view state. If no view state is associated with the object, this method returns <see langword="null" />.</returns>
		// Token: 0x06003F55 RID: 16213 RVA: 0x000CB6A9 File Offset: 0x000C98A9
		protected override object SaveViewState()
		{
			if (!this.SaveTextViewState)
			{
				this.ViewState.SetItemDirty("Text", false);
			}
			return base.SaveViewState();
		}

		// Token: 0x04002435 RID: 9269
		private static readonly object EventTextChanged = new object();

		// Token: 0x04002436 RID: 9270
		private const string _textBoxKeyHandlerCall = "if (WebForm_TextBoxKeyHandler(event) == false) return false;";

		// Token: 0x04002437 RID: 9271
		private const int DefaultMutliLineRows = 2;

		// Token: 0x04002438 RID: 9272
		private const int DefaultMutliLineColumns = 20;
	}
}
