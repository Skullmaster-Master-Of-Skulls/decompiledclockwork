using System;
using System.Collections;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000E2 RID: 226
	public class DHParameter : Asn1Encodable
	{
		// Token: 0x060005DD RID: 1501 RVA: 0x00017638 File Offset: 0x00016638
		public DHParameter(BigInteger p, BigInteger g, int l)
		{
			this.p = new DerInteger(p);
			this.g = new DerInteger(g);
			if (l != 0)
			{
				this.l = new DerInteger(l);
			}
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00017674 File Offset: 0x00016674
		public DHParameter(Asn1Sequence seq)
		{
			IEnumerator enumerator = seq.GetEnumerator();
			enumerator.MoveNext();
			this.p = (DerInteger)enumerator.Current;
			enumerator.MoveNext();
			this.g = (DerInteger)enumerator.Current;
			if (enumerator.MoveNext())
			{
				this.l = (DerInteger)enumerator.Current;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x000176D8 File Offset: 0x000166D8
		public BigInteger P
		{
			get
			{
				return this.p.PositiveValue;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x000176F0 File Offset: 0x000166F0
		public BigInteger G
		{
			get
			{
				return this.g.PositiveValue;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00017708 File Offset: 0x00016708
		public BigInteger L
		{
			get
			{
				if (this.l != null)
				{
					return this.l.PositiveValue;
				}
				return null;
			}
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001772C File Offset: 0x0001672C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.p, this.g });
			if (this.l != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.l });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040003B7 RID: 951
		internal DerInteger p;

		// Token: 0x040003B8 RID: 952
		internal DerInteger g;

		// Token: 0x040003B9 RID: 953
		internal DerInteger l;
	}
}
