using System;
using System.Collections;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents a formatter that creates a string representation of a filter expression 
	/// using the passed field name and data type. The expression uses LINQ syntax.
	/// </summary>
	// Token: 0x02001875 RID: 6261
	public class RadFilterLinqRowExpressionFormatter : IRadFilterExpressionFormatter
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
		// Token: 0x0600F2D1 RID: 62161 RVA: 0x00374D6C File Offset: 0x00372F6C
		public string FormatFieldName(string fieldName, Type dataType, bool isCaseSensitive)
		{
			dataType = RadFilterTypeHelper.GetNonNullableType(dataType);
			if (dataType == typeof(string) || dataType == typeof(char))
			{
				string text = (isCaseSensitive ? "" : ".ToUpper()");
				return string.Format("it[\"{0}\"].ToString(){1}", fieldName, text);
			}
			if (dataType == typeof(Guid))
			{
				string text2 = "Guid(iif(it[\"{0}\"]==Convert.DBNull,null,it[\"{0}\"])).ToString()";
				return string.Format(text2, fieldName, dataType.Name);
			}
			string text3 = "Convert.To{1}(iif(it[\"{0}\"]==Convert.DBNull,null,it[\"{0}\"]))";
			return string.Format(text3, fieldName, dataType.Name);
		}

		/// <summary>
		/// Formats the string expression using the passed filter value(s).
		/// </summary>
		/// <param name="values">An ArrayList with the expression values.</param>
		/// <param name="forType">The data type of the expression.</param>
		/// <param name="isCaseSensitive">A boolean value indicating whether the formatted expression
		/// should be case-sensitive.</param>
		/// <returns><returns>A formatted string representing the filter expression.</returns></returns>
		// Token: 0x0600F2D2 RID: 62162 RVA: 0x00374DFB File Offset: 0x00372FFB
		public ArrayList FormatFieldValue(ArrayList values, Type forType, bool isCaseSensitive)
		{
			return RadFilterDLinqExpressionFormatter.PrepareFieldValueFormat(values, forType, isCaseSensitive);
		}
	}
}
