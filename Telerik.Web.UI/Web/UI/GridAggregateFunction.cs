using System;

namespace Telerik.Web.UI
{
	/// <summary>
	///     Enumeration representing the aggregate functions which can be applied to a
	///     GridGroupByField (part of <see cref="P:Telerik.Web.UI.GridGroupByExpression.SelectFields" />
	///     collection)
	/// </summary>
	/// <remarks>
	///     Meaningful only when GridGroupByField is part of
	///     <see cref="P:Telerik.Web.UI.GridGroupByExpression.SelectFields" /> collection
	/// </remarks>
	/// <seealso cref="!:http://www.telerik.com/help/radgrid/v4_Net2/?grdGroupByProgrammaticDefinition.html">Programmatic GridGroupByField syntax</seealso>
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
	// Token: 0x02001104 RID: 4356
	public enum GridAggregateFunction
	{
		// Token: 0x04002EE8 RID: 12008
		None,
		// Token: 0x04002EE9 RID: 12009
		Sum,
		// Token: 0x04002EEA RID: 12010
		Min,
		// Token: 0x04002EEB RID: 12011
		Max,
		// Token: 0x04002EEC RID: 12012
		Last,
		// Token: 0x04002EED RID: 12013
		First,
		// Token: 0x04002EEE RID: 12014
		Count,
		// Token: 0x04002EEF RID: 12015
		Avg,
		// Token: 0x04002EF0 RID: 12016
		CountDistinct,
		// Token: 0x04002EF1 RID: 12017
		Custom
	}
}
