using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a field that displays custom content in a data-bound control.</summary>
	// Token: 0x020004F3 RID: 1267
	public class TemplateField : DataControlField
	{
		/// <summary>Gets or sets the template for displaying the alternating items in a <see cref="T:System.Web.UI.WebControls.TemplateField" /> object.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" />-implemented object that contains the template for displaying the alternating items in a <see cref="T:System.Web.UI.WebControls.TemplateField" />. The default is <see langword="null" />, which indicates that this property is not set.</returns>
		// Token: 0x17001267 RID: 4711
		// (get) Token: 0x06003F16 RID: 16150 RVA: 0x000CA8EB File Offset: 0x000C8AEB
		// (set) Token: 0x06003F17 RID: 16151 RVA: 0x000CA8F3 File Offset: 0x000C8AF3
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateField_AlternatingItemTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(IDataItemContainer), BindingDirection.TwoWay)]
		public virtual ITemplate AlternatingItemTemplate
		{
			get
			{
				return this.alternatingItemTemplate;
			}
			set
			{
				this.alternatingItemTemplate = value;
				this.OnFieldChanged();
			}
		}

		/// <summary>Gets or sets a value that specifies whether the control validates client input.</summary>
		/// <returns>
		///     <see langword="true" /> if the control validates client input; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x06003F18 RID: 16152 RVA: 0x0008688C File Offset: 0x00084A8C
		// (set) Token: 0x06003F19 RID: 16153 RVA: 0x00086894 File Offset: 0x00084A94
		[WebCategory("Behavior")]
		[WebSysDescription("Control_ValidateRequestMode")]
		[DefaultValue(ValidateRequestMode.Inherit)]
		public new ValidateRequestMode ValidateRequestMode
		{
			get
			{
				return base.ValidateRequestMode;
			}
			set
			{
				base.ValidateRequestMode = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the value that the <see cref="T:System.Web.UI.WebControls.TemplateField" /> object is bound to should be converted to <see langword="null" /> if it is <see cref="F:System.String.Empty" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the value that the <see cref="T:System.Web.UI.WebControls.TemplateField" /> is bound to should be converted to <see langword="null" /> when it is <see cref="F:System.String.Empty" />; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x06003F1A RID: 16154 RVA: 0x000CA904 File Offset: 0x000C8B04
		// (set) Token: 0x06003F1B RID: 16155 RVA: 0x0008690D File Offset: 0x00084B0D
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("ImageField_ConvertEmptyStringToNull")]
		public virtual bool ConvertEmptyStringToNull
		{
			get
			{
				object obj = base.ViewState["ConvertEmptyStringToNull"];
				return obj == null || (bool)obj;
			}
			set
			{
				base.ViewState["ConvertEmptyStringToNull"] = value;
			}
		}

		/// <summary>Gets or sets the template for displaying an item in edit mode in a <see cref="T:System.Web.UI.WebControls.TemplateField" /> object.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" />-implemented object that contains the template for displaying an item in edit mode in a <see cref="T:System.Web.UI.WebControls.TemplateField" />. The default is <see langword="null" />, which indicates that this property is not set.</returns>
		// Token: 0x1700126A RID: 4714
		// (get) Token: 0x06003F1C RID: 16156 RVA: 0x000CA92D File Offset: 0x000C8B2D
		// (set) Token: 0x06003F1D RID: 16157 RVA: 0x000CA935 File Offset: 0x000C8B35
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateField_EditItemTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(IDataItemContainer), BindingDirection.TwoWay)]
		public virtual ITemplate EditItemTemplate
		{
			get
			{
				return this.editItemTemplate;
			}
			set
			{
				this.editItemTemplate = value;
				this.OnFieldChanged();
			}
		}

		/// <summary>Gets or sets the template for displaying the footer section of a <see cref="T:System.Web.UI.WebControls.TemplateField" /> object.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" />-implemented object that contains the template for displaying the footer section of a <see cref="T:System.Web.UI.WebControls.TemplateField" />. The default is <see langword="null" />, which indicates that this property is not set.</returns>
		// Token: 0x1700126B RID: 4715
		// (get) Token: 0x06003F1E RID: 16158 RVA: 0x000CA944 File Offset: 0x000C8B44
		// (set) Token: 0x06003F1F RID: 16159 RVA: 0x000CA94C File Offset: 0x000C8B4C
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateField_FooterTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(IDataItemContainer))]
		public virtual ITemplate FooterTemplate
		{
			get
			{
				return this.footerTemplate;
			}
			set
			{
				this.footerTemplate = value;
				this.OnFieldChanged();
			}
		}

		/// <summary>Gets or sets the template for displaying the header section of a <see cref="T:System.Web.UI.WebControls.TemplateField" /> object.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" />-implemented object that contains the template for displaying the header section of a <see cref="T:System.Web.UI.WebControls.TemplateField" /> in a data-bound control. The default is <see langword="null" />, which indicates that this property is not set.</returns>
		// Token: 0x1700126C RID: 4716
		// (get) Token: 0x06003F20 RID: 16160 RVA: 0x000CA95B File Offset: 0x000C8B5B
		// (set) Token: 0x06003F21 RID: 16161 RVA: 0x000CA963 File Offset: 0x000C8B63
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateField_HeaderTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(IDataItemContainer))]
		public virtual ITemplate HeaderTemplate
		{
			get
			{
				return this.headerTemplate;
			}
			set
			{
				this.headerTemplate = value;
				this.OnFieldChanged();
			}
		}

		/// <summary>Gets or sets the template for displaying an item in insert mode in a <see cref="T:System.Web.UI.WebControls.TemplateField" /> object.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" />-implemented object that contains the template for displaying an item in insert mode in a <see cref="T:System.Web.UI.WebControls.TemplateField" />. The default is <see langword="null" />, which indicates that this property is not set.</returns>
		// Token: 0x1700126D RID: 4717
		// (get) Token: 0x06003F22 RID: 16162 RVA: 0x000CA972 File Offset: 0x000C8B72
		// (set) Token: 0x06003F23 RID: 16163 RVA: 0x000CA97A File Offset: 0x000C8B7A
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateField_InsertItemTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(IDataItemContainer), BindingDirection.TwoWay)]
		public virtual ITemplate InsertItemTemplate
		{
			get
			{
				return this.insertItemTemplate;
			}
			set
			{
				this.insertItemTemplate = value;
				this.OnFieldChanged();
			}
		}

		/// <summary>Gets or sets the template for displaying an item in a data-bound control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" />-implemented object that contains the template for displaying an item in a <see cref="T:System.Web.UI.WebControls.TemplateField" />. The default is <see langword="null" />, which indicates that this property is not set.</returns>
		// Token: 0x1700126E RID: 4718
		// (get) Token: 0x06003F24 RID: 16164 RVA: 0x000CA989 File Offset: 0x000C8B89
		// (set) Token: 0x06003F25 RID: 16165 RVA: 0x000CA991 File Offset: 0x000C8B91
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateField_ItemTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(IDataItemContainer), BindingDirection.TwoWay)]
		public virtual ITemplate ItemTemplate
		{
			get
			{
				return this.itemTemplate;
			}
			set
			{
				this.itemTemplate = value;
				this.OnFieldChanged();
			}
		}

		/// <summary>Copies the properties of the current <see cref="T:System.Web.UI.WebControls.TemplateField" />-derived object to the specified <see cref="T:System.Web.UI.WebControls.DataControlField" /> object.</summary>
		/// <param name="newField">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> to copy the properties of the current <see cref="T:System.Web.UI.WebControls.TemplateField" /> to.</param>
		// Token: 0x06003F26 RID: 16166 RVA: 0x000CA9A0 File Offset: 0x000C8BA0
		protected override void CopyProperties(DataControlField newField)
		{
			((TemplateField)newField).ConvertEmptyStringToNull = this.ConvertEmptyStringToNull;
			((TemplateField)newField).AlternatingItemTemplate = this.AlternatingItemTemplate;
			((TemplateField)newField).ItemTemplate = this.ItemTemplate;
			((TemplateField)newField).FooterTemplate = this.FooterTemplate;
			((TemplateField)newField).EditItemTemplate = this.EditItemTemplate;
			((TemplateField)newField).HeaderTemplate = this.HeaderTemplate;
			((TemplateField)newField).InsertItemTemplate = this.InsertItemTemplate;
			base.CopyProperties(newField);
		}

		/// <summary>Creates a new <see cref="T:System.Web.UI.WebControls.TemplateField" /> object.</summary>
		/// <returns>Always returns a new <see cref="T:System.Web.UI.WebControls.TemplateField" />.</returns>
		// Token: 0x06003F27 RID: 16167 RVA: 0x000CAA2B File Offset: 0x000C8C2B
		protected override DataControlField CreateField()
		{
			return new TemplateField();
		}

		/// <summary>Extracts the value of the data control fields as specified by one or more two-way binding statements (<see langword="DataBind" />) from the current table cell and adds the values to the specified <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> collection.</summary>
		/// <param name="dictionary">An <see cref="T:System.Collections.Specialized.IOrderedDictionary" />.</param>
		/// <param name="cell">A <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> that contains the text or controls of the <see cref="T:System.Web.UI.WebControls.TemplateField" />.</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values.</param>
		/// <param name="includeReadOnly">
		///       <see langword="true" /> to indicate that the values of read-only fields are included in the <paramref name="dictionary" /> collection; otherwise, <see langword="false" />.</param>
		// Token: 0x06003F28 RID: 16168 RVA: 0x000CAA34 File Offset: 0x000C8C34
		public override void ExtractValuesFromCell(IOrderedDictionary dictionary, DataControlFieldCell cell, DataControlRowState rowState, bool includeReadOnly)
		{
			DataBoundControlHelper.ExtractValuesFromBindableControls(dictionary, cell);
			IBindableTemplate bindableTemplate = this.ItemTemplate as IBindableTemplate;
			if ((rowState & DataControlRowState.Alternate) != DataControlRowState.Normal && this.AlternatingItemTemplate != null)
			{
				bindableTemplate = this.AlternatingItemTemplate as IBindableTemplate;
			}
			if ((rowState & DataControlRowState.Edit) != DataControlRowState.Normal && this.EditItemTemplate != null)
			{
				bindableTemplate = this.EditItemTemplate as IBindableTemplate;
			}
			else if ((rowState & DataControlRowState.Insert) != DataControlRowState.Normal && this.InsertVisible)
			{
				if (this.InsertItemTemplate != null)
				{
					bindableTemplate = this.InsertItemTemplate as IBindableTemplate;
				}
				else if (this.EditItemTemplate != null)
				{
					bindableTemplate = this.EditItemTemplate as IBindableTemplate;
				}
			}
			if (bindableTemplate != null)
			{
				bool convertEmptyStringToNull = this.ConvertEmptyStringToNull;
				foreach (object obj in bindableTemplate.ExtractValues(cell.BindingContainer))
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					object value = dictionaryEntry.Value;
					if (convertEmptyStringToNull && value is string && ((string)value).Length == 0)
					{
						dictionary[dictionaryEntry.Key] = null;
					}
					else
					{
						dictionary[dictionaryEntry.Key] = value;
					}
				}
			}
		}

		/// <summary>Adds text or controls to a cell's controls collection.</summary>
		/// <param name="cell">A <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> that contains the text or controls of the <see cref="T:System.Web.UI.WebControls.DataControlField" />.</param>
		/// <param name="cellType">One of the <see cref="T:System.Web.UI.WebControls.DataControlCellType" /> values.</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values, specifying the state of the row that contains the <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" />.</param>
		/// <param name="rowIndex">The index of the row that the <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> is contained in.</param>
		// Token: 0x06003F29 RID: 16169 RVA: 0x000CAB5C File Offset: 0x000C8D5C
		public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
		{
			base.InitializeCell(cell, cellType, rowState, rowIndex);
			ITemplate template = null;
			switch (cellType)
			{
			case DataControlCellType.Header:
				template = this.headerTemplate;
				break;
			case DataControlCellType.Footer:
				template = this.footerTemplate;
				break;
			case DataControlCellType.DataCell:
				template = this.itemTemplate;
				if ((rowState & DataControlRowState.Edit) != DataControlRowState.Normal)
				{
					if (this.editItemTemplate != null)
					{
						template = this.editItemTemplate;
					}
				}
				else if ((rowState & DataControlRowState.Insert) != DataControlRowState.Normal)
				{
					if (this.insertItemTemplate != null)
					{
						template = this.insertItemTemplate;
					}
					else if (this.editItemTemplate != null)
					{
						template = this.editItemTemplate;
					}
				}
				else if ((rowState & DataControlRowState.Alternate) != DataControlRowState.Normal && this.alternatingItemTemplate != null)
				{
					template = this.alternatingItemTemplate;
				}
				break;
			}
			if (template != null)
			{
				cell.Text = string.Empty;
				template.InstantiateIn(cell);
				return;
			}
			if (cellType == DataControlCellType.DataCell)
			{
				cell.Text = "&nbsp;";
			}
		}

		/// <summary>Determines whether the controls contained in a <see cref="T:System.Web.UI.WebControls.TemplateField" /> object support page callbacks.</summary>
		/// <exception cref="T:System.NotSupportedException">The default implementation of this method is called. </exception>
		// Token: 0x06003F2A RID: 16170 RVA: 0x000CAC19 File Offset: 0x000C8E19
		public override void ValidateSupportsCallback()
		{
			throw new NotSupportedException(SR.GetString("TemplateField_CallbacksNotSupported", new object[] { base.Control.ID }));
		}

		// Token: 0x0400242C RID: 9260
		private ITemplate headerTemplate;

		// Token: 0x0400242D RID: 9261
		private ITemplate footerTemplate;

		// Token: 0x0400242E RID: 9262
		private ITemplate itemTemplate;

		// Token: 0x0400242F RID: 9263
		private ITemplate editItemTemplate;

		// Token: 0x04002430 RID: 9264
		private ITemplate alternatingItemTemplate;

		// Token: 0x04002431 RID: 9265
		private ITemplate insertItemTemplate;
	}
}
