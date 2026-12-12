using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001E3 RID: 483
	public class BerTaggedObject : DerTaggedObject
	{
		// Token: 0x06000BFD RID: 3069 RVA: 0x0002FD9C File Offset: 0x0002ED9C
		public BerTaggedObject(int tagNo, Asn1Encodable obj)
			: base(tagNo, obj)
		{
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0002FDB4 File Offset: 0x0002EDB4
		public BerTaggedObject(bool explicitly, int tagNo, Asn1Encodable obj)
			: base(explicitly, tagNo, obj)
		{
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0002FDCC File Offset: 0x0002EDCC
		public BerTaggedObject(int tagNo)
			: base(false, tagNo, BerSequence.Empty)
		{
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x0002FDE8 File Offset: 0x0002EDE8
		internal override void Encode(DerOutputStream derOut)
		{
			if (derOut is Asn1OutputStream || derOut is BerOutputStream)
			{
				derOut.WriteTag(160, this.tagNo);
				derOut.WriteByte(128);
				if (!base.IsEmpty())
				{
					if (!this.explicitly)
					{
						IEnumerable enumerable;
						if (this.obj is Asn1OctetString)
						{
							if (this.obj is BerOctetString)
							{
								enumerable = (BerOctetString)this.obj;
							}
							else
							{
								Asn1OctetString asn1OctetString = (Asn1OctetString)this.obj;
								enumerable = new BerOctetString(asn1OctetString.GetOctets());
							}
						}
						else if (this.obj is Asn1Sequence)
						{
							enumerable = (Asn1Sequence)this.obj;
						}
						else
						{
							if (!(this.obj is Asn1Set))
							{
								throw Platform.CreateNotImplementedException(Platform.GetTypeName(this.obj));
							}
							enumerable = (Asn1Set)this.obj;
						}
						using (IEnumerator enumerator = enumerable.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
								derOut.WriteObject(asn1Encodable);
							}
							goto IL_0114;
						}
					}
					derOut.WriteObject(this.obj);
				}
				IL_0114:
				derOut.WriteByte(0);
				derOut.WriteByte(0);
				return;
			}
			base.Encode(derOut);
		}
	}
}
