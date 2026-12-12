using System;
using System.Globalization;
using System.Text;

namespace Org.BouncyCastle.Asn1
{
	/// UTC time object.
	// Token: 0x0200014F RID: 335
	public class DerUtcTime : Asn1Object
	{
		/// return an UTC Time from the passed in object.
		///
		/// @exception ArgumentException if the object cannot be converted.
		// Token: 0x06000BFF RID: 3071 RVA: 0x000428A8 File Offset: 0x000418A8
		public static DerUtcTime GetInstance(object obj)
		{
			if (obj == null || obj is DerUtcTime)
			{
				return (DerUtcTime)obj;
			}
			if (obj is Asn1OctetString)
			{
				return new DerUtcTime(((Asn1OctetString)obj).GetOctets());
			}
			throw new ArgumentException("illegal object in GetInstance: " + obj.GetType().Name);
		}

		/// return an UTC Time from a tagged object.
		///
		/// @param obj the tagged object holding the object we want
		/// @param explicitly true if the object is meant to be explicitly
		///              tagged false otherwise.
		/// @exception ArgumentException if the tagged object cannot
		///               be converted.
		// Token: 0x06000C00 RID: 3072 RVA: 0x000428FA File Offset: 0x000418FA
		public static DerUtcTime GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return DerUtcTime.GetInstance(obj.GetObject());
		}

		/// The correct format for this is YYMMDDHHMMSSZ (it used to be that seconds were
		/// never encoded. When you're creating one of these objects from scratch, that's
		/// what you want to use, otherwise we'll try to deal with whatever Gets read from
		/// the input stream... (this is why the input format is different from the GetTime()
		/// method output).
		/// <p>
		/// @param time the time string.</p>
		// Token: 0x06000C01 RID: 3073 RVA: 0x00042908 File Offset: 0x00041908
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

		/// base constructor from a DateTime object
		// Token: 0x06000C02 RID: 3074 RVA: 0x00042960 File Offset: 0x00041960
		public DerUtcTime(DateTime time)
		{
			this.time = time.ToString("yyMMddHHmmss") + "Z";
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x00042984 File Offset: 0x00041984
		internal DerUtcTime(byte[] bytes)
		{
			this.time = Encoding.ASCII.GetString(bytes, 0, bytes.Length);
		}

		/// return the time as a date based on whatever a 2 digit year will return. For
		/// standardised processing use ToAdjustedDateTime().
		///
		/// @return the resulting date
		/// @exception ParseException if the date string cannot be parsed.
		// Token: 0x06000C04 RID: 3076 RVA: 0x000429A1 File Offset: 0x000419A1
		public DateTime ToDateTime()
		{
			return this.ParseDateString(this.TimeString, "yyMMddHHmmss'GMT'zzz");
		}

		/// return the time as an adjusted date
		/// in the range of 1950 - 2049.
		///
		/// @return a date in the range of 1950 to 2049.
		/// @exception ParseException if the date string cannot be parsed.
		// Token: 0x06000C05 RID: 3077 RVA: 0x000429B4 File Offset: 0x000419B4
		public DateTime ToAdjustedDateTime()
		{
			return this.ParseDateString(this.AdjustedTimeString, "yyyyMMddHHmmss'GMT'zzz");
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x000429C8 File Offset: 0x000419C8
		private DateTime ParseDateString(string dateStr, string formatStr)
		{
			return DateTime.ParseExact(dateStr, formatStr, DateTimeFormatInfo.InvariantInfo).ToUniversalTime();
		}

		/// return the time - always in the form of
		///  YYMMDDhhmmssGMT(+hh:mm|-hh:mm).
		/// <p>
		/// Normally in a certificate we would expect "Z" rather than "GMT",
		/// however adding the "GMT" means we can just use:
		/// <pre>
		///     dateF = new SimpleDateFormat("yyMMddHHmmssz");
		/// </pre>
		/// To read in the time and Get a date which is compatible with our local
		/// time zone.</p>
		/// <p>
		/// <b>Note:</b> In some cases, due to the local date processing, this
		/// may lead to unexpected results. If you want to stick the normal
		/// convention of 1950 to 2049 use the GetAdjustedTime() method.</p>
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000C07 RID: 3079 RVA: 0x000429EC File Offset: 0x000419EC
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

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000C08 RID: 3080 RVA: 0x00042B25 File Offset: 0x00041B25
		[Obsolete("Use 'AdjustedTimeString' property instead")]
		public string AdjustedTime
		{
			get
			{
				return this.AdjustedTimeString;
			}
		}

		/// <summary>
		/// Return a time string as an adjusted date with a 4 digit year.
		/// This goes in the range of 1950 - 2049.
		/// </summary>
		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000C09 RID: 3081 RVA: 0x00042B30 File Offset: 0x00041B30
		public string AdjustedTimeString
		{
			get
			{
				string timeString = this.TimeString;
				string text = ((timeString[0] < '5') ? "20" : "19");
				return text + timeString;
			}
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00042B63 File Offset: 0x00041B63
		private byte[] GetOctets()
		{
			return Encoding.ASCII.GetBytes(this.time);
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x00042B75 File Offset: 0x00041B75
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(23, this.GetOctets());
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00042B88 File Offset: 0x00041B88
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerUtcTime derUtcTime = asn1Object as DerUtcTime;
			return derUtcTime != null && this.time.Equals(derUtcTime.time);
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x00042BB2 File Offset: 0x00041BB2
		protected override int Asn1GetHashCode()
		{
			return this.time.GetHashCode();
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x00042BBF File Offset: 0x00041BBF
		public override string ToString()
		{
			return this.time;
		}

		// Token: 0x04000983 RID: 2435
		private readonly string time;
	}
}
