using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays a check box that allows the user to select a <see langword="true" /> or <see langword="false" /> condition.</summary>
	// Token: 0x02000390 RID: 912
	[ControlValueProperty("Checked")]
	[DataBindingHandler("System.Web.UI.Design.TextDataBindingHandler, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultEvent("CheckedChanged")]
	[Designer("System.Web.UI.Design.WebControls.CheckBoxDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultProperty("Text")]
	[SupportsEventValidation]
	public class CheckBox : WebControl, IPostBackDataHandler, ICheckBoxControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.CheckBox" /> class.</summary>
		// Token: 0x06002B4B RID: 11083 RVA: 0x000879A4 File Offset: 0x00085BA4
		public CheckBox()
			: base(HtmlTextWriterTag.Input)
		{
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.CheckBox" /> state automatically posts back to the server when clicked.</summary>
		/// <returns>
		///     <see langword="true" /> to automatically post the state of the <see cref="T:System.Web.UI.WebControls.CheckBox" /> control to the server when it is clicked; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x06002B4C RID: 11084 RVA: 0x0008D504 File Offset: 0x0008B704
		// (set) Token: 0x06002B4D RID: 11085 RVA: 0x0008D52D File Offset: 0x0008B72D
		[DefaultValue(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("CheckBox_AutoPostBack")]
		[Themeable(false)]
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

		/// <summary>Gets or sets a value indicating whether validation is performed when the <see cref="T:System.Web.UI.WebControls.CheckBox" /> control is selected.</summary>
		/// <returns>
		///     <see langword="true" /> if validation is performed when the <see cref="T:System.Web.UI.WebControls.CheckBox" /> is clicked; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06002B4E RID: 11086 RVA: 0x0008D548 File Offset: 0x0008B748
		// (set) Token: 0x06002B4F RID: 11087 RVA: 0x0007DEFD File Offset: 0x0007C0FD
		[DefaultValue(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("AutoPostBackControl_CausesValidation")]
		[Themeable(false)]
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

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.CheckBox" /> control is checked.</summary>
		/// <returns>
		///     <see langword="true" /> to indicate a checked state; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06002B50 RID: 11088 RVA: 0x0008D574 File Offset: 0x0008B774
		// (set) Token: 0x06002B51 RID: 11089 RVA: 0x0008D59D File Offset: 0x0008B79D
		[Bindable(true, BindingDirection.TwoWay)]
		[DefaultValue(false)]
		[Themeable(false)]
		[WebSysDescription("CheckBox_Checked")]
		public virtual bool Checked
		{
			get
			{
				object obj = this.ViewState["Checked"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["Checked"] = value;
			}
		}

		/// <summary>Gets a reference to the collection of attributes for the rendered input element of the <see cref="T:System.Web.UI.WebControls.CheckBox" /> control.</summary>
		/// <returns>The collection of attribute names and values that are added to the rendered INPUT element for the <see cref="T:System.Web.UI.WebControls.CheckBox" /> control. The default is an empty <see cref="T:System.Web.UI.AttributeCollection" />.</returns>
		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06002B52 RID: 11090 RVA: 0x0008D5B8 File Offset: 0x0008B7B8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("CheckBox_InputAttributes")]
		public AttributeCollection InputAttributes
		{
			get
			{
				if (this._inputAttributes == null)
				{
					if (this._inputAttributesState == null)
					{
						this._inputAttributesState = new StateBag(true);
						if (base.IsTrackingViewState)
						{
							this._inputAttributesState.TrackViewState();
						}
					}
					this._inputAttributes = new AttributeCollection(this._inputAttributesState);
				}
				return this._inputAttributes;
			}
		}

		/// <summary>Gets a reference to the collection of attributes for the rendered LABEL element of the <see cref="T:System.Web.UI.WebControls.CheckBox" /> control.</summary>
		/// <returns>The collection of attribute names and values that are added to the rendered LABEL element for the <see cref="T:System.Web.UI.WebControls.CheckBox" />. The default is an empty <see cref="T:System.Web.UI.AttributeCollection" />.</returns>
		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x06002B53 RID: 11091 RVA: 0x0008D60C File Offset: 0x0008B80C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("CheckBox_LabelAttributes")]
		public AttributeCollection LabelAttributes
		{
			get
			{
				if (this._labelAttributes == null)
				{
					if (this._labelAttributesState == null)
					{
						this._labelAttributesState = new StateBag(true);
						if (base.IsTrackingViewState)
						{
							this._labelAttributesState.TrackViewState();
						}
					}
					this._labelAttributes = new AttributeCollection(this._labelAttributesState);
				}
				return this._labelAttributes;
			}
		}

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06002B54 RID: 11092 RVA: 0x000097B7 File Offset: 0x000079B7
		internal override bool RequiresLegacyRendering
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002B55 RID: 11093 RVA: 0x0008D660 File Offset: 0x0008B860
		private bool SaveCheckedViewState(bool autoPostBack)
		{
			if (base.Events[CheckBox.EventCheckedChanged] != null || !base.IsEnabled || !this.Visible || (autoPostBack && this.Page != null && !this.Page.ClientSupportsJavaScript))
			{
				return true;
			}
			Type type = base.GetType();
			return !(type == typeof(CheckBox)) && !(type == typeof(RadioButton));
		}

		/// <summary>Gets or sets the text label associated with the <see cref="T:System.Web.UI.WebControls.CheckBox" />.</summary>
		/// <returns>The text label associated with the <see langword="CheckBox" />. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x06002B56 RID: 11094 RVA: 0x0008D6D8 File Offset: 0x0008B8D8
		// (set) Token: 0x06002B57 RID: 11095 RVA: 0x00087B09 File Offset: 0x00085D09
		[Bindable(true)]
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("CheckBox_Text")]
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

		/// <summary>Gets or sets the alignment of the text label associated with the <see cref="T:System.Web.UI.WebControls.CheckBox" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.TextAlign" /> values. The default value is <see langword="Right" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is not one of the <see cref="T:System.Web.UI.WebControls.TextAlign" /> values. </exception>
		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x06002B58 RID: 11096 RVA: 0x0008D708 File Offset: 0x0008B908
		// (set) Token: 0x06002B59 RID: 11097 RVA: 0x0008D731 File Offset: 0x0008B931
		[WebCategory("Appearance")]
		[DefaultValue(TextAlign.Right)]
		[WebSysDescription("WebControl_TextAlign")]
		public virtual TextAlign TextAlign
		{
			get
			{
				object obj = this.ViewState["TextAlign"];
				if (obj != null)
				{
					return (TextAlign)obj;
				}
				return TextAlign.Right;
			}
			set
			{
				if (value < TextAlign.Left || value > TextAlign.Right)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["TextAlign"] = value;
			}
		}

		/// <summary>Gets or sets the group of controls for which the <see cref="T:System.Web.UI.WebControls.CheckBox" /> control causes validation when it posts back to the server. </summary>
		/// <returns>The group of controls for which the <see cref="T:System.Web.UI.WebControls.CheckBox" /> causes validation when it posts back to the server. The default is an empty string ("").</returns>
		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x06002B5A RID: 11098 RVA: 0x0008D75C File Offset: 0x0008B95C
		// (set) Token: 0x06002B5B RID: 11099 RVA: 0x0007E02D File Offset: 0x0007C22D
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Behavior")]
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

		/// <summary>Occurs when the value of the <see cref="P:System.Web.UI.WebControls.CheckBox.Checked" /> property changes between posts to the server.</summary>
		// Token: 0x1400005A RID: 90
		// (add) Token: 0x06002B5C RID: 11100 RVA: 0x0008D789 File Offset: 0x0008B989
		// (remove) Token: 0x06002B5D RID: 11101 RVA: 0x0008D79C File Offset: 0x0008B99C
		[WebCategory("Action")]
		[WebSysDescription("Control_OnServerCheckChanged")]
		public event EventHandler CheckedChanged
		{
			add
			{
				base.Events.AddHandler(CheckBox.EventCheckedChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(CheckBox.EventCheckedChanged, value);
			}
		}

		/// <summary>Adds the HTML attributes and styles of a <see cref="T:System.Web.UI.WebControls.CheckBox" /> control to be rendered to the specified output stream.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x06002B5E RID: 11102 RVA: 0x0008D7AF File Offset: 0x0008B9AF
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddDisplayInlineBlockIfNeeded(writer);
		}

		/// <summary>Loads the previously saved view state of the <see cref="T:System.Web.UI.WebControls.CheckBox" /> control.</summary>
		/// <param name="savedState">An object that contains the saved view state values for the control. </param>
		// Token: 0x06002B5F RID: 11103 RVA: 0x0008D7B8 File Offset: 0x0008B9B8
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				Triplet triplet = (Triplet)savedState;
				base.LoadViewState(triplet.First);
				if (triplet.Second != null)
				{
					if (this._inputAttributesState == null)
					{
						this._inputAttributesState = new StateBag();
						this._inputAttributesState.TrackViewState();
					}
					this._inputAttributesState.LoadViewState(triplet.Second);
				}
				if (triplet.Third != null)
				{
					if (this._labelAttributesState == null)
					{
						this._labelAttributesState = new StateBag();
						this._labelAttributesState.TrackViewState();
					}
					this._labelAttributesState.LoadViewState(BinaryCompatibility.Current.TargetsAtLeastFramework48 ? triplet.Third : triplet.Second);
				}
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.CheckBox.CheckedChanged" /> event of the <see cref="T:System.Web.UI.WebControls.CheckBox" /> control. This allows you to handle the event directly.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06002B60 RID: 11104 RVA: 0x0008D860 File Offset: 0x0008BA60
		protected virtual void OnCheckedChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[CheckBox.EventCheckedChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Registers client script for generating postback prior to rendering on the client if <see cref="P:System.Web.UI.WebControls.CheckBox.AutoPostBack" /> is <see langword="true" />.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06002B61 RID: 11105 RVA: 0x0008D890 File Offset: 0x0008BA90
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			bool autoPostBack = this.AutoPostBack;
			if (this.Page != null && base.IsEnabled)
			{
				this.Page.RegisterRequiresPostBack(this);
				if (autoPostBack)
				{
					this.Page.RegisterPostBackScript();
					this.Page.RegisterFocusScript();
					if (this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0)
					{
						this.Page.RegisterWebFormsScript();
					}
				}
			}
			if (!this.SaveCheckedViewState(autoPostBack))
			{
				this.ViewState.SetItemDirty("Checked", false);
				if (this.Page != null && base.IsEnabled)
				{
					this.Page.RegisterEnabledControl(this);
				}
			}
		}

		/// <summary>Saves the changes to the <see cref="T:System.Web.UI.WebControls.CheckBox" /> view state since the time the page was posted back to the server.</summary>
		/// <returns>The object that contains the changes to the <see cref="T:System.Web.UI.WebControls.CheckBox" /> view state; otherwise, if no view state is associated with the object, <see langword="null" />.</returns>
		// Token: 0x06002B62 RID: 11106 RVA: 0x0008D944 File Offset: 0x0008BB44
		protected override object SaveViewState()
		{
			object obj = base.SaveViewState();
			object obj2 = null;
			object obj3 = null;
			object obj4 = null;
			if (this._inputAttributesState != null)
			{
				obj2 = this._inputAttributesState.SaveViewState();
			}
			if (this._labelAttributesState != null)
			{
				obj3 = this._labelAttributesState.SaveViewState();
			}
			if (obj != null || obj2 != null || obj3 != null)
			{
				obj4 = new Triplet(obj, obj2, obj3);
			}
			return obj4;
		}

		/// <summary>Tracks view-state changes to the <see cref="T:System.Web.UI.WebControls.CheckBox" /> control so that they can be stored in the control's <see cref="T:System.Web.UI.StateBag" /> object. This object is accessible through the <see cref="P:System.Web.UI.Control.ViewState" /> property. </summary>
		// Token: 0x06002B63 RID: 11107 RVA: 0x0008D999 File Offset: 0x0008BB99
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._inputAttributesState != null)
			{
				this._inputAttributesState.TrackViewState();
			}
			if (this._labelAttributesState != null)
			{
				this._labelAttributesState.TrackViewState();
			}
		}

		/// <summary>Displays the <see cref="T:System.Web.UI.WebControls.CheckBox" /> on the client.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream to render on the client. </param>
		// Token: 0x06002B64 RID: 11108 RVA: 0x0008D9C8 File Offset: 0x0008BBC8
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.AddAttributesToRender(writer);
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			bool flag = false;
			if (!base.IsEnabled)
			{
				if (this.RenderingCompatibility < VersionUtil.Framework40)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
					flag = true;
				}
				else if (!this.Enabled && !string.IsNullOrEmpty(WebControl.DisabledCssClass))
				{
					if (string.IsNullOrEmpty(this.CssClass))
					{
						base.ControlStyle.CssClass = WebControl.DisabledCssClass;
					}
					else
					{
						base.ControlStyle.CssClass = WebControl.DisabledCssClass + " " + this.CssClass;
					}
					flag = true;
				}
			}
			if (base.ControlStyleCreated)
			{
				Style controlStyle = base.ControlStyle;
				if (!controlStyle.IsEmpty)
				{
					controlStyle.AddAttributesToRender(writer, this);
					flag = true;
				}
			}
			string toolTip = this.ToolTip;
			if (toolTip.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Title, toolTip);
				flag = true;
			}
			string text = null;
			if (base.HasAttributes)
			{
				AttributeCollection attributes = base.Attributes;
				string text2 = attributes["value"];
				if (text2 != null)
				{
					attributes.Remove("value");
				}
				text = attributes["onclick"];
				if (text != null)
				{
					text = Util.EnsureEndWithSemiColon(text);
					attributes.Remove("onclick");
				}
				if (attributes.Count != 0)
				{
					attributes.AddAttributes(writer);
					flag = true;
				}
				if (text2 != null)
				{
					attributes["value"] = text2;
				}
			}
			if (flag)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
			}
			string text3 = this.Text;
			string clientID = this.ClientID;
			if (text3.Length != 0)
			{
				if (this.TextAlign == TextAlign.Left)
				{
					this.RenderLabel(writer, text3, clientID);
					this.RenderInputTag(writer, clientID, text);
				}
				else
				{
					this.RenderInputTag(writer, clientID, text);
					this.RenderLabel(writer, text3, clientID);
				}
			}
			else
			{
				this.RenderInputTag(writer, clientID, text);
			}
			if (flag)
			{
				writer.RenderEndTag();
			}
		}

		// Token: 0x06002B65 RID: 11109 RVA: 0x0008DB94 File Offset: 0x0008BD94
		private void RenderLabel(HtmlTextWriter writer, string text, string clientID)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.For, clientID);
			if (BinaryCompatibility.Current.TargetsAtLeastFramework48 && this._labelAttributesState != null && this._labelAttributesState.Count != 0)
			{
				this.LabelAttributes.AddAttributes(writer);
			}
			else if (this._labelAttributes != null && this._labelAttributes.Count != 0)
			{
				this._labelAttributes.AddAttributes(writer);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Label);
			writer.Write(text);
			writer.RenderEndTag();
		}

		// Token: 0x06002B66 RID: 11110 RVA: 0x0008DC10 File Offset: 0x0008BE10
		internal virtual void RenderInputTag(HtmlTextWriter writer, string clientID, string onClick)
		{
			if (clientID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, clientID);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "checkbox");
			if (this.UniqueID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Name, this.UniqueID);
			}
			if (this._valueAttribute != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Value, this._valueAttribute);
			}
			if (this.Checked)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Checked, "checked");
			}
			if (!base.IsEnabled && this.SupportsDisabledAttribute)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
			}
			if (this.AutoPostBack && this.Page != null && this.Page.ClientSupportsJavaScript)
			{
				PostBackOptions postBackOptions = new PostBackOptions(this, string.Empty);
				if (this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0)
				{
					postBackOptions.PerformValidation = true;
					postBackOptions.ValidationGroup = this.ValidationGroup;
				}
				if (this.Page.Form != null)
				{
					postBackOptions.AutoPostBack = true;
				}
				onClick = Util.MergeScript(onClick, this.Page.ClientScript.GetPostBackEventReference(postBackOptions, true));
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, onClick);
				if (base.EnableLegacyRendering)
				{
					writer.AddAttribute("language", "javascript", false);
				}
			}
			else
			{
				if (this.Page != null)
				{
					this.Page.ClientScript.RegisterForEventValidation(this.UniqueID);
				}
				if (onClick != null)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Onclick, onClick);
				}
			}
			string accessKey = this.AccessKey;
			if (accessKey.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, accessKey);
			}
			int tabIndex = (int)this.TabIndex;
			if (tabIndex != 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, tabIndex.ToString(NumberFormatInfo.InvariantInfo));
			}
			if (BinaryCompatibility.Current.TargetsAtLeastFramework48 && this._inputAttributesState != null && this._inputAttributesState.Count != 0)
			{
				this.InputAttributes.AddAttributes(writer);
			}
			else if (this._inputAttributes != null && this._inputAttributes.Count != 0)
			{
				this._inputAttributes.AddAttributes(writer);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
		}

		/// <summary>Processes posted data for the <see cref="T:System.Web.UI.WebControls.CheckBox" /> control.</summary>
		/// <param name="postDataKey">The key value used to index an entry in the collection. </param>
		/// <param name="postCollection">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> that contains post information. </param>
		/// <returns>
		///     <see langword="true" /> if the state of the <see cref="T:System.Web.UI.WebControls.CheckBox" /> has changed; otherwise <see langword="false" />.</returns>
		// Token: 0x06002B67 RID: 11111 RVA: 0x0008DE0A File Offset: 0x0008C00A
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>Processes the postback data for the <see cref="T:System.Web.UI.WebControls.CheckBox" /> control.</summary>
		/// <param name="postDataKey">The index within the posted collection that references the content to load. </param>
		/// <param name="postCollection">The collection posted to the server.</param>
		/// <returns>
		///     <see langword="true" /> if the posted content is different from the last posting; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002B68 RID: 11112 RVA: 0x0008DE14 File Offset: 0x0008C014
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[postDataKey];
			bool flag = !string.IsNullOrEmpty(text);
			if (flag)
			{
				base.ValidateEvent(postDataKey);
			}
			bool flag2 = flag != this.Checked;
			this.Checked = flag;
			return flag2;
		}

		/// <summary>Raises when posted data for a control has changed.</summary>
		// Token: 0x06002B69 RID: 11113 RVA: 0x0008DE54 File Offset: 0x0008C054
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		/// <summary>Invokes the <see cref="M:System.Web.UI.WebControls.CheckBox.OnCheckedChanged(System.EventArgs)" /> method when the posted data for the <see cref="T:System.Web.UI.WebControls.CheckBox" /> control has changed.</summary>
		// Token: 0x06002B6A RID: 11114 RVA: 0x0008DE5C File Offset: 0x0008C05C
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
			this.OnCheckedChanged(EventArgs.Empty);
		}

		// Token: 0x04001F0D RID: 7949
		internal AttributeCollection _inputAttributes;

		// Token: 0x04001F0E RID: 7950
		private StateBag _inputAttributesState;

		// Token: 0x04001F0F RID: 7951
		private AttributeCollection _labelAttributes;

		// Token: 0x04001F10 RID: 7952
		private StateBag _labelAttributesState;

		// Token: 0x04001F11 RID: 7953
		private string _valueAttribute;

		// Token: 0x04001F12 RID: 7954
		private static readonly object EventCheckedChanged = new object();
	}
}
