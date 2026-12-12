using System;
using System.Globalization;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001FA RID: 506
	public class DerUtcTime : Asn1Object
	{
		// Token: 0x06000CA7 RID: 3239 RVA: 0x00031F8C File Offset: 0x00030F8C
		public static DerUtcTime GetInstance(object obj)
		{
			if (obj == null || obj is DerUtcTime)
			{
				return (DerUtcTime)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00031FC0 File Offset: 0x00030FC0
		public static DerUtcTime GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerUtcTime)
			{
				return DerUtcTime.GetInstance(@object);
			}
			return new DerUtcTime(((Asn1OctetString)@object).GetOctets());
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00031FF8 File Offset: 0x00030FF8
		public DerUtcTime(string time)
		{
			if (time == null)
			{
				throw new ArgumentNullException("time");
			}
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

		// Token: 0x06000CAA RID: 3242 RVA: 0x0003205C File Offset: 0x0003105C
		public DerUtcTime(DateTime time)
		{
			this.time = time.ToString("yyMMddHHmmss", CultureInfo.InvariantCulture) + "Z";
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00032090 File Offset: 0x00031090
		internal DerUtcTime(byte[] bytes)
		{
			this.time = Strings.FromAsciiByteArray(bytes);
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x000320B0 File Offset: 0x000310B0
		public DateTime ToDateTime()
		{
			return this.ParseDateString(this.TimeString, "yyMMddHHmmss'GMT'zzz");
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x000320D0 File Offset: 0x000310D0
		public DateTime ToAdjustedDateTime()
		{
			return this.ParseDateString(this.AdjustedTimeString, "yyyyMMddHHmmss'GMT'zzz");
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x000320F0 File Offset: 0x000310F0
		private DateTime ParseDateString(string dateStr, string formatStr)
		{
			return DateTime.ParseExact(dateStr, formatStr, DateTimeFormatInfo.InvariantInfo).ToUniversalTime();
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x00032114 File Offset: 0x00031114
		public string TimeString
		{
			get
			{
				if (this.time.IndexOf('-') < 0 && this.time.IndexOf('+') < 0)
				{
					if (this.time.Length == 11)
					{
						return this.time.Substring(0, 10) + "00GMT+00:00";
					}
					return this.time.Substring(0, 12) + "GMT+00:00";
				}
				else
				{
					int num = this.time.IndexOf('-');
					if (num < 0)
					{
						num = this.time.IndexOf('+');
					}
					string text = this.time;
					if (num == this.time.Length - 3)
					{
						text += "00";
					}
					if (num == 10)
					{
						return string.Concat(new string[]
						{
							text.Substring(0, 10),
							"00GMT",
							text.Substring(10, 3),
							":",
							text.Substring(13, 2)
						});
					}
					return string.Concat(new string[]
					{
						text.Substring(0, 12),
						"GMT",
						text.Substring(12, 3),
						":",
						text.Substring(15, 2)
					});
				}
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x00032250 File Offset: 0x00031250
		[Obsolete("Use 'AdjustedTimeString' property instead")]
		public string AdjustedTime
		{
			get
			{
				return this.AdjustedTimeString;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x00032264 File Offset: 0x00031264
		public string AdjustedTimeString
		{
			get
			{
				string timeString = this.TimeString;
				string text = ((timeString[0] < '5') ? "20" : "19");
				return text + timeString;
			}
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x00032298 File Offset: 0x00031298
		private byte[] GetOctets()
		{
			return Strings.ToAsciiByteArray(this.time);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x000322B0 File Offset: 0x000312B0
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(23, this.GetOctets());
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x000322CC File Offset: 0x000312CC
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerUtcTime derUtcTime = asn1Object as DerUtcTime;
			return derUtcTime != null && this.time.Equals(derUtcTime.time);
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x000322F8 File Offset: 0x000312F8
		protected override int Asn1GetHashCode()
		{
			return this.time.GetHashCode();
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00032310 File Offset: 0x00031310
		public override string ToString()
		{
			return this.time;
		}

		// Token: 0x040007D5 RID: 2005
		private readonly string time;
	}
}
