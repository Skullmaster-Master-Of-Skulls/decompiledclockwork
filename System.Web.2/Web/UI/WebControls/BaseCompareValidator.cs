using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004C9 RID: 1225
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class BaseCompareValidator : BaseValidator
	{
		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06003A8F RID: 14991 RVA: 0x000F71E0 File Offset: 0x000F61E0
		// (set) Token: 0x06003A90 RID: 14992 RVA: 0x000F7209 File Offset: 0x000F6209
		[WebCategory("Behavior")]
		[WebSysDescription("RangeValidator_Type")]
		[Themeable(false)]
		[DefaultValue(ValidationDataType.String)]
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

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06003A91 RID: 14993 RVA: 0x000F7234 File Offset: 0x000F6234
		// (set) Token: 0x06003A92 RID: 14994 RVA: 0x000F725D File Offset: 0x000F625D
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("BaseCompareValidator_CultureInvariantValues")]
		[Themeable(false)]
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

		// Token: 0x06003A93 RID: 14995 RVA: 0x000F7278 File Offset: 0x000F6278
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (base.RenderUplevel)
			{
				ValidationDataType type = this.Type;
				if (type != ValidationDataType.String)
				{
					string clientID = this.ClientID;
					HtmlTextWriter htmlTextWriter = (base.EnableLegacyRendering ? writer : null);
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

		// Token: 0x06003A94 RID: 14996 RVA: 0x000F7401 File Offset: 0x000F6401
		public static bool CanConvert(string text, ValidationDataType type)
		{
			return BaseCompareValidator.CanConvert(text, type, false);
		}

		// Token: 0x06003A95 RID: 14997 RVA: 0x000F740C File Offset: 0x000F640C
		public static bool CanConvert(string text, ValidationDataType type, bool cultureInvariant)
		{
			object obj = null;
			return BaseCompareValidator.Convert(text, type, cultureInvariant, out obj);
		}

		// Token: 0x06003A96 RID: 14998 RVA: 0x000F7428 File Offset: 0x000F6428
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

		// Token: 0x06003A97 RID: 14999 RVA: 0x000F7478 File Offset: 0x000F6478
		private static int GetCurrencyGroupSize(NumberFormatInfo info)
		{
			int[] currencyGroupSizes = info.CurrencyGroupSizes;
			if (currencyGroupSizes != null && currencyGroupSizes.Length == 1)
			{
				return currencyGroupSizes[0];
			}
			return -1;
		}

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06003A98 RID: 15000 RVA: 0x000F749A File Offset: 0x000F649A
		protected static int CutoffYear
		{
			get
			{
				return DateTimeFormatInfo.CurrentInfo.Calendar.TwoDigitYearMax;
			}
		}

		// Token: 0x06003A99 RID: 15001 RVA: 0x000F74AB File Offset: 0x000F64AB
		protected static int GetFullYear(int shortYear)
		{
			return DateTimeFormatInfo.CurrentInfo.Calendar.ToFourDigitYear(shortYear);
		}

		// Token: 0x06003A9A RID: 15002 RVA: 0x000F74BD File Offset: 0x000F64BD
		protected static bool Convert(string text, ValidationDataType type, out object value)
		{
			return BaseCompareValidator.Convert(text, type, false, out value);
		}

		// Token: 0x06003A9B RID: 15003 RVA: 0x000F74C8 File Offset: 0x000F64C8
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
					else if (DateTimeFormatInfo.CurrentInfo.Calendar.GetType() != typeof(GregorianCalendar))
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

		// Token: 0x06003A9C RID: 15004 RVA: 0x000F760C File Offset: 0x000F660C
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

		// Token: 0x06003A9D RID: 15005 RVA: 0x000F77E4 File Offset: 0x000F67E4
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

		// Token: 0x06003A9E RID: 15006 RVA: 0x000F78CC File Offset: 0x000F68CC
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
				string text3 = "^\\s*(\\d{1,2})([-/]|\\. ?)(\\d{1,2})(?:\\s|\\2)((\\d{4})|(\\d{2}))(?:\\sг\\.)?\\s*$";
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

		// Token: 0x06003A9F RID: 15007 RVA: 0x000F7AB3 File Offset: 0x000F6AB3
		protected static bool Compare(string leftText, string rightText, ValidationCompareOperator op, ValidationDataType type)
		{
			return BaseCompareValidator.Compare(leftText, false, rightText, false, op, type);
		}

		// Token: 0x06003AA0 RID: 15008 RVA: 0x000F7AC0 File Offset: 0x000F6AC0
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

		// Token: 0x06003AA1 RID: 15009 RVA: 0x000F7BC6 File Offset: 0x000F6BC6
		protected override bool DetermineRenderUplevel()
		{
			return (this.Type != ValidationDataType.Date || DateTimeFormatInfo.CurrentInfo.Calendar.GetType() == typeof(GregorianCalendar)) && base.DetermineRenderUplevel();
		}

		// Token: 0x06003AA2 RID: 15010 RVA: 0x000F7BF4 File Offset: 0x000F6BF4
		internal string ConvertToShortDateString(string text)
		{
			DateTime dateTime;
			if (DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out dateTime))
			{
				text = dateTime.ToShortDateString();
			}
			return text;
		}

		// Token: 0x06003AA3 RID: 15011 RVA: 0x000F7C1B File Offset: 0x000F6C1B
		internal bool IsInStandardDateFormat(string date)
		{
			return Regex.Match(date, "^\\s*(\\d+)([-/]|\\. ?)(\\d+)\\2(\\d+)\\s*$").Success;
		}

		// Token: 0x06003AA4 RID: 15012 RVA: 0x000F7C30 File Offset: 0x000F6C30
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
