using System;
using System.Collections;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents a formatter that creates a string representation of a filter expression 
	/// using the passed field name and data type. The expression is useful when <see cref="T:Telerik.Web.UI.RadGrid" />
	/// is pointed as a filter container.
	/// </summary>
	// Token: 0x02001877 RID: 6263
	public class RadFilterGridCalculatedColumnExpressionFormatter : IRadFilterExpressionFormatter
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
		// Token: 0x0600F2D7 RID: 62167 RVA: 0x00374EA0 File Offset: 0x003730A0
		public string FormatFieldName(string fieldName, Type dataType, bool isCaseSensitive)
		{
			dataType = RadFilterTypeHelper.GetNonNullableType(dataType);
			if (dataType == typeof(string))
			{
				string text = (isCaseSensitive ? "" : ".ToUpper()");
				return string.Format("{0}.ToString(){1}", fieldName, text);
			}
			if (dataType == typeof(char))
			{
				string text2 = (isCaseSensitive ? "" : ".ToUpper()");
				return string.Format("Char(iif(it.{0}==null,'''',it.{0})).ToString(){1}", fieldName, text2);
			}
			return string.Format("({1}?({0}))", fieldName, dataType.Name);
		}

		/// <summary>
		/// Formats the string expression using the passed filter value(s).
		/// </summary>
		/// <param name="values">An ArrayList with the expression values.</param>
		/// <param name="forType">The data type of the expression.</param>
		/// <param name="isCaseSensitive">A boolean value indicating whether the formatted expression
		/// should be case-sensitive.</param>
		/// <returns><returns>A formatted string representing the filter expression.</returns></returns>
		// Token: 0x0600F2D8 RID: 62168 RVA: 0x00374F24 File Offset: 0x00373124
		public ArrayList FormatFieldValue(ArrayList values, Type forType, bool isCaseSensitive)
		{
			return RadFilterDLinqExpressionFormatter.PrepareFieldValueFormat(values, forType, isCaseSensitive);
		}
	}
}
