using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001CF RID: 463
	public class BerBitString : DerBitString
	{
		// Token: 0x06000B8D RID: 2957 RVA: 0x0002EB64 File Offset: 0x0002DB64
		public BerBitString(byte[] data, int padBits)
			: base(data, padBits)
		{
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x0002EB7C File Offset: 0x0002DB7C
		public BerBitString(byte[] data)
			: base(data)
		{
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x0002EB90 File Offset: 0x0002DB90
		public BerBitString(int namedBits)
			: base(namedBits)
		{
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x0002EBA4 File Offset: 0x0002DBA4
		public BerBitString(Asn1Encodable obj)
			: base(obj)
		{
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x0002EBB8 File Offset: 0x0002DBB8
		internal override void Encode(DerOutputStream derOut)
		{
			if (derOut is Asn1OutputStream || derOut is BerOutputStream)
			{
				derOut.WriteEncoded(3, (byte)this.mPadBits, this.mData);
				return;
			}
			base.Encode(derOut);
		}
	}
}
