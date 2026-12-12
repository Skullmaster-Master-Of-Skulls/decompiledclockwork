using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509.Qualified
{
	// Token: 0x0200013F RID: 319
	public class MonetaryValue : Asn1Encodable
	{
		// Token: 0x060007B3 RID: 1971 RVA: 0x0001F77C File Offset: 0x0001E77C
		public static MonetaryValue GetInstance(object obj)
		{
			if (obj == null || obj is MonetaryValue)
			{
				return (MonetaryValue)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new MonetaryValue(Asn1Sequence.GetInstance(obj));
			}
			throw new ArgumentException("unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x0001F7CC File Offset: 0x0001E7CC
		private MonetaryValue(Asn1Sequence seq)
		{
			if (seq.Count != 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.currency = Iso4217CurrencyCode.GetInstance(seq[0]);
			this.amount = DerInteger.GetInstance(seq[1]);
			this.exponent = DerInteger.GetInstance(seq[2]);
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x0001F840 File Offset: 0x0001E840
		public MonetaryValue(Iso4217CurrencyCode currency, int amount, int exponent)
		{
			this.currency = currency;
			this.amount = new DerInteger(amount);
			this.exponent = new DerInteger(exponent);
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x0001F874 File Offset: 0x0001E874
		public Iso4217CurrencyCode Currency
		{
			get
			{
				return this.currency;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x0001F888 File Offset: 0x0001E888
		public BigInteger Amount
		{
			get
			{
				return this.amount.Value;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x0001F8A0 File Offset: 0x0001E8A0
		public BigInteger Exponent
		{
			get
			{
				return this.exponent.Value;
			}
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0001F8B8 File Offset: 0x0001E8B8
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.currency, this.amount, this.exponent });
		}

		// Token: 0x04000573 RID: 1395
		internal Iso4217CurrencyCode currency;

		// Token: 0x04000574 RID: 1396
		internal DerInteger amount;

		// Token: 0x04000575 RID: 1397
		internal DerInteger exponent;
	}
}
