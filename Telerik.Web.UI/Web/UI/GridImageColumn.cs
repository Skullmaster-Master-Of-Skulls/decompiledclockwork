using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Design;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Each cell in a GridImageColumn contains an image. To specify the image url of that image, you can do one of the following:
	/// - Set the ImageUrl property to a static value. When you use this method, every image appears the same in the entire column.
	/// - Set the DataImageUrlFields property to a field in the source that can be used to supply the image path and format it by 
	/// setting the DataImageUrlFormatString property. You can specify multiple fields if the image url is determined by more 
	/// than one field in the database.
	/// - Set the DataAlternateTextField property to specify by which field in the grid source the column will be sorted/filtered. 
	/// For the filtering you must also set explicitly the DataType property of the column to the type of the field specified 
	/// through the DataAlternateTextField property (System.String in the common case). You can also apply format using the 
	/// DataAlternateTextFormatString property.
	/// </summary>
	// Token: 0x020018FB RID: 6395
	public class GridImageColumn : GridColumn, IGridDataColumn
	{
		/// <summary>
		/// Gets or sets a string, representing a comma-separated enumeration of DataFields
		/// from the data source, which will form the url of the image which will be shown.
		/// </summary>
		/// <value>
		/// A <strong><em>string</em></strong>, representing a comma-separated enumeration
		/// of DataFields from the data source, which will form the url of the image which
		/// will be shown.
		/// </value>
		// Token: 0x17004A3D RID: 19005
		// (get) Token: 0x0600F6A3 RID: 63139 RVA: 0x0037F774 File Offset: 0x0037D974
		// (set) Token: 0x0600F6A4 RID: 63140 RVA: 0x0037F7A2 File Offset: 0x0037D9A2
		[Category("Data")]
		[NotifyParentProperty(true)]
		[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
		[TypeConverter(typeof(GridStringArrayConverter))]
		[DefaultValue("")]
		[Description("ImageColumn_DataImageUrlFields")]
		public virtual string[] DataImageUrlFields
		{
			get
			{
				object obj = base.ViewState["DataImageUrlFields"];
				if (obj != null)
				{
					return (string[])obj;
				}
				return new string[0];
			}
			set
			{
				base.ViewState["DataImageUrlFields"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>
		/// Gets or sets a string, specifying the FormatString of the DataNavigateURL.
		/// Essentially, the DataNavigateUrlFormatString property sets the formatting for the url
		/// string of the image.
		/// </summary>
		/// <value>
		/// A <strong><em>string</em></strong>, specifying the FormatString of the
		/// DataNavigateURL.
		/// </value>
		// Token: 0x17004A3E RID: 19006
		// (get) Token: 0x0600F6A5 RID: 63141 RVA: 0x0037F7BC File Offset: 0x0037D9BC
		// (set) Token: 0x0600F6A6 RID: 63142 RVA: 0x0037F7E9 File Offset: 0x0037D9E9
		[Category("Data")]
		[Description("The formatting applied to the value bound to the NavigateUrl property.")]
		[Localizable(true)]
		[NotifyParentProperty(true)]
		[DefaultValue("")]
		public virtual string DataImageUrlFormatString
		{
			get
			{
				object obj = base.ViewState["DataImageUrlFormatString"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["DataImageUrlFormatString"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>
		/// Gets or sets a string, specifying the url, from which the image should be
		/// retrieved. This property will be honored only if the DataImageUrlFields are
		/// not set. If either DataImageUrlFields are set, they will override the
		/// ImageUrl property.
		/// </summary>
		/// <value>
		/// A <strong><em>string</em></strong>, specifying the url, from which the image,
		/// should be loaded.
		/// </value>
		// Token: 0x17004A3F RID: 19007
		// (get) Token: 0x0600F6A7 RID: 63143 RVA: 0x0037F804 File Offset: 0x0037DA04
		// (set) Token: 0x0600F6A8 RID: 63144 RVA: 0x0037F831 File Offset: 0x0037DA31
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[Localizable(true)]
		[Description("ImageColumn_ImageUrl")]
		[Editor("Telerik.Web.Design.GridUrlImageColumnEditorForm, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[UrlProperty("*.gif;*.jpg;*.jpeg;*.bmp;*.wmf;*.png")]
		[Category("Behavior")]
		public virtual string ImageUrl
		{
			get
			{
				object obj = base.ViewState["ImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["ImageUrl"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x0600F6A9 RID: 63145 RVA: 0x0037F84C File Offset: 0x0037DA4C
		protected virtual string FormatDataImageUrlValue(object[] dataUrlValues)
		{
			for (int i = 0; i < dataUrlValues.Length; i++)
			{
				if (dataUrlValues[i] == null || dataUrlValues[i] == DBNull.Value)
				{
					dataUrlValues[i] = string.Empty;
				}
			}
			string dataImageUrlFormatString = this.DataImageUrlFormatString;
			if (dataImageUrlFormatString.Length == 0)
			{
				return dataUrlValues[0].ToString();
			}
			string text = string.Empty;
			try
			{
				text = string.Format(dataImageUrlFormatString, dataUrlValues);
			}
			catch (Exception)
			{
				throw new FormatException("Illegal DataNavigateUrlFormatString for column: " + this.UniqueName);
			}
			return text;
		}

		// Token: 0x0600F6AA RID: 63146 RVA: 0x0037F8D0 File Offset: 0x0037DAD0
		protected virtual string FormatDataAlternativeTextValue(object dataTextValue)
		{
			string empty = string.Empty;
			if (dataTextValue == null || dataTextValue == DBNull.Value)
			{
				return empty;
			}
			string dataAlternateTextFormatString = this.DataAlternateTextFormatString;
			if (dataAlternateTextFormatString.Length == 0)
			{
				return dataTextValue.ToString();
			}
			return string.Format(dataAlternateTextFormatString, dataTextValue);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600F6AB RID: 63147 RVA: 0x0037F90D File Offset: 0x0037DB0D
		public override void Initialize()
		{
			base.Initialize();
			this._urlFieldsDesc = new PropertyDescriptorCollection(new PropertyDescriptor[0]);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600F6AC RID: 63148 RVA: 0x0037F928 File Offset: 0x0037DB28
		public override void InitializeCell(TableCell cell, int columnIndex, GridItem inItem)
		{
			base.InitializeCell(cell, columnIndex, inItem);
			if (inItem.IsDataBound)
			{
				Image image = new Image();
				image.ID = string.Format("img{0}", this.UniqueName);
				image.ImageUrl = this.ImageUrl;
				image.AlternateText = this.AlternateText;
				image.ToolTip = this.AlternateText;
				image.ImageAlign = this.ImageAlign;
				image.Width = this.ImageWidth;
				image.Height = this.ImageHeight;
				if (this.DataImageUrlFields.Length != 0 || this.DataAlternateTextField.Length != 0)
				{
					image.DataBinding += this.OnDataBindColumn;
				}
				cell.Controls.Add(image);
			}
		}

		// Token: 0x0600F6AD RID: 63149 RVA: 0x0037F9E4 File Offset: 0x0037DBE4
		protected virtual void OnDataBindColumn(object sender, EventArgs e)
		{
			Image image = (Image)sender;
			GridItem bindingParentItem = GridColumn.GetBindingParentItem(image);
			object dataItem = bindingParentItem.DataItem;
			object obj = null;
			PropertyDescriptorCollection propertyDescriptorCollection = null;
			bool flag = this._textFieldDesc != null && this._textFieldDesc.ComponentType.FullName != dataItem.GetType().FullName;
			if (this._textFieldDesc == null || flag || this._urlFieldsDesc == null)
			{
				propertyDescriptorCollection = TypeDescriptor.GetProperties(dataItem);
			}
			if (this._textFieldDesc == null || flag)
			{
				string dataAlternateTextField = this.DataAlternateTextField;
				if (dataAlternateTextField.Length != 0)
				{
					if (propertyDescriptorCollection != null)
					{
						this._textFieldDesc = propertyDescriptorCollection.Find(dataAlternateTextField, true);
					}
					if (this._textFieldDesc == null && !base.DesignMode)
					{
						obj = this.ExtractPropertyValue(dataItem, dataAlternateTextField);
					}
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (this._urlFieldsDesc != null && this.DataImageUrlFields.Length > 0)
			{
				ArrayList arrayList = new ArrayList(this.DataImageUrlFields);
				foreach (object obj2 in arrayList)
				{
					string text = (string)obj2;
					if (text.Length != 0)
					{
						PropertyDescriptor propertyDescriptor = this._urlFieldsDesc.Find(text, true);
						if (propertyDescriptor != null && dataItem != null && propertyDescriptor.ComponentType.FullName != dataItem.GetType().FullName)
						{
							propertyDescriptor = TypeDescriptor.GetProperties(dataItem).Find(text, true);
						}
						if (propertyDescriptor == null || flag)
						{
							if (propertyDescriptorCollection != null)
							{
								propertyDescriptor = propertyDescriptorCollection.Find(text, true);
								if (propertyDescriptor != null)
								{
									this._urlFieldsDesc.Add(propertyDescriptor);
									dictionary.Add(text, propertyDescriptor);
								}
							}
						}
						else
						{
							dictionary.Add(text, propertyDescriptor);
						}
						if (propertyDescriptor == null && !base.DesignMode && !string.IsNullOrEmpty(text))
						{
							object obj3 = this.ExtractPropertyValue(dataItem, text);
							dictionary.Add(text, obj3);
						}
					}
				}
			}
			if (this._textFieldDesc != null)
			{
				object value = this._textFieldDesc.GetValue(dataItem);
				image.AlternateText = this.FormatDataAlternativeTextValue(value);
				image.ToolTip = image.AlternateText;
			}
			else if (this._textFieldDesc == null && !base.DesignMode && obj != null)
			{
				image.AlternateText = this.FormatDataAlternativeTextValue(obj);
				image.ToolTip = image.AlternateText;
			}
			else if (base.DesignMode && this.DataAlternateTextField.Length != 0)
			{
				image.AlternateText = "GridImageColumn";
			}
			if (dictionary.Count > 0)
			{
				object[] array = new object[dictionary.Count];
				int num = 0;
				foreach (string text2 in this.DataImageUrlFields)
				{
					if (dictionary.ContainsKey(text2) && dataItem != null)
					{
						if (dictionary[text2] is PropertyDescriptor)
						{
							array[num] = ((PropertyDescriptor)dictionary[text2]).GetValue(dataItem);
						}
						else
						{
							array[num] = dictionary[text2];
						}
					}
					num++;
				}
				image.ImageUrl = this.FormatDataImageUrlValue(array);
				return;
			}
			if (base.DesignMode && this.DataImageUrlFields.Length != 0)
			{
				image.ImageUrl = "url";
			}
		}

		// Token: 0x0600F6AE RID: 63150 RVA: 0x0037FD14 File Offset: 0x0037DF14
		private object ExtractPropertyValue(object obj1, string dataFieldName)
		{
			object obj2 = null;
			if (!string.IsNullOrEmpty(dataFieldName))
			{
				if (dataFieldName.IndexOf(".") > -1)
				{
					try
					{
						return DataBinder.Eval(obj1, dataFieldName);
					}
					catch
					{
						if (!GridBaseDataList.IsBindableType(obj1.GetType()))
						{
							obj2 = null;
						}
						return obj2;
					}
				}
				try
				{
					obj2 = DataBinder.GetPropertyValue(obj1, dataFieldName);
				}
				catch
				{
					try
					{
						obj2 = DataBinder.Eval(obj1, dataFieldName);
					}
					catch
					{
						if (!GridBaseDataList.IsBindableType(obj1.GetType()))
						{
							obj2 = null;
						}
					}
				}
			}
			return obj2;
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600F6AF RID: 63151 RVA: 0x0037FDA8 File Offset: 0x0037DFA8
		public override void PrepareCell(TableCell cell, GridItem item)
		{
			base.PrepareCell(cell, item);
			if (item is GridDataItem && cell.Controls.Count > 0 && cell.Controls[0] is Image && string.IsNullOrEmpty((cell.Controls[0] as Image).ImageUrl))
			{
				cell.Controls.Add(new LiteralControl("&nbsp;"));
			}
		}

		/// <summary>
		/// This method should be used in case you develop your own column. It returns true
		/// if the column supports filtering.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600F6B0 RID: 63152 RVA: 0x0037FE18 File Offset: 0x0037E018
		public override bool SupportsFiltering()
		{
			return this.AllowFiltering;
		}

		// Token: 0x0600F6B1 RID: 63153 RVA: 0x0037FE20 File Offset: 0x0037E020
		protected override string GetFilterDataField()
		{
			return this.DataAlternateTextField;
		}

		/// <summary>
		/// Calculate the default Group-by expression based on the settings of the
		/// <strong>DataField</strong> (if available)
		/// </summary>
		/// <remarks>
		/// For example, if a column's DataField is ProductType the default group-by expression will be:
		/// 'ProductType Group By ProductType'
		/// </remarks>
		/// <returns></returns>
		// Token: 0x0600F6B2 RID: 63154 RVA: 0x0037FE28 File Offset: 0x0037E028
		public override string GetDefaultGroupByExpression()
		{
			return this.DataAlternateTextField + " Group By " + this.DataAlternateTextField;
		}

		/// <summary>
		/// This method returns true if the column is bound to the specified field
		/// name.
		/// </summary>
		/// <param name="name">The name of the DataField, which will be checked.</param>
		/// <returns></returns>
		// Token: 0x0600F6B3 RID: 63155 RVA: 0x0037FE40 File Offset: 0x0037E040
		public override bool IsBoundToFieldName(string name)
		{
			if (string.IsNullOrEmpty(this.DataAlternateTextField))
			{
				return this.IsBoundToFieldName(this.DataImageUrlFields, name);
			}
			return string.Compare(this.DataAlternateTextField, name, true) == 0;
		}

		/// <summary>
		/// Determines whether [is bound to field name] [the specified URL fields].
		/// </summary>
		/// <param name="urlFields">The URL fields.</param>
		/// <param name="name">The name.</param>
		/// <returns></returns>
		// Token: 0x0600F6B4 RID: 63156 RVA: 0x0037FE70 File Offset: 0x0037E070
		public bool IsBoundToFieldName(string[] urlFields, string name)
		{
			bool flag = false;
			for (int i = 0; i < urlFields.Length; i++)
			{
				if (string.Compare(urlFields[i], name, true) == 0)
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600F6B5 RID: 63157 RVA: 0x0037FE9E File Offset: 0x0037E09E
		protected override string GenerateUniqueName()
		{
			return base.GenerateUniqueNameBase(this.DataAlternateTextField);
		}

		/// <summary>
		/// This method should be used in case you develop your own column. It returns the
		/// full list of <strong>DataFields</strong> used by the column.
		/// <strong>GridTableView</strong> uses this to decide which <strong>DataFields</strong>
		/// from the specified <strong>DataSource</strong> will be inlcuded in case of
		/// <strong>GridTableView.RetrieveAllDataFields</strong> is set to
		/// <strong>false</strong>.
		/// </summary>
		/// <param name="dataItemInstance"></param>
		/// <returns></returns>
		// Token: 0x0600F6B6 RID: 63158 RVA: 0x0037FEAC File Offset: 0x0037E0AC
		public override IDictionary GetCustomPropertyDataFields(object dataItemInstance)
		{
			Hashtable hashtable = new Hashtable();
			foreach (string text in this.DataImageUrlFields)
			{
				GridColumn.AddSubPropertyFieldInfo(hashtable, text, dataItemInstance);
			}
			if (!hashtable.ContainsKey(this.DataAlternateTextField))
			{
				GridColumn.AddSubPropertyFieldInfo(hashtable, this.DataAlternateTextField, dataItemInstance);
			}
			return hashtable;
		}

		/// <summary>Gets or sets a whether the column data can be sorted.</summary>
		/// <value>
		/// A <strong><em>boolean</em></strong> value, indicating whether the column data can
		/// be sorted.
		/// </value>
		// Token: 0x17004A40 RID: 19008
		// (get) Token: 0x0600F6B7 RID: 63159 RVA: 0x0037FEFC File Offset: 0x0037E0FC
		// (set) Token: 0x0600F6B8 RID: 63160 RVA: 0x0037FF25 File Offset: 0x0037E125
		[NotifyParentProperty(true)]
		[DefaultValue(true)]
		[Description("AllowSorting")]
		[Category("Behavior")]
		public virtual bool AllowSorting
		{
			get
			{
				object obj = base.ViewState["_as"];
				return obj == null || (bool)obj;
			}
			set
			{
				base.ViewState["_as"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17004A41 RID: 19009
		// (get) Token: 0x0600F6B9 RID: 63161 RVA: 0x0037FF43 File Offset: 0x0037E143
		protected override bool Sortable
		{
			get
			{
				return this.AllowSorting;
			}
		}

		// Token: 0x0600F6BA RID: 63162 RVA: 0x0037FF4B File Offset: 0x0037E14B
		internal override string GetSortExpression()
		{
			if (string.IsNullOrEmpty(this.SortExpression) && !string.IsNullOrEmpty(this.DataAlternateTextField) && this.AllowSorting)
			{
				return this.DataAlternateTextField;
			}
			return base.GetSortExpression();
		}

		/// <summary>
		/// Creates a copy of the current column.
		/// </summary>
		/// <remarks>
		/// <strong>Note:</strong> When implementing/overriding this method be sure to call
		/// the base member or call <strong>CopyBaseProperties</strong> to be sure that all base
		/// properties will be copied accordingly
		/// </remarks>
		/// <returns></returns>
		// Token: 0x0600F6BB RID: 63163 RVA: 0x0037FF7C File Offset: 0x0037E17C
		public override GridColumn Clone()
		{
			GridImageColumn gridImageColumn = new GridImageColumn();
			gridImageColumn.CopyBaseProperties(this);
			return gridImageColumn;
		}

		// Token: 0x0600F6BC RID: 63164 RVA: 0x0037FF98 File Offset: 0x0037E198
		protected override void CopyBaseProperties(GridColumn fromColumn)
		{
			base.CopyBaseProperties(fromColumn);
			GridImageColumn gridImageColumn = (GridImageColumn)fromColumn;
			this.DataImageUrlFields = gridImageColumn.DataImageUrlFields;
			this.DataImageUrlFormatString = gridImageColumn.DataImageUrlFormatString;
			this.ImageUrl = gridImageColumn.ImageUrl;
			this.AllowFiltering = gridImageColumn.AllowFiltering;
			this.AllowSorting = gridImageColumn.AllowSorting;
			this.AlternateText = gridImageColumn.AlternateText;
			this.ImageWidth = gridImageColumn.ImageWidth;
			this.ImageHeight = gridImageColumn.ImageHeight;
			this.ImageAlign = gridImageColumn.ImageAlign;
			this.DataAlternateTextField = gridImageColumn.DataAlternateTextField;
			this.DataAlternateTextFormatString = gridImageColumn.DataAlternateTextFormatString;
		}

		/// <summary>
		/// Gets or sets a string, specifying the text which will be shown as alternate
		/// text to the image
		/// </summary>
		// Token: 0x17004A42 RID: 19010
		// (get) Token: 0x0600F6BD RID: 63165 RVA: 0x00380038 File Offset: 0x0037E238
		// (set) Token: 0x0600F6BE RID: 63166 RVA: 0x00380065 File Offset: 0x0037E265
		[DefaultValue("")]
		[Category("Behavior")]
		[Localizable(true)]
		[Description("ImageColumn_AlternateText")]
		[NotifyParentProperty(true)]
		public virtual string AlternateText
		{
			get
			{
				object obj = base.ViewState["AlternateText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["AlternateText"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>
		/// Gets or sets the image alignment of the column Image control.
		/// </summary>
		/// <value>The image alignment of the column Image control.</value>
		// Token: 0x17004A43 RID: 19011
		// (get) Token: 0x0600F6BF RID: 63167 RVA: 0x00380080 File Offset: 0x0037E280
		// (set) Token: 0x0600F6C0 RID: 63168 RVA: 0x003800A9 File Offset: 0x0037E2A9
		[Description("Gets or sets the image alignment of the column Image control.")]
		[NotifyParentProperty(true)]
		[DefaultValue(typeof(ImageAlign), "NotSet")]
		[Category("Behavior")]
		public virtual ImageAlign ImageAlign
		{
			get
			{
				object obj = base.ViewState["ImageAlign"];
				if (obj != null)
				{
					return (ImageAlign)obj;
				}
				return ImageAlign.NotSet;
			}
			set
			{
				base.ViewState["ImageAlign"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>
		/// Gets or sets the width of the image
		/// </summary>
		// Token: 0x17004A44 RID: 19012
		// (get) Token: 0x0600F6C1 RID: 63169 RVA: 0x003800C8 File Offset: 0x0037E2C8
		// (set) Token: 0x0600F6C2 RID: 63170 RVA: 0x003800FA File Offset: 0x0037E2FA
		[Description("ImageColumn's image width")]
		[NotifyParentProperty(true)]
		[DefaultValue("")]
		[Category("Behavior")]
		[Localizable(true)]
		public Unit ImageWidth
		{
			get
			{
				object obj = base.ViewState["ImageWidth"];
				if (obj == null)
				{
					obj = Unit.Empty;
				}
				return (Unit)obj;
			}
			set
			{
				base.ViewState["ImageWidth"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the height of the image
		/// </summary>
		// Token: 0x17004A45 RID: 19013
		// (get) Token: 0x0600F6C3 RID: 63171 RVA: 0x00380114 File Offset: 0x0037E314
		// (set) Token: 0x0600F6C4 RID: 63172 RVA: 0x00380146 File Offset: 0x0037E346
		[NotifyParentProperty(true)]
		[Description("ImageColumn's image height")]
		[DefaultValue("")]
		[Category("Behavior")]
		[Localizable(true)]
		public Unit ImageHeight
		{
			get
			{
				object obj = base.ViewState["ImageHeight"];
				if (obj == null)
				{
					obj = Unit.Empty;
				}
				return (Unit)obj;
			}
			set
			{
				base.ViewState["ImageHeight"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a string, representing the DataField name from the data source,
		/// which will be used to supply the alternateText for the image in the column. This text can
		/// further be customized, by using the DataTextFormatString property.
		/// </summary>
		/// <value>
		/// A <strong><em>string</em></strong>, representing the DataField name from the data
		/// source, which will be used to supply the alternate text for the image in the column.
		/// </value>
		// Token: 0x17004A46 RID: 19014
		// (get) Token: 0x0600F6C5 RID: 63173 RVA: 0x00380160 File Offset: 0x0037E360
		// (set) Token: 0x0600F6C6 RID: 63174 RVA: 0x0038018D File Offset: 0x0037E38D
		[Description("ImageColumn_DataAlternateTextField")]
		[DefaultValue("")]
		[Category("Data")]
		[NotifyParentProperty(true)]
		public virtual string DataAlternateTextField
		{
			get
			{
				object obj = base.ViewState["DataAlternateTextField"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["DataAlternateTextField"] = value;
				base.UpdateUniqueNameIfDefault(value);
				this.OnColumnChanged();
			}
		}

		/// <summary>
		/// Gets or sets a string, specifying the format string, which will be used to format
		/// the alternate text of the image, rendered in the cells of the column.
		/// </summary>
		/// <value>
		/// A <strong><em>string</em></strong>, specifying the format string, which will be
		/// used to format the text of the hyperlink, rendered in the cells of the column.
		/// </value>
		// Token: 0x17004A47 RID: 19015
		// (get) Token: 0x0600F6C7 RID: 63175 RVA: 0x003801B0 File Offset: 0x0037E3B0
		// (set) Token: 0x0600F6C8 RID: 63176 RVA: 0x003801DD File Offset: 0x0037E3DD
		[DefaultValue("")]
		[Localizable(true)]
		[Category("Data")]
		[NotifyParentProperty(true)]
		[Description("The formatting applied to the value bound to the AlternateText property.")]
		public virtual string DataAlternateTextFormatString
		{
			get
			{
				object obj = base.ViewState["DataAlternateTextFormatString"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["DataAlternateTextFormatString"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>
		/// Gets or sets whether the column data can be filtered. The default value is
		/// true.
		/// </summary>
		/// <value>
		/// A <strong><em>Boolean</em></strong> value, indicating whether the column can be
		/// filtered.
		/// </value>
		// Token: 0x17004A48 RID: 19016
		// (get) Token: 0x0600F6C9 RID: 63177 RVA: 0x003801F8 File Offset: 0x0037E3F8
		// (set) Token: 0x0600F6CA RID: 63178 RVA: 0x00380221 File Offset: 0x0037E421
		[DefaultValue(true)]
		[Description("AllowFiltering")]
		[Category("Behavior")]
		[NotifyParentProperty(true)]
		public virtual bool AllowFiltering
		{
			get
			{
				object obj = base.ViewState["_af"];
				return obj == null || (bool)obj;
			}
			set
			{
				base.ViewState["_af"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>
		/// Returns the DataField that will be used for Filter and Sorting operations
		/// </summary>
		// Token: 0x0600F6CB RID: 63179 RVA: 0x0038023F File Offset: 0x0037E43F
		public string GetActiveDataField()
		{
			return this.GetFilterDataField();
		}

		// Token: 0x0400467F RID: 18047
		protected const string SuportedExtensions = "*.gif;*.jpg;*.jpeg;*.bmp;*.wmf;*.png";

		// Token: 0x04004680 RID: 18048
		private PropertyDescriptor _textFieldDesc;

		// Token: 0x04004681 RID: 18049
		private PropertyDescriptorCollection _urlFieldsDesc = new PropertyDescriptorCollection(new PropertyDescriptor[0]);
	}
}
