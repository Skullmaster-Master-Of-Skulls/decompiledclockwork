using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.CryptoPro
{
	// Token: 0x0200007E RID: 126
	public class ECGost3410ParamSetParameters : Asn1Encodable
	{
		// Token: 0x0600036E RID: 878 RVA: 0x0000DA44 File Offset: 0x0000CA44
		public static ECGost3410ParamSetParameters GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return ECGost3410ParamSetParameters.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000DA60 File Offset: 0x0000CA60
		public static ECGost3410ParamSetParameters GetInstance(object obj)
		{
			if (obj == null || obj is ECGost3410ParamSetParameters)
			{
				return (ECGost3410ParamSetParameters)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new ECGost3410ParamSetParameters((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid GOST3410Parameter: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000DAA8 File Offset: 0x0000CAA8
		public ECGost3410ParamSetParameters(BigInteger a, BigInteger b, BigInteger p, BigInteger q, int x, BigInteger y)
		{
			this.a = new DerInteger(a);
			this.b = new DerInteger(b);
			this.p = new DerInteger(p);
			this.q = new DerInteger(q);
			this.x = new DerInteger(x);
			this.y = new DerInteger(y);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000DB08 File Offset: 0x0000CB08
		public ECGost3410ParamSetParameters(Asn1Sequence seq)
		{
			if (seq.Count != 6)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.a = DerInteger.GetInstance(seq[0]);
			this.b = DerInteger.GetInstance(seq[1]);
			this.p = DerInteger.GetInstance(seq[2]);
			this.q = DerInteger.GetInstance(seq[3]);
			this.x = DerInteger.GetInstance(seq[4]);
			this.y = DerInteger.GetInstance(seq[5]);
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0000DBA0 File Offset: 0x0000CBA0
		public BigInteger P
		{
			get
			{
				return this.p.PositiveValue;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0000DBB8 File Offset: 0x0000CBB8
		public BigInteger Q
		{
			get
			{
				return this.q.PositiveValue;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0000DBD0 File Offset: 0x0000CBD0
		public BigInteger A
		{
			get
			{
				return this.a.PositiveValue;
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0000DBE8 File Offset: 0x0000CBE8
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.a, this.b, this.p, this.q, this.x, this.y });
		}

		// Token: 0x040001F8 RID: 504
		internal readonly DerInteger p;

		// Token: 0x040001F9 RID: 505
		internal readonly DerInteger q;

		// Token: 0x040001FA RID: 506
		internal readonly DerInteger a;

		// Token: 0x040001FB RID: 507
		internal readonly DerInteger b;

		// Token: 0x040001FC RID: 508
		internal readonly DerInteger x;

		// Token: 0x040001FD RID: 509
		internal readonly DerInteger y;
	}
}
