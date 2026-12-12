using System;
using System.Collections;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents a formatter that creates a string representation of a filter expression 
	/// using the passed field name and data type. The expression uses Dynamic LINQ syntax.
	/// </summary>
	// Token: 0x02001872 RID: 6258
	public class RadFilterDLinqExpressionFormatter : IRadFilterExpressionFormatter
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
		// Token: 0x0600F2C6 RID: 62150 RVA: 0x003749B0 File Offset: 0x00372BB0
		public string FormatFieldName(string fieldName, Type dataType, bool isCaseSensitive)
		{
			dataType = RadFilterTypeHelper.GetNonNullableType(dataType);
			if (dataType == typeof(string))
			{
				string text = (isCaseSensitive ? "" : ".ToUpper()");
				return string.Format("iif(it.{0}==null,\"\",it.{0}).ToString(){1}", fieldName, text);
			}
			if (dataType == typeof(char))
			{
				string text2 = (isCaseSensitive ? "" : ".ToUpper()");
				return string.Format("Char(iif(it.{0}==null,'''',it.{0})).ToString(){1}", fieldName, text2);
			}
			return string.Format("it.{0}", fieldName);
		}

		// Token: 0x0600F2C7 RID: 62151 RVA: 0x00374A30 File Offset: 0x00372C30
		internal static ArrayList PrepareFieldValueFormat(ArrayList values, Type forType, bool isCaseSensitive)
		{
			ArrayList arrayList = new ArrayList();
			forType = RadFilterTypeHelper.GetNonNullableType(forType);
			for (int i = 0; i < values.Count; i++)
			{
				string text;
				if (forType == typeof(TimeSpan))
				{
					text = "TimeSpan.Parse(\"{0}\")";
				}
				else if (forType == typeof(DateTime))
				{
					text = "DateTime.Parse(\"{0}\")";
				}
				else if (forType == typeof(Guid))
				{
					text = "Guid(\"{0}\").ToString()";
				}
				else if (forType == typeof(string) || forType == typeof(char))
				{
					text = (isCaseSensitive ? "\"{0}\"" : "\"{0}\".ToUpper()");
				}
				else
				{
					text = "{0}";
				}
				arrayList.Add(string.Format(text, (values[i] == null) ? "null" : values[i]));
			}
			return arrayList;
		}

		/// <summary>
		/// Formats the string expression using the passed filter value(s).
		/// </summary>
		/// <param name="values">An ArrayList with the expression values.</param>
		/// <param name="forType">The data type of the expression.</param>
		/// <param name="isCaseSensitive">A boolean value indicating whether the formatted expression
		/// should be case-sensitive.</param>
		/// <returns><returns>A formatted string representing the filter expression.</returns></returns>
		// Token: 0x0600F2C8 RID: 62152 RVA: 0x00374B11 File Offset: 0x00372D11
		public ArrayList FormatFieldValue(ArrayList values, Type forType, bool isCaseSensitive)
		{
			return RadFilterDLinqExpressionFormatter.PrepareFieldValueFormat(values, forType, isCaseSensitive);
		}
	}
}
