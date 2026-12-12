using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001D3 RID: 467
	public class DerOctetString : Asn1OctetString
	{
		// Token: 0x06000BA5 RID: 2981 RVA: 0x0002EE84 File Offset: 0x0002DE84
		public DerOctetString(byte[] str)
			: base(str)
		{
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0002EE98 File Offset: 0x0002DE98
		public DerOctetString(Asn1Encodable obj)
			: base(obj)
		{
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x0002EEAC File Offset: 0x0002DEAC
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(4, this.str);
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x0002EEC8 File Offset: 0x0002DEC8
		internal static void Encode(DerOutputStream derOut, byte[] bytes, int offset, int length)
		{
			derOut.WriteEncoded(4, bytes, offset, length);
		}
	}
}
