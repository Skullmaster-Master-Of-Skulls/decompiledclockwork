using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001DB RID: 475
	public class BerSequence : DerSequence
	{
		// Token: 0x06000BD7 RID: 3031 RVA: 0x0002F754 File Offset: 0x0002E754
		public new static BerSequence FromVector(Asn1EncodableVector v)
		{
			if (v.Count >= 1)
			{
				return new BerSequence(v);
			}
			return BerSequence.Empty;
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0002F778 File Offset: 0x0002E778
		public BerSequence()
		{
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0002F78C File Offset: 0x0002E78C
		public BerSequence(Asn1Encodable obj)
			: base(obj)
		{
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0002F7A0 File Offset: 0x0002E7A0
		public BerSequence(params Asn1Encodable[] v)
			: base(v)
		{
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x0002F7B4 File Offset: 0x0002E7B4
		public BerSequence(Asn1EncodableVector v)
			: base(v)
		{
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0002F7C8 File Offset: 0x0002E7C8
		internal override void Encode(DerOutputStream derOut)
		{
			if (derOut is Asn1OutputStream || derOut is BerOutputStream)
			{
				derOut.WriteByte(48);
				derOut.WriteByte(128);
				foreach (object obj in this)
				{
					Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
					derOut.WriteObject(asn1Encodable);
				}
				derOut.WriteByte(0);
				derOut.WriteByte(0);
				return;
			}
			base.Encode(derOut);
		}

		// Token: 0x040007AA RID: 1962
		public new static readonly BerSequence Empty = new BerSequence();
	}
}
