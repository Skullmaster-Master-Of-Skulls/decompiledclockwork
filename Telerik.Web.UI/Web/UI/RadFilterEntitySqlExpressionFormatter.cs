using System;
using System.Collections;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents a formatter that creates a string representation of a filter expression 
	/// using the passed field name and data type. The expression uses Entity SQL syntax.
	/// </summary>
	// Token: 0x02001873 RID: 6259
	public class RadFilterEntitySqlExpressionFormatter : IRadFilterExpressionFormatter
	{
		/// <summary>
		/// Creates a formatted string using the respective syntax that is populated with the 
		/// provided field name and data type parameters.
		/// </summary>
		/// <param name="fieldName">The name of the field the expression is built for.</param>
		/// <param name="dataType">The data type of the field the expression is built for.</param>
		/// <param name="isCaseSensitive">A boolean value indicating whether the formatted expression
		/// should be case-sensitive.</param>
		/// <returns>A formatted string representing the filter expression.</returns>
		// Token: 0x0600F2CA RID: 62154 RVA: 0x00374B23 File Offset: 0x00372D23
		public string FormatFieldName(string fieldName, Type dataType, bool isCaseSensitive)
		{
			return string.Format("it.{0}", fieldName);
		}

		/// <summary>
		/// Formats the string expression using the passed filter value(s).
		/// </summary>
		/// <param name="values">An ArrayList with the expression values.</param>
		/// <param name="forType">The data type of the expression.</param>
		/// <param name="isCaseSensitive">A boolean value indicating whether the formatted expression
		/// should be case-sensitive.</param>
		/// <returns><returns>A formatted string representing the filter expression.</returns></returns>
		// Token: 0x0600F2CB RID: 62155 RVA: 0x00374B30 File Offset: 0x00372D30
		public ArrayList FormatFieldValue(ArrayList values, Type forType, bool isCaseSensitive)
		{
			ArrayList arrayList = new ArrayList();
			forType = RadFilterTypeHelper.GetNonNullableType(forType);
			for (int i = 0; i < values.Count; i++)
			{
				string text;
				if (forType == typeof(TimeSpan))
				{
					text = "TIME'{0}')";
				}
				else if (forType == typeof(DateTime))
				{
					text = "DATETIME'{0}'";
				}
				else if (forType == typeof(Guid))
				{
					text = "GUID('{0}')";
				}
				else if (forType == typeof(string) || forType == typeof(char))
				{
					text = "\"{0}\"";
				}
				else if (forType == typeof(decimal))
				{
					text = "{0}m";
				}
				else
				{
					text = "{0}";
				}
				if (forType == typeof(DateTime))
				{
					arrayList.Add(string.Format(text, ((DateTime)values[i]).ToString("yyyy-MM-dd HH:mm")));
				}
				else
				{
					arrayList.Add(string.Format(text, values[i]));
				}
			}
			return arrayList;
		}
	}
}
