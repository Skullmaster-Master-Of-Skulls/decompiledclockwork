using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020001B1 RID: 433
	public class X9FieldElement : Asn1Encodable
	{
		// Token: 0x06000AD7 RID: 2775 RVA: 0x0002C07C File Offset: 0x0002B07C
		public X9FieldElement(ECFieldElement f)
		{
			this.f = f;
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0002C098 File Offset: 0x0002B098
		public X9FieldElement(BigInteger p, Asn1OctetString s)
			: this(new FpFieldElement(p, new BigInteger(1, s.GetOctets())))
		{
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0002C0C0 File Offset: 0x0002B0C0
		public X9FieldElement(int m, int k1, int k2, int k3, Asn1OctetString s)
			: this(new F2mFieldElement(m, k1, k2, k3, new BigInteger(1, s.GetOctets())))
		{
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000ADA RID: 2778 RVA: 0x0002C0EC File Offset: 0x0002B0EC
		public ECFieldElement Value
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0002C100 File Offset: 0x0002B100
		public override Asn1Object ToAsn1Object()
		{
			int byteLength = X9IntegerConverter.GetByteLength(this.f);
			byte[] array = X9IntegerConverter.IntegerToBytes(this.f.ToBigInteger(), byteLength);
			return new DerOctetString(array);
		}

		// Token: 0x04000721 RID: 1825
		private ECFieldElement f;
	}
}
