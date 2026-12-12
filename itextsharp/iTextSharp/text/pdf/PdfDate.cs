using System;
using System.Globalization;
using System.Text;

namespace iTextSharp.text.pdf
{
	// Token: 0x020000CF RID: 207
	public class PdfDate : PdfString
	{
		/// Constructs a <CODE>PdfDate</CODE>-object.
		///
		/// @param       d           the date that has to be turned into a <CODE>PdfDate</CODE>-object
		// Token: 0x06000731 RID: 1841 RVA: 0x0002609C File Offset: 0x0002509C
		public PdfDate(DateTime d)
		{
			this.value = d.ToString("\\D\\:yyyyMMddHHmmss", DateTimeFormatInfo.InvariantInfo);
			string text = d.ToString("zzz", DateTimeFormatInfo.InvariantInfo);
			text = text.Replace(":", "'");
			this.value = this.value + text + "'";
		}

		/// Constructs a <CODE>PdfDate</CODE>-object, representing the current day and time.
		// Token: 0x06000732 RID: 1842 RVA: 0x00026100 File Offset: 0x00025100
		public PdfDate()
			: this(DateTime.Now)
		{
		}

		/// Adds a number of leading zeros to a given <CODE>string</CODE> in order to get a <CODE>string</CODE>
		/// of a certain length.
		///
		/// @param       i           a given number
		/// @param       length      the length of the resulting <CODE>string</CODE>
		/// @return      the resulting <CODE>string</CODE>
		// Token: 0x06000733 RID: 1843 RVA: 0x0002610D File Offset: 0x0002510D
		private static string SetLength(int i, int length)
		{
			return i.ToString().PadLeft(length, '0');
		}

		/// Gives the W3C format of the PdfDate.
		/// @return a formatted date
		// Token: 0x06000734 RID: 1844 RVA: 0x0002611E File Offset: 0x0002511E
		public string GetW3CDate()
		{
			return PdfDate.GetW3CDate(this.value);
		}

		/// Gives the W3C format of the PdfDate.
		/// @param d the date in the format D:YYYYMMDDHHmmSSOHH'mm'
		/// @return a formatted date
		// Token: 0x06000735 RID: 1845 RVA: 0x0002612C File Offset: 0x0002512C
		public static string GetW3CDate(string d)
		{
			if (d.StartsWith("D:"))
			{
				d = d.Substring(2);
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (d.Length < 4)
			{
				return "0000";
			}
			stringBuilder.Append(d.Substring(0, 4));
			d = d.Substring(4);
			if (d.Length < 2)
			{
				return stringBuilder.ToString();
			}
			stringBuilder.Append('-').Append(d.Substring(0, 2));
			d = d.Substring(2);
			if (d.Length < 2)
			{
				return stringBuilder.ToString();
			}
			stringBuilder.Append('-').Append(d.Substring(0, 2));
			d = d.Substring(2);
			if (d.Length < 2)
			{
				return stringBuilder.ToString();
			}
			stringBuilder.Append('T').Append(d.Substring(0, 2));
			d = d.Substring(2);
			if (d.Length < 2)
			{
				stringBuilder.Append(":00Z");
				return stringBuilder.ToString();
			}
			stringBuilder.Append(':').Append(d.Substring(0, 2));
			d = d.Substring(2);
			if (d.Length < 2)
			{
				stringBuilder.Append('Z');
				return stringBuilder.ToString();
			}
			stringBuilder.Append(':').Append(d.Substring(0, 2));
			d = d.Substring(2);
			if (d.StartsWith("-") || d.StartsWith("+"))
			{
				string text = d.Substring(0, 1);
				d = d.Substring(1);
				string text2 = "00";
				if (d.Length >= 2)
				{
					string text3 = d.Substring(0, 2);
					if (d.Length > 2)
					{
						d = d.Substring(3);
						if (d.Length >= 2)
						{
							text2 = d.Substring(0, 2);
						}
					}
					stringBuilder.Append(text).Append(text3).Append(':')
						.Append(text2);
					return stringBuilder.ToString();
				}
			}
			stringBuilder.Append('Z');
			return stringBuilder.ToString();
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0002631C File Offset: 0x0002531C
		public static DateTime Decode(string date)
		{
			if (date.StartsWith("D:"))
			{
				date = date.Substring(2);
			}
			int num = 1;
			int num2 = 1;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = int.Parse(date.Substring(0, 4));
			if (date.Length >= 6)
			{
				num = int.Parse(date.Substring(4, 2));
				if (date.Length >= 8)
				{
					num2 = int.Parse(date.Substring(6, 2));
					if (date.Length >= 10)
					{
						num3 = int.Parse(date.Substring(8, 2));
						if (date.Length >= 12)
						{
							num4 = int.Parse(date.Substring(10, 2));
							if (date.Length >= 14)
							{
								num5 = int.Parse(date.Substring(12, 2));
							}
						}
					}
				}
			}
			DateTime dateTime = new DateTime(num8, num, num2, num3, num4, num5);
			if (date.Length <= 14)
			{
				return dateTime;
			}
			char c = date[14];
			if (c == 'Z')
			{
				return dateTime.ToLocalTime();
			}
			if (date.Length >= 17)
			{
				num6 = int.Parse(date.Substring(15, 2));
				if (date.Length >= 20)
				{
					num7 = int.Parse(date.Substring(18, 2));
				}
			}
			TimeSpan timeSpan = new TimeSpan(num6, num7, 0);
			if (c == '-')
			{
				dateTime += timeSpan;
			}
			else
			{
				dateTime -= timeSpan;
			}
			return dateTime.ToLocalTime();
		}
	}
}
