using System;
using System.Globalization;
using System.Text;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001ED RID: 493
	public class DerGeneralizedTime : Asn1Object
	{
		// Token: 0x06000C49 RID: 3145 RVA: 0x00030D58 File Offset: 0x0002FD58
		public static DerGeneralizedTime GetInstance(object obj)
		{
			if (obj == null || obj is DerGeneralizedTime)
			{
				return (DerGeneralizedTime)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x00030D94 File Offset: 0x0002FD94
		public static DerGeneralizedTime GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerGeneralizedTime)
			{
				return DerGeneralizedTime.GetInstance(@object);
			}
			return new DerGeneralizedTime(((Asn1OctetString)@object).GetOctets());
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x00030DCC File Offset: 0x0002FDCC
		public DerGeneralizedTime(string time)
		{
			this.time = time;
			try
			{
				this.ToDateTime();
			}
			catch (FormatException ex)
			{
				throw new ArgumentException("invalid date string: " + ex.Message);
			}
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x00030E24 File Offset: 0x0002FE24
		public DerGeneralizedTime(DateTime time)
		{
			this.time = time.ToString("yyyyMMddHHmmss\\Z");
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x00030E4C File Offset: 0x0002FE4C
		internal DerGeneralizedTime(byte[] bytes)
		{
			this.time = Strings.FromAsciiByteArray(bytes);
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000C4E RID: 3150 RVA: 0x00030E6C File Offset: 0x0002FE6C
		public string TimeString
		{
			get
			{
				return this.time;
			}
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00030E80 File Offset: 0x0002FE80
		public string GetTime()
		{
			if (this.time[this.time.Length - 1] == 'Z')
			{
				return this.time.Substring(0, this.time.Length - 1) + "GMT+00:00";
			}
			int num = this.time.Length - 5;
			char c = this.time[num];
			if (c == '-' || c == '+')
			{
				return string.Concat(new string[]
				{
					this.time.Substring(0, num),
					"GMT",
					this.time.Substring(num, 3),
					":",
					this.time.Substring(num + 3)
				});
			}
			num = this.time.Length - 3;
			c = this.time[num];
			if (c == '-' || c == '+')
			{
				return this.time.Substring(0, num) + "GMT" + this.time.Substring(num) + ":00";
			}
			return this.time + this.CalculateGmtOffset();
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x00030FA0 File Offset: 0x0002FFA0
		private string CalculateGmtOffset()
		{
			char c = '+';
			DateTime dateTime = this.ToDateTime();
			TimeSpan timeSpan = TimeZone.CurrentTimeZone.GetUtcOffset(dateTime);
			if (timeSpan.CompareTo(TimeSpan.Zero) < 0)
			{
				c = '-';
				timeSpan = timeSpan.Duration();
			}
			int hours = timeSpan.Hours;
			int minutes = timeSpan.Minutes;
			return string.Concat(new object[]
			{
				"GMT",
				c,
				DerGeneralizedTime.Convert(hours),
				":",
				DerGeneralizedTime.Convert(minutes)
			});
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x00031034 File Offset: 0x00030034
		private static string Convert(int time)
		{
			if (time < 10)
			{
				return "0" + time;
			}
			return time.ToString();
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x00031060 File Offset: 0x00030060
		public DateTime ToDateTime()
		{
			string text = this.time;
			bool flag = false;
			string text2;
			if (Platform.EndsWith(text, "Z"))
			{
				if (this.HasFractionalSeconds)
				{
					int num = text.Length - text.IndexOf('.') - 2;
					text2 = "yyyyMMddHHmmss." + this.FString(num) + "\\Z";
				}
				else
				{
					text2 = "yyyyMMddHHmmss\\Z";
				}
			}
			else if (this.time.IndexOf('-') > 0 || this.time.IndexOf('+') > 0)
			{
				text = this.GetTime();
				flag = true;
				if (this.HasFractionalSeconds)
				{
					int num2 = Platform.IndexOf(text, "GMT") - 1 - text.IndexOf('.');
					text2 = "yyyyMMddHHmmss." + this.FString(num2) + "'GMT'zzz";
				}
				else
				{
					text2 = "yyyyMMddHHmmss'GMT'zzz";
				}
			}
			else if (this.HasFractionalSeconds)
			{
				int num3 = text.Length - 1 - text.IndexOf('.');
				text2 = "yyyyMMddHHmmss." + this.FString(num3);
			}
			else
			{
				text2 = "yyyyMMddHHmmss";
			}
			return this.ParseDateString(text, text2, flag);
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x00031170 File Offset: 0x00030170
		private string FString(int count)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < count; i++)
			{
				stringBuilder.Append('f');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x000311A0 File Offset: 0x000301A0
		private DateTime ParseDateString(string s, string format, bool makeUniversal)
		{
			DateTimeStyles dateTimeStyles = DateTimeStyles.None;
			if (Platform.EndsWith(format, "Z"))
			{
				try
				{
					dateTimeStyles = (DateTimeStyles)Enums.GetEnumValue(typeof(DateTimeStyles), "AssumeUniversal");
				}
				catch (Exception)
				{
				}
				dateTimeStyles |= DateTimeStyles.AdjustToUniversal;
			}
			DateTime dateTime = DateTime.ParseExact(s, format, DateTimeFormatInfo.InvariantInfo, dateTimeStyles);
			if (!makeUniversal)
			{
				return dateTime;
			}
			return dateTime.ToUniversalTime();
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x00031218 File Offset: 0x00030218
		private bool HasFractionalSeconds
		{
			get
			{
				return this.time.IndexOf('.') == 14;
			}
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x00031238 File Offset: 0x00030238
		private byte[] GetOctets()
		{
			return Strings.ToAsciiByteArray(this.time);
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x00031250 File Offset: 0x00030250
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(24, this.GetOctets());
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x0003126C File Offset: 0x0003026C
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerGeneralizedTime derGeneralizedTime = asn1Object as DerGeneralizedTime;
			return derGeneralizedTime != null && this.time.Equals(derGeneralizedTime.time);
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x00031298 File Offset: 0x00030298
		protected override int Asn1GetHashCode()
		{
			return this.time.GetHashCode();
		}

		// Token: 0x040007C5 RID: 1989
		private readonly string time;
	}
}
