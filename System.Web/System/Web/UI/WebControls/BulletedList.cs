using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Creates a control that generates a list of items in a bulleted format.</summary>
	// Token: 0x02000381 RID: 897
	[DefaultProperty("BulletStyle")]
	[DefaultEvent("Click")]
	[Designer("System.Web.UI.Design.WebControls.BulletedListDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SupportsEventValidation]
	public class BulletedList : ListControl, IPostBackEventHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.BulletedList" /> class.</summary>
		// Token: 0x060029C1 RID: 10689 RVA: 0x00087271 File Offset: 0x00085471
		public BulletedList()
		{
			this._firstItem = 0;
			this._itemCount = -1;
		}

		/// <summary>Gets or sets the value of the <see cref="P:System.Web.UI.WebControls.ListControl.AutoPostBack" /> property for the base class.</summary>
		/// <returns>
		///     <see langword="false" />.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to assign a value to the <see cref="P:System.Web.UI.WebControls.BulletedList.AutoPostBack" />. </exception>
		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x060029C2 RID: 10690 RVA: 0x00087287 File Offset: 0x00085487
		// (set) Token: 0x060029C3 RID: 10691 RVA: 0x0008728F File Offset: 0x0008548F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool AutoPostBack
		{
			get
			{
				return base.AutoPostBack;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("Property_Set_Not_Supported", new object[]
				{
					"AutoPostBack",
					base.GetType().ToString()
				}));
			}
		}

		/// <summary>Gets or sets the bullet style for the <see cref="T:System.Web.UI.WebControls.BulletedList" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.BulletStyle" /> values. The default is <see cref="F:System.Web.UI.WebControls.BulletStyle.NotSet" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified type is not one of the <see cref="T:System.Web.UI.WebControls.BulletStyle" /> values. </exception>
		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x060029C4 RID: 10692 RVA: 0x000872BC File Offset: 0x000854BC
		// (set) Token: 0x060029C5 RID: 10693 RVA: 0x000872E5 File Offset: 0x000854E5
		[WebCategory("Appearance")]
		[DefaultValue(BulletStyle.NotSet)]
		[WebSysDescription("BulletedList_BulletStyle")]
		public virtual BulletStyle BulletStyle
		{
			get
			{
				object obj = this.ViewState["BulletStyle"];
				if (obj != null)
				{
					return (BulletStyle)obj;
				}
				return BulletStyle.NotSet;
			}
			set
			{
				if (value < BulletStyle.NotSet || value > BulletStyle.CustomImage)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["BulletStyle"] = value;
			}
		}

		/// <summary>Gets or sets the path to an image to display for each bullet in a <see cref="T:System.Web.UI.WebControls.BulletedList" /> control.</summary>
		/// <returns>The path to an image to display as each bullet in a <see cref="T:System.Web.UI.WebControls.BulletedList" />.</returns>
		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x060029C6 RID: 10694 RVA: 0x00087314 File Offset: 0x00085514
		// (set) Token: 0x060029C7 RID: 10695 RVA: 0x00087341 File Offset: 0x00085541
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("BulletedList_BulletImageUrl")]
		public virtual string BulletImageUrl
		{
			get
			{
				object obj = this.ViewState["BulletImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["BulletImageUrl"] = value;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.ControlCollection" /> collection for the control.</summary>
		/// <returns>A control collection for the control.</returns>
		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x060029C8 RID: 10696 RVA: 0x0006080F File Offset: 0x0005EA0F
		public override ControlCollection Controls
		{
			get
			{
				return new EmptyControlCollection(this);
			}
		}

		/// <summary>Gets or sets the display mode of the list content in a <see cref="T:System.Web.UI.WebControls.BulletedList" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.BulletedListDisplayMode" /> values. The default is <see cref="F:System.Web.UI.WebControls.BulletedListDisplayMode.Text" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified type is not one of the <see cref="T:System.Web.UI.WebControls.BulletedListDisplayMode" /> values. </exception>
		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x060029C9 RID: 10697 RVA: 0x00087354 File Offset: 0x00085554
		// (set) Token: 0x060029CA RID: 10698 RVA: 0x0008737D File Offset: 0x0008557D
		[WebCategory("Behavior")]
		[DefaultValue(BulletedListDisplayMode.Text)]
		[WebSysDescription("BulletedList_BulletedListDisplayMode")]
		public virtual BulletedListDisplayMode DisplayMode
		{
			get
			{
				object obj = this.ViewState["DisplayMode"];
				if (obj != null)
				{
					return (BulletedListDisplayMode)obj;
				}
				return BulletedListDisplayMode.Text;
			}
			set
			{
				if (value < BulletedListDisplayMode.Text || value > BulletedListDisplayMode.LinkButton)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["DisplayMode"] = value;
			}
		}

		/// <summary>Gets or sets the value that starts the numbering of list items in an ordered <see cref="T:System.Web.UI.WebControls.BulletedList" /> control.</summary>
		/// <returns>The value that starts the numbering of list items in an ordered <see cref="T:System.Web.UI.WebControls.BulletedList" /> control. The default is 1.</returns>
		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x060029CB RID: 10699 RVA: 0x000873A8 File Offset: 0x000855A8
		// (set) Token: 0x060029CC RID: 10700 RVA: 0x000873D1 File Offset: 0x000855D1
		[WebCategory("Appearance")]
		[DefaultValue(1)]
		[WebSysDescription("BulletedList_FirstBulletNumber")]
		public virtual int FirstBulletNumber
		{
			get
			{
				object obj = this.ViewState["FirstBulletNumber"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 1;
			}
			set
			{
				this.ViewState["FirstBulletNumber"] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the control is rendered if the data source has no data or if the control is not data-bound.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is rendered if the data source has no data or if the control is not data-bound; otherwise <see langword="false" />.</returns>
		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x060029CD RID: 10701 RVA: 0x000873EC File Offset: 0x000855EC
		// (set) Token: 0x060029CE RID: 10702 RVA: 0x00087415 File Offset: 0x00085615
		[DefaultValue(false)]
		[Themeable(true)]
		[WebCategory("Behavior")]
		[WebSysDescription("ListControl_RenderWhenDataEmpty")]
		public virtual bool RenderWhenDataEmpty
		{
			get
			{
				object obj = this.ViewState["RenderWhenDataEmpty"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["RenderWhenDataEmpty"] = value;
			}
		}

		/// <summary>Gets or sets the zero-based index of the currently selected item in a <see cref="T:System.Web.UI.WebControls.BulletedList" /> control.</summary>
		/// <returns>Always returns -1.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to assign a value to the <see cref="P:System.Web.UI.WebControls.BulletedList.SelectedIndex" />. </exception>
		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x060029CF RID: 10703 RVA: 0x0008742D File Offset: 0x0008562D
		// (set) Token: 0x060029D0 RID: 10704 RVA: 0x00087435 File Offset: 0x00085635
		[Bindable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int SelectedIndex
		{
			get
			{
				return base.SelectedIndex;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("BulletedList_SelectionNotSupported"));
			}
		}

		/// <summary>Gets the currently selected item in a <see cref="T:System.Web.UI.WebControls.BulletedList" /> control.</summary>
		/// <returns>
		///     <see langword="null" />.</returns>
		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x060029D1 RID: 10705 RVA: 0x00087446 File Offset: 0x00085646
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ListItem SelectedItem
		{
			get
			{
				return base.SelectedItem;
			}
		}

		/// <summary>Gets or sets the <see cref="P:System.Web.UI.WebControls.ListItem.Value" /> property of the selected <see cref="T:System.Web.UI.WebControls.ListItem" /> object in the <see cref="T:System.Web.UI.WebControls.BulletedList" /> control.</summary>
		/// <returns>The <see cref="P:System.Web.UI.WebControls.ListItem.Value" /> of the selected <see cref="T:System.Web.UI.WebControls.ListItem" /> in the <see cref="T:System.Web.UI.WebControls.BulletedList" />; otherwise, an empty string (""), if no item is selected.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to assign a value to the <see cref="P:System.Web.UI.WebControls.BulletedList.SelectedValue" />. </exception>
		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x060029D2 RID: 10706 RVA: 0x0008744E File Offset: 0x0008564E
		// (set) Token: 0x060029D3 RID: 10707 RVA: 0x00087435 File Offset: 0x00085635
		[Bindable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string SelectedValue
		{
			get
			{
				return base.SelectedValue;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("BulletedList_SelectionNotSupported"));
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value for the specified <see cref="T:System.Web.UI.WebControls.BulletedList" /> control.</summary>
		/// <returns>The HTML text writer tag value.</returns>
		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x060029D4 RID: 10708 RVA: 0x00087456 File Offset: 0x00085656
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return this.TagKeyInternal;
			}
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x060029D5 RID: 10709 RVA: 0x00087460 File Offset: 0x00085660
		internal HtmlTextWriterTag TagKeyInternal
		{
			get
			{
				switch (this.BulletStyle)
				{
				case BulletStyle.NotSet:
					return HtmlTextWriterTag.Ul;
				case BulletStyle.Numbered:
				case BulletStyle.LowerAlpha:
				case BulletStyle.UpperAlpha:
				case BulletStyle.LowerRoman:
				case BulletStyle.UpperRoman:
					return HtmlTextWriterTag.Ol;
				case BulletStyle.Disc:
				case BulletStyle.Circle:
				case BulletStyle.Square:
					return HtmlTextWriterTag.Ul;
				case BulletStyle.CustomImage:
					return HtmlTextWriterTag.Ul;
				default:
					return HtmlTextWriterTag.Ol;
				}
			}
		}

		/// <summary>Gets or sets the target window or frame in which to display the Web page content that is linked to when a hyperlink in a <see cref="T:System.Web.UI.WebControls.BulletedList" /> control is clicked.</summary>
		/// <returns>The target window or frame in which to load the Web page linked to when a hyperlink in a <see cref="T:System.Web.UI.WebControls.BulletedList" /> is clicked. The default is an empty string ("").</returns>
		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x060029D6 RID: 10710 RVA: 0x000874B4 File Offset: 0x000856B4
		// (set) Token: 0x060029D7 RID: 10711 RVA: 0x0008326D File Offset: 0x0008146D
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("BulletedList_Target")]
		[TypeConverter(typeof(TargetConverter))]
		public virtual string Target
		{
			get
			{
				object obj = this.ViewState["Target"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Target"] = value;
			}
		}

		/// <summary>Gets or sets the text for the <see cref="T:System.Web.UI.WebControls.BulletedList" /> control.</summary>
		/// <returns>The <see cref="P:System.Web.UI.WebControls.ListControl.SelectedValue" /> of the <see cref="T:System.Web.UI.WebControls.BulletedList" />, if one of the items in the <see cref="T:System.Web.UI.WebControls.BulletedList" /> is selected; otherwise, an empty string ("").</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to assign a value to the <see cref="P:System.Web.UI.WebControls.BulletedList.Text" />. </exception>
		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x060029D8 RID: 10712 RVA: 0x000874E1 File Offset: 0x000856E1
		// (set) Token: 0x060029D9 RID: 10713 RVA: 0x000874E9 File Offset: 0x000856E9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("BulletedList_TextNotSupported"));
			}
		}

		/// <summary>Occurs when a link button in a <see cref="T:System.Web.UI.WebControls.BulletedList" /> control is clicked.</summary>
		// Token: 0x1400004D RID: 77
		// (add) Token: 0x060029DA RID: 10714 RVA: 0x000874FA File Offset: 0x000856FA
		// (remove) Token: 0x060029DB RID: 10715 RVA: 0x0008750D File Offset: 0x0008570D
		[WebCategory("Action")]
		[WebSysDescription("BulletedList_OnClick")]
		public event BulletedListEventHandler Click
		{
			add
			{
				base.Events.AddHandler(BulletedList.EventClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(BulletedList.EventClick, value);
			}
		}

		/// <summary>Adds the HTML attributes and styles for a <see cref="T:System.Web.UI.WebControls.BulletedList" /> control to render to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.  </param>
		// Token: 0x060029DC RID: 10716 RVA: 0x00087520 File Offset: 0x00085720
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			bool flag = false;
			switch (this.BulletStyle)
			{
			case BulletStyle.Numbered:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "decimal");
				flag = true;
				break;
			case BulletStyle.LowerAlpha:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "lower-alpha");
				flag = true;
				break;
			case BulletStyle.UpperAlpha:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "upper-alpha");
				flag = true;
				break;
			case BulletStyle.LowerRoman:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "lower-roman");
				flag = true;
				break;
			case BulletStyle.UpperRoman:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "upper-roman");
				flag = true;
				break;
			case BulletStyle.Disc:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "disc");
				break;
			case BulletStyle.Circle:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "circle");
				break;
			case BulletStyle.Square:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "square");
				break;
			case BulletStyle.CustomImage:
			{
				string text = base.ResolveClientUrl(this.BulletImageUrl);
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleImage, "url(" + HttpUtility.UrlPathEncode(text) + ")");
				break;
			}
			}
			int firstBulletNumber = this.FirstBulletNumber;
			if (flag && firstBulletNumber != 1)
			{
				writer.AddAttribute("start", firstBulletNumber.ToString(CultureInfo.InvariantCulture));
			}
			base.AddAttributesToRender(writer);
		}

		// Token: 0x060029DD RID: 10717 RVA: 0x00087648 File Offset: 0x00085848
		private string GetPostBackEventReference(string eventArgument)
		{
			if (this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0)
			{
				return "javascript:" + Util.GetClientValidatedPostback(this, this.ValidationGroup, eventArgument);
			}
			return this.Page.ClientScript.GetPostBackClientHyperlink(this, eventArgument, true);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.BulletedList.Click" /> event for the <see cref="T:System.Web.UI.WebControls.BulletedList" /> control.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.BulletedListEventArgs" /> that contains the event data. </param>
		// Token: 0x060029DE RID: 10718 RVA: 0x000876A4 File Offset: 0x000858A4
		protected virtual void OnClick(BulletedListEventArgs e)
		{
			BulletedListEventHandler bulletedListEventHandler = (BulletedListEventHandler)base.Events[BulletedList.EventClick];
			if (bulletedListEventHandler != null)
			{
				bulletedListEventHandler(this, e);
			}
		}

		/// <summary>Renders the bulleted text for each list item in a <see cref="T:System.Web.UI.WebControls.BulletedList" /> control.</summary>
		/// <param name="item">A collection of <see cref="T:System.Web.UI.WebControls.ListItem" /> objects in a <see cref="T:System.Web.UI.WebControls.BulletedList" />. </param>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.UI.WebControls.ListItem" /> to retrieve from the collection. </param>
		/// <param name="writer">The output stream that renders HTML content to the client. </param>
		// Token: 0x060029DF RID: 10719 RVA: 0x000876D4 File Offset: 0x000858D4
		protected virtual void RenderBulletText(ListItem item, int index, HtmlTextWriter writer)
		{
			switch (this.DisplayMode)
			{
			case BulletedListDisplayMode.Text:
				if (!item.Enabled)
				{
					this.RenderDisabledAttributeHelper(writer, false);
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
				}
				HttpUtility.HtmlEncode(item.Text, writer);
				if (!item.Enabled)
				{
					writer.RenderEndTag();
					return;
				}
				break;
			case BulletedListDisplayMode.HyperLink:
				if (this._cachedIsEnabled && item.Enabled)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Href, base.ResolveClientUrl(item.Value));
					string target = this.Target;
					if (!string.IsNullOrEmpty(target))
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Target, this.Target);
					}
				}
				else
				{
					this.RenderDisabledAttributeHelper(writer, item.Enabled);
				}
				this.RenderAccessKey(writer, this.AccessKey);
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				HttpUtility.HtmlEncode(item.Text, writer);
				writer.RenderEndTag();
				return;
			case BulletedListDisplayMode.LinkButton:
				if (this._cachedIsEnabled && item.Enabled)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Href, this.GetPostBackEventReference(index.ToString(CultureInfo.InvariantCulture)));
				}
				else
				{
					this.RenderDisabledAttributeHelper(writer, item.Enabled);
				}
				this.RenderAccessKey(writer, this.AccessKey);
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				HttpUtility.HtmlEncode(item.Text, writer);
				writer.RenderEndTag();
				break;
			default:
				return;
			}
		}

		// Token: 0x060029E0 RID: 10720 RVA: 0x00087807 File Offset: 0x00085A07
		private void RenderDisabledAttributeHelper(HtmlTextWriter writer, bool isItemEnabled)
		{
			if (this.SupportsDisabledAttribute)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
				return;
			}
			if (!isItemEnabled && !string.IsNullOrEmpty(WebControl.DisabledCssClass))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, WebControl.DisabledCssClass);
			}
		}

		// Token: 0x060029E1 RID: 10721 RVA: 0x0008783C File Offset: 0x00085A3C
		internal void RenderAccessKey(HtmlTextWriter writer, string AccessKey)
		{
			if (AccessKey.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, AccessKey);
			}
		}

		/// <summary>Writes the <see cref="T:System.Web.UI.WebControls.BulletedList" /> control content to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object for display on the client.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x060029E2 RID: 10722 RVA: 0x0008785C File Offset: 0x00085A5C
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.Items.Count == 0 && !this.RenderWhenDataEmpty)
			{
				return;
			}
			base.Render(writer);
		}

		/// <summary>Renders the list items of a <see cref="T:System.Web.UI.WebControls.BulletedList" /> control as bullets into the specified <see cref="T:System.Web.UI.HtmlTextWriter" />.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client. </param>
		// Token: 0x060029E3 RID: 10723 RVA: 0x0008787C File Offset: 0x00085A7C
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			this._cachedIsEnabled = base.IsEnabled;
			if (this._itemCount == -1)
			{
				for (int i = 0; i < this.Items.Count; i++)
				{
					this.Items[i].RenderAttributes(writer);
					writer.RenderBeginTag(HtmlTextWriterTag.Li);
					this.RenderBulletText(this.Items[i], i, writer);
					writer.RenderEndTag();
				}
				return;
			}
			for (int j = this._firstItem; j < this._firstItem + this._itemCount; j++)
			{
				this.Items[j].RenderAttributes(writer);
				writer.RenderBeginTag(HtmlTextWriterTag.Li);
				this.RenderBulletText(this.Items[j], j, writer);
				writer.RenderEndTag();
			}
		}

		/// <summary>Raises events for the <see cref="T:System.Web.UI.WebControls.BulletedList" /> control when a form is posted back to the server.</summary>
		/// <param name="eventArgument">The string representation for the index of the list item that raised the event.</param>
		// Token: 0x060029E4 RID: 10724 RVA: 0x0008793A File Offset: 0x00085B3A
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			if (this.CausesValidation)
			{
				this.Page.Validate(this.ValidationGroup);
			}
			this.OnClick(new BulletedListEventArgs(int.Parse(eventArgument, CultureInfo.InvariantCulture)));
		}

		/// <summary>For a description of this method, see <see cref="M:System.Web.UI.IPostBackEventHandler.RaisePostBackEvent(System.String)" />.</summary>
		/// <param name="eventArgument">A string that represents an optional event argument to pass to the event handler. </param>
		// Token: 0x060029E5 RID: 10725 RVA: 0x00087978 File Offset: 0x00085B78
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x04001E7B RID: 7803
		private static readonly object EventClick = new object();

		// Token: 0x04001E7C RID: 7804
		private bool _cachedIsEnabled;

		// Token: 0x04001E7D RID: 7805
		private int _firstItem;

		// Token: 0x04001E7E RID: 7806
		private int _itemCount;
	}
}
