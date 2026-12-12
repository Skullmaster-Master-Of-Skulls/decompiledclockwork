using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace CronExpressionDescriptor
{
	// Token: 0x02000135 RID: 309
	internal class ExpressionParser
	{
		// Token: 0x0600080C RID: 2060 RVA: 0x0001B55C File Offset: 0x0001975C
		public ExpressionParser(string expression, Options options)
		{
			this.m_expression = expression;
			this.m_options = options;
			this.m_en_culture = new CultureInfo("en-US");
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0001B588 File Offset: 0x00019788
		public string[] Parse()
		{
			string[] array = new string[7].Select<string, string>((string el) => "").ToArray<string>();
			if (string.IsNullOrEmpty(this.m_expression))
			{
				throw new MissingFieldException("ExpressionDescriptor", "expression");
			}
			string[] array2 = this.m_expression.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length < 5)
			{
				throw new FormatException(string.Format("Error: Expression only has {0} parts.  At least 5 part are required.", array2.Length));
			}
			if (array2.Length == 5)
			{
				Array.Copy(array2, 0, array, 1, 5);
			}
			else if (array2.Length == 6)
			{
				Regex regex = new Regex("\\d{4}$");
				if (regex.IsMatch(array2[5]))
				{
					Array.Copy(array2, 0, array, 1, 6);
				}
				else
				{
					Array.Copy(array2, 0, array, 0, 6);
				}
			}
			else
			{
				if (array2.Length != 7)
				{
					throw new FormatException(string.Format("Error: Expression has too many parts ({0}).  Expression must not have more than 7 parts.", array2.Length));
				}
				array = array2;
			}
			this.NormalizeExpression(array);
			return array;
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0001B6FC File Offset: 0x000198FC
		private void NormalizeExpression(string[] expressionParts)
		{
			expressionParts[3] = expressionParts[3].Replace("?", "*");
			expressionParts[5] = expressionParts[5].Replace("?", "*");
			if (expressionParts[0].StartsWith("0/"))
			{
				expressionParts[0] = expressionParts[0].Replace("0/", "*/");
			}
			if (expressionParts[1].StartsWith("0/"))
			{
				expressionParts[1] = expressionParts[1].Replace("0/", "*/");
			}
			if (expressionParts[2].StartsWith("0/"))
			{
				expressionParts[2] = expressionParts[2].Replace("0/", "*/");
			}
			if (expressionParts[3].StartsWith("1/"))
			{
				expressionParts[3] = expressionParts[3].Replace("1/", "*/");
			}
			if (expressionParts[4].StartsWith("1/"))
			{
				expressionParts[4] = expressionParts[4].Replace("1/", "*/");
			}
			if (expressionParts[5].StartsWith("1/"))
			{
				expressionParts[5] = expressionParts[5].Replace("1/", "*/");
			}
			if (expressionParts[6].StartsWith("1/"))
			{
				expressionParts[6] = expressionParts[6].Replace("1/", "*/");
			}
			if (!this.m_options.DayOfWeekStartIndexZero)
			{
				expressionParts[5] = ExpressionParser.DecreaseDaysOfWeek(expressionParts[5]);
			}
			if (expressionParts[3] == "?")
			{
				expressionParts[3] = "*";
			}
			for (int i = 0; i <= 6; i++)
			{
				DayOfWeek dayOfWeek = (DayOfWeek)i;
				string text = dayOfWeek.ToString().Substring(0, 3).ToUpperInvariant();
				expressionParts[5] = expressionParts[5].Replace(text, i.ToString());
			}
			for (int i = 1; i <= 12; i++)
			{
				DateTime dateTime = new DateTime(DateTime.Now.Year, i, 1);
				string text2 = dateTime.ToString("MMM", this.m_en_culture).ToUpperInvariant();
				expressionParts[4] = expressionParts[4].Replace(text2, i.ToString());
			}
			if (expressionParts[0] == "0")
			{
				expressionParts[0] = string.Empty;
			}
			for (int i = 0; i < expressionParts.Length; i++)
			{
				if (expressionParts[i] == "*/1")
				{
					expressionParts[i] = "*";
				}
				if (expressionParts[i].Contains("/") && expressionParts[i].IndexOfAny(new char[] { '*', '-', ',' }) == -1)
				{
					string text3;
					switch (i)
					{
					case 4:
						text3 = "12";
						break;
					case 5:
						text3 = "6";
						break;
					case 6:
						text3 = "9999";
						break;
					default:
						text3 = null;
						break;
					}
					if (text3 != null)
					{
						string[] array = expressionParts[i].Split(new char[] { '/' });
						expressionParts[i] = string.Format("{0}-{1}/{2}", array[0], text3, array[1]);
					}
				}
			}
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0001BB34 File Offset: 0x00019D34
		private static string DecreaseDaysOfWeek(string dayOfWeekExpressionPart)
		{
			char[] array = dayOfWeekExpressionPart.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				int num;
				if ((i == 0 || (array[i - 1] != '#' && array[i - 1] != '/')) && int.TryParse(array[i].ToString(), out num))
				{
					array[i] = (num - 1).ToString()[0];
				}
			}
			return new string(array);
		}

		// Token: 0x040002A8 RID: 680
		private string m_expression;

		// Token: 0x040002A9 RID: 681
		private Options m_options;

		// Token: 0x040002AA RID: 682
		private CultureInfo m_en_culture;
	}
}
