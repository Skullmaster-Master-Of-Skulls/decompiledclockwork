using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Serves as the base class for the different column types of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
	// Token: 0x02000395 RID: 917
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public abstract class DataGridColumn : IStateManager
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataGridColumn" /> class.</summary>
		// Token: 0x06002BB8 RID: 11192 RVA: 0x0008EBFF File Offset: 0x0008CDFF
		protected DataGridColumn()
		{
			this.statebag = new StateBag();
		}

		/// <summary>Gets a value that indicates whether the column is in design mode.</summary>
		/// <returns>
		///     <see langword="true" /> if the column is in design mode; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06002BB9 RID: 11193 RVA: 0x0008EC12 File Offset: 0x0008CE12
		protected bool DesignMode
		{
			get
			{
				return this.owner != null && this.owner.DesignMode;
			}
		}

		/// <summary>Gets the style properties for the footer section of the column.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains the style properties for the footer section of the column. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" />.</returns>
		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06002BBA RID: 11194 RVA: 0x0008EC29 File Offset: 0x0008CE29
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("DataGridColumn_FooterStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public virtual TableItemStyle FooterStyle
		{
			get
			{
				if (this.footerStyle == null)
				{
					this.footerStyle = new TableItemStyle();
					if (this.IsTrackingViewState)
					{
						((IStateManager)this.footerStyle).TrackViewState();
					}
				}
				return this.footerStyle;
			}
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06002BBB RID: 11195 RVA: 0x0008EC57 File Offset: 0x0008CE57
		internal TableItemStyle FooterStyleInternal
		{
			get
			{
				return this.footerStyle;
			}
		}

		/// <summary>Gets or sets the text displayed in the footer section of the column.</summary>
		/// <returns>The text displayed in the footer section of the column. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06002BBC RID: 11196 RVA: 0x0008EC60 File Offset: 0x0008CE60
		// (set) Token: 0x06002BBD RID: 11197 RVA: 0x0008EC8D File Offset: 0x0008CE8D
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("DataGridColumn_FooterText")]
		public virtual string FooterText
		{
			get
			{
				object obj = this.ViewState["FooterText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["FooterText"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the location of an image to display in the header section of the column.</summary>
		/// <returns>The location of an image to display in the header section of the column. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06002BBE RID: 11198 RVA: 0x0008ECA8 File Offset: 0x0008CEA8
		// (set) Token: 0x06002BBF RID: 11199 RVA: 0x0008ECD5 File Offset: 0x0008CED5
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[UrlProperty]
		[WebSysDescription("DataGridColumn_HeaderImageUrl")]
		public virtual string HeaderImageUrl
		{
			get
			{
				object obj = this.ViewState["HeaderImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["HeaderImageUrl"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets the style properties for the header section of the column.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains the style properties for the header section of the column. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" />.</returns>
		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06002BC0 RID: 11200 RVA: 0x0008ECEE File Offset: 0x0008CEEE
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("DataGridColumn_HeaderStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public virtual TableItemStyle HeaderStyle
		{
			get
			{
				if (this.headerStyle == null)
				{
					this.headerStyle = new TableItemStyle();
					if (this.IsTrackingViewState)
					{
						((IStateManager)this.headerStyle).TrackViewState();
					}
				}
				return this.headerStyle;
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06002BC1 RID: 11201 RVA: 0x0008ED1C File Offset: 0x0008CF1C
		internal TableItemStyle HeaderStyleInternal
		{
			get
			{
				return this.headerStyle;
			}
		}

		/// <summary>Gets or sets the text displayed in the header section of the column.</summary>
		/// <returns>The text displayed in the header section of the column. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06002BC2 RID: 11202 RVA: 0x0008ED24 File Offset: 0x0008CF24
		// (set) Token: 0x06002BC3 RID: 11203 RVA: 0x0008ED51 File Offset: 0x0008CF51
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("DataGridColumn_HeaderText")]
		public virtual string HeaderText
		{
			get
			{
				object obj = this.ViewState["HeaderText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["HeaderText"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets the style properties for the item cells of the column.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains the style properties for the item cells of the column. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" />.</returns>
		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06002BC4 RID: 11204 RVA: 0x0008ED6A File Offset: 0x0008CF6A
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("DataGridColumn_ItemStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public virtual TableItemStyle ItemStyle
		{
			get
			{
				if (this.itemStyle == null)
				{
					this.itemStyle = new TableItemStyle();
					if (this.IsTrackingViewState)
					{
						((IStateManager)this.itemStyle).TrackViewState();
					}
				}
				return this.itemStyle;
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06002BC5 RID: 11205 RVA: 0x0008ED98 File Offset: 0x0008CF98
		internal TableItemStyle ItemStyleInternal
		{
			get
			{
				return this.itemStyle;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control that the column is a member of.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.DataGrid" /> control that the column is a member of.</returns>
		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06002BC6 RID: 11206 RVA: 0x0008EDA0 File Offset: 0x0008CFA0
		protected DataGrid Owner
		{
			get
			{
				return this.owner;
			}
		}

		/// <summary>Gets or sets the name of the field or expression to pass to the <see cref="M:System.Web.UI.WebControls.DataGrid.OnSortCommand(System.Web.UI.WebControls.DataGridSortCommandEventArgs)" /> method when a column is selected for sorting.</summary>
		/// <returns>The name of the field to pass to <see cref="M:System.Web.UI.WebControls.DataGrid.OnSortCommand(System.Web.UI.WebControls.DataGridSortCommandEventArgs)" /> when a column is selected for sorting. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06002BC7 RID: 11207 RVA: 0x0008EDA8 File Offset: 0x0008CFA8
		// (set) Token: 0x06002BC8 RID: 11208 RVA: 0x0008EDD5 File Offset: 0x0008CFD5
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("DataGridColumn_SortExpression")]
		public virtual string SortExpression
		{
			get
			{
				object obj = this.ViewState["SortExpression"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["SortExpression"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.StateBag" /> object that allows a column derived from the <see cref="T:System.Web.UI.WebControls.DataGridColumn" /> class to store its properties.</summary>
		/// <returns>The <see cref="T:System.Web.UI.StateBag" /> for the <see cref="T:System.Web.UI.WebControls.DataGridColumn" />.</returns>
		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06002BC9 RID: 11209 RVA: 0x0008EDEE File Offset: 0x0008CFEE
		protected StateBag ViewState
		{
			get
			{
				return this.statebag;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the column is visible in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> if the column is visible in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06002BCA RID: 11210 RVA: 0x0008EDF8 File Offset: 0x0008CFF8
		// (set) Token: 0x06002BCB RID: 11211 RVA: 0x0008EE21 File Offset: 0x0008D021
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("DataGridColumn_Visible")]
		public bool Visible
		{
			get
			{
				object obj = this.ViewState["Visible"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["Visible"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Provides the base implementation to reset a column derived from the <see cref="T:System.Web.UI.WebControls.DataGridColumn" /> class to its initial state.</summary>
		// Token: 0x06002BCC RID: 11212 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void Initialize()
		{
		}

		/// <summary>Provides the base implementation to reset the specified cell from a column derived from the <see cref="T:System.Web.UI.WebControls.DataGridColumn" /> class to its initial state.</summary>
		/// <param name="cell">A <see cref="T:System.Web.UI.WebControls.TableCell" /> that represents the cell to reset. </param>
		/// <param name="columnIndex">The column number where the cell is located. </param>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> values. </param>
		// Token: 0x06002BCD RID: 11213 RVA: 0x0008EE40 File Offset: 0x0008D040
		public virtual void InitializeCell(TableCell cell, int columnIndex, ListItemType itemType)
		{
			if (itemType != ListItemType.Header)
			{
				if (itemType != ListItemType.Footer)
				{
					return;
				}
				string text = this.FooterText;
				if (text.Length == 0)
				{
					text = "&nbsp;";
				}
				cell.Text = text;
			}
			else
			{
				WebControl webControl = null;
				bool flag = true;
				string text2 = null;
				if (this.owner != null && !this.owner.AllowSorting)
				{
					flag = false;
				}
				if (flag)
				{
					text2 = this.SortExpression;
					if (text2.Length == 0)
					{
						flag = false;
					}
				}
				string headerImageUrl = this.HeaderImageUrl;
				if (headerImageUrl.Length != 0)
				{
					if (flag)
					{
						webControl = new ImageButton
						{
							ImageUrl = this.HeaderImageUrl,
							CommandName = "Sort",
							CommandArgument = text2,
							CausesValidation = false
						};
					}
					else
					{
						webControl = new Image
						{
							ImageUrl = headerImageUrl
						};
					}
				}
				else
				{
					string text3 = this.HeaderText;
					if (flag)
					{
						webControl = new DataGridLinkButton
						{
							Text = text3,
							CommandName = "Sort",
							CommandArgument = text2,
							CausesValidation = false
						};
					}
					else
					{
						if (text3.Length == 0)
						{
							text3 = "&nbsp;";
						}
						cell.Text = text3;
					}
				}
				if (webControl != null)
				{
					cell.Controls.Add(webControl);
					return;
				}
			}
		}

		/// <summary>Gets a value that determines whether the <see cref="T:System.Web.UI.WebControls.DataGridColumn" /> object is marked to save its state.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.DataGridColumn" /> is marked; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06002BCE RID: 11214 RVA: 0x0008EF68 File Offset: 0x0008D168
		protected bool IsTrackingViewState
		{
			get
			{
				return this.marked;
			}
		}

		/// <summary>Loads the state of the <see cref="T:System.Web.UI.WebControls.DataGridColumn" /> object.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that contains the saved state of the <see cref="T:System.Web.UI.WebControls.DataGridColumn" />. </param>
		// Token: 0x06002BCF RID: 11215 RVA: 0x0008EF70 File Offset: 0x0008D170
		protected virtual void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				if (array[0] != null)
				{
					((IStateManager)this.ViewState).LoadViewState(array[0]);
				}
				if (array[1] != null)
				{
					((IStateManager)this.ItemStyle).LoadViewState(array[1]);
				}
				if (array[2] != null)
				{
					((IStateManager)this.HeaderStyle).LoadViewState(array[2]);
				}
				if (array[3] != null)
				{
					((IStateManager)this.FooterStyle).LoadViewState(array[3]);
				}
			}
		}

		/// <summary>Causes tracking of view-state changes to the server control so they can be stored in the server control's <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		// Token: 0x06002BD0 RID: 11216 RVA: 0x0008EFD4 File Offset: 0x0008D1D4
		protected virtual void TrackViewState()
		{
			this.marked = true;
			((IStateManager)this.ViewState).TrackViewState();
			if (this.itemStyle != null)
			{
				((IStateManager)this.itemStyle).TrackViewState();
			}
			if (this.headerStyle != null)
			{
				((IStateManager)this.headerStyle).TrackViewState();
			}
			if (this.footerStyle != null)
			{
				((IStateManager)this.footerStyle).TrackViewState();
			}
		}

		/// <summary>Calls the <see cref="M:System.Web.UI.Design.WebControls.DataGridDesigner.OnColumnsChanged" /> method.</summary>
		// Token: 0x06002BD1 RID: 11217 RVA: 0x0008F02C File Offset: 0x0008D22C
		protected virtual void OnColumnChanged()
		{
			if (this.owner != null)
			{
				this.owner.OnColumnsChanged();
			}
		}

		/// <summary>Saves the current state of the <see cref="T:System.Web.UI.WebControls.DataGridColumn" /> object.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the saved state of the <see cref="T:System.Web.UI.WebControls.DataGridColumn" />.</returns>
		// Token: 0x06002BD2 RID: 11218 RVA: 0x0008F044 File Offset: 0x0008D244
		protected virtual object SaveViewState()
		{
			object obj = ((IStateManager)this.ViewState).SaveViewState();
			object obj2 = ((this.itemStyle != null) ? ((IStateManager)this.itemStyle).SaveViewState() : null);
			object obj3 = ((this.headerStyle != null) ? ((IStateManager)this.headerStyle).SaveViewState() : null);
			object obj4 = ((this.footerStyle != null) ? ((IStateManager)this.footerStyle).SaveViewState() : null);
			if (obj != null || obj2 != null || obj3 != null || obj4 != null)
			{
				return new object[] { obj, obj2, obj3, obj4 };
			}
			return null;
		}

		// Token: 0x06002BD3 RID: 11219 RVA: 0x0008F0C6 File Offset: 0x0008D2C6
		internal void SetOwner(DataGrid owner)
		{
			this.owner = owner;
		}

		/// <summary>Returns the string representation of the column.</summary>
		/// <returns>Returns <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x06002BD4 RID: 11220 RVA: 0x0002871A File Offset: 0x0002691A
		public override string ToString()
		{
			return string.Empty;
		}

		/// <summary>Gets a value that indicates whether the column is tracking view state changes.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.DataGridColumn" /> object is tracking its view-state changes; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06002BD5 RID: 11221 RVA: 0x0008F0CF File Offset: 0x0008D2CF
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		/// <summary>Loads previously saved state.</summary>
		/// <param name="state">An <see cref="T:System.Object" /> that represents the <see cref="T:System.Web.UI.WebControls.DataGridColumn" /> object to restore.</param>
		// Token: 0x06002BD6 RID: 11222 RVA: 0x0008F0D7 File Offset: 0x0008D2D7
		void IStateManager.LoadViewState(object state)
		{
			this.LoadViewState(state);
		}

		/// <summary>Starts tracking state changes.</summary>
		// Token: 0x06002BD7 RID: 11223 RVA: 0x0008F0E0 File Offset: 0x0008D2E0
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		/// <summary>Returns an object containing state changes.</summary>
		/// <returns>The <see cref="T:System.Object" /> that contains the view state changes.</returns>
		// Token: 0x06002BD8 RID: 11224 RVA: 0x0008F0E8 File Offset: 0x0008D2E8
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x04001F1C RID: 7964
		private DataGrid owner;

		// Token: 0x04001F1D RID: 7965
		private TableItemStyle itemStyle;

		// Token: 0x04001F1E RID: 7966
		private TableItemStyle headerStyle;

		// Token: 0x04001F1F RID: 7967
		private TableItemStyle footerStyle;

		// Token: 0x04001F20 RID: 7968
		private StateBag statebag;

		// Token: 0x04001F21 RID: 7969
		private bool marked;
	}
}
