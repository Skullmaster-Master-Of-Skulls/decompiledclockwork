using System;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020001B0 RID: 432
	public class X9ECPoint : Asn1Encodable
	{
		// Token: 0x06000ACF RID: 2767 RVA: 0x0002BF44 File Offset: 0x0002AF44
		public X9ECPoint(ECPoint p)
			: this(p, false)
		{
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0002BF5C File Offset: 0x0002AF5C
		public X9ECPoint(ECPoint p, bool compressed)
		{
			this.p = p.Normalize();
			this.encoding = new DerOctetString(p.GetEncoded(compressed));
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0002BF90 File Offset: 0x0002AF90
		public X9ECPoint(ECCurve c, byte[] encoding)
		{
			this.c = c;
			this.encoding = new DerOctetString(Arrays.Clone(encoding));
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0002BFBC File Offset: 0x0002AFBC
		public X9ECPoint(ECCurve c, Asn1OctetString s)
			: this(c, s.GetOctets())
		{
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0002BFD8 File Offset: 0x0002AFD8
		public byte[] GetPointEncoding()
		{
			return Arrays.Clone(this.encoding.GetOctets());
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x0002BFF8 File Offset: 0x0002AFF8
		public ECPoint Point
		{
			get
			{
				if (this.p == null)
				{
					this.p = this.c.DecodePoint(this.encoding.GetOctets()).Normalize();
				}
				return this.p;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x0002C034 File Offset: 0x0002B034
		public bool IsPointCompressed
		{
			get
			{
				byte[] octets = this.encoding.GetOctets();
				return octets != null && octets.Length > 0 && (octets[0] == 2 || octets[0] == 3);
			}
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x0002C068 File Offset: 0x0002B068
		public override Asn1Object ToAsn1Object()
		{
			return this.encoding;
		}

		// Token: 0x0400071E RID: 1822
		private readonly Asn1OctetString encoding;

		// Token: 0x0400071F RID: 1823
		private ECCurve c;

		// Token: 0x04000720 RID: 1824
		private ECPoint p;
	}
}
