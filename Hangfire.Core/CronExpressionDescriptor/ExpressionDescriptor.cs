using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace CronExpressionDescriptor
{
	// Token: 0x02000134 RID: 308
	internal class ExpressionDescriptor
	{
		// Token: 0x060007DB RID: 2011 RVA: 0x00019D84 File Offset: 0x00017F84
		public ExpressionDescriptor(string expression)
			: this(expression, new Options())
		{
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00019D98 File Offset: 0x00017F98
		public ExpressionDescriptor(string expression, Options options)
		{
			this.m_expression = expression;
			this.m_options = options;
			this.m_expressionParts = new string[7];
			this.m_parsed = false;
			this.m_culture = Thread.CurrentThread.CurrentUICulture;
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00019DFC File Offset: 0x00017FFC
		public string GetDescription(DescriptionTypeEnum type)
		{
			string text = string.Empty;
			try
			{
				if (!this.m_parsed)
				{
					ExpressionParser expressionParser = new ExpressionParser(this.m_expression, this.m_options);
					this.m_expressionParts = expressionParser.Parse();
					this.m_parsed = true;
				}
				switch (type)
				{
				case DescriptionTypeEnum.FULL:
					text = this.GetFullDescription();
					break;
				case DescriptionTypeEnum.TIMEOFDAY:
					text = this.GetTimeOfDayDescription();
					break;
				case DescriptionTypeEnum.SECONDS:
					text = this.GetSecondsDescription();
					break;
				case DescriptionTypeEnum.MINUTES:
					text = this.GetMinutesDescription();
					break;
				case DescriptionTypeEnum.HOURS:
					text = this.GetHoursDescription();
					break;
				case DescriptionTypeEnum.DAYOFWEEK:
					text = this.GetDayOfWeekDescription();
					break;
				case DescriptionTypeEnum.MONTH:
					text = this.GetMonthDescription();
					break;
				case DescriptionTypeEnum.DAYOFMONTH:
					text = this.GetDayOfMonthDescription();
					break;
				case DescriptionTypeEnum.YEAR:
					text = this.GetYearDescription();
					break;
				default:
					text = this.GetSecondsDescription();
					break;
				}
			}
			catch (Exception ex)
			{
				if (this.m_options.ThrowExceptionOnParseError)
				{
					throw;
				}
				text = ex.Message;
			}
			return text;
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00019F3C File Offset: 0x0001813C
		protected string GetFullDescription()
		{
			string text;
			try
			{
				string timeOfDayDescription = this.GetTimeOfDayDescription();
				string dayOfMonthDescription = this.GetDayOfMonthDescription();
				string monthDescription = this.GetMonthDescription();
				string dayOfWeekDescription = this.GetDayOfWeekDescription();
				string yearDescription = this.GetYearDescription();
				text = string.Format("{0}{1}{2}{3}{4}", new object[] { timeOfDayDescription, dayOfMonthDescription, dayOfWeekDescription, monthDescription, yearDescription });
				text = this.TransformVerbosity(text, this.m_options.Verbose);
				text = this.TransformCase(text, this.m_options.CasingType);
			}
			catch (Exception ex)
			{
				text = Resources.AnErrorOccuredWhenGeneratingTheExpressionD;
				if (this.m_options.ThrowExceptionOnParseError)
				{
					throw new FormatException(text, ex);
				}
			}
			return text;
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x0001A020 File Offset: 0x00018220
		protected string GetTimeOfDayDescription()
		{
			string text = this.m_expressionParts[0];
			string text2 = this.m_expressionParts[1];
			string text3 = this.m_expressionParts[2];
			StringBuilder stringBuilder = new StringBuilder();
			if (text2.IndexOfAny(this.m_specialCharacters) == -1 && text3.IndexOfAny(this.m_specialCharacters) == -1 && text.IndexOfAny(this.m_specialCharacters) == -1)
			{
				stringBuilder.Append(Resources.AtSpace).Append(this.FormatTime(text3, text2, text));
			}
			else if (text2.Contains("-") && !text2.Contains(",") && text3.IndexOfAny(this.m_specialCharacters) == -1)
			{
				string[] array = text2.Split(new char[] { '-' });
				stringBuilder.Append(string.Format(Resources.EveryMinuteBetweenX0AndX1, this.FormatTime(text3, array[0]), this.FormatTime(text3, array[1])));
			}
			else if (text3.Contains(",") && text2.IndexOfAny(this.m_specialCharacters) == -1)
			{
				string[] array2 = text3.Split(new char[] { ',' });
				stringBuilder.Append(Resources.At);
				for (int i = 0; i < array2.Length; i++)
				{
					stringBuilder.Append(" ").Append(this.FormatTime(array2[i], text2));
					if (i < array2.Length - 2)
					{
						stringBuilder.Append(",");
					}
					if (i == array2.Length - 2)
					{
						stringBuilder.Append(Resources.SpaceAnd);
					}
				}
			}
			else
			{
				string secondsDescription = this.GetSecondsDescription();
				string minutesDescription = this.GetMinutesDescription();
				string hoursDescription = this.GetHoursDescription();
				stringBuilder.Append(secondsDescription);
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(minutesDescription);
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(hoursDescription);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x0001A2C4 File Offset: 0x000184C4
		protected string GetSecondsDescription()
		{
			return this.GetSegmentDescription(this.m_expressionParts[0], Resources.EverySecond, (string s) => s, (string s) => string.Format(Resources.EveryX0Seconds, s), (string s) => Resources.SecondsX0ThroughX1PastTheMinute, (string s) => (s == "0") ? string.Empty : ((int.Parse(s) < 20) ? Resources.AtX0SecondsPastTheMinute : (Resources.AtX0SecondsPastTheMinuteGt20 ?? Resources.AtX0SecondsPastTheMinute)));
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0001A38C File Offset: 0x0001858C
		protected string GetMinutesDescription()
		{
			return this.GetSegmentDescription(this.m_expressionParts[1], Resources.EveryMinute, (string s) => s, (string s) => string.Format(Resources.EveryX0Minutes, s), (string s) => Resources.MinutesX0ThroughX1PastTheHour, delegate(string s)
			{
				string text;
				try
				{
					text = ((s == "0") ? string.Empty : ((int.Parse(s) < 20) ? Resources.AtX0MinutesPastTheHour : (Resources.AtX0MinutesPastTheHourGt20 ?? Resources.AtX0MinutesPastTheHour)));
				}
				catch
				{
					text = Resources.AtX0MinutesPastTheHour;
				}
				return text;
			});
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0001A454 File Offset: 0x00018654
		protected string GetHoursDescription()
		{
			string text = this.m_expressionParts[2];
			return this.GetSegmentDescription(text, Resources.EveryHour, (string s) => this.FormatTime(s, "0"), (string s) => string.Format(Resources.EveryX0Hours, s), (string s) => Resources.BetweenX0AndX1, (string s) => Resources.AtX0);
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0001A504 File Offset: 0x00018704
		protected string GetDayOfWeekDescription()
		{
			return this.GetSegmentDescription(this.m_expressionParts[5], Resources.ComaEveryDay, delegate(string s)
			{
				string text = s;
				if (s.Contains("#"))
				{
					text = s.Remove(s.IndexOf("#"));
				}
				else if (s.Contains("L"))
				{
					text = text.Replace("L", string.Empty);
				}
				return this.m_culture.DateTimeFormat.GetDayName((DayOfWeek)Convert.ToInt32(text));
			}, (string s) => string.Format(Resources.ComaEveryX0DaysOfTheWeek, s), (string s) => Resources.ComaX0ThroughX1, delegate(string s)
			{
				string text5;
				if (s.Contains("#"))
				{
					string text2 = s.Substring(s.IndexOf("#") + 1);
					string text3 = null;
					string text4 = text2;
					if (text4 != null)
					{
						if (!(text4 == "1"))
						{
							if (!(text4 == "2"))
							{
								if (!(text4 == "3"))
								{
									if (!(text4 == "4"))
									{
										if (text4 == "5")
										{
											text3 = Resources.Fifth;
										}
									}
									else
									{
										text3 = Resources.Forth;
									}
								}
								else
								{
									text3 = Resources.Third;
								}
							}
							else
							{
								text3 = Resources.Second;
							}
						}
						else
						{
							text3 = Resources.First;
						}
					}
					text5 = Resources.ComaOnThe + text3 + Resources.SpaceX0OfTheMonth;
				}
				else if (s.Contains("L"))
				{
					text5 = Resources.ComaOnTheLastX0OfTheMonth;
				}
				else
				{
					text5 = Resources.ComaOnlyOnX0;
				}
				return text5;
			});
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0001A5B4 File Offset: 0x000187B4
		protected string GetMonthDescription()
		{
			return this.GetSegmentDescription(this.m_expressionParts[4], string.Empty, (string s) => new DateTime(DateTime.Now.Year, Convert.ToInt32(s), 1).ToString("MMMM"), (string s) => string.Format(Resources.ComaEveryX0Months, s), (string s) => Resources.ComaMonthX0ThroughMonthX1 ?? Resources.ComaX0ThroughX1, (string s) => Resources.ComaOnlyInX0);
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0001A67C File Offset: 0x0001887C
		protected string GetDayOfMonthDescription()
		{
			string text = this.m_expressionParts[3];
			string text2 = text;
			if (text2 != null)
			{
				if (text2 == "L")
				{
					return Resources.ComaOnTheLastDayOfTheMonth;
				}
				if (text2 == "WL" || text2 == "LW")
				{
					return Resources.ComaOnTheLastWeekdayOfTheMonth;
				}
			}
			Regex regex = new Regex("(\\d{1,2}W)|(W\\d{1,2})");
			string text4;
			if (regex.IsMatch(text))
			{
				Match match = regex.Match(text);
				int num = int.Parse(match.Value.Replace("W", ""));
				string text3 = ((num == 1) ? Resources.FirstWeekday : string.Format(Resources.WeekdayNearestDayX0, num));
				text4 = string.Format(Resources.ComaOnTheX0OfTheMonth, text3);
			}
			else
			{
				text4 = this.GetSegmentDescription(text, Resources.ComaEveryDay, (string s) => s, (string s) => (s == "1") ? Resources.ComaEveryDay : Resources.ComaEveryX0Days, (string s) => Resources.ComaBetweenDayX0AndX1OfTheMonth, (string s) => Resources.ComaOnDayX0OfTheMonth);
			}
			return text4;
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0001A820 File Offset: 0x00018A20
		private string GetYearDescription()
		{
			return this.GetSegmentDescription(this.m_expressionParts[6], string.Empty, (string s) => Regex.IsMatch(s, "^\\d+$") ? new DateTime(Convert.ToInt32(s), 1, 1).ToString("yyyy") : s, (string s) => string.Format(Resources.ComaEveryX0Years, s), (string s) => Resources.ComaYearX0ThroughYearX1 ?? Resources.ComaX0ThroughX1, (string s) => Resources.ComaOnlyInX0);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0001A8E8 File Offset: 0x00018AE8
		protected string GetSegmentDescription(string expression, string allDescription, Func<string, string> getSingleItemDescription, Func<string, string> getIntervalDescriptionFormat, Func<string, string> getBetweenDescriptionFormat, Func<string, string> getDescriptionFormat)
		{
			string text = null;
			if (string.IsNullOrEmpty(expression))
			{
				text = string.Empty;
			}
			else if (expression == "*")
			{
				text = allDescription;
			}
			else if (expression.IndexOfAny(new char[] { '/', '-', ',' }) == -1)
			{
				text = string.Format(getDescriptionFormat(expression), getSingleItemDescription(expression));
			}
			else if (expression.Contains("/"))
			{
				string[] array = expression.Split(new char[] { '/' });
				text = string.Format(getIntervalDescriptionFormat(array[1]), getSingleItemDescription(array[1]));
				if (array[0].Contains("-"))
				{
					string text2 = this.GenerateBetweenSegmentDescription(array[0], getBetweenDescriptionFormat, getSingleItemDescription);
					if (!text2.StartsWith(", "))
					{
						text += ", ";
					}
					text += text2;
				}
				else if (array[0].IndexOfAny(new char[] { '*', ',' }) == -1)
				{
					string text3 = string.Format(getDescriptionFormat(array[0]), getSingleItemDescription(array[0]));
					text3 = text3.Replace(", ", "");
					text += string.Format(Resources.CommaStartingX0, text3);
				}
			}
			else if (expression.Contains(","))
			{
				string[] array = expression.Split(new char[] { ',' });
				string text4 = string.Empty;
				for (int i = 0; i < array.Length; i++)
				{
					if (i > 0 && array.Length > 2)
					{
						text4 += ",";
						if (i < array.Length - 1)
						{
							text4 += " ";
						}
					}
					if (i > 0 && array.Length > 1 && (i == array.Length - 1 || array.Length == 2))
					{
						text4 += Resources.SpaceAndSpace;
					}
					if (array[i].Contains("-"))
					{
						string text2 = this.GenerateBetweenSegmentDescription(array[i], (string s) => Resources.ComaX0ThroughX1, getSingleItemDescription);
						text2 = text2.Replace(", ", "");
						text4 += text2;
					}
					else
					{
						text4 += getSingleItemDescription(array[i]);
					}
				}
				text = string.Format(getDescriptionFormat(expression), text4);
			}
			else if (expression.Contains("-"))
			{
				text = this.GenerateBetweenSegmentDescription(expression, getBetweenDescriptionFormat, getSingleItemDescription);
			}
			return text;
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0001AC5C File Offset: 0x00018E5C
		protected string GenerateBetweenSegmentDescription(string betweenExpression, Func<string, string> getBetweenDescriptionFormat, Func<string, string> getSingleItemDescription)
		{
			string empty = string.Empty;
			string[] array = betweenExpression.Split(new char[] { '-' });
			string text = getSingleItemDescription(array[0]);
			string text2 = getSingleItemDescription(array[1]);
			text2 = text2.Replace(":00", ":59");
			string text3 = getBetweenDescriptionFormat(betweenExpression);
			return empty + string.Format(text3, text, text2);
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0001ACDC File Offset: 0x00018EDC
		protected string FormatTime(string hourExpression, string minuteExpression)
		{
			return this.FormatTime(hourExpression, minuteExpression, string.Empty);
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0001AD04 File Offset: 0x00018F04
		protected string FormatTime(string hourExpression, string minuteExpression, string secondExpression)
		{
			int num = Convert.ToInt32(hourExpression);
			string text = string.Empty;
			if (!this.m_options.Use24HourTimeFormat)
			{
				text = ((num >= 12) ? " PM" : " AM");
				if (num > 12)
				{
					num -= 12;
				}
			}
			string text2 = Convert.ToInt32(minuteExpression).ToString();
			string text3 = string.Empty;
			if (!string.IsNullOrEmpty(secondExpression))
			{
				text3 = ":" + Convert.ToInt32(secondExpression).ToString().PadLeft(2, '0');
			}
			return string.Format("{0}:{1}{2}{3}", new object[]
			{
				num.ToString().PadLeft(2, '0'),
				text2.PadLeft(2, '0'),
				text3,
				text
			});
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0001ADF8 File Offset: 0x00018FF8
		protected string TransformVerbosity(string description, bool useVerboseFormat)
		{
			if (!useVerboseFormat)
			{
				description = description.Replace(Resources.ComaEveryMinute, string.Empty);
				description = description.Replace(Resources.ComaEveryHour, string.Empty);
				description = description.Replace(Resources.ComaEveryDay, string.Empty);
			}
			return description;
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x0001AE54 File Offset: 0x00019054
		protected string TransformCase(string description, CasingTypeEnum caseType)
		{
			switch (caseType)
			{
			case CasingTypeEnum.Title:
				description = Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(description);
				break;
			case CasingTypeEnum.Sentence:
				description = Thread.CurrentThread.CurrentCulture.TextInfo.ToUpper(description[0]) + description.Substring(1);
				break;
			default:
				description = description.ToLower();
				break;
			}
			return description;
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0001AEE0 File Offset: 0x000190E0
		public static string GetDescription(string expression)
		{
			return ExpressionDescriptor.GetDescription(expression, new Options());
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0001AF04 File Offset: 0x00019104
		public static string GetDescription(string expression, Options options)
		{
			ExpressionDescriptor expressionDescriptor = new ExpressionDescriptor(expression, options);
			return expressionDescriptor.GetDescription(DescriptionTypeEnum.FULL);
		}

		// Token: 0x04000287 RID: 647
		private readonly char[] m_specialCharacters = new char[] { '/', '-', ',', '*' };

		// Token: 0x04000288 RID: 648
		private string m_expression;

		// Token: 0x04000289 RID: 649
		private Options m_options;

		// Token: 0x0400028A RID: 650
		private string[] m_expressionParts;

		// Token: 0x0400028B RID: 651
		private bool m_parsed;

		// Token: 0x0400028C RID: 652
		private CultureInfo m_culture;
	}
}
