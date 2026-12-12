using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200015C RID: 348
	public class DsaParameter : Asn1Encodable
	{
		// Token: 0x06000896 RID: 2198 RVA: 0x00022A0C File Offset: 0x00021A0C
		public static DsaParameter GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return DsaParameter.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00022A28 File Offset: 0x00021A28
		public static DsaParameter GetInstance(object obj)
		{
			if (obj == null || obj is DsaParameter)
			{
				return (DsaParameter)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new DsaParameter((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid DsaParameter: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00022A70 File Offset: 0x00021A70
		public DsaParameter(BigInteger p, BigInteger q, BigInteger g)
		{
			this.p = new DerInteger(p);
			this.q = new DerInteger(q);
			this.g = new DerInteger(g);
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00022AA8 File Offset: 0x00021AA8
		private DsaParameter(Asn1Sequence seq)
		{
			if (seq.Count != 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.p = DerInteger.GetInstance(seq[0]);
			this.q = DerInteger.GetInstance(seq[1]);
			this.g = DerInteger.GetInstance(seq[2]);
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x00022B1C File Offset: 0x00021B1C
		public BigInteger P
		{
			get
			{
				return this.p.PositiveValue;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x00022B34 File Offset: 0x00021B34
		public BigInteger Q
		{
			get
			{
				return this.q.PositiveValue;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x00022B4C File Offset: 0x00021B4C
		public BigInteger G
		{
			get
			{
				return this.g.PositiveValue;
			}
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00022B64 File Offset: 0x00021B64
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.p, this.q, this.g });
		}

		// Token: 0x040005D1 RID: 1489
		internal readonly DerInteger p;

		// Token: 0x040005D2 RID: 1490
		internal readonly DerInteger q;

		// Token: 0x040005D3 RID: 1491
		internal readonly DerInteger g;
	}
}
