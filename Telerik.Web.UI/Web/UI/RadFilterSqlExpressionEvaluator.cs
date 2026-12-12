using System;
using System.Collections;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents a base for the SQL expression evaluator classes in <see cref="T:Telerik.Web.UI.RadFilter" />
	/// </summary>
	// Token: 0x020018E3 RID: 6371
	public abstract class RadFilterSqlExpressionEvaluator : RadFilterExpressionEvaluatorBase
	{
		/// <summary>
		/// Based on a passed RadFilterFunction object returns a specific RadFilterSqlExpressionEvaluator object.
		/// </summary>
		/// <param name="function">A RadFilterFunction instance representing the current filter function.</param>
		/// <returns>A RadFilterSqlEvaluator inherited object representing a specific evaluator, based on the 
		/// provided function.</returns>
		// Token: 0x0600F5E6 RID: 62950 RVA: 0x0037CE1C File Offset: 0x0037B01C
		public static RadFilterSqlExpressionEvaluator GetEvaluator(RadFilterFunction function)
		{
			RadFilterSqlExpressionEvaluator radFilterSqlExpressionEvaluator;
			switch (function)
			{
			case RadFilterFunction.Contains:
				radFilterSqlExpressionEvaluator = new RadFilterSqlContainsExpressionEvaluator();
				break;
			case RadFilterFunction.DoesNotContain:
				radFilterSqlExpressionEvaluator = new RadFilterSqlDoesNotContainExpressionEvaluator();
				break;
			case RadFilterFunction.StartsWith:
				radFilterSqlExpressionEvaluator = new RadFilterSqlStartsWithExpressionEvaluator();
				break;
			case RadFilterFunction.EndsWith:
				radFilterSqlExpressionEvaluator = new RadFilterSqlEndsWithExpressionEvaluator();
				break;
			case RadFilterFunction.EqualTo:
				radFilterSqlExpressionEvaluator = new RadFilterSqlEqualToExpressionEvaluator();
				break;
			case RadFilterFunction.NotEqualTo:
				radFilterSqlExpressionEvaluator = new RadFilterSqlNotEqualToExpressionEvaluator();
				break;
			case RadFilterFunction.GreaterThan:
				radFilterSqlExpressionEvaluator = new RadFilterSqlGreaterThanExpressionEvaluator();
				break;
			case RadFilterFunction.LessThan:
				radFilterSqlExpressionEvaluator = new RadFilterSqlLessThanExpressionEvaluator();
				break;
			case RadFilterFunction.GreaterThanOrEqualTo:
				radFilterSqlExpressionEvaluator = new RadFilterSqlGreaterThanOrEqualToExpressionEvaluator();
				break;
			case RadFilterFunction.LessThanOrEqualTo:
				radFilterSqlExpressionEvaluator = new RadFilterSqlLessThanOrEqualToExpressionEvaluator();
				break;
			case RadFilterFunction.Between:
				radFilterSqlExpressionEvaluator = new RadFilterSqlBetweenExpressionEvaluator();
				break;
			case RadFilterFunction.NotBetween:
				radFilterSqlExpressionEvaluator = new RadFilterSqlNotBetweenExpressionEvaluator();
				break;
			case RadFilterFunction.IsEmpty:
				radFilterSqlExpressionEvaluator = new RadFilterSqlIsEmptyExpressionEvaluator();
				break;
			case RadFilterFunction.NotIsEmpty:
				radFilterSqlExpressionEvaluator = new RadFilterSqlNotIsEmptyExpressionEvaluator();
				break;
			case RadFilterFunction.IsNull:
				radFilterSqlExpressionEvaluator = new RadFilterSqlIsNullExpressionEvaluator();
				break;
			case RadFilterFunction.NotIsNull:
				radFilterSqlExpressionEvaluator = new RadFilterSqlNotIsNullExpressionEvaluator();
				break;
			default:
				radFilterSqlExpressionEvaluator = new RadFilterSqlEqualToExpressionEvaluator();
				break;
			}
			return radFilterSqlExpressionEvaluator;
		}

		// Token: 0x0600F5E7 RID: 62951 RVA: 0x0037CF00 File Offset: 0x0037B100
		protected virtual ArrayList ExtractPlaceHolders(IRadFilterValueExpression valueExpression, string fieldName)
		{
			ArrayList arrayList = this.EnsureQoutes(valueExpression.Values);
			arrayList.Insert(0, fieldName);
			return arrayList;
		}

		// Token: 0x0600F5E8 RID: 62952 RVA: 0x0037CF24 File Offset: 0x0037B124
		protected bool ShouldAddQoutes(Type valueType)
		{
			return valueType == typeof(string) || valueType == typeof(char) || valueType == typeof(Guid) || valueType == typeof(DateTime) || valueType == typeof(TimeSpan) || valueType == typeof(bool) || valueType == typeof(object);
		}

		// Token: 0x0600F5E9 RID: 62953 RVA: 0x0037CFB4 File Offset: 0x0037B1B4
		protected ArrayList EnsureQoutes(ArrayList sourceList)
		{
			int i = 0;
			int count = sourceList.Count;
			while (i < count)
			{
				object obj = sourceList[i];
				if (obj is string)
				{
					sourceList[i] = obj.ToString().Replace("'", "''");
				}
				i++;
			}
			return sourceList;
		}
	}
}
