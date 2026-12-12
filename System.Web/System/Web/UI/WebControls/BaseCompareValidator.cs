using System;
using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;

namespace System.Web.UI.WebControls
{
	/// <summary>Serves as the abstract base class for validation controls that perform typed comparisons. </summary>
	// Token: 0x0200037A RID: 890
	public abstract class BaseCompareValidator : BaseValidator
	{
		/// <summary>Gets or sets the data type that the values being compared are converted to before the comparison is made.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ValidationDataType" /> enumeration values. The default value is <see langword="String" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified data type is not one of the <see cref="T:System.Web.UI.WebControls.ValidationDataType" /> values.</exception>
		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x060028FB RID: 10491 RVA: 0x00084540 File Offset: 0x00082740
		// (set) Token: 0x060028FC RID: 10492 RVA: 0x00084569 File Offset: 0x00082769
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(ValidationDataType.String)]
		[WebSysDescription("RangeValidator_Type")]
		public ValidationDataType Type
		{
			get
			{
				object obj = this.ViewState["Type"];
				if (obj != null)
				{
					return (ValidationDataType)obj;
				}
				return ValidationDataType.String;
			}
			set
			{
				if (value < ValidationDataType.String || value > ValidationDataType.Currency)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["Type"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether values are converted to a culture-neutral format before being compared.</summary>
		/// <returns>
		///     <see langword="true" /> to convert values to a culture-neutral format before they are compared; otherwise, <see langword="false" />.The default is <see langword="false" />.</returns>
		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x060028FD RID: 10493 RVA: 0x00084594 File Offset: 0x00082794
		// (set) Token: 0x060028FE RID: 10494 RVA: 0x000845BD File Offset: 0x000827BD
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(false)]
		[WebSysDescription("BaseCompareValidator_CultureInvariantValues")]
		public bool CultureInvariantValues
		{
			get
			{
				object obj = this.ViewState["CultureInvariantValues"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["CultureInvariantValues"] = value;
			}
		}

		/// <summary>Adds the HTML attributes and styles that need to be rendered for the control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x060028FF RID: 10495 RVA: 0x000845D8 File Offset: 0x000827D8
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (base.RenderUplevel)
			{
				ValidationDataType type = this.Type;
				if (type != ValidationDataType.String)
				{
					string clientID = this.ClientID;
					HtmlTextWriter htmlTextWriter = ((base.EnableLegacyRendering || base.IsUnobtrusive) ? writer : null);
					base.AddExpandoAttribute(htmlTextWriter, clientID, "type", PropertyConverter.EnumToString(typeof(ValidationDataType), type), false);
					NumberFormatInfo currentInfo = NumberFormatInfo.CurrentInfo;
					if (type == ValidationDataType.Double)
					{
						string numberDecimalSeparator = currentInfo.NumberDecimalSeparator;
						base.AddExpandoAttribute(htmlTextWriter, clientID, "decimalchar", numberDecimalSeparator);
						return;
					}
					if (type == ValidationDataType.Currency)
					{
						string currencyDecimalSeparator = currentInfo.CurrencyDecimalSeparator;
						base.AddExpandoAttribute(htmlTextWriter, clientID, "decimalchar", currencyDecimalSeparator);
						string text = currentInfo.CurrencyGroupSeparator;
						if (text[0] == '\u00a0')
						{
							text = " ";
						}
						base.AddExpandoAttribute(htmlTextWriter, clientID, "groupchar", text);
						base.AddExpandoAttribute(htmlTextWriter, clientID, "digits", currentInfo.CurrencyDecimalDigits.ToString(NumberFormatInfo.InvariantInfo), false);
						int currencyGroupSize = BaseCompareValidator.GetCurrencyGroupSize(currentInfo);
						if (currencyGroupSize > 0)
						{
							base.AddExpandoAttribute(htmlTextWriter, clientID, "groupsize", currencyGroupSize.ToString(NumberFormatInfo.InvariantInfo), false);
							return;
						}
					}
					else if (type == ValidationDataType.Date)
					{
						base.AddExpandoAttribute(htmlTextWriter, clientID, "dateorder", BaseCompareValidator.GetDateElementOrder(), false);
						base.AddExpandoAttribute(htmlTextWriter, clientID, "cutoffyear", BaseCompareValidator.CutoffYear.ToString(NumberFormatInfo.InvariantInfo), false);
						int year = DateTime.Today.Year;
						base.AddExpandoAttribute(htmlTextWriter, clientID, "century", (year - year % 100).ToString(NumberFormatInfo.InvariantInfo), false);
					}
				}
			}
		}

		/// <summary>Determines whether the specified string can be converted to the specified data type. This version of the overloaded method tests currency, double, and date values using the format used by the current culture.</summary>
		/// <param name="text">The string to test.</param>
		/// <param name="type">One of the <see cref="T:System.Web.UI.WebControls.ValidationDataType" /> values.</param>
		/// <returns>
		///     <see langword="true" /> if the specified data string can be converted to the specified data type; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002900 RID: 10496 RVA: 0x00084769 File Offset: 0x00082969
		public static bool CanConvert(string text, ValidationDataType type)
		{
			return BaseCompareValidator.CanConvert(text, type, false);
		}

		/// <summary>Determines whether the specified string can be converted to the specified data type. This version of the overloaded method allows you to specify whether values are tested using a culture-neutral format.</summary>
		/// <param name="text">The string to test.</param>
		/// <param name="type">One of the <see cref="T:System.Web.UI.WebControls.ValidationDataType" /> enumeration values.</param>
		/// <param name="cultureInvariant">
		///       <see langword="true" /> to test values using a culture-neutral format; otherwise, <see langword="false" />.</param>
		/// <returns>
		///     <see langword="true" /> if the specified data string can be converted to the specified data type; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002901 RID: 10497 RVA: 0x00084774 File Offset: 0x00082974
		public static bool CanConvert(string text, ValidationDataType type, bool cultureInvariant)
		{
			object obj = null;
			return BaseCompareValidator.Convert(text, type, cultureInvariant, out obj);
		}

		/// <summary>Determines the order in which the month, day, and year appear in a date value for the current culture.</summary>
		/// <returns>A string that represents the order in which the month, day, and year appear in a date value for the current culture.</returns>
		// Token: 0x06002902 RID: 10498 RVA: 0x00084790 File Offset: 0x00082990
		protected static string GetDateElementOrder()
		{
			DateTimeFormatInfo currentInfo = DateTimeFormatInfo.CurrentInfo;
			string shortDatePattern = currentInfo.ShortDatePattern;
			if (shortDatePattern.IndexOf('y') < shortDatePattern.IndexOf('M'))
			{
				return "ymd";
			}
			if (shortDatePattern.IndexOf('M') < shortDatePattern.IndexOf('d'))
			{
				return "mdy";
			}
			return "dmy";
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x000847E0 File Offset: 0x000829E0
		private static int GetCurrencyGroupSize(NumberFormatInfo info)
		{
			int[] currencyGroupSizes = info.CurrencyGroupSizes;
			if (currencyGroupSizes != null && currencyGroupSizes.Length == 1)
			{
				return currencyGroupSizes[0];
			}
			return -1;
		}

		/// <summary>Gets the maximum year that can be represented by a two-digit year.</summary>
		/// <returns>The maximum year that can be represented by a two-digit year.</returns>
		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06002904 RID: 10500 RVA: 0x00084802 File Offset: 0x00082A02
		protected static int CutoffYear
		{
			get
			{
				return DateTimeFormatInfo.CurrentInfo.Calendar.TwoDigitYearMax;
			}
		}

		/// <summary>Generates the four-digit year representation of the specified two-digit year.</summary>
		/// <param name="shortYear">A two-digit year.</param>
		/// <returns>The four-digit year representation of the specified two-digit year.</returns>
		// Token: 0x06002905 RID: 10501 RVA: 0x00084813 File Offset: 0x00082A13
		protected static int GetFullYear(int shortYear)
		{
			return DateTimeFormatInfo.CurrentInfo.Calendar.ToFourDigitYear(shortYear);
		}

		/// <summary>Converts the specified text into an object of the specified data type. This version of the overloaded method converts currency, double, and date values using the format used by the current culture.</summary>
		/// <param name="text">The text to convert.</param>
		/// <param name="type">One of the <see cref="T:System.Web.UI.WebControls.ValidationDataType" /> values.</param>
		/// <param name="value">When this method returns, contains an object with the conversion result. This parameter is passed uninitialized.</param>
		/// <returns>
		///     <see langword="true" /> if the conversion is successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002906 RID: 10502 RVA: 0x00084825 File Offset: 0x00082A25
		protected static bool Convert(string text, ValidationDataType type, out object value)
		{
			return BaseCompareValidator.Convert(text, type, false, out value);
		}

		/// <summary>Converts the specified text into an object of the specified data type. This version of the overloaded method allows you to specify whether values are converted using a culture-neutral format.</summary>
		/// <param name="text">The text to convert.</param>
		/// <param name="type">One of the <see cref="T:System.Web.UI.WebControls.ValidationDataType" /> values.</param>
		/// <param name="cultureInvariant">
		///       <see langword="true" /> to convert values to a culture-neutral format; otherwise, <see langword="false" />.</param>
		/// <param name="value">When this method returns, contains an object with the conversion result. This parameter is passed uninitialized.</param>
		/// <returns>
		///     <see langword="true" /> if the conversion is successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002907 RID: 10503 RVA: 0x00084830 File Offset: 0x00082A30
		protected static bool Convert(string text, ValidationDataType type, bool cultureInvariant, out object value)
		{
			value = null;
			try
			{
				switch (type)
				{
				case ValidationDataType.String:
					value = text;
					break;
				case ValidationDataType.Integer:
					value = int.Parse(text, CultureInfo.InvariantCulture);
					break;
				case ValidationDataType.Double:
				{
					string text2;
					if (cultureInvariant)
					{
						text2 = BaseCompareValidator.ConvertDouble(text, CultureInfo.InvariantCulture.NumberFormat);
					}
					else
					{
						text2 = BaseCompareValidator.ConvertDouble(text, NumberFormatInfo.CurrentInfo);
					}
					if (text2 != null)
					{
						value = double.Parse(text2, CultureInfo.InvariantCulture);
					}
					break;
				}
				case ValidationDataType.Date:
					if (cultureInvariant)
					{
						value = BaseCompareValidator.ConvertDate(text, "ymd");
					}
					else if (!(DateTimeFormatInfo.CurrentInfo.Calendar.GetType() == typeof(GregorianCalendar)))
					{
						value = DateTime.Parse(text, CultureInfo.CurrentCulture);
					}
					else
					{
						string dateElementOrder = BaseCompareValidator.GetDateElementOrder();
						value = BaseCompareValidator.ConvertDate(text, dateElementOrder);
					}
					break;
				case ValidationDataType.Currency:
				{
					string text3;
					if (cultureInvariant)
					{
						text3 = BaseCompareValidator.ConvertCurrency(text, CultureInfo.InvariantCulture.NumberFormat);
					}
					else
					{
						text3 = BaseCompareValidator.ConvertCurrency(text, NumberFormatInfo.CurrentInfo);
					}
					if (text3 != null)
					{
						value = decimal.Parse(text3, CultureInfo.InvariantCulture);
					}
					break;
				}
				}
			}
			catch
			{
				value = null;
			}
			return value != null;
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x00084974 File Offset: 0x00082B74
		private static string ConvertCurrency(string text, NumberFormatInfo info)
		{
			string currencyDecimalSeparator = info.CurrencyDecimalSeparator;
			string text2 = info.CurrencyGroupSeparator;
			int currencyGroupSize = BaseCompareValidator.GetCurrencyGroupSize(info);
			string text4;
			string text5;
			if (currencyGroupSize > 0)
			{
				string text3 = currencyGroupSize.ToString(NumberFormatInfo.InvariantInfo);
				text4 = "{1," + text3 + "}";
				text5 = "{" + text3 + "}";
			}
			else
			{
				text5 = (text4 = "+");
			}
			if (text2[0] == '\u00a0')
			{
				text2 = " ";
			}
			int currencyDecimalDigits = info.CurrencyDecimalDigits;
			bool flag = currencyDecimalDigits > 0;
			string text6 = string.Concat(new string[]
			{
				"^\\s*([-\\+])?((\\d",
				text4,
				"(\\",
				text2,
				"\\d",
				text5,
				")+)|\\d*)",
				flag ? string.Concat(new string[]
				{
					"\\",
					currencyDecimalSeparator,
					"?(\\d{0,",
					currencyDecimalDigits.ToString(NumberFormatInfo.InvariantInfo),
					"})"
				}) : string.Empty,
				"\\s*$"
			});
			Match match = Regex.Match(text, text6);
			if (!match.Success)
			{
				return null;
			}
			if (match.Groups[2].Length == 0 && flag && match.Groups[5].Length == 0)
			{
				return null;
			}
			return match.Groups[1].Value + match.Groups[2].Value.Replace(text2, string.Empty) + ((flag && match.Groups[5].Length > 0) ? ("." + match.Groups[5].Value) : string.Empty);
		}

		// Token: 0x06002909 RID: 10505 RVA: 0x00084B38 File Offset: 0x00082D38
		private static string ConvertDouble(string text, NumberFormatInfo info)
		{
			if (text.Length == 0)
			{
				return "0";
			}
			string numberDecimalSeparator = info.NumberDecimalSeparator;
			string text2 = "^\\s*([-\\+])?(\\d*)\\" + numberDecimalSeparator + "?(\\d*)\\s*$";
			Match match = Regex.Match(text, text2);
			if (!match.Success)
			{
				return null;
			}
			if (match.Groups[2].Length == 0 && match.Groups[3].Length == 0)
			{
				return null;
			}
			return match.Groups[1].Value + ((match.Groups[2].Length > 0) ? match.Groups[2].Value : "0") + ((match.Groups[3].Length > 0) ? ("." + match.Groups[3].Value) : string.Empty);
		}

		// Token: 0x0600290A RID: 10506 RVA: 0x00084C20 File Offset: 0x00082E20
		private static object ConvertDate(string text, string dateElementOrder)
		{
			string text2 = "^\\s*((\\d{4})|(\\d{2}))([-/]|\\. ?)(\\d{1,2})\\4(\\d{1,2})\\.?\\s*$";
			Match match = Regex.Match(text, text2);
			int num;
			int num2;
			int num3;
			if (match.Success && (match.Groups[2].Success || dateElementOrder == "ymd"))
			{
				num = int.Parse(match.Groups[6].Value, CultureInfo.InvariantCulture);
				num2 = int.Parse(match.Groups[5].Value, CultureInfo.InvariantCulture);
				if (match.Groups[2].Success)
				{
					num3 = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
				}
				else
				{
					num3 = BaseCompareValidator.GetFullYear(int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture));
				}
			}
			else
			{
				if (dateElementOrder == "ymd")
				{
					return null;
				}
				string text3 = "^\\s*(\\d{1,2})([-/]|\\. ?)(\\d{1,2})(?:\\s|\\2)((\\d{4})|(\\d{2}))(?:\\sг\\.|\\.)?\\s*$";
				match = Regex.Match(text, text3);
				if (!match.Success)
				{
					return null;
				}
				if (dateElementOrder == "mdy")
				{
					num = int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
					num2 = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
				}
				else
				{
					num = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
					num2 = int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
				}
				if (match.Groups[5].Success)
				{
					num3 = int.Parse(match.Groups[5].Value, CultureInfo.InvariantCulture);
				}
				else
				{
					num3 = BaseCompareValidator.GetFullYear(int.Parse(match.Groups[6].Value, CultureInfo.InvariantCulture));
				}
			}
			return new DateTime(num3, num2, num);
		}

		/// <summary>Compares two strings using the specified operator and data type. This version of the overloaded method compares currency, double, and date values using the format used by the current culture.</summary>
		/// <param name="leftText">The value on the left side of the operator.</param>
		/// <param name="rightText">The value on the right side of the operator.</param>
		/// <param name="op">One of the <see cref="T:System.Web.UI.WebControls.ValidationCompareOperator" /> values. </param>
		/// <param name="type">One of the <see cref="T:System.Web.UI.WebControls.ValidationDataType" /> values.</param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="leftValue" /> parameter relates to the <paramref name="rightValue" /> parameter in the manner specified by the <paramref name="op" /> parameter; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600290B RID: 10507 RVA: 0x00084E07 File Offset: 0x00083007
		protected static bool Compare(string leftText, string rightText, ValidationCompareOperator op, ValidationDataType type)
		{
			return BaseCompareValidator.Compare(leftText, false, rightText, false, op, type);
		}

		/// <summary>Compares two strings using the specified operator and validation data type. This version of the overload allows you to specify whether values are compared using a culture-neutral format.</summary>
		/// <param name="leftText">The value on the left side of the operator.</param>
		/// <param name="cultureInvariantLeftText">
		///       <see langword="true" /> to convert the left side value to a culture-neutral format; otherwise, <see langword="false" />.</param>
		/// <param name="rightText">The value on the right side of the operator.</param>
		/// <param name="cultureInvariantRightText">
		///       <see langword="true" /> to convert the right side value to a culture-neutral format; otherwise, <see langword="false" />.</param>
		/// <param name="op">One of the <see cref="T:System.Web.UI.WebControls.ValidationCompareOperator" /> values.</param>
		/// <param name="type">One of the <see cref="T:System.Web.UI.WebControls.ValidationDataType" /> values.</param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="leftValue" /> parameter relates to the <paramref name="rightValue" /> parameter in the manner specified by the <paramref name="op" /> parameter; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600290C RID: 10508 RVA: 0x00084E14 File Offset: 0x00083014
		protected static bool Compare(string leftText, bool cultureInvariantLeftText, string rightText, bool cultureInvariantRightText, ValidationCompareOperator op, ValidationDataType type)
		{
			object obj;
			if (!BaseCompareValidator.Convert(leftText, type, cultureInvariantLeftText, out obj))
			{
				return false;
			}
			if (op == ValidationCompareOperator.DataTypeCheck)
			{
				return true;
			}
			object obj2;
			if (!BaseCompareValidator.Convert(rightText, type, cultureInvariantRightText, out obj2))
			{
				return true;
			}
			int num;
			switch (type)
			{
			case ValidationDataType.String:
				num = string.Compare((string)obj, (string)obj2, false, CultureInfo.CurrentCulture);
				break;
			case ValidationDataType.Integer:
				num = ((int)obj).CompareTo(obj2);
				break;
			case ValidationDataType.Double:
				num = ((double)obj).CompareTo(obj2);
				break;
			case ValidationDataType.Date:
				num = ((DateTime)obj).CompareTo(obj2);
				break;
			case ValidationDataType.Currency:
				num = ((decimal)obj).CompareTo(obj2);
				break;
			default:
				return true;
			}
			switch (op)
			{
			case ValidationCompareOperator.Equal:
				return num == 0;
			case ValidationCompareOperator.NotEqual:
				return num != 0;
			case ValidationCompareOperator.GreaterThan:
				return num > 0;
			case ValidationCompareOperator.GreaterThanEqual:
				return num >= 0;
			case ValidationCompareOperator.LessThan:
				return num < 0;
			case ValidationCompareOperator.LessThanEqual:
				return num <= 0;
			default:
				return true;
			}
		}

		/// <summary>Determines whether the validation control can be rendered for a newer ("uplevel") browser.</summary>
		/// <returns>
		///     <see langword="true" /> if the validation control can be rendered for an "uplevel" browser; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600290D RID: 10509 RVA: 0x00084F10 File Offset: 0x00083110
		protected override bool DetermineRenderUplevel()
		{
			return (this.Type != ValidationDataType.Date || !(DateTimeFormatInfo.CurrentInfo.Calendar.GetType() != typeof(GregorianCalendar))) && base.DetermineRenderUplevel();
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x00084F44 File Offset: 0x00083144
		internal string ConvertToShortDateString(string text)
		{
			DateTime dateTime;
			if (DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out dateTime))
			{
				text = dateTime.ToShortDateString();
			}
			return text;
		}

		// Token: 0x0600290F RID: 10511 RVA: 0x00084F6B File Offset: 0x0008316B
		internal bool IsInStandardDateFormat(string date)
		{
			return Regex.Match(date, "^\\s*(\\d+)([-/]|\\. ?)(\\d+)\\2(\\d+)\\s*$").Success;
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x00084F80 File Offset: 0x00083180
		internal string ConvertCultureInvariantToCurrentCultureFormat(string valueInString, ValidationDataType type)
		{
			object obj;
			BaseCompareValidator.Convert(valueInString, type, true, out obj);
			if (obj is DateTime)
			{
				return ((DateTime)obj).ToShortDateString();
			}
			return global::System.Convert.ToString(obj, CultureInfo.CurrentCulture);
		}
	}
}
