using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Serves as the abstract base class that defines the properties, methods, and events common for all list-type controls.</summary>
	// Token: 0x02000453 RID: 1107
	[ControlValueProperty("SelectedValue")]
	[DataBindingHandler("System.Web.UI.Design.WebControls.ListControlDataBindingHandler, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultEvent("SelectedIndexChanged")]
	[ParseChildren(true, "Items")]
	[Designer("System.Web.UI.Design.WebControls.ListControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class ListControl : DataBoundControl, IEditableTextControl, ITextControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ListControl" /> class.</summary>
		// Token: 0x0600356B RID: 13675 RVA: 0x000ACEDA File Offset: 0x000AB0DA
		public ListControl()
		{
			this.cachedSelectedIndex = -1;
		}

		/// <summary>Gets or sets a value that indicates whether list items are cleared before data binding.</summary>
		/// <returns>
		///     <see langword="true" /> if list items are not cleared before data binding; otherwise, <see langword="false" />, if the items collection is cleared before data binding is performed. The default is <see langword="false" />.</returns>
		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x0600356C RID: 13676 RVA: 0x000ACEEC File Offset: 0x000AB0EC
		// (set) Token: 0x0600356D RID: 13677 RVA: 0x000ACF15 File Offset: 0x000AB115
		[DefaultValue(false)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("ListControl_AppendDataBoundItems")]
		public virtual bool AppendDataBoundItems
		{
			get
			{
				object obj = this.ViewState["AppendDataBoundItems"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AppendDataBoundItems"] = value;
				if (base.Initialized)
				{
					base.RequiresDataBinding = true;
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether a postback to the server automatically occurs when the user changes the list selection.</summary>
		/// <returns>
		///     <see langword="true" /> if a postback to the server automatically occurs whenever the user changes the selection of the list; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x0600356E RID: 13678 RVA: 0x000ACF3C File Offset: 0x000AB13C
		// (set) Token: 0x0600356F RID: 13679 RVA: 0x0008D52D File Offset: 0x0008B72D
		[DefaultValue(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("ListControl_AutoPostBack")]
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

		/// <summary>Gets or sets a value indicating whether validation is performed when a control that is derived from the <see cref="T:System.Web.UI.WebControls.ListControl" /> class is clicked.</summary>
		/// <returns>
		///     <see langword="true" /> if validation is performed when the <see cref="T:System.Web.UI.WebControls.ListControl" /> control is clicked; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06003570 RID: 13680 RVA: 0x000ACF68 File Offset: 0x000AB168
		// (set) Token: 0x06003571 RID: 13681 RVA: 0x0007DEFD File Offset: 0x0007C0FD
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

		/// <summary>Gets or sets the field of the data source that provides the text content of the list items.</summary>
		/// <returns>The field of the data source that provides the text content of the list items. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06003572 RID: 13682 RVA: 0x000ACF94 File Offset: 0x000AB194
		// (set) Token: 0x06003573 RID: 13683 RVA: 0x000ACFC1 File Offset: 0x000AB1C1
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("ListControl_DataTextField")]
		public virtual string DataTextField
		{
			get
			{
				object obj = this.ViewState["DataTextField"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["DataTextField"] = value;
				if (base.Initialized)
				{
					base.RequiresDataBinding = true;
				}
			}
		}

		/// <summary>Gets or sets the formatting string used to control how data bound to the list control is displayed.</summary>
		/// <returns>The formatting string for data bound to the control. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06003574 RID: 13684 RVA: 0x000ACFE4 File Offset: 0x000AB1E4
		// (set) Token: 0x06003575 RID: 13685 RVA: 0x000AD011 File Offset: 0x000AB211
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("ListControl_DataTextFormatString")]
		public virtual string DataTextFormatString
		{
			get
			{
				object obj = this.ViewState["DataTextFormatString"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["DataTextFormatString"] = value;
				if (base.Initialized)
				{
					base.RequiresDataBinding = true;
				}
			}
		}

		/// <summary>Gets or sets the field of the data source that provides the value of each list item.</summary>
		/// <returns>The field of the data source that provides the value of each list item. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x06003576 RID: 13686 RVA: 0x000AD034 File Offset: 0x000AB234
		// (set) Token: 0x06003577 RID: 13687 RVA: 0x000AD061 File Offset: 0x000AB261
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("ListControl_DataValueField")]
		public virtual string DataValueField
		{
			get
			{
				object obj = this.ViewState["DataValueField"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["DataValueField"] = value;
				if (base.Initialized)
				{
					base.RequiresDataBinding = true;
				}
			}
		}

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x06003578 RID: 13688 RVA: 0x00007722 File Offset: 0x00005922
		internal virtual bool IsMultiSelectInternal
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the collection of items in the list control.</summary>
		/// <returns>The items within the list. The default is an empty list.</returns>
		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x06003579 RID: 13689 RVA: 0x000AD083 File Offset: 0x000AB283
		[WebCategory("Default")]
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ListItemsCollectionEditor,System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[WebSysDescription("ListControl_Items")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public virtual ListItemCollection Items
		{
			get
			{
				if (this.items == null)
				{
					this.items = new ListItemCollection();
					if (base.IsTrackingViewState)
					{
						this.items.TrackViewState();
					}
				}
				return this.items;
			}
		}

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x0600357A RID: 13690 RVA: 0x000AD0B4 File Offset: 0x000AB2B4
		internal bool SaveSelectedIndicesViewState
		{
			get
			{
				if (base.Events[ListControl.EventSelectedIndexChanged] != null || base.Events[ListControl.EventTextChanged] != null || !base.IsEnabled || !this.Visible || (this.AutoPostBack && this.Page != null && !this.Page.ClientSupportsJavaScript))
				{
					return true;
				}
				foreach (object obj in this.Items)
				{
					ListItem listItem = (ListItem)obj;
					if (!listItem.Enabled)
					{
						return true;
					}
				}
				Type type = base.GetType();
				return !(type == typeof(DropDownList)) && !(type == typeof(ListBox)) && !(type == typeof(CheckBoxList)) && !(type == typeof(RadioButtonList));
			}
		}

		/// <summary>Gets or sets the lowest ordinal index of the selected items in the list.</summary>
		/// <returns>The lowest ordinal index of the selected items in the list. The default is -1, which indicates that nothing is selected.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index was set to less than -1, or greater than or equal to the number of items on the list at the time the list is rendered. </exception>
		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x0600357B RID: 13691 RVA: 0x000AD1BC File Offset: 0x000AB3BC
		// (set) Token: 0x0600357C RID: 13692 RVA: 0x000AD1F8 File Offset: 0x000AB3F8
		[Bindable(true)]
		[Browsable(false)]
		[DefaultValue(0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("WebControl_SelectedIndex")]
		public virtual int SelectedIndex
		{
			get
			{
				for (int i = 0; i < this.Items.Count; i++)
				{
					if (this.Items[i].Selected)
					{
						return i;
					}
				}
				return -1;
			}
			set
			{
				if (value < -1)
				{
					if (this.Items.Count != 0)
					{
						throw new ArgumentOutOfRangeException("value", SR.GetString("ListControl_SelectionOutOfRange", new object[] { this.ID, "SelectedIndex" }));
					}
					value = -1;
				}
				if ((this.Items.Count != 0 && value < this.Items.Count) || value == -1)
				{
					this.ClearSelection();
					if (value >= 0)
					{
						this.Items[value].Selected = true;
					}
				}
				else if (this._stateLoaded)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("ListControl_SelectionOutOfRange", new object[] { this.ID, "SelectedIndex" }));
				}
				this.cachedSelectedIndex = value;
			}
		}

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x0600357D RID: 13693 RVA: 0x000AD2C0 File Offset: 0x000AB4C0
		internal virtual ArrayList SelectedIndicesInternal
		{
			get
			{
				this.cachedSelectedIndices = new ArrayList(3);
				for (int i = 0; i < this.Items.Count; i++)
				{
					if (this.Items[i].Selected)
					{
						this.cachedSelectedIndices.Add(i);
					}
				}
				return this.cachedSelectedIndices;
			}
		}

		/// <summary>Gets the selected item with the lowest index in the list control.</summary>
		/// <returns>The lowest indexed item selected from the list control. The default is <see langword="null" />.</returns>
		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x0600357E RID: 13694 RVA: 0x000AD31C File Offset: 0x000AB51C
		[WebCategory("Behavior")]
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("ListControl_SelectedItem")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ListItem SelectedItem
		{
			get
			{
				int selectedIndex = this.SelectedIndex;
				if (selectedIndex >= 0)
				{
					return this.Items[selectedIndex];
				}
				return null;
			}
		}

		/// <summary>Gets the value of the selected item in the list control, or selects the item in the list control that contains the specified value.</summary>
		/// <returns>The value of the selected item in the list control. The default is an empty string ("").</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is not in the list of available values and view state or other state has been loaded (a postback has been performed). For more information, see the Remarks section.</exception>
		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x0600357F RID: 13695 RVA: 0x000AD344 File Offset: 0x000AB544
		// (set) Token: 0x06003580 RID: 13696 RVA: 0x000AD374 File Offset: 0x000AB574
		[Bindable(true, BindingDirection.TwoWay)]
		[Browsable(false)]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Themeable(false)]
		[WebSysDescription("ListControl_SelectedValue")]
		[WebCategory("Behavior")]
		public virtual string SelectedValue
		{
			get
			{
				int selectedIndex = this.SelectedIndex;
				if (selectedIndex >= 0)
				{
					return this.Items[selectedIndex].Value;
				}
				return string.Empty;
			}
			set
			{
				if (this.Items.Count != 0)
				{
					if (value == null || (base.DesignMode && value.Length == 0))
					{
						this.ClearSelection();
						return;
					}
					ListItem listItem = this.Items.FindByValue(value);
					bool flag = this.Page != null && this.Page.IsPostBack && this._stateLoaded;
					if (flag && listItem == null)
					{
						throw new ArgumentOutOfRangeException("value", SR.GetString("ListControl_SelectionOutOfRange", new object[] { this.ID, "SelectedValue" }));
					}
					if (listItem != null)
					{
						this.ClearSelection();
						listItem.Selected = true;
					}
				}
				this.cachedSelectedValue = value;
			}
		}

		/// <summary>Gets or sets the <see cref="P:System.Web.UI.WebControls.ListControl.SelectedValue" /> property of the <see cref="T:System.Web.UI.WebControls.ListControl" /> control.</summary>
		/// <returns>The <see cref="P:System.Web.UI.WebControls.ListControl.SelectedValue" /> of the <see cref="T:System.Web.UI.WebControls.ListControl" />.</returns>
		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06003581 RID: 13697 RVA: 0x000AD420 File Offset: 0x000AB620
		// (set) Token: 0x06003582 RID: 13698 RVA: 0x000AD428 File Offset: 0x000AB628
		[Browsable(false)]
		[Themeable(false)]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("ListControl_Text")]
		[WebCategory("Behavior")]
		public virtual string Text
		{
			get
			{
				return this.SelectedValue;
			}
			set
			{
				this.SelectedValue = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value for the <see cref="T:System.Web.UI.WebControls.ListControl" /> control. </summary>
		/// <returns>The <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value for the <see cref="T:System.Web.UI.WebControls.ListControl" /> control.</returns>
		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06003583 RID: 13699 RVA: 0x000AD431 File Offset: 0x000AB631
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Select;
			}
		}

		/// <summary>Gets or sets the group of controls for which the control that is derived from the <see cref="T:System.Web.UI.WebControls.ListControl" /> class causes validation when it posts back to the server. </summary>
		/// <returns>The group of controls for which the derived <see cref="T:System.Web.UI.WebControls.ListControl" /> causes validation when it posts back to the server. The default is an empty string ("").</returns>
		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x06003584 RID: 13700 RVA: 0x000AD438 File Offset: 0x000AB638
		// (set) Token: 0x06003585 RID: 13701 RVA: 0x0007E02D File Offset: 0x0007C22D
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

		/// <summary>Occurs when the selection from the list control changes between posts to the server.</summary>
		// Token: 0x140000B0 RID: 176
		// (add) Token: 0x06003586 RID: 13702 RVA: 0x000AD465 File Offset: 0x000AB665
		// (remove) Token: 0x06003587 RID: 13703 RVA: 0x000AD478 File Offset: 0x000AB678
		[WebCategory("Action")]
		[WebSysDescription("ListControl_OnSelectedIndexChanged")]
		public event EventHandler SelectedIndexChanged
		{
			add
			{
				base.Events.AddHandler(ListControl.EventSelectedIndexChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ListControl.EventSelectedIndexChanged, value);
			}
		}

		/// <summary>Occurs when the <see cref="P:System.Web.UI.WebControls.ListControl.Text" /> and <see cref="P:System.Web.UI.WebControls.ListControl.SelectedValue" /> properties change.</summary>
		// Token: 0x140000B1 RID: 177
		// (add) Token: 0x06003588 RID: 13704 RVA: 0x000AD48B File Offset: 0x000AB68B
		// (remove) Token: 0x06003589 RID: 13705 RVA: 0x000AD49E File Offset: 0x000AB69E
		[WebCategory("Action")]
		[WebSysDescription("ListControl_TextChanged")]
		public event EventHandler TextChanged
		{
			add
			{
				base.Events.AddHandler(ListControl.EventTextChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ListControl.EventTextChanged, value);
			}
		}

		/// <summary>Applies HTML attributes and styles to render to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object. </summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> object that represents the output stream to render HTML content on the client.</param>
		// Token: 0x0600358A RID: 13706 RVA: 0x000AD4B4 File Offset: 0x000AB6B4
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			if (this.IsMultiSelectInternal)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Multiple, "multiple");
			}
			if (this.AutoPostBack && this.Page != null && this.Page.ClientSupportsJavaScript)
			{
				string text = null;
				if (base.HasAttributes)
				{
					text = base.Attributes["onchange"];
					if (text != null)
					{
						text = Util.EnsureEndWithSemiColon(text);
						base.Attributes.Remove("onchange");
					}
				}
				PostBackOptions postBackOptions = new PostBackOptions(this, string.Empty);
				if (this.CausesValidation)
				{
					postBackOptions.PerformValidation = true;
					postBackOptions.ValidationGroup = this.ValidationGroup;
				}
				if (this.Page.Form != null)
				{
					postBackOptions.AutoPostBack = true;
				}
				text = Util.MergeScript(text, this.Page.ClientScript.GetPostBackEventReference(postBackOptions, true));
				writer.AddAttribute(HtmlTextWriterAttribute.Onchange, text);
				if (base.EnableLegacyRendering)
				{
					writer.AddAttribute("language", "javascript", false);
				}
			}
			if (this.Enabled && (!base.IsEnabled & this.SupportsDisabledAttribute))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
			}
			base.AddAttributesToRender(writer);
		}

		/// <summary>Clears out the list selection and sets the <see cref="P:System.Web.UI.WebControls.ListItem.Selected" /> property of all items to false.</summary>
		// Token: 0x0600358B RID: 13707 RVA: 0x000AD5EC File Offset: 0x000AB7EC
		public virtual void ClearSelection()
		{
			for (int i = 0; i < this.Items.Count; i++)
			{
				this.Items[i].Selected = false;
			}
		}

		/// <summary>Loads the previously saved view state of the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the state of the <see cref="T:System.Web.UI.WebControls.ListControl" /> -derived control.</param>
		// Token: 0x0600358C RID: 13708 RVA: 0x000AD624 File Offset: 0x000AB824
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				Triplet triplet = (Triplet)savedState;
				base.LoadViewState(triplet.First);
				this.Items.LoadViewState(triplet.Second);
				ArrayList arrayList = triplet.Third as ArrayList;
				if (arrayList != null)
				{
					this.SelectInternal(arrayList);
				}
			}
			else
			{
				base.LoadViewState(null);
			}
			this._stateLoaded = true;
		}

		// Token: 0x0600358D RID: 13709 RVA: 0x000AD67E File Offset: 0x000AB87E
		private void OnDataSourceViewSelectCallback(IEnumerable data)
		{
			this._asyncSelectPending = false;
			this.PerformDataBinding(data);
			this.PostPerformDataBindingAction();
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.DataBinding" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data. </param>
		// Token: 0x0600358E RID: 13710 RVA: 0x000AD694 File Offset: 0x000AB894
		protected override void OnDataBinding(EventArgs e)
		{
			base.OnDataBinding(e);
			DataSourceView data = this.GetData();
			if (data == null)
			{
				throw new InvalidOperationException(SR.GetString("DataControl_ViewNotFound", new object[] { this.ID }));
			}
			bool flag = false;
			if (AppSettings.EnableAsyncModelBinding)
			{
				ModelDataSourceView modelDataSourceView = data as ModelDataSourceView;
				flag = modelDataSourceView != null && modelDataSourceView.IsSelectMethodAsync;
			}
			if (flag)
			{
				this._asyncSelectPending = true;
				data.Select(base.SelectArguments, new DataSourceViewSelectCallback(this.OnDataSourceViewSelectCallback));
				return;
			}
			IEnumerable enumerable = data.ExecuteSelect(DataSourceSelectArguments.Empty);
			this.PerformDataBinding(enumerable);
		}

		// Token: 0x0600358F RID: 13711 RVA: 0x000AD724 File Offset: 0x000AB924
		internal void EnsureDataBoundInLoadPostData()
		{
			if (!this.SkipEnsureDataBoundInLoadPostData)
			{
				this.EnsureDataBound();
			}
		}

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06003590 RID: 13712 RVA: 0x000AD734 File Offset: 0x000AB934
		// (set) Token: 0x06003591 RID: 13713 RVA: 0x000AD73C File Offset: 0x000AB93C
		internal bool SkipEnsureDataBoundInLoadPostData { get; set; }

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06003592 RID: 13714 RVA: 0x000AD748 File Offset: 0x000AB948
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && base.IsEnabled)
			{
				if (this.AutoPostBack)
				{
					this.Page.RegisterPostBackScript();
					this.Page.RegisterFocusScript();
					if (this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0)
					{
						this.Page.RegisterWebFormsScript();
					}
				}
				if (!this.SaveSelectedIndicesViewState)
				{
					this.Page.RegisterEnabledControl(this);
				}
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ListControl.SelectedIndexChanged" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06003593 RID: 13715 RVA: 0x000AD7CC File Offset: 0x000AB9CC
		protected virtual void OnSelectedIndexChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[ListControl.EventSelectedIndexChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
			this.OnTextChanged(e);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ListControl.TextChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data. </param>
		// Token: 0x06003594 RID: 13716 RVA: 0x000AD804 File Offset: 0x000ABA04
		protected virtual void OnTextChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[ListControl.EventTextChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Binds the specified data source to the control that is derived from the <see cref="T:System.Web.UI.WebControls.ListControl" /> class.</summary>
		/// <param name="dataSource">An <see cref="T:System.Collections.IEnumerable" /> that represents the data source.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The cached value of <see cref="P:System.Web.UI.WebControls.ListControl.SelectedIndex" /> is out of range.</exception>
		/// <exception cref="T:System.ArgumentException">The cached values of <see cref="P:System.Web.UI.WebControls.ListControl.SelectedIndex" /> and <see cref="P:System.Web.UI.WebControls.ListControl.SelectedValue" /> do not match.</exception>
		// Token: 0x06003595 RID: 13717 RVA: 0x000AD834 File Offset: 0x000ABA34
		protected internal override void PerformDataBinding(IEnumerable dataSource)
		{
			base.PerformDataBinding(dataSource);
			if (dataSource != null)
			{
				bool flag = false;
				bool flag2 = false;
				string dataTextField = this.DataTextField;
				string dataValueField = this.DataValueField;
				string dataTextFormatString = this.DataTextFormatString;
				if (!this.AppendDataBoundItems)
				{
					this.Items.Clear();
				}
				ICollection collection = dataSource as ICollection;
				if (collection != null)
				{
					this.Items.Capacity = collection.Count + this.Items.Count;
				}
				if (dataTextField.Length != 0 || dataValueField.Length != 0)
				{
					flag = true;
				}
				if (dataTextFormatString.Length != 0)
				{
					flag2 = true;
				}
				foreach (object obj in dataSource)
				{
					ListItem listItem = new ListItem();
					if (flag)
					{
						if (dataTextField.Length > 0)
						{
							listItem.Text = DataBinder.GetPropertyValue(obj, dataTextField, dataTextFormatString);
						}
						if (dataValueField.Length > 0)
						{
							listItem.Value = DataBinder.GetPropertyValue(obj, dataValueField, null);
						}
					}
					else
					{
						if (flag2)
						{
							listItem.Text = string.Format(CultureInfo.CurrentCulture, dataTextFormatString, new object[] { obj });
						}
						else
						{
							listItem.Text = obj.ToString();
						}
						listItem.Value = obj.ToString();
					}
					this.Items.Add(listItem);
				}
			}
			if (this.cachedSelectedValue == null)
			{
				if (this.cachedSelectedIndex != -1)
				{
					this.SelectedIndex = this.cachedSelectedIndex;
					this.cachedSelectedIndex = -1;
				}
				return;
			}
			int num = this.Items.FindByValueInternal(this.cachedSelectedValue, true);
			if (-1 == num)
			{
				throw new ArgumentOutOfRangeException("value", SR.GetString("ListControl_SelectionOutOfRange", new object[] { this.ID, "SelectedValue" }));
			}
			if (this.cachedSelectedIndex != -1 && this.cachedSelectedIndex != num)
			{
				throw new ArgumentException(SR.GetString("Attributes_mutually_exclusive", new object[] { "SelectedIndex", "SelectedValue" }));
			}
			this.SelectedIndex = num;
			this.cachedSelectedValue = null;
			this.cachedSelectedIndex = -1;
		}

		/// <summary>Retrieves data from the associated data source.</summary>
		// Token: 0x06003596 RID: 13718 RVA: 0x000ADA58 File Offset: 0x000ABC58
		protected override void PerformSelect()
		{
			this.OnDataBinding(EventArgs.Empty);
			this.PostPerformDataBindingAction();
		}

		// Token: 0x06003597 RID: 13719 RVA: 0x000ADA6B File Offset: 0x000ABC6B
		private void PostPerformDataBindingAction()
		{
			if (this._asyncSelectPending)
			{
				return;
			}
			base.RequiresDataBinding = false;
			base.MarkAsDataBound();
			this.OnDataBound(EventArgs.Empty);
		}

		/// <summary>Renders the items in the <see cref="T:System.Web.UI.WebControls.ListControl" /> control.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream used to write content to a Web page. </param>
		// Token: 0x06003598 RID: 13720 RVA: 0x000ADA90 File Offset: 0x000ABC90
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			ListItemCollection listItemCollection = this.Items;
			int count = listItemCollection.Count;
			if (count > 0)
			{
				bool flag = false;
				for (int i = 0; i < count; i++)
				{
					ListItem listItem = listItemCollection[i];
					if (listItem.Enabled)
					{
						writer.WriteBeginTag("option");
						if (listItem.Selected)
						{
							if (flag)
							{
								this.VerifyMultiSelect();
							}
							flag = true;
							writer.WriteAttribute("selected", "selected");
						}
						writer.WriteAttribute("value", listItem.Value, true);
						if (listItem.HasAttributes)
						{
							listItem.Attributes.Render(writer);
						}
						if (this.Page != null)
						{
							this.Page.ClientScript.RegisterForEventValidation(this.UniqueID, listItem.Value);
						}
						writer.Write('>');
						HttpUtility.HtmlEncode(listItem.Text, writer);
						writer.WriteEndTag("option");
						writer.WriteLine();
					}
				}
			}
		}

		/// <summary>Saves the current view state of the <see cref="T:System.Web.UI.WebControls.ListControl" /> -derived control and the items it contains.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the saved state of the <see cref="T:System.Web.UI.WebControls.ListControl" /> control.</returns>
		// Token: 0x06003599 RID: 13721 RVA: 0x000ADB80 File Offset: 0x000ABD80
		protected override object SaveViewState()
		{
			object obj = base.SaveViewState();
			object obj2 = this.Items.SaveViewState();
			object obj3 = null;
			if (this.SaveSelectedIndicesViewState)
			{
				obj3 = this.SelectedIndicesInternal;
			}
			if (obj3 != null || obj2 != null || obj != null)
			{
				return new Triplet(obj, obj2, obj3);
			}
			return null;
		}

		// Token: 0x0600359A RID: 13722 RVA: 0x000ADBC4 File Offset: 0x000ABDC4
		internal void SelectInternal(ArrayList selectedIndices)
		{
			this.ClearSelection();
			for (int i = 0; i < selectedIndices.Count; i++)
			{
				int num = (int)selectedIndices[i];
				if (num >= 0 && num < this.Items.Count)
				{
					this.Items[num].Selected = true;
				}
			}
			this.cachedSelectedIndices = selectedIndices;
		}

		// Token: 0x0600359B RID: 13723 RVA: 0x000ADC20 File Offset: 0x000ABE20
		internal static void SetControlToRepeatID(Control owner, Control controlToRepeat, int index)
		{
			string text = index.ToString(NumberFormatInfo.InvariantInfo);
			if (owner.EffectiveClientIDMode != ClientIDMode.Static)
			{
				controlToRepeat.ID = text;
				controlToRepeat.ClientIDMode = ClientIDMode.Inherit;
				return;
			}
			if (string.IsNullOrEmpty(owner.ID))
			{
				controlToRepeat.ID = text;
				controlToRepeat.ClientIDMode = ClientIDMode.AutoID;
				return;
			}
			controlToRepeat.ID = owner.ID + "_" + text;
			controlToRepeat.ClientIDMode = ClientIDMode.Inherit;
		}

		/// <summary>Sets the <see cref="P:System.Web.UI.WebControls.ListItem.Selected" /> property of a <see cref="T:System.Web.UI.WebControls.ListItem" /> control after a page is posted.</summary>
		/// <param name="selectedIndex">The index of the selected item in the <see cref="P:System.Web.UI.WebControls.ListControl.Items" /> collection.</param>
		// Token: 0x0600359C RID: 13724 RVA: 0x000ADC8C File Offset: 0x000ABE8C
		protected void SetPostDataSelection(int selectedIndex)
		{
			if (this.Items.Count != 0 && selectedIndex < this.Items.Count)
			{
				this.ClearSelection();
				if (selectedIndex >= 0)
				{
					this.Items[selectedIndex].Selected = true;
				}
			}
		}

		/// <summary>Marks the starting point to begin tracking and saving view-state changes to a <see cref="T:System.Web.UI.WebControls.ListControl" /> -derived control.</summary>
		// Token: 0x0600359D RID: 13725 RVA: 0x000ADCC5 File Offset: 0x000ABEC5
		protected override void TrackViewState()
		{
			base.TrackViewState();
			this.Items.TrackViewState();
		}

		/// <summary>Determines whether the list control supports multiselection mode.</summary>
		/// <exception cref="T:System.Web.HttpException">
		///         <see cref="P:System.Web.UI.WebControls.ListBox.SelectionMode" /> is set to <see cref="F:System.Web.UI.WebControls.ListSelectionMode.Single" />.</exception>
		// Token: 0x0600359E RID: 13726 RVA: 0x000ADCD8 File Offset: 0x000ABED8
		protected internal virtual void VerifyMultiSelect()
		{
			if (!this.IsMultiSelectInternal)
			{
				throw new HttpException(SR.GetString("Cant_Multiselect_In_Single_Mode"));
			}
		}

		// Token: 0x040021BB RID: 8635
		private static readonly object EventSelectedIndexChanged = new object();

		// Token: 0x040021BC RID: 8636
		private static readonly object EventTextChanged = new object();

		// Token: 0x040021BD RID: 8637
		private ListItemCollection items;

		// Token: 0x040021BE RID: 8638
		private int cachedSelectedIndex;

		// Token: 0x040021BF RID: 8639
		private string cachedSelectedValue;

		// Token: 0x040021C0 RID: 8640
		private ArrayList cachedSelectedIndices;

		// Token: 0x040021C1 RID: 8641
		private bool _stateLoaded;

		// Token: 0x040021C2 RID: 8642
		private bool _asyncSelectPending;
	}
}
