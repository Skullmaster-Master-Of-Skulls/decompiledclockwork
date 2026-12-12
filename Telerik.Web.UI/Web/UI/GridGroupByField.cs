using System;
using System.ComponentModel;

namespace Telerik.Web.UI
{
	/// <summary>
	///     Field which is part of each <see cref="P:Telerik.Web.UI.GridGroupByExpression.SelectFields" />
	///     and <see cref="P:Telerik.Web.UI.GridGroupByExpression.GroupByFields" /> collection
	/// </summary>
	/// <example>
	/// 	<code lang="VB" title="VB">
	/// Dim groupExpression As GridGroupByExpression = New GridGroupByExpression()
	///
	/// Dim groupByField As GridGroupByField = New GridGroupByField()
	///
	/// groupByField = New GridGroupByField()
	/// groupByField.FieldName = "Received"
	/// groupExpression.SelectFields.Add(groupByField)
	///
	/// groupByField = New GridGroupByField()
	/// groupByField.FieldName = "Received"
	/// groupExpression.GroupByFields.Add(groupByField)
	///
	/// RadGrid1.MasterTableView.GroupByExpressions.Add(groupExpression)
	///     </code>
	/// 	<code lang="CS" title="C#">
	/// GridGroupByExpression groupExpression = new GridGroupByExpression(); 
	///
	/// GridGroupByField groupByField = new GridGroupByField(); 
	/// groupByField = new GridGroupByField(); 
	/// groupByField.FieldName = "Received"; 
	/// groupExpression.SelectFields.Add(groupByField); 
	///
	/// groupByField = new GridGroupByField(); 
	/// groupByField.FieldName = "Received"; 
	/// groupExpression.GroupByFields.Add(groupByField); 
	///
	/// RadGrid1.MasterTableView.GroupByExpressions.Add(groupExpression);
	///     </code>
	/// </example>
	/// <remarks>
	///     Some of the GridGroupByField properties are meaningful only when present under
	///     specific collection - <see cref="P:Telerik.Web.UI.GridGroupByExpression.SelectFields" /> or
	///     <see cref="P:Telerik.Web.UI.GridGroupByExpression.GroupByFields" />
	/// </remarks>
	/// <seealso cref="!:http://www.telerik.com/help/radgrid/v4_Net2/?grdGroupByDeclarativeDefinition.html">Declarative GridGroupByField syntax</seealso>
	/// <seealso cref="!:http://www.telerik.com/help/radgrid/v4_Net2/?grdGroupByProgrammaticDefinition.html">Programmatic GridGroupByField syntax</seealso>
	// Token: 0x02001105 RID: 4357
	public class GridGroupByField
	{
		/// <summary>
		/// Gets or sets a string that represents the <strong>DataField</strong> column
		/// property that will be used to form the <strong>GroupByExpression</strong>.
		/// </summary>
		/// <remarks>
		/// Unless you have specified a <strong>FieldAlias</strong>, the value of this
		/// property will be used when Telerik RadGrid constructs the text for
		/// <strong>GridGroupHeaderItem</strong>. <strong>FieldName</strong> has a meaning both for
		/// <strong>SelectFields</strong> and <strong>GroupByFields</strong> of
		/// <strong>GroupByExpression</strong>.
		/// </remarks>
		/// <value>
		/// String representing the <strong>DataField</strong> for the corresponding grouped
		/// column
		/// </value>
		/// <example>
		/// 	<code lang="CS" title="C#">
		/// GridGroupByField gridGroupByField;
		///
		/// //Add select fields (before the "Group By" clause)
		/// gridGroupByField = new GridGroupByField();
		/// gridGroupByField.FieldName = "EmployeeID";
		/// gridGroupByField.HeaderText = "Employee";
		/// expression.SelectFields.Add( gridGroupByField );
		///
		/// //Add a field for group-by (after the "Group By" clause)
		/// gridGroupByField = new GridGroupByField();
		/// gridGroupByField.FieldName = "EmployeeID";
		/// expression.GroupByFields.Add( gridGroupByField );
		///     </code>
		/// 	<code lang="VB" title="VB">
		/// Dim gridGroupByField As GridGroupByField
		///
		/// 'Add select field (before the "Group By" clause)
		/// gridGroupByField = New GridGroupByField()
		/// gridGroupByField.FieldName = "EmployeeID"
		/// gridGroupByField.HeaderText = "Employee"
		/// expression.SelectFields.Add(gridGroupByField)
		///
		/// 'Add a field for group-by (after the "Group By" clause)
		/// gridGroupByField = New GridGroupByField()
		/// gridGroupByField.FieldName = "EmployeeID"
		/// expression.GroupByFields.Add(gridGroupByField)
		///     </code>
		/// </example>
		/// <seealso cref="!:http://www.telerik.com/help/radgrid/v4_Net2/?grdGroupByDeclarativeDefinition.html">Declarative GridGroupByField syntax</seealso>
		/// <seealso cref="!:http://www.telerik.com/help/radgrid/v4_Net2/?grdGroupByProgrammaticDefinition.html">Programmatic GridGroupByField syntax</seealso>
		// Token: 0x170039B5 RID: 14773
		// (get) Token: 0x0600B22E RID: 45614 RVA: 0x0026CDE2 File Offset: 0x0026AFE2
		// (set) Token: 0x0600B22F RID: 45615 RVA: 0x0026CDEA File Offset: 0x0026AFEA
		[DefaultValue("")]
		[Localizable(true)]
		[NotifyParentProperty(true)]
		public string FieldName
		{
			get
			{
				return this._fieldName;
			}
			set
			{
				this._fieldName = value;
				if (string.IsNullOrEmpty(this._fieldAlias))
				{
					this._fieldAlias = value;
				}
			}
		}

		/// <summary>
		/// Gets or sets a value representing a friendly name for the field used for forming
		/// the group by expression. This name will be displayed in each group header when grouping
		/// by the respective field.
		/// </summary>
		/// <remarks>
		/// 	<para>
		///         Use this property for setting the field text that will be displayed in the
		///         <strong>GridGroupHeaderItem</strong>. If this property is not set, the value of
		///         <see cref="P:Telerik.Web.UI.GridGroupByField.FieldName" /> property will be used. Note that this property has
		///         a meaning <em>only</em> for GridGroupByField part of the <u>SelectFields</u> of
		///         <strong>GridGroupByExpression</strong>.
		///     </para>
		/// 	<para>This property is useful in cases when:</para>
		/// 	<list type="bullet">
		/// 		<item>you want to change the value displayed in group header (different than
		///         the default <strong>DataField</strong> column value)<br />
		///         or</item>
		/// 		<item>group by a template column and Telerik RadGrid cannot get the
		///         header text for that column.</item>
		/// 	</list>
		/// </remarks>
		/// <example>
		/// 	<code lang="CS" title="C#">
		/// GridGroupByField gridGroupByField;
		///
		/// //Add select fields (before the "Group By" clause)
		/// gridGroupByField = new GridGroupByField();
		/// gridGroupByField.FieldName = "EmployeeID";
		/// gridGroupByField.FieldAlias = "EmployeeIdentificator";
		/// expression.SelectFields.Add( gridGroupByField );
		///     </code>
		/// 	<code lang="VB" title="VB">
		/// Dim gridGroupByField As GridGroupByField
		///
		/// 'Add select fields (before the "Group By" clause)
		/// gridGroupByField = New GridGroupByField
		/// gridGroupByField.FieldName = "EmployeeID"
		/// gridGroupByField.FieldAlias = "EmployeeIdentificator"
		/// expression.SelectFields.Add(gridGroupByField)
		///     </code>
		/// </example>
		/// <value>String representing the friendly name shown</value>
		/// <seealso cref="!:http://www.telerik.com/help/radgrid/v4_Net2/?grdGroupByDeclarativeDefinition.html">Declarative GridGroupByField syntax</seealso>
		/// <seealso cref="!:http://www.telerik.com/help/radgrid/v4_Net2/?grdGroupByProgrammaticDefinition.html">Programmatic GridGroupByField syntax</seealso>
		// Token: 0x170039B6 RID: 14774
		// (get) Token: 0x0600B230 RID: 45616 RVA: 0x0026CE07 File Offset: 0x0026B007
		// (set) Token: 0x0600B231 RID: 45617 RVA: 0x0026CE0F File Offset: 0x0026B00F
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[Localizable(true)]
		public string FieldAlias
		{
			get
			{
				return this._fieldAlias;
			}
			set
			{
				this._fieldAlias = value;
			}
		}

		/// <remarks>
		///     Meaningful only for fields in the
		///     <see cref="P:Telerik.Web.UI.GridGroupByExpression.SelectFields" /> collection.
		/// </remarks>
		/// <summary>
		///     Gets or sets aggregate function (from <see cref="T:Telerik.Web.UI.GridAggregateFunction" />
		///     enumeration values) that will be applied on the grouped data.
		/// </summary>
		/// <value>
		/// Returns the result from currently used aggregate function. This property defaults
		/// to <strong>GridAggregateFunction.None</strong>
		/// </value>
		/// <example>
		/// 	<code lang="CS" title="C#">
		/// GridGroupByField gridGroupByField;
		///
		/// gridGroupByField = new GridGroupByField();
		/// gridGroupByField.FieldName = "Freight";
		/// gridGroupByField.HeaderText = "Total shipping cost is ";
		/// gridGroupByField.Aggregate = GridAggregateFunction.Sum;
		/// expression.SelectFields.Add( gridGroupByField );
		///     </code>
		/// 	<code lang="VB" title="VB">
		/// Dim gridGroupByField As GridGroupByField
		///
		/// gridGroupByField = New GridGroupByField
		/// gridGroupByField.FieldName = "Freight"
		/// gridGroupByField.HeaderText = "Total shipping cost is "
		/// gridGroupByField.Aggregate = GridAggregateFunction.Sum
		/// expression.SelectFields.Add(gridGroupByField)
		///     </code>
		/// </example>
		/// <seealso cref="!:http://www.telerik.com/help/radgrid/v4_Net2/?grdGroupByProgrammaticDefinition.html">Programmatic GridGroupByField syntax</seealso>
		// Token: 0x170039B7 RID: 14775
		// (get) Token: 0x0600B232 RID: 45618 RVA: 0x0026CE18 File Offset: 0x0026B018
		// (set) Token: 0x0600B233 RID: 45619 RVA: 0x0026CE20 File Offset: 0x0026B020
		[NotifyParentProperty(true)]
		[DefaultValue(typeof(GridAggregateFunction), "None")]
		public GridAggregateFunction Aggregate
		{
			get
			{
				return this._aggregate;
			}
			set
			{
				this._aggregate = value;
			}
		}

		/// <summary>
		///     Method setting the aggregate function applied for a
		///     <strong>GridGroupByField</strong> which is part of the
		///     <see cref="P:Telerik.Web.UI.GridGroupByExpression.SelectFields" /> collection.
		/// </summary>
		/// <returns>N/A</returns>
		/// <example>
		/// 	<code lang="VB" title="VB">
		/// Dim groupExpression As GridGroupByExpression = New GridGroupByExpression()
		///
		/// Dim groupByField As GridGroupByField = New GridGroupByField()
		/// groupByField.FieldName = "Size"
		/// groupByField.SetAggregate(GridAggregateFunction.Sum)
		/// groupExpression.SelectFields.Add(groupByField)
		///
		/// groupByField = New GridGroupByField()
		/// groupByField.FieldName = "Received"
		/// groupExpression.SelectFields.Add(groupByField)
		///
		/// groupByField = New GridGroupByField()
		/// groupByField.FieldName = "Received"
		/// groupExpression.GroupByFields.Add(groupByField)
		///
		/// RadGrid1.MasterTableView.GroupByExpressions.Add(groupExpression)
		///     </code>
		/// 	<code lang="CS" title="C#">
		/// GridGroupByExpression groupExpression = new GridGroupByExpression(); 
		///
		/// GridGroupByField groupByField = new GridGroupByField(); 
		/// groupByField.FieldName = "Size"; 
		/// groupByField.SetAggregate(GridAggregateFunction.Sum); 
		/// groupExpression.SelectFields.Add(groupByField); 
		///
		/// groupByField = new GridGroupByField(); 
		/// groupByField.FieldName = "Received"; 
		/// groupExpression.SelectFields.Add(groupByField); 
		///
		/// groupByField = new GridGroupByField(); 
		/// groupByField.FieldName = "Received"; 
		/// groupExpression.GroupByFields.Add(groupByField); 
		///
		/// RadGrid1.MasterTableView.GroupByExpressions.Add(groupExpression);
		///     </code>
		/// </example>
		/// <remarks>
		///     Meaningful only for GridGroupByFields from the
		///     <see cref="P:Telerik.Web.UI.GridGroupByExpression.SelectFields" /> collection
		/// </remarks>
		// Token: 0x0600B234 RID: 45620 RVA: 0x0026CE2C File Offset: 0x0026B02C
		public void SetAggregate(string value)
		{
			try
			{
				this.Aggregate = (GridAggregateFunction)Enum.Parse(typeof(GridAggregateFunction), value, true);
			}
			catch
			{
				throw new GridGroupByException("Aggregate function " + value + " is unknown. Please check the expression syntax.");
			}
		}

		/// <remarks>
		///     Meaningful only for fields in the
		///     <see cref="P:Telerik.Web.UI.GridGroupByExpression.GroupByFields" /> collection. 'None' value is
		///     not supported because it can not determine uniquely the order in which the groups
		///     will be displayed.
		/// </remarks>
		/// <summary>
		///     Gets or sets the value representing how the data will be sorted. Acceptable values
		///     are the values of <see cref="T:Telerik.Web.UI.GridSortOrder" /> enumeration except for None
		///     (Ascending, Descending).
		/// </summary>
		/// <value>
		/// Returns the sorting mode applied to the grouped data. By default it is
		/// Ascending.
		/// </value>
		/// <example>
		/// 	<code lang="CS" title="C#">
		/// GridGroupByField gridGroupByField;
		///
		/// gridGroupByField = new GridGroupByField();
		/// gridGroupByField.FieldName = "EmployeeID";
		/// gridGroupByField.SortOrder = GridSortOrder.Descending;
		/// expression.GroupByFields.Add( gridGroupByField );
		///     </code>
		/// 	<code lang="VB" title="VB">
		/// Dim gridGroupByField As GridGroupByField
		///
		/// gridGroupByField = New GridGroupByField
		/// gridGroupByField.FieldName = "EmployeeID"
		/// gridGroupByField.SortOrder = GridSortOrder.Descending
		/// expression.GroupByFields.Add(gridGroupByField)
		///     </code>
		/// </example>
		/// <seealso cref="!:http://www.telerik.com/help/radgrid/v4_Net2/?grdGroupByProgrammaticDefinition.html">Programmatic GridGroupByField syntax</seealso>
		// Token: 0x170039B8 RID: 14776
		// (get) Token: 0x0600B235 RID: 45621 RVA: 0x0026CE80 File Offset: 0x0026B080
		// (set) Token: 0x0600B236 RID: 45622 RVA: 0x0026CE88 File Offset: 0x0026B088
		[NotifyParentProperty(true)]
		[DefaultValue(typeof(GridSortOrder), "Ascending")]
		public GridSortOrder SortOrder
		{
			get
			{
				return this._sortOrder;
			}
			set
			{
				this._sortOrder = value;
			}
		}

		/// <summary>
		///     Method setting the sort order applied for a <strong>GridGroupByField</strong> which
		///     is part of the <see cref="P:Telerik.Web.UI.GridGroupByExpression.GroupByFields" /> collection.
		/// </summary>
		/// <returns>N/A</returns>
		/// <remarks>
		///     Meaningful only for GridGroupByFields from the
		///     <see cref="P:Telerik.Web.UI.GridGroupByExpression.GroupByFields" /> collection
		/// </remarks>
		/// <example>
		/// 	<code lang="CS" title="C#">
		/// GridGroupByExpression groupExpression = new GridGroupByExpression(); 
		///
		/// groupByField = new GridGroupByField(); 
		/// groupByField.FieldName = "Received"; 
		/// groupExpression.SelectFields.Add(groupByField); 
		///
		/// groupByField = new GridGroupByField(); 
		/// groupByField.FieldName = "Received"; 
		/// groupByField.SetSortOrder(GridSortOrder.Ascending);
		/// groupExpression.GroupByFields.Add(groupByField); 
		///
		/// RadGrid1.MasterTableView.GroupByExpressions.Add(groupExpression);
		///     </code>
		/// 	<code lang="VB" title="VB">
		/// Dim groupExpression As GridGroupByExpression = New GridGroupByExpression()
		///
		/// Dim groupByField As GridGroupByField = New GridGroupByField()
		///
		/// groupByField = New GridGroupByField()
		/// groupByField.FieldName = "Received"
		/// groupExpression.SelectFields.Add(groupByField)
		///
		/// groupByField = New GridGroupByField()
		/// groupByField.FieldName = "Received"
		/// groupByField.SetSortOrder(GridSortOrder.Descending)
		/// groupExpression.GroupByFields.Add(groupByField)
		///
		/// RadGrid1.MasterTableView.GroupByExpressions.Add(groupExpression)
		///     </code>
		/// </example>
		// Token: 0x0600B237 RID: 45623 RVA: 0x0026CE94 File Offset: 0x0026B094
		public void SetSortOrder(string SortOrder)
		{
			try
			{
				this.SortOrder = (GridSortOrder)Enum.Parse(typeof(GridSortOrder), SortOrder);
			}
			catch
			{
				throw new GridGroupByException("Sort order " + SortOrder + " is unknown. Please check the expression syntax.");
			}
		}

		// Token: 0x170039B9 RID: 14777
		// (get) Token: 0x0600B238 RID: 45624 RVA: 0x0026CEE8 File Offset: 0x0026B0E8
		// (set) Token: 0x0600B239 RID: 45625 RVA: 0x0026CEF0 File Offset: 0x0026B0F0
		internal string RelationName
		{
			get
			{
				return this._relationName;
			}
			set
			{
				this._relationName = value;
			}
		}

		/// <remarks>
		/// 	<para>
		///         Meaningful only for fields in the
		///         <see cref="P:Telerik.Web.UI.GridGroupByExpression.SelectFields" /> collection.
		///     </para>
		/// 	<para>When rendering RadGrid is using this expression to format field's value. It
		///     is mandatory that {0} parameter is specified in the string - it will be replaced
		///     with field's runtime value.</para>
		/// </remarks>
		/// <summary>
		///     Gets or sets the string that will be used to format the GridGroupByField part of
		///     the <see cref="P:Telerik.Web.UI.GridGroupByExpression.SelectFields" /> collection.
		/// </summary>
		/// <value>
		/// String, formated by the GridGroupByField's FormatString property. It defaults to:
		/// "{0}".
		/// </value>
		/// <example>
		/// 	<code lang="CS" title="C#">
		/// GridGroupByField gridGroupByField;
		///
		/// gridGroupByField = new GridGroupByField();
		/// gridGroupByField.FieldName = "EmployeeID";
		/// gridGroupByField.FormatString = "&lt;strong&gt;{0}&lt;/strong&gt;";
		/// expression.SelectFields.Add( gridGroupByField );
		///     </code>
		/// 	<code lang="VB" title="VB">
		/// Dim gridGroupByField As GridGroupByField
		///
		/// gridGroupByField = New GridGroupByField
		/// gridGroupByField.FieldName = "EmployeeID"
		/// gridGroupByField.FormatString = "&lt;strong&gt;{0}&lt;/strong&gt;"
		/// expression.SelectFields.Add(gridGroupByField)
		///     </code>
		/// </example>
		/// <seealso cref="!:http://www.telerik.com/help/radgrid/v4_Net2/?grdGroupByDeclarativeDefinition.html">Declarative GridGroupByField syntax</seealso>
		/// <seealso cref="!:http://www.telerik.com/help/radgrid/v4_Net2/?grdGroupByProgrammaticDefinition.html">Programmatic GridGroupByField syntax</seealso>
		// Token: 0x170039BA RID: 14778
		// (get) Token: 0x0600B23A RID: 45626 RVA: 0x0026CEF9 File Offset: 0x0026B0F9
		// (set) Token: 0x0600B23B RID: 45627 RVA: 0x0026CF01 File Offset: 0x0026B101
		[Localizable(true)]
		[NotifyParentProperty(true)]
		[DefaultValue("")]
		public string FormatString
		{
			get
			{
				return this._formatString;
			}
			set
			{
				this._formatString = value;
			}
		}

		/// <remarks>
		///     Meaningful only for fields in the
		///     <see cref="P:Telerik.Web.UI.GridGroupByExpression.SelectFields" /> collection. When rendering
		///     RadGrid will override the <strong>FieldAlias</strong> value with the
		///     <strong>HeaderText</strong> specified.
		/// </remarks>
		/// <value>
		/// 	<strong>string</strong>, copied from the column's HeaderText if this group
		/// expression is based on a column. It defaults to the <strong>FieldAlias</strong> value
		/// (if specified).
		/// </value>
		/// <summary>
		///     Gets or sets the expression that will be displayed in the
		///     <see cref="T:Telerik.Web.UI.GridGroupHeaderItem" />.
		/// </summary>
		/// <example>
		/// 	<code lang="CS" title="C#">
		/// GridGroupByField gridGroupByField;
		///
		/// gridGroupByField = new GridGroupByField();
		/// gridGroupByField.FieldName = "EmployeeID";
		/// gridGroupByField.HeaderText = "EmployeeNo";
		/// expression.SelectFields.Add( gridGroupByField );
		///     </code>
		/// 	<code lang="VB" title="VB">
		/// Dim gridGroupByField As GridGroupByField
		///
		/// gridGroupByField = New GridGroupByField
		/// gridGroupByField.FieldName = "EmployeeID"
		/// gridGroupByField.HeaderText = "EmployeeNo"
		/// expression.SelectFields.Add(gridGroupByField)
		///     </code>
		/// </example>
		/// <seealso cref="!:http://www.telerik.com/help/radgrid/v4_Net2/?grdGroupByProgrammaticDefinition.html">Programmatic GridGroupByField syntax</seealso>
		// Token: 0x170039BB RID: 14779
		// (get) Token: 0x0600B23C RID: 45628 RVA: 0x0026CF0A File Offset: 0x0026B10A
		// (set) Token: 0x0600B23D RID: 45629 RVA: 0x0026CF12 File Offset: 0x0026B112
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[Localizable(true)]
		public string HeaderText
		{
			get
			{
				return this._headerText;
			}
			set
			{
				this._headerText = value;
			}
		}

		/// <summary>
		///     Method which gets the <strong>HeaderText</strong> value from GridGroupByField part
		///     of the <see cref="P:Telerik.Web.UI.GridGroupByExpression.SelectFields" /> collection
		/// </summary>
		/// <returns>String containing the <strong>HeaderText</strong> value</returns>
		/// <remarks>
		///     Meaningful only for GridGroupByFields from the
		///     <see cref="P:Telerik.Web.UI.GridGroupByExpression.SelectFields" /> collection
		/// </remarks>
		/// <example>
		/// 	<code lang="VB" title="VB">
		/// Dim groupExpression As GridGroupByExpression = RadGrid1.MasterTableView.GroupByExpressions(0)
		/// Dim headerText as String = groupExpression.SelectFields(0).GetHeaderText()
		///     </code>
		/// 	<code lang="CS" title="C#">
		/// GridGroupByExpression groupExpression = RadGrid1.MasterTableView.GroupByExpressions[0] as GridGroupByExpression;
		/// String headerText = groupExpression.SelectFields[0].GetHeaderText()
		///     </code>
		/// </example>
		// Token: 0x0600B23E RID: 45630 RVA: 0x0026CF1B File Offset: 0x0026B11B
		public string GetHeaderText()
		{
			this.Validate();
			if (!string.IsNullOrEmpty(this.HeaderText))
			{
				return this.HeaderText;
			}
			return this.FieldAlias;
		}

		/// <summary>
		/// 	<para>Gets or sets the string that separates header text from value text as the
		///     field is rendered in the <strong>GroupHeaderItems</strong>.</para>
		/// </summary>
		/// <value>
		/// 	<para>string, represents the separator between the header text and value
		///     text.</para>
		/// 	<para>This field value defaults to <strong>": "</strong>.</para>
		/// </value>
		/// <example>
		/// 	<code lang="CS" title="C#">
		/// GridGroupByField gridGroupByField;
		///
		/// gridGroupByField = new GridGroupByField();
		/// gridGroupByField.FieldName = "EmployeeID";
		/// gridGroupByField.HeaderValueSeparator = " for current group: ";
		/// expression.SelectFields.Add( gridGroupByField );
		///     </code>
		/// 	<code lang="VB" title="VB">
		/// Dim gridGroupByField As GridGroupByField
		///
		/// gridGroupByField = New GridGroupByField
		/// gridGroupByField.FieldName = "EmployeeID"
		/// gridGroupByField.HeaderValueSeparator = " for current group: "
		/// expression.SelectFields.Add(gridGroupByField)
		///     </code>
		/// </example>
		/// <remarks>
		///     Meaningful only for fields in the
		///     <see cref="P:Telerik.Web.UI.GridGroupByExpression.SelectFields" /> collection.
		/// </remarks>
		/// <seealso cref="!:http://www.telerik.com/help/radgrid/v4_Net2/?grdGroupByProgrammaticDefinition.html">Programmatic GridGroupByField syntax</seealso>
		/// <seealso cref="!:http://www.telerik.com/help/radgrid/v4_Net2/?grdGroupByDeclarativeDefinition.html">Declarative GridGroupByField syntax</seealso>
		// Token: 0x170039BC RID: 14780
		// (get) Token: 0x0600B23F RID: 45631 RVA: 0x0026CF3D File Offset: 0x0026B13D
		// (set) Token: 0x0600B240 RID: 45632 RVA: 0x0026CF45 File Offset: 0x0026B145
		[DefaultValue(": ")]
		[Localizable(true)]
		[NotifyParentProperty(true)]
		public string HeaderValueSeparator
		{
			get
			{
				return this._headerValueSeparator;
			}
			set
			{
				this._headerValueSeparator = value;
			}
		}

		/// <summary>
		///     Method which gets the <strong>FormatString</strong> value from GridGroupByField
		///     part of the <see cref="P:Telerik.Web.UI.GridGroupByExpression.SelectFields" /> collection
		/// </summary>
		/// <returns>String containing the <strong>FormatString</strong> value</returns>
		/// <remarks>
		///     Meaningful only for GridGroupByFields from the
		///     <see cref="P:Telerik.Web.UI.GridGroupByExpression.SelectFields" /> collection
		/// </remarks>
		/// <example>
		/// 	<code lang="VB" title="VB">
		/// Dim groupExpression As GridGroupByExpression = RadGrid1.MasterTableView.GroupByExpressions(0)
		/// Dim formatString As String = groupExpression.SelectFields(0).GetFormatString()
		///     </code>
		/// 	<code lang="CS" title="C#">
		/// GridGroupByExpression groupExpression = RadGrid1.MasterTableView.GroupByExpressions[0] As GridGroupByExpression; 
		/// String formatString = groupExpression.SelectFields[0].GetFormatString()
		///     </code>
		/// </example>
		// Token: 0x0600B241 RID: 45633 RVA: 0x0026CF50 File Offset: 0x0026B150
		public string GetFormatString()
		{
			this.Validate();
			if (!string.IsNullOrEmpty(this.FormatString))
			{
				return this.GetHeaderText() + this.HeaderValueSeparator + this.FormatString;
			}
			return this.GetHeaderText() + this.HeaderValueSeparator + "{0}";
		}

		/// <summary>Inherited but not used</summary>
		// Token: 0x0600B242 RID: 45634 RVA: 0x0026CFA0 File Offset: 0x0026B1A0
		public void Validate()
		{
			if (string.IsNullOrEmpty(this.FieldName))
			{
				throw new GridGroupByException("Field definition is not valid. Field name cannot be null or empty.");
			}
			if (this.FieldName.IndexOfAny(GridGroupByField.InvalidChars) >= 0)
			{
				throw new GridGroupByException("Field definition is not valid. FieldName contains invalid characters: " + this.FieldName);
			}
			if (string.IsNullOrEmpty(this.FieldAlias))
			{
				throw new GridGroupByException("Field definition is not valid. FieldAlias cannot be null or empty.");
			}
			if (this.FieldAlias.IndexOfAny(GridGroupByField.InvalidChars) >= 0)
			{
				throw new GridGroupByException("Field definition is not valid. FieldAlias contains invalid characters: " + this.FieldAlias);
			}
		}

		/// <summary>
		/// Method that retrieves a <b>System.String</b> that indicates the current
		/// object
		/// </summary>
		/// <returns>The string format of the object.</returns>
		/// <seealso cref="!:http://msdn.microsoft.com/library/default.asp?url=/workshop/webcontrols/webforms/library/shared/tostring.asp">Object.ToString()</seealso>
		// Token: 0x0600B243 RID: 45635 RVA: 0x0026D030 File Offset: 0x0026B230
		public override string ToString()
		{
			this.Validate();
			string text = "";
			if (this.Aggregate != GridAggregateFunction.None)
			{
				text = text + this.Aggregate.ToString().ToLower() + "(";
			}
			text += this.FieldName;
			if (this.Aggregate != GridAggregateFunction.None)
			{
				text += ")";
			}
			if (this.FieldAlias != this.FieldName)
			{
				string text2 = this.FieldAlias.Replace(" ", "");
				text = text + " " + text2;
			}
			return text + " " + this.GetSortOrderAsString();
		}

		// Token: 0x0600B244 RID: 45636 RVA: 0x0026D0DC File Offset: 0x0026B2DC
		internal string GetSortOrderAsString()
		{
			if (this.SortOrder != GridSortOrder.Ascending)
			{
				return GridSortExpression.SortOrderAsString(this.SortOrder);
			}
			return string.Empty;
		}

		/// <summary>Inherited but not used</summary>
		// Token: 0x0600B245 RID: 45637 RVA: 0x0026D0F8 File Offset: 0x0026B2F8
		public void CopyFrom(GridGroupByField field)
		{
			this.FieldName = field.FieldName;
			this.FieldAlias = field.FieldAlias;
			this.Aggregate = field.Aggregate;
			this.FormatString = field.FormatString;
			this.HeaderText = field.HeaderText;
			this.HeaderValueSeparator = field.HeaderValueSeparator;
			this.RelationName = field.RelationName;
			this.SortOrder = field.SortOrder;
		}

		// Token: 0x04002EF2 RID: 12018
		private string _fieldName;

		// Token: 0x04002EF3 RID: 12019
		private string _fieldAlias;

		// Token: 0x04002EF4 RID: 12020
		private GridAggregateFunction _aggregate;

		// Token: 0x04002EF5 RID: 12021
		private GridSortOrder _sortOrder = GridSortOrder.Ascending;

		// Token: 0x04002EF6 RID: 12022
		private string _relationName;

		// Token: 0x04002EF7 RID: 12023
		private string _formatString;

		// Token: 0x04002EF8 RID: 12024
		private string _headerText;

		// Token: 0x04002EF9 RID: 12025
		private string _headerValueSeparator = ": ";

		// Token: 0x04002EFA RID: 12026
		private static readonly char[] InvalidChars = new char[]
		{
			' ', '!', ',', '|', '"', '\'', ';', '\\', '/', '(',
			')', '[', ']'
		};
	}
}
