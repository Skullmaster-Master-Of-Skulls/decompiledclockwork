using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a list control that encapsulates a group of radio button controls.</summary>
	// Token: 0x020004A8 RID: 1192
	[ValidationProperty("SelectedItem")]
	[SupportsEventValidation]
	public class RadioButtonList : ListControl, IRepeatInfoUser, INamingContainer, IPostBackDataHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> class.</summary>
		// Token: 0x06003BA5 RID: 15269 RVA: 0x000C1C1C File Offset: 0x000BFE1C
		public RadioButtonList()
		{
			this._offset = 0;
		}

		/// <summary>Gets or sets the distance (in pixels) between the border and the contents of the table cell.</summary>
		/// <returns>The distance (in pixels) between the border and the contents of the table cell. The default is -1, which indicates that this property is not set.</returns>
		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x06003BA6 RID: 15270 RVA: 0x00085330 File Offset: 0x00083530
		// (set) Token: 0x06003BA7 RID: 15271 RVA: 0x0008534C File Offset: 0x0008354C
		[WebCategory("Layout")]
		[DefaultValue(-1)]
		[WebSysDescription("RadioButtonList_CellPadding")]
		public virtual int CellPadding
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return -1;
				}
				return ((TableStyle)base.ControlStyle).CellPadding;
			}
			set
			{
				((TableStyle)base.ControlStyle).CellPadding = value;
			}
		}

		/// <summary>Gets or sets the distance (in pixels) between adjacent table cells.</summary>
		/// <returns>The distance (in pixels) between adjacent table cells. The default is -1, which indicates that this property is not set.</returns>
		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x06003BA8 RID: 15272 RVA: 0x0008E370 File Offset: 0x0008C570
		// (set) Token: 0x06003BA9 RID: 15273 RVA: 0x0008537B File Offset: 0x0008357B
		[WebCategory("Layout")]
		[DefaultValue(-1)]
		[WebSysDescription("RadioButtonList_CellSpacing")]
		public virtual int CellSpacing
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return -1;
				}
				return ((TableStyle)base.ControlStyle).CellSpacing;
			}
			set
			{
				((TableStyle)base.ControlStyle).CellSpacing = value;
			}
		}

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x06003BAA RID: 15274 RVA: 0x000C1C2C File Offset: 0x000BFE2C
		private RadioButton ControlToRepeat
		{
			get
			{
				if (this._controlToRepeat != null)
				{
					return this._controlToRepeat;
				}
				this._controlToRepeat = new RadioButton();
				this._controlToRepeat.EnableViewState = false;
				this.Controls.Add(this._controlToRepeat);
				this._controlToRepeat.AutoPostBack = this.AutoPostBack;
				this._controlToRepeat.CausesValidation = this.CausesValidation;
				this._controlToRepeat.ValidationGroup = this.ValidationGroup;
				return this._controlToRepeat;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the control is rendered if the data source has no data or if the control is not data-bound.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is rendered if the data source has no data or if the control is not data-bound; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x06003BAB RID: 15275 RVA: 0x000C1CAC File Offset: 0x000BFEAC
		// (set) Token: 0x06003BAC RID: 15276 RVA: 0x00087415 File Offset: 0x00085615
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

		/// <summary>Gets or sets the number of columns to display in the <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> control.</summary>
		/// <returns>The number of columns to display in the <see cref="T:System.Web.UI.WebControls.RadioButtonList" />. The default is 0, which indicates that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The number of columns is set to a negative value. </exception>
		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x06003BAD RID: 15277 RVA: 0x000C1CD8 File Offset: 0x000BFED8
		// (set) Token: 0x06003BAE RID: 15278 RVA: 0x0008E3E1 File Offset: 0x0008C5E1
		[WebCategory("Layout")]
		[DefaultValue(0)]
		[WebSysDescription("RadioButtonList_RepeatColumns")]
		public virtual int RepeatColumns
		{
			get
			{
				object obj = this.ViewState["RepeatColumns"];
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
				this.ViewState["RepeatColumns"] = value;
			}
		}

		/// <summary>Gets or sets the direction in which the radio buttons within the group are displayed.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.RepeatDirection" /> values. The default is <see langword="Vertical" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The display direction of the list is not one of the <see cref="T:System.Web.UI.WebControls.RepeatDirection" /> values. </exception>
		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x06003BAF RID: 15279 RVA: 0x000C1D04 File Offset: 0x000BFF04
		// (set) Token: 0x06003BB0 RID: 15280 RVA: 0x0008E431 File Offset: 0x0008C631
		[WebCategory("Layout")]
		[DefaultValue(RepeatDirection.Vertical)]
		[WebSysDescription("Item_RepeatDirection")]
		public virtual RepeatDirection RepeatDirection
		{
			get
			{
				object obj = this.ViewState["RepeatDirection"];
				if (obj != null)
				{
					return (RepeatDirection)obj;
				}
				return RepeatDirection.Vertical;
			}
			set
			{
				if (value < RepeatDirection.Horizontal || value > RepeatDirection.Vertical)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["RepeatDirection"] = value;
			}
		}

		/// <summary>Gets or sets a value that specifies whether the list will be rendered by using a <see langword="table" /> element, a <see langword="ul" /> element, an <see langword="ol" /> element, or a <see langword="span" /> element.</summary>
		/// <returns>A value that specifies whether the list will be rendered by using a <see langword="table" /> element, a <see langword="ul" /> element, an <see langword="ol" /> element, or a <see langword="span" /> element. The default is <see cref="F:System.Web.UI.WebControls.RepeatLayout.Table" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The radio button layout is not one of the <see cref="T:System.Web.UI.WebControls.RepeatLayout" /> values. </exception>
		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x06003BB1 RID: 15281 RVA: 0x000C1D30 File Offset: 0x000BFF30
		// (set) Token: 0x06003BB2 RID: 15282 RVA: 0x0008E485 File Offset: 0x0008C685
		[WebCategory("Layout")]
		[DefaultValue(RepeatLayout.Table)]
		[WebSysDescription("WebControl_RepeatLayout")]
		public virtual RepeatLayout RepeatLayout
		{
			get
			{
				object obj = this.ViewState["RepeatLayout"];
				if (obj != null)
				{
					return (RepeatLayout)obj;
				}
				return RepeatLayout.Table;
			}
			set
			{
				EnumerationRangeValidationUtil.ValidateRepeatLayout(value);
				this.ViewState["RepeatLayout"] = value;
			}
		}

		/// <summary>Gets or sets the text alignment for the radio buttons within the group.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.TextAlign" /> values. The default is <see langword="Right" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The label text alignment associated with the radio buttons is not one of the <see cref="T:System.Web.UI.WebControls.TextAlign" /> values. </exception>
		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x06003BB3 RID: 15283 RVA: 0x000C1D5C File Offset: 0x000BFF5C
		// (set) Token: 0x06003BB4 RID: 15284 RVA: 0x0008D731 File Offset: 0x0008B931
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

		/// <summary>Creates a style object that is used internally by the <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> control to implement all style-related properties.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains the style properties of the control.</returns>
		// Token: 0x06003BB5 RID: 15285 RVA: 0x0008E4CD File Offset: 0x0008C6CD
		protected override Style CreateControlStyle()
		{
			return new TableStyle(this.ViewState);
		}

		/// <summary>Searches the current naming container for a server control with the specified ID and path offset. The <see cref="M:System.Web.UI.WebControls.RadioButtonList.FindControl(System.String,System.Int32)" /> method always returns the <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> object.</summary>
		/// <param name="id">The identifier for the control to find.</param>
		/// <param name="pathOffset">The number of controls up the page control hierarchy needed to reach a naming container. </param>
		/// <returns>The current <see cref="T:System.Web.UI.WebControls.RadioButtonList" />.</returns>
		// Token: 0x06003BB6 RID: 15286 RVA: 0x00004335 File Offset: 0x00002535
		protected override Control FindControl(string id, int pathOffset)
		{
			return this;
		}

		/// <summary>Processes posted data for the <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> control.</summary>
		/// <param name="postDataKey">The key identifier for the control, used to index the <paramref name="postCollection" />. </param>
		/// <param name="postCollection">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> that contains value information indexed by control identifiers.</param>
		/// <returns>
		///     <see langword="true" /> if the server control's state changed as a result of the postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003BB7 RID: 15287 RVA: 0x000C1D85 File Offset: 0x000BFF85
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>Processes the posted data for the <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> control.</summary>
		/// <param name="postDataKey">The key identifier for the control, used to index the <paramref name="postCollection" />.</param>
		/// <param name="postCollection">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> that contains value information indexed by control identifiers. </param>
		/// <returns>
		///     <see langword="true" /> if the state of the <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> is different from the last posting; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003BB8 RID: 15288 RVA: 0x000C1D90 File Offset: 0x000BFF90
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[postDataKey];
			int selectedIndex = this.SelectedIndex;
			base.EnsureDataBoundInLoadPostData();
			int count = this.Items.Count;
			int i = 0;
			while (i < count)
			{
				if (text == this.Items[i].Value && this.Items[i].Enabled)
				{
					base.ValidateEvent(postDataKey, text);
					if (i != selectedIndex)
					{
						base.SetPostDataSelection(i);
						return true;
					}
					return false;
				}
				else
				{
					i++;
				}
			}
			return false;
		}

		/// <summary>Raised when posted data for a control has changed.</summary>
		// Token: 0x06003BB9 RID: 15289 RVA: 0x000C1E0E File Offset: 0x000C000E
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		/// <summary>Notifies the ASP.NET application that the state of the <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> control has changed.</summary>
		// Token: 0x06003BBA RID: 15290 RVA: 0x000C1E18 File Offset: 0x000C0018
		protected virtual void RaisePostDataChangedEvent()
		{
			if (this.AutoPostBack && this.Page != null && !this.Page.IsPostBackEventControlRegistered)
			{
				this.Page.AutoPostBackControl = this;
				if (this.CausesValidation)
				{
					this.Page.Validate(this.ValidationGroup);
				}
			}
			this.OnSelectedIndexChanged(EventArgs.Empty);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event.</summary>
		/// <param name="e">The event data.</param>
		// Token: 0x06003BBB RID: 15291 RVA: 0x0008E4DA File Offset: 0x0008C6DA
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!base.DesignMode && !string.IsNullOrEmpty(this.ItemType))
			{
				DataBoundControlHelper.EnableDynamicData(this, this.ItemType);
			}
		}

		/// <summary>Displays the <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> control on the client.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream for rendering on the client. </param>
		// Token: 0x06003BBC RID: 15292 RVA: 0x000C1E74 File Offset: 0x000C0074
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.RepeatLayout == RepeatLayout.Table && this.RenderWhenDataEmpty)
			{
				throw new InvalidOperationException(SR.GetString("ListControl_RenderWhenDataEmptyNotSupportedWithTableLayout", new object[] { this.ID }));
			}
			if (this.Items.Count == 0 && !base.EnableLegacyRendering && !this.RenderWhenDataEmpty)
			{
				return;
			}
			RepeatInfo repeatInfo = new RepeatInfo();
			Style style = (base.ControlStyleCreated ? base.ControlStyle : null);
			short tabIndex = this.TabIndex;
			bool flag = false;
			this.ControlToRepeat.TabIndex = tabIndex;
			if (tabIndex != 0)
			{
				if (!this.ViewState.IsItemDirty("TabIndex"))
				{
					flag = true;
				}
				this.TabIndex = 0;
			}
			repeatInfo.RepeatColumns = this.RepeatColumns;
			repeatInfo.RepeatDirection = this.RepeatDirection;
			if (!base.DesignMode && !this.Context.Request.Browser.Tables)
			{
				repeatInfo.RepeatLayout = RepeatLayout.Flow;
			}
			else
			{
				repeatInfo.RepeatLayout = this.RepeatLayout;
			}
			if (repeatInfo.RepeatLayout == RepeatLayout.Flow)
			{
				repeatInfo.EnableLegacyRendering = base.EnableLegacyRendering;
			}
			repeatInfo.RenderRepeater(writer, this, style, this);
			if (this.Page != null)
			{
				this.Page.ClientScript.RegisterForEventValidation(this.UniqueID);
			}
			if (tabIndex != 0)
			{
				this.TabIndex = tabIndex;
			}
			if (flag)
			{
				this.ViewState.SetItemDirty("TabIndex", false);
			}
		}

		/// <summary>Gets a value that indicates whether the list control contains a footer section.</summary>
		/// <returns>
		///     <see langword="true" /> if the list control contains a footer section; otherwise, <see langword="false" />. </returns>
		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x06003BBD RID: 15293 RVA: 0x000C1FC0 File Offset: 0x000C01C0
		bool IRepeatInfoUser.HasFooter
		{
			get
			{
				return this.HasFooter;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> control contains a footer section.</summary>
		/// <returns>
		///     <see langword="false" />, indicating that the <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> does not contain a footer section.</returns>
		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x06003BBE RID: 15294 RVA: 0x00007722 File Offset: 0x00005922
		protected virtual bool HasFooter
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value that indicates whether the list control contains a heading section.</summary>
		/// <returns>
		///     <see langword="true" /> if the list control contains a header section; otherwise, <see langword="false" />. </returns>
		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x06003BBF RID: 15295 RVA: 0x000C1FC8 File Offset: 0x000C01C8
		bool IRepeatInfoUser.HasHeader
		{
			get
			{
				return this.HasHeader;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> control contains a heading section.</summary>
		/// <returns>
		///     <see langword="false" />, indicating that a <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> control does not contain a heading section.</returns>
		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x06003BC0 RID: 15296 RVA: 0x00007722 File Offset: 0x00005922
		protected virtual bool HasHeader
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value that indicates whether the list control contains a separator between items in the list.</summary>
		/// <returns>
		///     <see langword="true" /> if the list control contains has separators; otherwise, <see langword="false" />. </returns>
		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x06003BC1 RID: 15297 RVA: 0x000C1FD0 File Offset: 0x000C01D0
		bool IRepeatInfoUser.HasSeparators
		{
			get
			{
				return this.HasSeparators;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> control contains separators between items in the list.</summary>
		/// <returns>
		///     <see langword="false" />, indicating that a <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> control does not contain separators.</returns>
		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x06003BC2 RID: 15298 RVA: 0x00007722 File Offset: 0x00005922
		protected virtual bool HasSeparators
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the number of items in the list control.</summary>
		/// <returns>The number of items in the control.</returns>
		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x06003BC3 RID: 15299 RVA: 0x000C1FD8 File Offset: 0x000C01D8
		int IRepeatInfoUser.RepeatedItemCount
		{
			get
			{
				return this.RepeatedItemCount;
			}
		}

		/// <summary>Gets the number of list items in the <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> control.</summary>
		/// <returns>The number of items in the list control.</returns>
		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x06003BC4 RID: 15300 RVA: 0x0008E81E File Offset: 0x0008CA1E
		protected virtual int RepeatedItemCount
		{
			get
			{
				if (this.Items == null)
				{
					return 0;
				}
				return this.Items.Count;
			}
		}

		/// <summary>Retrieves the style of the specified item type at the specified index in the list control.</summary>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> enumeration values. </param>
		/// <param name="repeatIndex">An ordinal index that specifies the location of the item in the list. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that represents the style of the specified item type at the specified index in the list control.</returns>
		// Token: 0x06003BC5 RID: 15301 RVA: 0x000C1FE0 File Offset: 0x000C01E0
		Style IRepeatInfoUser.GetItemStyle(ListItemType itemType, int repeatIndex)
		{
			return this.GetItemStyle(itemType, repeatIndex);
		}

		/// <summary>Retrieves the style of the specified item type at the specified index in the list control.</summary>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> enumeration values. </param>
		/// <param name="repeatIndex">An ordinal index that specifies the location of the item in the list control. </param>
		/// <returns>
		///     <see langword="null" />, indicating that style attributes are not set on individual list items in a <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> control.</returns>
		// Token: 0x06003BC6 RID: 15302 RVA: 0x0000298D File Offset: 0x00000B8D
		protected virtual Style GetItemStyle(ListItemType itemType, int repeatIndex)
		{
			return null;
		}

		/// <summary>Renders an item in the list with the specified information.</summary>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> enumeration values. </param>
		/// <param name="repeatIndex">An ordinal index that specifies the location of the item in the list. </param>
		/// <param name="repeatInfo">A <see cref="T:System.Web.UI.WebControls.RepeatInfo" /> that represents the information used to render the item in the list. </param>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client. </param>
		// Token: 0x06003BC7 RID: 15303 RVA: 0x000C1FEA File Offset: 0x000C01EA
		void IRepeatInfoUser.RenderItem(ListItemType itemType, int repeatIndex, RepeatInfo repeatInfo, HtmlTextWriter writer)
		{
			this.RenderItem(itemType, repeatIndex, repeatInfo, writer);
		}

		/// <summary>Renders a list item in the <see cref="T:System.Web.UI.WebControls.RadioButtonList" /> control.</summary>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> enumeration values. </param>
		/// <param name="repeatIndex">An ordinal index that specifies the location of the item in the list control. </param>
		/// <param name="repeatInfo">A <see cref="T:System.Web.UI.WebControls.RepeatInfo" /> that represents the information used to render the item in the list. </param>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client. </param>
		// Token: 0x06003BC8 RID: 15304 RVA: 0x000C1FF8 File Offset: 0x000C01F8
		protected virtual void RenderItem(ListItemType itemType, int repeatIndex, RepeatInfo repeatInfo, HtmlTextWriter writer)
		{
			if (repeatIndex == 0)
			{
				this._cachedIsEnabled = base.IsEnabled;
				this._cachedRegisterEnabled = this.Page != null && !base.SaveSelectedIndicesViewState;
			}
			RadioButton controlToRepeat = this.ControlToRepeat;
			int num = repeatIndex + this._offset;
			ListItem listItem = this.Items[num];
			controlToRepeat.Attributes.Clear();
			if (listItem.HasAttributes)
			{
				foreach (object obj in listItem.Attributes.Keys)
				{
					string text = (string)obj;
					controlToRepeat.Attributes[text] = listItem.Attributes[text];
				}
			}
			if (!string.IsNullOrEmpty(controlToRepeat.CssClass))
			{
				controlToRepeat.CssClass = "";
			}
			ListControl.SetControlToRepeatID(this, controlToRepeat, num);
			controlToRepeat.Text = listItem.Text;
			controlToRepeat.Attributes["value"] = listItem.Value;
			controlToRepeat.Checked = listItem.Selected;
			controlToRepeat.Enabled = this._cachedIsEnabled && listItem.Enabled;
			controlToRepeat.TextAlign = this.TextAlign;
			controlToRepeat.RenderControl(writer);
			if (controlToRepeat.Enabled && this._cachedRegisterEnabled && this.Page != null)
			{
				this.Page.RegisterEnabledControl(controlToRepeat);
			}
		}

		// Token: 0x04002346 RID: 9030
		private RadioButton _controlToRepeat;

		// Token: 0x04002347 RID: 9031
		private bool _cachedIsEnabled;

		// Token: 0x04002348 RID: 9032
		private bool _cachedRegisterEnabled;

		// Token: 0x04002349 RID: 9033
		private int _offset;
	}
}
