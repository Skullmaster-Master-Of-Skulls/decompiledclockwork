using System;
using System.Collections;
using System.Globalization;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents a formatter that creates a string representation of a filter expression 
	/// using the passed field name and data type. The expression uses OQL syntax.
	/// </summary>
	// Token: 0x02001874 RID: 6260
	public class RadFilterOqlExpressionFormatter : IRadFilterExpressionFormatter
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
		// Token: 0x0600F2CD RID: 62157 RVA: 0x00374C56 File Offset: 0x00372E56
		public string FormatFieldName(string fieldName, Type dataType, bool isCaseSensitive)
		{
			return string.Format("{0}", fieldName);
		}

		/// <summary>
		/// Formats the string expression using the passed filter value(s).
		/// </summary>
		/// <param name="values">An ArrayList with the expression values.</param>
		/// <param name="forType">The data type of the expression.</param>
		/// <param name="isCaseSensitive">A boolean value indicating whether the formatted expression
		/// should be case-sensitive.</param>
		/// <returns><returns>A formatted string representing the filter expression.</returns></returns>
		// Token: 0x0600F2CE RID: 62158 RVA: 0x00374C64 File Offset: 0x00372E64
		public ArrayList FormatFieldValue(ArrayList values, Type forType, bool isCaseSensitive)
		{
			ArrayList arrayList = new ArrayList();
			forType = RadFilterTypeHelper.GetNonNullableType(forType);
			for (int i = 0; i < values.Count; i++)
			{
				if (forType == typeof(TimeSpan))
				{
					DateTime dateTime = new DateTime(((TimeSpan)values[i]).Ticks);
					arrayList.Add(this.FormatDateTime(dateTime));
				}
				else if (forType == typeof(DateTime))
				{
					arrayList.Add(this.FormatDateTime((DateTime)values[i]));
				}
				else if (forType == typeof(string))
				{
					arrayList.Add(string.Format("\"{0}\"", values[i]));
				}
				else
				{
					arrayList.Add(string.Format("{0}", values[i]));
				}
			}
			return arrayList;
		}

		/// <summary>
		/// Creates a formatted string representing a DateTime value, using invariant DateFormatInfo.
		/// </summary>
		/// <param name="value">The DateTime value to create a formatted string from.</param>
		/// <returns>The resulting string that represents the DateTime value.</returns>
		// Token: 0x0600F2CF RID: 62159 RVA: 0x00374D45 File Offset: 0x00372F45
		public string FormatDateTime(DateTime value)
		{
			return string.Format("timestamp '{0}'", value.ToString("yyyy-MM-dd H:mm:ss", DateTimeFormatInfo.InvariantInfo));
		}
	}
}
