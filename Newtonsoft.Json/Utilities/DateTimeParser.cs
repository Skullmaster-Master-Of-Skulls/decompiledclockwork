using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200003F RID: 63
	internal struct DateTimeParser
	{
		// Token: 0x0600044E RID: 1102 RVA: 0x00011F72 File Offset: 0x00010172
		public bool Parse(char[] text, int startIndex, int length)
		{
			this._text = text;
			this._end = startIndex + length;
			return this.ParseDate(startIndex) && this.ParseChar(DateTimeParser.Lzyyyy_MM_dd + startIndex, 'T') && this.ParseTimeAndZoneAndWhitespace(DateTimeParser.Lzyyyy_MM_ddT + startIndex);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00011FB0 File Offset: 0x000101B0
		private bool ParseDate(int start)
		{
			return this.Parse4Digit(start, out this.Year) && 1 <= this.Year && this.ParseChar(start + DateTimeParser.Lzyyyy, '-') && this.Parse2Digit(start + DateTimeParser.Lzyyyy_, out this.Month) && 1 <= this.Month && this.Month <= 12 && this.ParseChar(start + DateTimeParser.Lzyyyy_MM, '-') && this.Parse2Digit(start + DateTimeParser.Lzyyyy_MM_, out this.Day) && 1 <= this.Day && this.Day <= DateTime.DaysInMonth(this.Year, this.Month);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00012061 File Offset: 0x00010261
		private bool ParseTimeAndZoneAndWhitespace(int start)
		{
			return this.ParseTime(ref start) && this.ParseZone(start);
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00012078 File Offset: 0x00010278
		private bool ParseTime(ref int start)
		{
			if (!this.Parse2Digit(start, out this.Hour) || this.Hour > 24 || !this.ParseChar(start + DateTimeParser.LzHH, ':') || !this.Parse2Digit(start + DateTimeParser.LzHH_, out this.Minute) || this.Minute >= 60 || !this.ParseChar(start + DateTimeParser.LzHH_mm, ':') || !this.Parse2Digit(start + DateTimeParser.LzHH_mm_, out this.Second) || this.Second >= 60 || (this.Hour == 24 && (this.Minute != 0 || this.Second != 0)))
			{
				return false;
			}
			start += DateTimeParser.LzHH_mm_ss;
			if (this.ParseChar(start, '.'))
			{
				this.Fraction = 0;
				int num = 0;
				for (;;)
				{
					int num2 = start + 1;
					start = num2;
					if (num2 >= this._end || num >= 7)
					{
						break;
					}
					int num3 = (int)(this._text[start] - '0');
					if (num3 < 0 || num3 > 9)
					{
						break;
					}
					this.Fraction = this.Fraction * 10 + num3;
					num++;
				}
				if (num < 7)
				{
					if (num == 0)
					{
						return false;
					}
					this.Fraction *= DateTimeParser.Power10[7 - num];
				}
				if (this.Hour == 24 && this.Fraction != 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x000121B8 File Offset: 0x000103B8
		private bool ParseZone(int start)
		{
			if (start < this._end)
			{
				char c = this._text[start];
				if (c == 'Z' || c == 'z')
				{
					this.Zone = ParserTimeZone.Utc;
					start++;
				}
				else
				{
					if (start + 2 < this._end && this.Parse2Digit(start + DateTimeParser.Lz_, out this.ZoneHour) && this.ZoneHour <= 99)
					{
						if (c != '+')
						{
							if (c == '-')
							{
								this.Zone = ParserTimeZone.LocalWestOfUtc;
								start += DateTimeParser.Lz_zz;
							}
						}
						else
						{
							this.Zone = ParserTimeZone.LocalEastOfUtc;
							start += DateTimeParser.Lz_zz;
						}
					}
					if (start < this._end)
					{
						if (this.ParseChar(start, ':'))
						{
							start++;
							if (start + 1 < this._end && this.Parse2Digit(start, out this.ZoneMinute) && this.ZoneMinute <= 99)
							{
								start += 2;
							}
						}
						else if (start + 1 < this._end && this.Parse2Digit(start, out this.ZoneMinute) && this.ZoneMinute <= 99)
						{
							start += 2;
						}
					}
				}
			}
			return start == this._end;
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x000122C4 File Offset: 0x000104C4
		private bool Parse4Digit(int start, out int num)
		{
			if (start + 3 < this._end)
			{
				int num2 = (int)(this._text[start] - '0');
				int num3 = (int)(this._text[start + 1] - '0');
				int num4 = (int)(this._text[start + 2] - '0');
				int num5 = (int)(this._text[start + 3] - '0');
				if (0 <= num2 && num2 < 10 && 0 <= num3 && num3 < 10 && 0 <= num4 && num4 < 10 && 0 <= num5 && num5 < 10)
				{
					num = ((num2 * 10 + num3) * 10 + num4) * 10 + num5;
					return true;
				}
			}
			num = 0;
			return false;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00012350 File Offset: 0x00010550
		private bool Parse2Digit(int start, out int num)
		{
			if (start + 1 < this._end)
			{
				int num2 = (int)(this._text[start] - '0');
				int num3 = (int)(this._text[start + 1] - '0');
				if (0 <= num2 && num2 < 10 && 0 <= num3 && num3 < 10)
				{
					num = num2 * 10 + num3;
					return true;
				}
			}
			num = 0;
			return false;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x000123A2 File Offset: 0x000105A2
		private bool ParseChar(int start, char ch)
		{
			return start < this._end && this._text[start] == ch;
		}

		// Token: 0x04000186 RID: 390
		public int Year;

		// Token: 0x04000187 RID: 391
		public int Month;

		// Token: 0x04000188 RID: 392
		public int Day;

		// Token: 0x04000189 RID: 393
		public int Hour;

		// Token: 0x0400018A RID: 394
		public int Minute;

		// Token: 0x0400018B RID: 395
		public int Second;

		// Token: 0x0400018C RID: 396
		public int Fraction;

		// Token: 0x0400018D RID: 397
		public int ZoneHour;

		// Token: 0x0400018E RID: 398
		public int ZoneMinute;

		// Token: 0x0400018F RID: 399
		public ParserTimeZone Zone;

		// Token: 0x04000190 RID: 400
		private char[] _text;

		// Token: 0x04000191 RID: 401
		private int _end;

		// Token: 0x04000192 RID: 402
		private static readonly int[] Power10 = new int[] { -1, 10, 100, 1000, 10000, 100000, 1000000 };

		// Token: 0x04000193 RID: 403
		private static readonly int Lzyyyy = "yyyy".Length;

		// Token: 0x04000194 RID: 404
		private static readonly int Lzyyyy_ = "yyyy-".Length;

		// Token: 0x04000195 RID: 405
		private static readonly int Lzyyyy_MM = "yyyy-MM".Length;

		// Token: 0x04000196 RID: 406
		private static readonly int Lzyyyy_MM_ = "yyyy-MM-".Length;

		// Token: 0x04000197 RID: 407
		private static readonly int Lzyyyy_MM_dd = "yyyy-MM-dd".Length;

		// Token: 0x04000198 RID: 408
		private static readonly int Lzyyyy_MM_ddT = "yyyy-MM-ddT".Length;

		// Token: 0x04000199 RID: 409
		private static readonly int LzHH = "HH".Length;

		// Token: 0x0400019A RID: 410
		private static readonly int LzHH_ = "HH:".Length;

		// Token: 0x0400019B RID: 411
		private static readonly int LzHH_mm = "HH:mm".Length;

		// Token: 0x0400019C RID: 412
		private static readonly int LzHH_mm_ = "HH:mm:".Length;

		// Token: 0x0400019D RID: 413
		private static readonly int LzHH_mm_ss = "HH:mm:ss".Length;

		// Token: 0x0400019E RID: 414
		private static readonly int Lz_ = "-".Length;

		// Token: 0x0400019F RID: 415
		private static readonly int Lz_zz = "-zz".Length;

		// Token: 0x040001A0 RID: 416
		private const short MaxFractionDigits = 7;
	}
}
