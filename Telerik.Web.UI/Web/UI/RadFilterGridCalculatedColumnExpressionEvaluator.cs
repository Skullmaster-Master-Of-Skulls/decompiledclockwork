using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents an expression evaluator used for building filter expressions for 
	/// <see cref="T:Telerik.Web.UI.RadGrid" /> in scenarios where a calculated column is present.
	/// </summary>
	// Token: 0x020018D0 RID: 6352
	public abstract class RadFilterGridCalculatedColumnExpressionEvaluator : RadFilterDynamicLinqExpressionEvaluator
	{
		/// <summary>
		/// Returns a reference to the RadFilterDynamicLinqExpressionEvaluator instance.
		/// </summary>
		/// <param name="function">The RadFilterFunction used in the evaluated filter expression.</param>
		/// <returns>The RadFilterDynamicLinqExpressionEvaluator for the specific function provided.</returns>
		// Token: 0x0600F5A6 RID: 62886 RVA: 0x0037C3E4 File Offset: 0x0037A5E4
		public new static RadFilterDynamicLinqExpressionEvaluator GetEvaluator(RadFilterFunction function)
		{
			RadFilterDynamicLinqExpressionEvaluator evaluator = RadFilterDynamicLinqExpressionEvaluator.GetEvaluator(function);
			evaluator.Formatter = new RadFilterGridCalculatedColumnExpressionFormatter();
			return evaluator;
		}
	}
}
