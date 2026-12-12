using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	/// <summary>Serves as the base class for all data control field types, which represent a column of data in tabular data-bound controls such as <see cref="T:System.Web.UI.WebControls.DetailsView" /> and <see cref="T:System.Web.UI.WebControls.GridView" />.</summary>
	// Token: 0x020003B2 RID: 946
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[DefaultProperty("HeaderText")]
	public abstract class DataControlField : IStateManager, IDataSourceViewSchemaAccessor
	{
		// Token: 0x1400006A RID: 106
		// (add) Token: 0x06002D92 RID: 11666 RVA: 0x00094F40 File Offset: 0x00093140
		// (remove) Token: 0x06002D93 RID: 11667 RVA: 0x00094F78 File Offset: 0x00093178
		internal event EventHandler FieldChanged;

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataControlField" /> class.</summary>
		// Token: 0x06002D94 RID: 11668 RVA: 0x00094FAD File Offset: 0x000931AD
		protected DataControlField()
		{
			this._statebag = new StateBag();
			this._dataSourceViewSchema = null;
		}

		/// <summary>Gets or sets text that is rendered as the <see langword="AbbreviatedText" /> property value in some controls.</summary>
		/// <returns>A string that represents abbreviated text read by screen readers. The default value is an empty string ("").</returns>
		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x06002D95 RID: 11669 RVA: 0x00094FC8 File Offset: 0x000931C8
		// (set) Token: 0x06002D96 RID: 11670 RVA: 0x00094FF5 File Offset: 0x000931F5
		[Localizable(true)]
		[WebCategory("Accessibility")]
		[DefaultValue("")]
		[WebSysDescription("DataControlField_AccessibleHeaderText")]
		public virtual string AccessibleHeaderText
		{
			get
			{
				object obj = this.ViewState["AccessibleHeaderText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, this.ViewState["AccessibleHeaderText"]))
				{
					this.ViewState["AccessibleHeaderText"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets the style of any Web server controls contained by the <see cref="T:System.Web.UI.WebControls.DataControlField" /> object.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that governs the appearance of Web server controls contained by the field.</returns>
		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x06002D97 RID: 11671 RVA: 0x00095026 File Offset: 0x00093226
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("DataControlField_ControlStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public Style ControlStyle
		{
			get
			{
				if (this._controlStyle == null)
				{
					this._controlStyle = new Style();
					if (this.IsTrackingViewState)
					{
						((IStateManager)this._controlStyle).TrackViewState();
					}
				}
				return this._controlStyle;
			}
		}

		/// <summary>Gets or sets a value that specifies whether the control validates client input.</summary>
		/// <returns>
		///     <see langword="true" /> if the control validates client input; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x06002D98 RID: 11672 RVA: 0x00095054 File Offset: 0x00093254
		// (set) Token: 0x06002D99 RID: 11673 RVA: 0x0009507D File Offset: 0x0009327D
		protected internal virtual ValidateRequestMode ValidateRequestMode
		{
			get
			{
				object obj = this.ViewState["ValidateRequestMode"];
				if (obj != null)
				{
					return (ValidateRequestMode)obj;
				}
				return ValidateRequestMode.Inherit;
			}
			set
			{
				if (value < ValidateRequestMode.Inherit || value > ValidateRequestMode.Enabled)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (value != this.ValidateRequestMode)
				{
					this.ViewState["ValidateRequestMode"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x06002D9A RID: 11674 RVA: 0x000950B7 File Offset: 0x000932B7
		internal Style ControlStyleInternal
		{
			get
			{
				return this._controlStyle;
			}
		}

		/// <summary>Gets a reference to the data control that the <see cref="T:System.Web.UI.WebControls.DataControlField" /> object is associated with.</summary>
		/// <returns>The data control that owns the <see cref="T:System.Web.UI.WebControls.DataControlField" />.</returns>
		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x06002D9B RID: 11675 RVA: 0x000950BF File Offset: 0x000932BF
		protected Control Control
		{
			get
			{
				return this._control;
			}
		}

		/// <summary>Gets a value indicating whether a data control field is currently viewed in a design-time environment.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.DataControlField" /> is currently viewed in a design-time environment; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x06002D9C RID: 11676 RVA: 0x000950C7 File Offset: 0x000932C7
		protected bool DesignMode
		{
			get
			{
				return this._control != null && this._control.DesignMode;
			}
		}

		/// <summary>Gets or sets the style of the footer of the data control field.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that governs the appearance of the footer item of the <see cref="T:System.Web.UI.WebControls.DataControlField" />.</returns>
		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x06002D9D RID: 11677 RVA: 0x000950DE File Offset: 0x000932DE
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("DataControlField_FooterStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle FooterStyle
		{
			get
			{
				if (this._footerStyle == null)
				{
					this._footerStyle = new TableItemStyle();
					if (this.IsTrackingViewState)
					{
						((IStateManager)this._footerStyle).TrackViewState();
					}
				}
				return this._footerStyle;
			}
		}

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x06002D9E RID: 11678 RVA: 0x0009510C File Offset: 0x0009330C
		internal TableItemStyle FooterStyleInternal
		{
			get
			{
				return this._footerStyle;
			}
		}

		/// <summary>Gets or sets the text that is displayed in the footer item of a data control field.</summary>
		/// <returns>A string that is displayed in the footer item of the <see cref="T:System.Web.UI.WebControls.DataControlField" />.</returns>
		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x06002D9F RID: 11679 RVA: 0x00095114 File Offset: 0x00093314
		// (set) Token: 0x06002DA0 RID: 11680 RVA: 0x00095141 File Offset: 0x00093341
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("DataControlField_FooterText")]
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
				if (!object.Equals(value, this.ViewState["FooterText"]))
				{
					this.ViewState["FooterText"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the URL of an image that is displayed in the header item of a data control field.</summary>
		/// <returns>A string that represents a fully qualified or relative URL to an image that is displayed in the header item of the <see cref="T:System.Web.UI.WebControls.DataControlField" />.</returns>
		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x06002DA1 RID: 11681 RVA: 0x00095174 File Offset: 0x00093374
		// (set) Token: 0x06002DA2 RID: 11682 RVA: 0x000951A1 File Offset: 0x000933A1
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("DataControlField_HeaderImageUrl")]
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
				if (!object.Equals(value, this.ViewState["HeaderImageUrl"]))
				{
					this.ViewState["HeaderImageUrl"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the style of the header of the data control field.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that governs the appearance of the <see cref="T:System.Web.UI.WebControls.DataControlField" /> header item.</returns>
		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x06002DA3 RID: 11683 RVA: 0x000951D2 File Offset: 0x000933D2
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("DataControlField_HeaderStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle HeaderStyle
		{
			get
			{
				if (this._headerStyle == null)
				{
					this._headerStyle = new TableItemStyle();
					if (this.IsTrackingViewState)
					{
						((IStateManager)this._headerStyle).TrackViewState();
					}
				}
				return this._headerStyle;
			}
		}

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x06002DA4 RID: 11684 RVA: 0x00095200 File Offset: 0x00093400
		internal TableItemStyle HeaderStyleInternal
		{
			get
			{
				return this._headerStyle;
			}
		}

		/// <summary>Gets or sets the text that is displayed in the header item of a data control field.</summary>
		/// <returns>A string that is displayed in the header item of the <see cref="T:System.Web.UI.WebControls.DataControlField" />.</returns>
		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x06002DA5 RID: 11685 RVA: 0x00095208 File Offset: 0x00093408
		// (set) Token: 0x06002DA6 RID: 11686 RVA: 0x00095235 File Offset: 0x00093435
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("DataControlField_HeaderText")]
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
				if (!object.Equals(value, this.ViewState["HeaderText"]))
				{
					this.ViewState["HeaderText"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.DataControlField" /> object is visible when its parent data-bound control is in insert mode.</summary>
		/// <returns>
		///     <see langword="true" /> if the field is visible when its parent data-bound control is rendered in insert mode; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06002DA7 RID: 11687 RVA: 0x00095268 File Offset: 0x00093468
		// (set) Token: 0x06002DA8 RID: 11688 RVA: 0x00095294 File Offset: 0x00093494
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("DataControlField_InsertVisible")]
		public virtual bool InsertVisible
		{
			get
			{
				object obj = this.ViewState["InsertVisible"];
				return obj == null || (bool)obj;
			}
			set
			{
				object obj = this.ViewState["InsertVisible"];
				if (obj == null || value != (bool)obj)
				{
					this.ViewState["InsertVisible"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets the style of any text-based content displayed by a data control field.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that governs the appearance of text displayed in a <see cref="T:System.Web.UI.WebControls.DataControlField" />.</returns>
		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x06002DA9 RID: 11689 RVA: 0x000952DA File Offset: 0x000934DA
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("DataControlField_ItemStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle ItemStyle
		{
			get
			{
				if (this._itemStyle == null)
				{
					this._itemStyle = new TableItemStyle();
					if (this.IsTrackingViewState)
					{
						((IStateManager)this._itemStyle).TrackViewState();
					}
				}
				return this._itemStyle;
			}
		}

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x06002DAA RID: 11690 RVA: 0x00095308 File Offset: 0x00093508
		internal TableItemStyle ItemStyleInternal
		{
			get
			{
				return this._itemStyle;
			}
		}

		/// <summary>Gets or sets a value indicating whether the header item of a data control field is rendered.</summary>
		/// <returns>
		///     <see langword="true" /> if the header item of the <see cref="T:System.Web.UI.WebControls.DataControlField" /> is rendered; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06002DAB RID: 11691 RVA: 0x00095310 File Offset: 0x00093510
		// (set) Token: 0x06002DAC RID: 11692 RVA: 0x0009533C File Offset: 0x0009353C
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("DataControlField_ShowHeader")]
		public virtual bool ShowHeader
		{
			get
			{
				object obj = this.ViewState["ShowHeader"];
				return obj == null || (bool)obj;
			}
			set
			{
				object obj = this.ViewState["ShowHeader"];
				if (obj == null || (bool)obj != value)
				{
					this.ViewState["ShowHeader"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets a sort expression that is used by a data source control to sort data.</summary>
		/// <returns>A sort expression that is used by a data source control to sort data. The default value is an empty string ("").</returns>
		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06002DAD RID: 11693 RVA: 0x00095384 File Offset: 0x00093584
		// (set) Token: 0x06002DAE RID: 11694 RVA: 0x000953B1 File Offset: 0x000935B1
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebSysDescription("DataControlField_SortExpression")]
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
				if (!object.Equals(value, this.ViewState["SortExpression"]))
				{
					this.ViewState["SortExpression"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets a dictionary of state information that allows you to save and restore the view state of a <see cref="T:System.Web.UI.WebControls.DataControlField" /> object across multiple requests for the same page.</summary>
		/// <returns>An instance of <see cref="T:System.Web.UI.StateBag" /> that contains the <see cref="T:System.Web.UI.WebControls.DataControlField" /> view-state information.</returns>
		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06002DAF RID: 11695 RVA: 0x000953E2 File Offset: 0x000935E2
		protected StateBag ViewState
		{
			get
			{
				return this._statebag;
			}
		}

		/// <summary>Gets or sets a value indicating whether a data control field is rendered.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.DataControlField" /> is rendered; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06002DB0 RID: 11696 RVA: 0x000953EC File Offset: 0x000935EC
		// (set) Token: 0x06002DB1 RID: 11697 RVA: 0x00095418 File Offset: 0x00093618
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("DataControlField_Visible")]
		public bool Visible
		{
			get
			{
				object obj = this.ViewState["Visible"];
				return obj == null || (bool)obj;
			}
			set
			{
				object obj = this.ViewState["Visible"];
				if (obj == null || value != (bool)obj)
				{
					this.ViewState["Visible"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Creates a duplicate copy of the current <see cref="T:System.Web.UI.WebControls.DataControlField" />-derived object.</summary>
		/// <returns>A duplicate copy of the current <see cref="T:System.Web.UI.WebControls.DataControlField" />.</returns>
		// Token: 0x06002DB2 RID: 11698 RVA: 0x00095460 File Offset: 0x00093660
		protected internal DataControlField CloneField()
		{
			DataControlField dataControlField = this.CreateField();
			this.CopyProperties(dataControlField);
			return dataControlField;
		}

		/// <summary>Copies the properties of the current <see cref="T:System.Web.UI.WebControls.DataControlField" />-derived object to the specified <see cref="T:System.Web.UI.WebControls.DataControlField" /> object.</summary>
		/// <param name="newField">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> to which to copy the properties of the current <see cref="T:System.Web.UI.WebControls.DataControlField" />.</param>
		// Token: 0x06002DB3 RID: 11699 RVA: 0x0009547C File Offset: 0x0009367C
		protected virtual void CopyProperties(DataControlField newField)
		{
			newField.AccessibleHeaderText = this.AccessibleHeaderText;
			newField.ControlStyle.CopyFrom(this.ControlStyle);
			newField.FooterStyle.CopyFrom(this.FooterStyle);
			newField.HeaderStyle.CopyFrom(this.HeaderStyle);
			newField.ItemStyle.CopyFrom(this.ItemStyle);
			newField.FooterText = this.FooterText;
			newField.HeaderImageUrl = this.HeaderImageUrl;
			newField.HeaderText = this.HeaderText;
			newField.InsertVisible = this.InsertVisible;
			newField.ShowHeader = this.ShowHeader;
			newField.SortExpression = this.SortExpression;
			newField.Visible = this.Visible;
			newField.ValidateRequestMode = this.ValidateRequestMode;
		}

		/// <summary>When overridden in a derived class, creates an empty <see cref="T:System.Web.UI.WebControls.DataControlField" />-derived object.</summary>
		/// <returns>An empty <see cref="T:System.Web.UI.WebControls.DataControlField" />-derived object.</returns>
		// Token: 0x06002DB4 RID: 11700
		protected abstract DataControlField CreateField();

		/// <summary>Extracts the value of the data control field from the current table cell and adds the value to the specified <see cref="T:System.Collections.IDictionary" /> collection.</summary>
		/// <param name="dictionary">An <see cref="T:System.Collections.Specialized.IOrderedDictionary" />.</param>
		/// <param name="cell">A <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> that contains the text or controls of the <see cref="T:System.Web.UI.WebControls.DataControlField" />.</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values.</param>
		/// <param name="includeReadOnly">
		///       <see langword="true" /> to indicate that the values of read-only fields are included in the <paramref name="dictionary" /> collection; otherwise, <see langword="false" />.</param>
		// Token: 0x06002DB5 RID: 11701 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void ExtractValuesFromCell(IOrderedDictionary dictionary, DataControlFieldCell cell, DataControlRowState rowState, bool includeReadOnly)
		{
		}

		/// <summary>Performs basic instance initialization for a data control field.</summary>
		/// <param name="sortingEnabled">A value that indicates whether the control supports the sorting of columns of data.</param>
		/// <param name="control">The data control that owns the <see cref="T:System.Web.UI.WebControls.DataControlField" />.</param>
		/// <returns>Always returns <see langword="false" />.</returns>
		// Token: 0x06002DB6 RID: 11702 RVA: 0x00095539 File Offset: 0x00093739
		public virtual bool Initialize(bool sortingEnabled, Control control)
		{
			this._sortingEnabled = sortingEnabled;
			this._control = control;
			return false;
		}

		/// <summary>Adds text or controls to a cell's controls collection.</summary>
		/// <param name="cell">A <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> that contains the text or controls of the <see cref="T:System.Web.UI.WebControls.DataControlField" />.</param>
		/// <param name="cellType">One of the <see cref="T:System.Web.UI.WebControls.DataControlCellType" /> values.</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values, specifying the state of the row that contains the <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" />.</param>
		/// <param name="rowIndex">The index of the row that the <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> is contained in.</param>
		// Token: 0x06002DB7 RID: 11703 RVA: 0x0009554C File Offset: 0x0009374C
		public virtual void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
		{
			if (cellType != DataControlCellType.Header)
			{
				if (cellType != DataControlCellType.Footer)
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
				string sortExpression = this.SortExpression;
				bool flag = this._sortingEnabled && sortExpression.Length > 0;
				string headerImageUrl = this.HeaderImageUrl;
				string text2 = this.HeaderText;
				if (headerImageUrl.Length != 0)
				{
					if (flag)
					{
						IPostBackContainer postBackContainer = this._control as IPostBackContainer;
						ImageButton imageButton;
						if (postBackContainer != null)
						{
							imageButton = new DataControlImageButton(postBackContainer);
							((DataControlImageButton)imageButton).EnableCallback(null);
						}
						else
						{
							imageButton = new ImageButton();
						}
						imageButton.ImageUrl = this.HeaderImageUrl;
						imageButton.CommandName = "Sort";
						imageButton.CommandArgument = sortExpression;
						if (!(imageButton is DataControlImageButton))
						{
							imageButton.CausesValidation = false;
						}
						imageButton.AlternateText = text2;
						webControl = imageButton;
					}
					else
					{
						Image image = new Image();
						image.ImageUrl = headerImageUrl;
						webControl = image;
						image.AlternateText = text2;
					}
				}
				else if (flag)
				{
					IPostBackContainer postBackContainer2 = this._control as IPostBackContainer;
					LinkButton linkButton;
					if (postBackContainer2 != null)
					{
						linkButton = new DataControlLinkButton(postBackContainer2);
						((DataControlLinkButton)linkButton).EnableCallback(null);
					}
					else
					{
						linkButton = new LinkButton();
					}
					linkButton.Text = text2;
					linkButton.CommandName = "Sort";
					linkButton.CommandArgument = sortExpression;
					if (!(linkButton is DataControlLinkButton))
					{
						linkButton.CausesValidation = false;
					}
					webControl = linkButton;
				}
				else
				{
					if (text2.Length == 0)
					{
						text2 = "&nbsp;";
					}
					cell.Text = text2;
				}
				if (webControl != null)
				{
					cell.Controls.Add(webControl);
					return;
				}
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.DataControlField" /> object is saving changes to its view state.</summary>
		/// <returns>
		///     <see langword="true" /> if the data source view is marked to save its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x06002DB8 RID: 11704 RVA: 0x000956DD File Offset: 0x000938DD
		protected bool IsTrackingViewState
		{
			get
			{
				return this._trackViewState;
			}
		}

		/// <summary>Restores the data source view's previously saved view state.</summary>
		/// <param name="savedState">An object that represents the <see cref="T:System.Web.UI.WebControls.DataControlField" /> state to restore.</param>
		// Token: 0x06002DB9 RID: 11705 RVA: 0x000956E8 File Offset: 0x000938E8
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

		/// <summary>Raises the <see langword="FieldChanged" /> event.</summary>
		// Token: 0x06002DBA RID: 11706 RVA: 0x0009574B File Offset: 0x0009394B
		protected virtual void OnFieldChanged()
		{
			if (this.FieldChanged != null)
			{
				this.FieldChanged(this, EventArgs.Empty);
			}
		}

		/// <summary>Saves the changes made to the <see cref="T:System.Web.UI.WebControls.DataControlField" /> view state since the time the page was posted back to the server.</summary>
		/// <returns>The object that contains the changes to the <see cref="T:System.Web.UI.WebControls.DataControlField" /> view state. If there is no view state associated with the object, this method returns <see langword="null" />.</returns>
		// Token: 0x06002DBB RID: 11707 RVA: 0x00095768 File Offset: 0x00093968
		protected virtual object SaveViewState()
		{
			object obj = ((IStateManager)this.ViewState).SaveViewState();
			object obj2 = ((this._itemStyle != null) ? ((IStateManager)this._itemStyle).SaveViewState() : null);
			object obj3 = ((this._headerStyle != null) ? ((IStateManager)this._headerStyle).SaveViewState() : null);
			object obj4 = ((this._footerStyle != null) ? ((IStateManager)this._footerStyle).SaveViewState() : null);
			object obj5 = ((this._controlStyle != null) ? ((IStateManager)this._controlStyle).SaveViewState() : null);
			if (obj != null || obj2 != null || obj3 != null || obj4 != null || obj5 != null)
			{
				return new object[] { obj, obj2, obj3, obj4, obj5 };
			}
			return null;
		}

		// Token: 0x06002DBC RID: 11708 RVA: 0x0009580C File Offset: 0x00093A0C
		internal void SetDirty()
		{
			this._statebag.SetDirty(true);
			if (this._itemStyle != null)
			{
				this._itemStyle.SetDirty();
			}
			if (this._headerStyle != null)
			{
				this._headerStyle.SetDirty();
			}
			if (this._footerStyle != null)
			{
				this._footerStyle.SetDirty();
			}
			if (this._controlStyle != null)
			{
				this._controlStyle.SetDirty();
			}
		}

		/// <summary>Returns a string that represents this <see cref="T:System.Web.UI.WebControls.DataControlField" /> object.</summary>
		/// <returns>A string that represents this <see cref="T:System.Web.UI.WebControls.DataControlField" />.</returns>
		// Token: 0x06002DBD RID: 11709 RVA: 0x00095874 File Offset: 0x00093A74
		public override string ToString()
		{
			string text = this.HeaderText.Trim();
			if (text.Length <= 0)
			{
				return base.GetType().Name;
			}
			return text;
		}

		/// <summary>Causes the <see cref="T:System.Web.UI.WebControls.DataControlField" /> object to track changes to its view state so they can be stored in the control's <see cref="P:System.Web.UI.WebControls.DataControlField.ViewState" /> property and persisted across requests for the same page.</summary>
		// Token: 0x06002DBE RID: 11710 RVA: 0x000958A4 File Offset: 0x00093AA4
		protected virtual void TrackViewState()
		{
			this._trackViewState = true;
			((IStateManager)this.ViewState).TrackViewState();
			if (this._itemStyle != null)
			{
				((IStateManager)this._itemStyle).TrackViewState();
			}
			if (this._headerStyle != null)
			{
				((IStateManager)this._headerStyle).TrackViewState();
			}
			if (this._footerStyle != null)
			{
				((IStateManager)this._footerStyle).TrackViewState();
			}
			if (this._controlStyle != null)
			{
				((IStateManager)this._controlStyle).TrackViewState();
			}
		}

		/// <summary>When overridden in a derived class, signals that the controls contained by a field support callbacks.</summary>
		/// <exception cref="T:System.NotSupportedException">The method is called on a default instance of the <see cref="T:System.Web.UI.WebControls.DataControlField" /> class.</exception>
		// Token: 0x06002DBF RID: 11711 RVA: 0x0009590F File Offset: 0x00093B0F
		public virtual void ValidateSupportsCallback()
		{
			throw new NotSupportedException(SR.GetString("DataControlField_CallbacksNotSupported", new object[] { this.Control.ID }));
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.DataControlField" /> object is saving changes to its view state.</summary>
		/// <returns>
		///     <see langword="true" /> to indicate that the <see cref="T:System.Web.UI.WebControls.DataControlField" /> is saving changes to its view state; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06002DC0 RID: 11712 RVA: 0x00095934 File Offset: 0x00093B34
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		/// <summary>Restores the data control field's previously saved view state.</summary>
		/// <param name="state">An <see cref="T:System.Object" /> that contains the saved view state values for the control.</param>
		// Token: 0x06002DC1 RID: 11713 RVA: 0x0009593C File Offset: 0x00093B3C
		void IStateManager.LoadViewState(object state)
		{
			this.LoadViewState(state);
		}

		/// <summary>Causes the <see cref="T:System.Web.UI.WebControls.DataControlField" /> object to track changes to its view state so they can be stored in the control's <see cref="P:System.Web.UI.WebControls.DataControlField.ViewState" /> property and persisted across requests for the same page.</summary>
		// Token: 0x06002DC2 RID: 11714 RVA: 0x00095945 File Offset: 0x00093B45
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		/// <summary>Saves the changes made to the <see cref="T:System.Web.UI.WebControls.DataControlField" /> view state since the time the page was posted back to the server.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the saved view state values for the control.</returns>
		// Token: 0x06002DC3 RID: 11715 RVA: 0x0009594D File Offset: 0x00093B4D
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		/// <summary>Gets or sets the schema associated with this <see cref="T:System.Web.UI.WebControls.DataControlField" /> object.</summary>
		/// <returns>The schema associated with this <see cref="T:System.Web.UI.WebControls.DataControlField" />.</returns>
		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x06002DC4 RID: 11716 RVA: 0x00095955 File Offset: 0x00093B55
		// (set) Token: 0x06002DC5 RID: 11717 RVA: 0x0009595D File Offset: 0x00093B5D
		object IDataSourceViewSchemaAccessor.DataSourceViewSchema
		{
			get
			{
				return this._dataSourceViewSchema;
			}
			set
			{
				this._dataSourceViewSchema = value;
			}
		}

		// Token: 0x04001FA3 RID: 8099
		private TableItemStyle _itemStyle;

		// Token: 0x04001FA4 RID: 8100
		private TableItemStyle _headerStyle;

		// Token: 0x04001FA5 RID: 8101
		private TableItemStyle _footerStyle;

		// Token: 0x04001FA6 RID: 8102
		private Style _controlStyle;

		// Token: 0x04001FA7 RID: 8103
		private StateBag _statebag;

		// Token: 0x04001FA8 RID: 8104
		private bool _trackViewState;

		// Token: 0x04001FA9 RID: 8105
		private bool _sortingEnabled;

		// Token: 0x04001FAA RID: 8106
		private Control _control;

		// Token: 0x04001FAB RID: 8107
		private object _dataSourceViewSchema;
	}
}
