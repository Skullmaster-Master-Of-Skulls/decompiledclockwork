using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001E2 RID: 482
	public class DerTaggedObject : Asn1TaggedObject
	{
		// Token: 0x06000BF9 RID: 3065 RVA: 0x0002FCD4 File Offset: 0x0002ECD4
		public DerTaggedObject(int tagNo, Asn1Encodable obj)
			: base(tagNo, obj)
		{
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0002FCEC File Offset: 0x0002ECEC
		public DerTaggedObject(bool explicitly, int tagNo, Asn1Encodable obj)
			: base(explicitly, tagNo, obj)
		{
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0002FD04 File Offset: 0x0002ED04
		public DerTaggedObject(int tagNo)
			: base(false, tagNo, DerSequence.Empty)
		{
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x0002FD20 File Offset: 0x0002ED20
		internal override void Encode(DerOutputStream derOut)
		{
			if (base.IsEmpty())
			{
				derOut.WriteEncoded(160, this.tagNo, new byte[0]);
				return;
			}
			byte[] derEncoded = this.obj.GetDerEncoded();
			if (this.explicitly)
			{
				derOut.WriteEncoded(160, this.tagNo, derEncoded);
				return;
			}
			int num = (int)((derEncoded[0] & 32) | 128);
			derOut.WriteTag(num, this.tagNo);
			derOut.Write(derEncoded, 1, derEncoded.Length - 1);
		}
	}
}
