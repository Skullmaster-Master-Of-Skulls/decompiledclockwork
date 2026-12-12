using System;
using System.Globalization;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200017E RID: 382
	public class Time : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x06000990 RID: 2448 RVA: 0x00026620 File Offset: 0x00025620
		public static Time GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return Time.GetInstance(obj.GetObject());
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x00026638 File Offset: 0x00025638
		public Time(Asn1Object time)
		{
			if (time == null)
			{
				throw new ArgumentNullException("time");
			}
			if (!(time is DerUtcTime) && !(time is DerGeneralizedTime))
			{
				throw new ArgumentException("unknown object passed to Time");
			}
			this.time = time;
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x0002667C File Offset: 0x0002567C
		public Time(DateTime date)
		{
			string text = date.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) + "Z";
			int num = int.Parse(text.Substring(0, 4));
			if (num < 1950 || num > 2049)
			{
				this.time = new DerGeneralizedTime(text);
				return;
			}
			this.time = new DerUtcTime(text.Substring(2));
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x000266E8 File Offset: 0x000256E8
		public static Time GetInstance(object obj)
		{
			if (obj == null || obj is Time)
			{
				return (Time)obj;
			}
			if (obj is DerUtcTime)
			{
				return new Time((DerUtcTime)obj);
			}
			if (obj is DerGeneralizedTime)
			{
				return new Time((DerGeneralizedTime)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0002674C File Offset: 0x0002574C
		public string GetTime()
		{
			if (this.time is DerUtcTime)
			{
				return ((DerUtcTime)this.time).AdjustedTimeString;
			}
			return ((DerGeneralizedTime)this.time).GetTime();
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x00026788 File Offset: 0x00025788
		public DateTime ToDateTime()
		{
			DateTime dateTime;
			try
			{
				if (this.time is DerUtcTime)
				{
					dateTime = ((DerUtcTime)this.time).ToAdjustedDateTime();
				}
				else
				{
					dateTime = ((DerGeneralizedTime)this.time).ToDateTime();
				}
			}
			catch (FormatException ex)
			{
				throw new InvalidOperationException("invalid date string: " + ex.Message);
			}
			return dateTime;
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x000267FC File Offset: 0x000257FC
		public override Asn1Object ToAsn1Object()
		{
			return this.time;
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00026810 File Offset: 0x00025810
		public override string ToString()
		{
			return this.GetTime();
		}

		// Token: 0x04000655 RID: 1621
		private readonly Asn1Object time;
	}
}
