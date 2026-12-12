using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.IsisMtt.X509
{
	// Token: 0x020000B5 RID: 181
	public class MonetaryLimit : Asn1Encodable
	{
		// Token: 0x060004C2 RID: 1218 RVA: 0x000132A0 File Offset: 0x000122A0
		public static MonetaryLimit GetInstance(object obj)
		{
			if (obj == null || obj is MonetaryLimit)
			{
				return (MonetaryLimit)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new MonetaryLimit(Asn1Sequence.GetInstance(obj));
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x000132F0 File Offset: 0x000122F0
		private MonetaryLimit(Asn1Sequence seq)
		{
			if (seq.Count != 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			this.currency = DerPrintableString.GetInstance(seq[0]);
			this.amount = DerInteger.GetInstance(seq[1]);
			this.exponent = DerInteger.GetInstance(seq[2]);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00013360 File Offset: 0x00012360
		public MonetaryLimit(string currency, int amount, int exponent)
		{
			this.currency = new DerPrintableString(currency, true);
			this.amount = new DerInteger(amount);
			this.exponent = new DerInteger(exponent);
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00013398 File Offset: 0x00012398
		public virtual string Currency
		{
			get
			{
				return this.currency.GetString();
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x000133B0 File Offset: 0x000123B0
		public virtual BigInteger Amount
		{
			get
			{
				return this.amount.Value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x000133C8 File Offset: 0x000123C8
		public virtual BigInteger Exponent
		{
			get
			{
				return this.exponent.Value;
			}
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x000133E0 File Offset: 0x000123E0
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.currency, this.amount, this.exponent });
		}

		// Token: 0x040002BA RID: 698
		private readonly DerPrintableString currency;

		// Token: 0x040002BB RID: 699
		private readonly DerInteger amount;

		// Token: 0x040002BC RID: 700
		private readonly DerInteger exponent;
	}
}
