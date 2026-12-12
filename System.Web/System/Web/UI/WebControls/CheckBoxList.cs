using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Creates a multi selection check box group that can be dynamically created by binding the control to a data source.</summary>
	// Token: 0x02000392 RID: 914
	public class CheckBoxList : ListControl, IRepeatInfoUser, INamingContainer, IPostBackDataHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> class.</summary>
		// Token: 0x06002B85 RID: 11141 RVA: 0x0008E330 File Offset: 0x0008C530
		public CheckBoxList()
		{
			this._controlToRepeat = new CheckBox();
			this._controlToRepeat.EnableViewState = false;
			this._controlToRepeat.ID = "0";
			this.Controls.Add(this._controlToRepeat);
		}

		/// <summary>Gets or sets the distance (in pixels) between the border and contents of the cell.</summary>
		/// <returns>The distance (in pixels) between the border and contents of the cell. The default is -1, which indicates this property is not set.</returns>
		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06002B86 RID: 11142 RVA: 0x00085330 File Offset: 0x00083530
		// (set) Token: 0x06002B87 RID: 11143 RVA: 0x0008534C File Offset: 0x0008354C
		[WebCategory("Layout")]
		[DefaultValue(-1)]
		[WebSysDescription("CheckBoxList_CellPadding")]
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

		/// <summary>Gets or sets the distance (in pixels) between cells.</summary>
		/// <returns>The distance (in pixels) between cells. The default is <see langword="-1" />, which indicates that this property is not set.</returns>
		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06002B88 RID: 11144 RVA: 0x0008E370 File Offset: 0x0008C570
		// (set) Token: 0x06002B89 RID: 11145 RVA: 0x0008537B File Offset: 0x0008357B
		[WebCategory("Layout")]
		[DefaultValue(-1)]
		[WebSysDescription("CheckBoxList_CellSpacing")]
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

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06002B8A RID: 11146 RVA: 0x000097B7 File Offset: 0x000079B7
		internal override bool IsMultiSelectInternal
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the control is rendered when the data source has no data or the control is not data-bound.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is rendered when the data source has no data or the control is not data-bound; otherwise <see langword="false" />.</returns>
		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06002B8B RID: 11147 RVA: 0x0008E38C File Offset: 0x0008C58C
		// (set) Token: 0x06002B8C RID: 11148 RVA: 0x00087415 File Offset: 0x00085615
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

		/// <summary>Gets or sets the number of columns to display in the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> control.</summary>
		/// <returns>The number of columns to display in the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> control. The default is <see langword="0" />, which indicates this property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The number of columns is set to a negative value. </exception>
		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06002B8D RID: 11149 RVA: 0x0008E3B8 File Offset: 0x0008C5B8
		// (set) Token: 0x06002B8E RID: 11150 RVA: 0x0008E3E1 File Offset: 0x0008C5E1
		[WebCategory("Layout")]
		[DefaultValue(0)]
		[WebSysDescription("CheckBoxList_RepeatColumns")]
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

		/// <summary>Gets or sets a value that indicates whether the control displays vertically or horizontally.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.RepeatDirection" /> values. The default is <see langword="Vertical" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified display direction of the list is not one of the <see cref="T:System.Web.UI.WebControls.RepeatDirection" /> values. </exception>
		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06002B8F RID: 11151 RVA: 0x0008E408 File Offset: 0x0008C608
		// (set) Token: 0x06002B90 RID: 11152 RVA: 0x0008E431 File Offset: 0x0008C631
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
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified layout is not one of the <see cref="T:System.Web.UI.WebControls.RepeatLayout" /> values. </exception>
		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06002B91 RID: 11153 RVA: 0x0008E45C File Offset: 0x0008C65C
		// (set) Token: 0x06002B92 RID: 11154 RVA: 0x0008E485 File Offset: 0x0008C685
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

		/// <summary>Gets or sets the text alignment for the check boxes within the group.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.TextAlign" /> values. The default value is <see langword="Right" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified label text alignment is not one of the <see cref="T:System.Web.UI.WebControls.TextAlign" /> values. </exception>
		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06002B93 RID: 11155 RVA: 0x0008E4A4 File Offset: 0x0008C6A4
		// (set) Token: 0x06002B94 RID: 11156 RVA: 0x0008D731 File Offset: 0x0008B931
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

		/// <summary>Creates a style object that is used internally by the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> control to implement all style related properties.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains the style properties of the control.</returns>
		// Token: 0x06002B95 RID: 11157 RVA: 0x0008E4CD File Offset: 0x0008C6CD
		protected override Style CreateControlStyle()
		{
			return new TableStyle(this.ViewState);
		}

		/// <summary>Searches the current naming container for a server control with the specified ID and path offset. The <see cref="M:System.Web.UI.WebControls.CheckBoxList.FindControl(System.String,System.Int32)" /> method always returns the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> object. </summary>
		/// <param name="id">The identifier for the control to find.</param>
		/// <param name="pathOffset">The number of controls up the page control hierarchy needed to reach a naming container. </param>
		/// <returns>The current <see cref="T:System.Web.UI.WebControls.CheckBoxList" />.</returns>
		// Token: 0x06002B96 RID: 11158 RVA: 0x00004335 File Offset: 0x00002535
		protected override Control FindControl(string id, int pathOffset)
		{
			return this;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event.</summary>
		/// <param name="e">An object that contains event data.</param>
		// Token: 0x06002B97 RID: 11159 RVA: 0x0008E4DA File Offset: 0x0008C6DA
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!base.DesignMode && !string.IsNullOrEmpty(this.ItemType))
			{
				DataBoundControlHelper.EnableDynamicData(this, this.ItemType);
			}
		}

		/// <summary>Configures the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> control prior to rendering on the client.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002B98 RID: 11160 RVA: 0x0008E504 File Offset: 0x0008C704
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this._controlToRepeat.AutoPostBack = this.AutoPostBack;
			this._controlToRepeat.CausesValidation = this.CausesValidation;
			this._controlToRepeat.ValidationGroup = this.ValidationGroup;
			if (this.Page != null)
			{
				for (int i = 0; i < this.Items.Count; i++)
				{
					ListControl.SetControlToRepeatID(this, this._controlToRepeat, i);
					this.Page.RegisterRequiresPostBack(this._controlToRepeat);
				}
			}
		}

		/// <summary>Displays the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> on the client.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream for rendering on the client. </param>
		// Token: 0x06002B99 RID: 11161 RVA: 0x0008E588 File Offset: 0x0008C788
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
			this._controlToRepeat.TextAlign = this.TextAlign;
			this._controlToRepeat.TabIndex = tabIndex;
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
			this._oldAccessKey = this.AccessKey;
			this.AccessKey = string.Empty;
			repeatInfo.RenderRepeater(writer, this, style, this);
			this.AccessKey = this._oldAccessKey;
			if (tabIndex != 0)
			{
				this.TabIndex = tabIndex;
			}
			if (flag)
			{
				this.ViewState.SetItemDirty("TabIndex", false);
			}
		}

		/// <summary>Processes posted data for the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> control.</summary>
		/// <param name="postDataKey">The key identifier for the control, used to index the <paramref name="postCollection" />.</param>
		/// <param name="postCollection">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> object that contains value information indexed by control identifiers. </param>
		/// <returns>
		///     <see langword="true" /> if the server control's state changes as a result of the postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002B9A RID: 11162 RVA: 0x0008E6EA File Offset: 0x0008C8EA
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>Processes the posted data for the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> control.</summary>
		/// <param name="postDataKey">The key identifier for the control, used to index the <see cref="T:System.Collections.Specialized.NameValueCollection" /> specified in the <paramref name="postCollection" /> parameter.</param>
		/// <param name="postCollection">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> that contains value information indexed by control identifiers. </param>
		/// <returns>
		///     <see langword="true" /> if the state of the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> is different from the last posting; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002B9B RID: 11163 RVA: 0x0008E6F4 File Offset: 0x0008C8F4
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			if (!base.IsEnabled)
			{
				return false;
			}
			string text = postDataKey.Substring(this.UniqueID.Length + 1);
			int num = text.LastIndexOf('_');
			if (num != -1)
			{
				text = text.Substring(num + 1);
			}
			int num2 = int.Parse(text, CultureInfo.InvariantCulture);
			base.EnsureDataBoundInLoadPostData();
			if (num2 >= 0 && num2 < this.Items.Count)
			{
				ListItem listItem = this.Items[num2];
				if (!listItem.Enabled)
				{
					return false;
				}
				bool flag = postCollection[postDataKey] != null;
				if (listItem.Selected != flag)
				{
					listItem.Selected = flag;
					if (!this._hasNotifiedOfChange)
					{
						this._hasNotifiedOfChange = true;
						return true;
					}
				}
			}
			return false;
		}

		/// <summary>Raised when posted data for a control has changed.</summary>
		// Token: 0x06002B9C RID: 11164 RVA: 0x0008E7A1 File Offset: 0x0008C9A1
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		/// <summary>Notifies the ASP.NET application that the state of the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> control has changed.</summary>
		// Token: 0x06002B9D RID: 11165 RVA: 0x0008E7AC File Offset: 0x0008C9AC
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
			this.OnSelectedIndexChanged(EventArgs.Empty);
		}

		/// <summary>Gets a value that indicates whether the list control contains a footer section.</summary>
		/// <returns>
		///     <see langword="true" /> if the list control contains a footer section; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06002B9E RID: 11166 RVA: 0x0008E7FE File Offset: 0x0008C9FE
		bool IRepeatInfoUser.HasFooter
		{
			get
			{
				return this.HasFooter;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> control contains a footer section.</summary>
		/// <returns>
		///     <see langword="false" />, indicating that a <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> does not contain a footer section.</returns>
		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06002B9F RID: 11167 RVA: 0x00007722 File Offset: 0x00005922
		protected virtual bool HasFooter
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value that indicates whether the list control contains a heading section.</summary>
		/// <returns>
		///     <see langword="true" /> if the list control contains a heading section; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06002BA0 RID: 11168 RVA: 0x0008E806 File Offset: 0x0008CA06
		bool IRepeatInfoUser.HasHeader
		{
			get
			{
				return this.HasHeader;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> control contains a heading section. </summary>
		/// <returns>
		///     <see langword="false" />, indicating that a <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> does not contain a heading section.</returns>
		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06002BA1 RID: 11169 RVA: 0x00007722 File Offset: 0x00005922
		protected virtual bool HasHeader
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value that indicates whether the list control contains a separator between items in the list.</summary>
		/// <returns>
		///     <see langword="true" /> if the list control contains a separator; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06002BA2 RID: 11170 RVA: 0x0008E80E File Offset: 0x0008CA0E
		bool IRepeatInfoUser.HasSeparators
		{
			get
			{
				return this.HasSeparators;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> control contains a separator between items in the list. </summary>
		/// <returns>
		///     <see langword="false" />, indicating that a <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> does not contain separators.</returns>
		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06002BA3 RID: 11171 RVA: 0x00007722 File Offset: 0x00005922
		protected virtual bool HasSeparators
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the number of items in the list control.</summary>
		/// <returns>The number of items in the list.</returns>
		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06002BA4 RID: 11172 RVA: 0x0008E816 File Offset: 0x0008CA16
		int IRepeatInfoUser.RepeatedItemCount
		{
			get
			{
				return this.RepeatedItemCount;
			}
		}

		/// <summary>Gets the number of list items in the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> control. </summary>
		/// <returns>The number of items in the <see cref="T:System.Web.UI.WebControls.CheckBoxList" />.</returns>
		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06002BA5 RID: 11173 RVA: 0x0008E81E File Offset: 0x0008CA1E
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

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.WebControls.IRepeatInfoUser.GetItemStyle(System.Web.UI.WebControls.ListItemType,System.Int32)" />. </summary>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> enumeration values. </param>
		/// <param name="repeatIndex">An ordinal index that specifies the location of the item in the list control. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> object that represents the style of the specified item type at the specified index in the list control.</returns>
		// Token: 0x06002BA6 RID: 11174 RVA: 0x0008E835 File Offset: 0x0008CA35
		Style IRepeatInfoUser.GetItemStyle(ListItemType itemType, int repeatIndex)
		{
			return this.GetItemStyle(itemType, repeatIndex);
		}

		/// <summary>Retrieves the style of the specified item type at the specified index in the list control.</summary>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> enumeration values. </param>
		/// <param name="repeatIndex">An ordinal index that specifies the location of the item in the list control. </param>
		/// <returns>
		///     <see langword="null" />, indicating that style attributes are not set on individual list items in a <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> control.</returns>
		// Token: 0x06002BA7 RID: 11175 RVA: 0x0000298D File Offset: 0x00000B8D
		protected virtual Style GetItemStyle(ListItemType itemType, int repeatIndex)
		{
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.WebControls.IRepeatInfoUser.RenderItem(System.Web.UI.WebControls.ListItemType,System.Int32,System.Web.UI.WebControls.RepeatInfo,System.Web.UI.HtmlTextWriter)" />. </summary>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> enumeration values. </param>
		/// <param name="repeatIndex">An ordinal index that specifies the location of the item in the list control. </param>
		/// <param name="repeatInfo">A <see cref="T:System.Web.UI.WebControls.RepeatInfo" /> object that represents the information used to render the item in the list. </param>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> object that represents the output stream to render HTML content on the client. </param>
		// Token: 0x06002BA8 RID: 11176 RVA: 0x0008E83F File Offset: 0x0008CA3F
		void IRepeatInfoUser.RenderItem(ListItemType itemType, int repeatIndex, RepeatInfo repeatInfo, HtmlTextWriter writer)
		{
			this.RenderItem(itemType, repeatIndex, repeatInfo, writer);
		}

		/// <summary>Renders a list item in the <see cref="T:System.Web.UI.WebControls.CheckBoxList" /> control.</summary>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> enumeration values. </param>
		/// <param name="repeatIndex">An ordinal index that specifies the location of the item in the list control. </param>
		/// <param name="repeatInfo">A <see cref="T:System.Web.UI.WebControls.RepeatInfo" /> object that represents the information used to render the item in the list. </param>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> object that represents the output stream to render HTML content on the client. </param>
		// Token: 0x06002BA9 RID: 11177 RVA: 0x0008E84C File Offset: 0x0008CA4C
		protected virtual void RenderItem(ListItemType itemType, int repeatIndex, RepeatInfo repeatInfo, HtmlTextWriter writer)
		{
			if (repeatIndex == 0)
			{
				this._cachedIsEnabled = base.IsEnabled;
				this._cachedRegisterEnabled = this.Page != null && base.IsEnabled && !base.SaveSelectedIndicesViewState;
			}
			ListItem listItem = this.Items[repeatIndex];
			this._controlToRepeat.Attributes.Clear();
			if (listItem.HasAttributes)
			{
				foreach (object obj in listItem.Attributes.Keys)
				{
					string text = (string)obj;
					this._controlToRepeat.Attributes[text] = listItem.Attributes[text];
				}
			}
			if (!string.IsNullOrEmpty(this._controlToRepeat.CssClass))
			{
				this._controlToRepeat.CssClass = "";
			}
			if (this.RenderingCompatibility >= VersionUtil.Framework40)
			{
				this._controlToRepeat.InputAttributes.Add("value", listItem.Value);
			}
			ListControl.SetControlToRepeatID(this, this._controlToRepeat, repeatIndex);
			this._controlToRepeat.Text = listItem.Text;
			this._controlToRepeat.Checked = listItem.Selected;
			this._controlToRepeat.Enabled = this._cachedIsEnabled && listItem.Enabled;
			this._controlToRepeat.AccessKey = this._oldAccessKey;
			if (this._cachedRegisterEnabled && this._controlToRepeat.Enabled)
			{
				this.Page.RegisterEnabledControl(this._controlToRepeat);
			}
			this._controlToRepeat.RenderControl(writer);
		}

		// Token: 0x04001F14 RID: 7956
		private CheckBox _controlToRepeat;

		// Token: 0x04001F15 RID: 7957
		private string _oldAccessKey;

		// Token: 0x04001F16 RID: 7958
		private bool _hasNotifiedOfChange;

		// Token: 0x04001F17 RID: 7959
		private bool _cachedRegisterEnabled;

		// Token: 0x04001F18 RID: 7960
		private bool _cachedIsEnabled;
	}
}
