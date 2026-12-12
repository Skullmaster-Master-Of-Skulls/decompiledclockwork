using System;
using System.Collections;

namespace Telerik.Web.UI
{
	// Token: 0x020018F0 RID: 6384
	internal class RadFilterSqlLessThanOrEqualToExpressionEvaluator : RadFilterSqlExpressionEvaluator
	{
		// Token: 0x0600F603 RID: 62979 RVA: 0x0037D310 File Offset: 0x0037B510
		public override RadFilterEvaluationData GetEvaluationData(RadFilterNonGroupExpression expression)
		{
			string text;
			if (base.ShouldAddQoutes(expression.FieldType))
			{
				text = "[{0}] <= '{1}'";
			}
			else
			{
				text = "[{0}] <= {1}";
			}
			ArrayList arrayList = this.ExtractPlaceHolders((IRadFilterValueExpression)expression, expression.FieldName);
			return new RadFilterEvaluationData(expression, arrayList, text);
		}
	}
}
