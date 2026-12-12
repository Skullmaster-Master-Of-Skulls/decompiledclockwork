using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Telerik.Web.UI
{
	/// <summary>
	/// GridCalculatedColumn displays a value that is calculated based on one or more fields and an 
	/// expression that indicates how to calculate the display value. Use the DataFields property to 
	/// list all the fields that are used to calculate the column value. The Expression property then
	/// specifies how the field values are to be combined, using parameters based on the order of the
	/// fields listed in the DataFields property.
	/// </summary>
	// Token: 0x020019F3 RID: 6643
	public class GridCalculatedColumn : GridColumn, IGridDataColumn
	{
		/// <summary>
		/// Creates a copy of the current column.
		/// </summary>
		/// <remarks>
		/// <strong>Note:</strong> When implementing/overriding this method be sure to call
		/// the base member or call <strong>CopyBaseProperties</strong> to be sure that all base
		/// properties will be copied accordingly
		/// </remarks>
		/// <returns></returns>
		// Token: 0x06010125 RID: 65829 RVA: 0x0039BE54 File Offset: 0x0039A054
		public override GridColumn Clone()
		{
			GridCalculatedColumn gridCalculatedColumn = new GridCalculatedColumn();
			gridCalculatedColumn.CopyBaseProperties(this);
			return gridCalculatedColumn;
		}

		// Token: 0x06010126 RID: 65830 RVA: 0x0039BE70 File Offset: 0x0039A070
		protected override void CopyBaseProperties(GridColumn fromColumn)
		{
			base.CopyBaseProperties(fromColumn);
			GridCalculatedColumn gridCalculatedColumn = (GridCalculatedColumn)fromColumn;
			this.AllowFiltering = gridCalculatedColumn.AllowFiltering;
			this.AllowSorting = gridCalculatedColumn.AllowSorting;
			this.Expression = gridCalculatedColumn.Expression;
			this.Aggregate = gridCalculatedColumn.Aggregate;
			this.DataFields = gridCalculatedColumn.DataFields;
			this.DataFormatString = gridCalculatedColumn.DataFormatString;
			this.FooterAggregateFormatString = gridCalculatedColumn.FooterAggregateFormatString;
		}

		// Token: 0x06010127 RID: 65831 RVA: 0x0039BEDF File Offset: 0x0039A0DF
		internal override string GetSortExpression()
		{
			if (!string.IsNullOrEmpty(this.SortExpression))
			{
				return this.SortExpression;
			}
			if (!string.IsNullOrEmpty(this.UniqueName) && this.AllowSorting)
			{
				return this.GetResultFieldName();
			}
			return "";
		}

		/// <summary>
		/// 	<para>Gets or sets the field name from the specified data source to bind to the
		/// <strong><see cref="T:Telerik.Web.UI.GridCalculatedColumn" /></strong>.</para>
		/// </summary>
		/// <value>
		/// A <strong><em>string</em></strong>, specifying the data field from the data
		/// source, from which to bind the column.
		/// </value>
		// Token: 0x17004D9B RID: 19867
		// (get) Token: 0x06010128 RID: 65832 RVA: 0x0039BF18 File Offset: 0x0039A118
		// (set) Token: 0x06010129 RID: 65833 RVA: 0x0039BF41 File Offset: 0x0039A141
		[NotifyParentProperty(true)]
		[Category("Data")]
		[DefaultValue(typeof(GridAggregateFunction), "None")]
		[Description("GridBoundColumn aggregate function")]
		public virtual GridAggregateFunction Aggregate
		{
			get
			{
				object obj = base.ViewState["Aggregate"];
				if (obj != null)
				{
					return (GridAggregateFunction)obj;
				}
				return GridAggregateFunction.None;
			}
			set
			{
				base.ViewState["Aggregate"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>
		/// Sets or gets format string for the footer/group footer aggregate.
		/// </summary>
		/// <value>The footer aggregate format string.</value>
		// Token: 0x17004D9C RID: 19868
		// (get) Token: 0x0601012A RID: 65834 RVA: 0x0039BF60 File Offset: 0x0039A160
		// (set) Token: 0x0601012B RID: 65835 RVA: 0x0039BFC4 File Offset: 0x0039A1C4
		[Category("Behavior")]
		[DefaultValue("")]
		[Localizable(true)]
		[Description("Sets or gets format string for the footer/group footer aggregate.")]
		[NotifyParentProperty(true)]
		public virtual string FooterAggregateFormatString
		{
			get
			{
				object obj = base.ViewState["FooterAggregateFormatString"];
				if (obj == null)
				{
					return string.Empty;
				}
				if (base.Owner != null && base.Owner.OwnerGrid.ExportSettings.SuppressColumnDataFormatStrings && base.Owner.OwnerGrid.IsExporting)
				{
					return "{0}";
				}
				return (string)obj;
			}
			set
			{
				base.ViewState["FooterAggregateFormatString"] = value;
				this.OnColumnChanged();
			}
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0601012C RID: 65836 RVA: 0x0039BFE0 File Offset: 0x0039A1E0
		public override void InitializeCell(TableCell cell, int columnIndex, GridItem inItem)
		{
			GridGroupFooterItem gridGroupFooterItem = inItem as GridGroupFooterItem;
			if (gridGroupFooterItem == null || gridGroupFooterItem.OwnerTableView.GroupFooterTemplate == null)
			{
				base.InitializeCell(cell, columnIndex, inItem);
				if ((inItem is GridFooterItem || gridGroupFooterItem != null) && this.Aggregate != GridAggregateFunction.None)
				{
					cell.DataBinding += this.footerCell_DataBinding;
				}
				if (inItem.IsDataBound && !(inItem is GridEditFormInsertItem) && !(inItem is GridDataInsertItem) && (this.DataFields.Length != 0 || this.Expression.Length != 0))
				{
					cell.DataBinding += this.cell_DataBinding;
				}
				return;
			}
			if (base.Owner._resolvedDataSource is GridEnumerableFromViewState)
			{
				return;
			}
			if (gridGroupFooterItem != null && this.Aggregate != GridAggregateFunction.None)
			{
				if (base.Owner.OwnerGrid.IsDesignMode)
				{
					return;
				}
				if (this.Aggregate == GridAggregateFunction.Custom)
				{
					GridCustomAggregateEventArgs e = new GridCustomAggregateEventArgs((GridItem)cell.Parent, this, "");
					base.Owner.OwnerGrid.CallOnCustomAggregate(e);
					this.PopulateAggragateInGroupFooter(cell, e.Result);
				}
				if (base.Owner.OwnerGrid.EnableLinqExpressions)
				{
					this.ApplyAggregates35(cell, string.Empty);
					return;
				}
				this.ApplyAggregates(cell, string.Empty);
			}
		}

		// Token: 0x0601012D RID: 65837 RVA: 0x0039C11C File Offset: 0x0039A31C
		private bool PopulateAggragateInGroupFooter(TableCell cell, object result)
		{
			GridGroupFooterItem gridGroupFooterItem = cell.Parent as GridGroupFooterItem;
			if (gridGroupFooterItem != null && gridGroupFooterItem.OwnerTableView.GroupFooterTemplate != null)
			{
				string resultFieldName = this.GetResultFieldName();
				gridGroupFooterItem.AggregatesValues.Add(resultFieldName, result);
				return true;
			}
			return false;
		}

		// Token: 0x0601012E RID: 65838 RVA: 0x0039C15C File Offset: 0x0039A35C
		private void footerCell_DataBinding(object sender, EventArgs e)
		{
			if (base.Owner.OwnerGrid.IsDesignMode)
			{
				return;
			}
			if (base.Owner.ShowFooter || base.Owner.OwnerGrid.ShowFooter || base.Owner.ShowGroupFooter)
			{
				TableCell tableCell = (TableCell)sender;
				string text = (string.IsNullOrEmpty(this.FooterText) ? string.Format("{0} : ", this.Aggregate.ToString()) : this.FooterText);
				if (!string.IsNullOrEmpty(this.FooterAggregateFormatString) || !string.IsNullOrEmpty(this.DataFormatString))
				{
					text = "";
				}
				if (this.Aggregate == GridAggregateFunction.Custom)
				{
					GridCustomAggregateEventArgs e2 = new GridCustomAggregateEventArgs((GridItem)tableCell.Parent, this, "");
					base.Owner.OwnerGrid.CallOnCustomAggregate(e2);
					tableCell.Text = this.FormatCellText(text, e2.Result);
					return;
				}
				if (base.Owner.OwnerGrid.EnableLinqExpressions)
				{
					this.ApplyAggregates35(tableCell, text);
					return;
				}
				this.ApplyAggregates(tableCell, text);
			}
		}

		// Token: 0x0601012F RID: 65839 RVA: 0x0039C26C File Offset: 0x0039A46C
		private string FormatCellText(string footerText, object aggregateResult)
		{
			if (base.Owner != null && base.Owner.OwnerGrid.IsExporting && base.Owner.OwnerGrid.ExportSettings.SuppressColumnDataFormatStrings)
			{
				return aggregateResult.ToString();
			}
			if (!string.IsNullOrEmpty(this.FooterAggregateFormatString))
			{
				try
				{
					return string.Format(this.FooterAggregateFormatString, aggregateResult);
				}
				catch
				{
					throw new FormatException(string.Format("Invalid FooterAggregateFormatString for column with UniqueName \"{0}\"", this.UniqueName));
				}
			}
			if (!string.IsNullOrEmpty(this.DataFormatString))
			{
				try
				{
					return string.Format(this.DataFormatString, aggregateResult);
				}
				catch
				{
					throw new FormatException(string.Format("Invalid FooterAggregateFormatString for column with UniqueName \"{0}\"", this.UniqueName));
				}
			}
			return string.Format("{0}{1}", footerText, aggregateResult);
		}

		// Token: 0x06010130 RID: 65840 RVA: 0x0039C344 File Offset: 0x0039A544
		private void ApplyAggregates(TableCell cell, string footerText)
		{
			object obj = null;
			string text = string.Format("GroupedResult{0}", ((GridItem)cell.Parent).GroupLevel);
			DataTable dataTable = (DataTable)((GridEnumerableFromDataView)base.Owner._resolvedDataSource).GroupingDataSet.ExtendedProperties[text];
			if (dataTable == null)
			{
				dataTable = ((GridEnumerableFromDataView)base.Owner._resolvedDataSource)._dataView.Table;
			}
			string filterExpression = base.Owner.FilterExpression;
			string resultFieldName = this.GetResultFieldName();
			if (this.Aggregate == GridAggregateFunction.Count)
			{
				obj = dataTable.DefaultView.Count;
				cell.Text = this.FormatCellText(footerText, dataTable.DefaultView.Count);
			}
			if (this.Aggregate == GridAggregateFunction.First && dataTable.Rows.Count > 0)
			{
				obj = dataTable.DefaultView[0][resultFieldName];
				cell.Text = this.FormatCellText(footerText, dataTable.DefaultView[0][resultFieldName]);
			}
			if (this.Aggregate == GridAggregateFunction.Last && dataTable.Rows.Count > 0)
			{
				obj = dataTable.DefaultView[dataTable.DefaultView.Count - 1][resultFieldName];
				cell.Text = this.FormatCellText(footerText, dataTable.DefaultView[dataTable.DefaultView.Count - 1][resultFieldName]);
			}
			if (this.Aggregate == GridAggregateFunction.Max && dataTable.Rows.Count > 0)
			{
				obj = dataTable.Compute(string.Format("Max({0})", resultFieldName), filterExpression);
				cell.Text = this.FormatCellText(footerText, obj);
			}
			if (this.Aggregate == GridAggregateFunction.Min && dataTable.Rows.Count > 0)
			{
				obj = dataTable.Compute(string.Format("Min({0})", resultFieldName), filterExpression);
				cell.Text = this.FormatCellText(footerText, obj);
			}
			if (this.Aggregate == GridAggregateFunction.Sum && dataTable.Rows.Count > 0)
			{
				obj = dataTable.Compute(string.Format("Sum({0})", resultFieldName), filterExpression);
				cell.Text = this.FormatCellText(footerText, obj);
			}
			if (this.Aggregate == GridAggregateFunction.Avg && dataTable.Rows.Count > 0)
			{
				obj = dataTable.Compute(string.Format("Avg({0})", resultFieldName), filterExpression);
				cell.Text = this.FormatCellText(footerText, obj);
			}
			if (this.Aggregate == GridAggregateFunction.CountDistinct && dataTable.Rows.Count > 0)
			{
				obj = GridBoundColumn.GetDistinctCount(dataTable, resultFieldName);
				cell.Text = this.FormatCellText(footerText, obj);
			}
			this.PopulateAggragateInGroupFooter(cell, obj);
		}

		// Token: 0x06010131 RID: 65841 RVA: 0x0039C5D4 File Offset: 0x0039A7D4
		[SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.String.Format(System.String,System.Object)")]
		private void ApplyAggregates35(TableCell cell, string footerText)
		{
			string text = string.Format("GroupedResult{0}", ((GridItem)cell.Parent).GroupLevel);
			DataTable dataTable = (DataTable)((GridEnumerableFromDataView)base.Owner._resolvedDataSource).GroupingDataSet.ExtendedProperties[text];
			string resultFieldName = this.GetResultFieldName();
			object obj;
			if (dataTable != null)
			{
				IEnumerable<DataRow> enumerable = dataTable.AsEnumerable();
				IQueryable<DataRow> queryable = enumerable.AsQueryable<DataRow>();
				obj = GridBoundColumn.GetAggregate(enumerable, queryable, resultFieldName, base.DataType, this.Aggregate);
			}
			else
			{
				if (base.Owner.originalEnumerable == null)
				{
					this.ApplyAggregates(cell, footerText);
					return;
				}
				obj = GridBoundColumn.GetAggregate(base.Owner.originalEnumerable, base.Owner.originalQueryable, resultFieldName, base.DataType, this.Aggregate);
			}
			if (this.PopulateAggragateInGroupFooter(cell, obj))
			{
				return;
			}
			cell.Text = this.FormatCellText(footerText, obj);
		}

		// Token: 0x06010132 RID: 65842 RVA: 0x0039C6B8 File Offset: 0x0039A8B8
		private void cell_DataBinding(object sender, EventArgs e)
		{
			string text = "";
			TableCell tableCell = (TableCell)sender;
			GridItem bindingParentItem = GridColumn.GetBindingParentItem(tableCell);
			if (base.Owner.OwnerGrid.EnableLinqExpressions && base.Owner.originalEnumerable != null)
			{
				if (!(bindingParentItem.DataItem is GridInsertionObject))
				{
					text = this.FormatDataValue(DataBinder.Eval(bindingParentItem.DataItem, this.GetResultFieldName()));
				}
			}
			else if (base.DesignMode)
			{
				text = "GridCalculatedColumn";
			}
			else
			{
				DataTable table = ((GridEnumerableFromDataView)base.Owner._resolvedDataSource)._dataView.Table;
				object obj = bindingParentItem.DataItem;
				if (base.Owner.relatedRows.First<KeyValuePair<object, Dictionary<string, object>>>().Key.GetType() == typeof(int) && obj.GetType() == typeof(DataRowView))
				{
					obj = bindingParentItem.ItemIndex;
				}
				Dictionary<string, object> dictionary = base.Owner.relatedRows[obj];
				text = this.FormatDataValue(dictionary[this.UniqueName]);
			}
			tableCell.Text = text;
		}

		// Token: 0x06010133 RID: 65843 RVA: 0x0039C7DC File Offset: 0x0039A9DC
		protected virtual string FormatDataValue(object dataValue)
		{
			string text = "&nbsp;";
			if (dataValue == null || dataValue == DBNull.Value)
			{
				return text;
			}
			if (this.DataFormatString.Length == 0)
			{
				return dataValue.ToString();
			}
			return string.Format(this.DataFormatString, dataValue);
		}

		// Token: 0x06010134 RID: 65844 RVA: 0x0039C81C File Offset: 0x0039AA1C
		[SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.String.Format(System.String,System.Object,System.Object)")]
		internal string FormatExpression()
		{
			string text = string.Empty;
			try
			{
				if (base.Owner.OwnerGrid.EnableLinqExpressions && base.Owner.originalEnumerable != null)
				{
					List<string> list = new List<string>();
					foreach (string text2 in this.DataFields)
					{
						string text3 = GridDataTableFromEnumerable.TransformDataFieldName(text2, base.Owner.originalQueryable.ElementType);
						list.Add(string.Format("{0}({1})", base.DataType.ToString().Split(new char[] { '.' })[1], text3));
					}
					text = string.Format(this.Expression, list.ToArray());
				}
				else
				{
					text = string.Format(this.Expression, this.DataFields).Replace("\"", "'");
				}
			}
			catch (Exception)
			{
				throw new FormatException("Illegal Expression for column: " + this.UniqueName);
			}
			return text;
		}

		// Token: 0x06010135 RID: 65845 RVA: 0x0039C924 File Offset: 0x0039AB24
		[SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.String.Format(System.String,System.Object[])")]
		[SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.String.Format(System.String,System.Object,System.Object)")]
		internal string FormatExpression(List<string> types)
		{
			string text = string.Empty;
			try
			{
				List<string> list = new List<string>();
				int num = 0;
				foreach (string text2 in this.DataFields)
				{
					string text3 = GridDataTableFromEnumerable.TransformDataFieldName(text2, base.Owner.originalQueryable.ElementType);
					list.Add(string.Format("{0}({1})", types[num], text3));
					num++;
				}
				text = string.Format(this.Expression, list.ToArray());
			}
			catch (Exception)
			{
				throw new FormatException("Illegal Expression for column: " + this.UniqueName);
			}
			return text;
		}

		/// <summary>
		/// Gets or sets whether the column data can be filtered. The default value is
		/// true.
		/// </summary>
		/// <value>
		/// A <strong><em>Boolean</em></strong> value, indicating whether the column can be
		/// filtered.
		/// </value>
		// Token: 0x17004D9D RID: 19869
		// (get) Token: 0x06010136 RID: 65846 RVA: 0x0039C9D4 File Offset: 0x0039ABD4
		// (set) Token: 0x06010137 RID: 65847 RVA: 0x0039C9FD File Offset: 0x0039ABFD
		[NotifyParentProperty(true)]
		[Description("AllowFiltering")]
		[Category("Behavior")]
		[DefaultValue(true)]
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

		/// <remarks>
		/// 	<div>
		/// 		<para>Use the <b>DataFormatString</b> property to provide a custom format for the items
		/// in the column.</para>
		/// 		<para>The data format string consists of two parts, separated by a colon, in the form {
		/// <span class="parameter">A</span> : <span class="parameter">Bxx</span> }.<br />
		/// For example, the formatting string {0:C2} displays a currency formatted number with two
		/// decimal places.</para>
		/// 		<para><strong>Note:</strong> The entire string must be enclosed in braces to indicate
		/// that it is a format string and not a literal string. Any text outside the braces is
		/// displayed as literal text.</para>
		/// 		<para>The value before the colon (<span class="parameter">A</span> in the general
		/// example) specifies the parameter index in a zero-based list of parameters.</para>
		/// 		<div class="alert">
		/// 			<para><strong>Note:</strong> This value can only be set to 0 because there is only one
		/// value in each cell.</para></div>
		/// 		<para>The value before the colon (<span class="parameter">A</span> in the general
		/// example) specifies the parameter index in a zero-based list of parameters.</para>
		/// 		<para>The character after the colon (<span class="parameter">B</span> in the general
		/// example) specifies the format to display the value in. The following table lists the
		/// common formats.</para>
		/// 		<div class="labelheading">
		/// 			<div class="tableSection">
		/// 				<list type="table">
		/// 					<listheader>
		/// 						<term>
		/// 							<para>Format character</para></term>
		/// 						<description>
		/// 							<para>Description</para></description></listheader>
		/// 					<item>
		/// 						<term>
		/// 							<para><b>C</b></para></term>
		/// 						<description>
		/// 							<para>Displays numeric values in currency format.</para></description></item>
		/// 					<item>
		/// 						<term>
		/// 							<para><b>D</b></para></term>
		/// 						<description>
		/// 							<para>Displays numeric values in decimal format.</para></description></item>
		/// 					<item>
		/// 						<term>
		/// 							<para><b>E</b></para></term>
		/// 						<description>
		/// 							<para>Displays numeric values in scientific (exponential)
		/// format.</para></description></item>
		/// 					<item>
		/// 						<term>
		/// 							<para><b>F</b></para></term>
		/// 						<description>
		/// 							<para>Displays numeric values in fixed format.</para></description></item>
		/// 					<item>
		/// 						<term>
		/// 							<para><b>G</b></para></term>
		/// 						<description>
		/// 							<para>Displays numeric values in general format.</para></description></item>
		/// 					<item>
		/// 						<term>
		/// 							<para><b>N</b></para></term>
		/// 						<description>
		/// 							<para>Displays numeric values in number format.</para></description></item>
		/// 					<item>
		/// 						<term>
		/// 							<para><b>X</b></para></term>
		/// 						<description>
		/// 							<para>Displays numeric values in hexadecimal
		/// format.</para></description></item></list></div>
		/// 			<div class="tableSection">
		/// 				<para><strong>Note:</strong> The format character is not case-sensitive, except for
		/// <b>X</b>, which displays the hexadecimal characters in the case specified.</para></div>
		/// 			<div class="alert">The value after the format character
		/// (<span class="parameter">xx</span> in the general example) specifies the number of
		/// significant digits or decimal places to display.</div>
		/// 			<para>For more information on formatting strings, see
		/// <a href="http://msdn2.microsoft.com/en-us/library/26etazsy(VS.80).aspx">Formatting
		/// Overview</a> (external link to MSDN library).</para></div></div>
		/// </remarks>
		/// <summary>
		/// Gets or sets the string that specifies the display format for items in the
		/// column.
		/// </summary>
		/// <value>
		/// A <strong><em>string</em></strong> that specifies the display format for items in
		/// the column
		/// </value>
		// Token: 0x17004D9E RID: 19870
		// (get) Token: 0x06010138 RID: 65848 RVA: 0x0039CA1C File Offset: 0x0039AC1C
		// (set) Token: 0x06010139 RID: 65849 RVA: 0x0039CA80 File Offset: 0x0039AC80
		[Localizable(true)]
		[Category("Behavior")]
		[DefaultValue("")]
		[Description("DataFormatString")]
		[NotifyParentProperty(true)]
		public virtual string DataFormatString
		{
			get
			{
				object obj = base.ViewState["DataFormatString"];
				if (obj == null)
				{
					return string.Empty;
				}
				if (base.Owner != null && base.Owner.OwnerGrid.ExportSettings.SuppressColumnDataFormatStrings && base.Owner.OwnerGrid.IsExporting)
				{
					return "{0}";
				}
				return (string)obj;
			}
			set
			{
				base.ViewState["DataFormatString"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets a whether the column data can be sorted.</summary>
		/// <value>
		/// A <strong><em>boolean</em></strong> value, indicating whether the column data can
		/// be sorted.
		/// </value>
		// Token: 0x17004D9F RID: 19871
		// (get) Token: 0x0601013A RID: 65850 RVA: 0x0039CA9C File Offset: 0x0039AC9C
		// (set) Token: 0x0601013B RID: 65851 RVA: 0x0039CAC5 File Offset: 0x0039ACC5
		[DefaultValue(true)]
		[Description("AllowSorting")]
		[Category("Behavior")]
		[NotifyParentProperty(true)]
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

		/// <summary>
		/// This method should be used in case you develop your own column. It returns true
		/// if the column supports filtering.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0601013C RID: 65852 RVA: 0x0039CAE3 File Offset: 0x0039ACE3
		public override bool SupportsFiltering()
		{
			return this.AllowFiltering;
		}

		// Token: 0x0601013D RID: 65853 RVA: 0x0039CAEB File Offset: 0x0039ACEB
		protected override string GetFilterDataField()
		{
			return this.GetResultFieldName();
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
		// Token: 0x0601013E RID: 65854 RVA: 0x0039CAF4 File Offset: 0x0039ACF4
		public override string GetDefaultGroupByExpression()
		{
			string resultFieldName = this.GetResultFieldName();
			return string.Concat(new string[] { resultFieldName, " [", this.HeaderText, "] Group By ", resultFieldName });
		}

		// Token: 0x0601013F RID: 65855 RVA: 0x0039CB36 File Offset: 0x0039AD36
		internal string GetResultFieldName()
		{
			return this.UniqueName + "Result";
		}

		/// <summary>
		/// Gets or sets a string, representing a comma-separated enumeration of DataFields
		/// from the data source, which will form the expression.
		/// </summary>
		/// <value>
		/// A <strong><em>string</em></strong>, representing a comma-separated enumeration of
		/// DataFields from the data source, which will form the expression.
		/// </value>
		// Token: 0x17004DA0 RID: 19872
		// (get) Token: 0x06010140 RID: 65856 RVA: 0x0039CB48 File Offset: 0x0039AD48
		// (set) Token: 0x06010141 RID: 65857 RVA: 0x0039CB76 File Offset: 0x0039AD76
		[NotifyParentProperty(true)]
		[DefaultValue("")]
		[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
		[Description("DataFields")]
		[Category("Data")]
		[TypeConverter(typeof(GridStringArrayConverter))]
		public virtual string[] DataFields
		{
			get
			{
				object obj = base.ViewState["DataFields"];
				if (obj != null)
				{
					return (string[])obj;
				}
				return new string[0];
			}
			set
			{
				base.ViewState["DataFields"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>
		/// Gets or sets the expression used to filter rows, calculate the values in a column, or create an aggregate column.
		/// <see href="http://msdn.microsoft.com/en-us/library/system.data.datacolumn.expression(v=vs.71).aspx" />
		/// <seealso href="http://msdn.microsoft.com/en-us/library/system.data.datacolumn.expression(v=vs.71).aspx" />
		/// </summary>
		/// <value>The expression used to filter rows, calculate the values in a column, or create an aggregate column.</value>
		// Token: 0x17004DA1 RID: 19873
		// (get) Token: 0x06010142 RID: 65858 RVA: 0x0039CB90 File Offset: 0x0039AD90
		// (set) Token: 0x06010143 RID: 65859 RVA: 0x0039CBBD File Offset: 0x0039ADBD
		[NotifyParentProperty(true)]
		[Description("Expression")]
		[Category("Data")]
		[DefaultValue("")]
		public virtual string Expression
		{
			get
			{
				object obj = base.ViewState["Expression"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "";
			}
			set
			{
				base.ViewState["Expression"] = value;
				this.OnColumnChanged();
			}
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
		// Token: 0x06010144 RID: 65860 RVA: 0x0039CBD8 File Offset: 0x0039ADD8
		public override IDictionary GetCustomPropertyDataFields(object dataItemInstance)
		{
			Hashtable hashtable = new Hashtable();
			foreach (string text in this.DataFields)
			{
				GridColumn.AddSubPropertyFieldInfo(hashtable, text, dataItemInstance);
			}
			return hashtable;
		}

		/// <summary>
		/// For GridCalculatedColumn it is the same as the GetFilterDataField function.
		/// </summary>
		// Token: 0x06010145 RID: 65861 RVA: 0x0039CC0D File Offset: 0x0039AE0D
		public string GetActiveDataField()
		{
			return this.GetFilterDataField();
		}
	}
}
