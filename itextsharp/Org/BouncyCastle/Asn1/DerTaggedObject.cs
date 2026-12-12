using System;

namespace Org.BouncyCastle.Asn1
{
	/// DER TaggedObject - in ASN.1 notation this is any object preceded by
	/// a [n] where n is some number - these are assumed to follow the construction
	/// rules (as with sequences).
	// Token: 0x02000153 RID: 339
	public class DerTaggedObject : Asn1TaggedObject
	{
		/// @param tagNo the tag number for this object.
		/// @param obj the tagged object.
		// Token: 0x06000C25 RID: 3109 RVA: 0x00042F21 File Offset: 0x00041F21
		public DerTaggedObject(int tagNo, Asn1Encodable obj)
			: base(tagNo, obj)
		{
		}

		/// @param explicitly true if an explicitly tagged object.
		/// @param tagNo the tag number for this object.
		/// @param obj the tagged object.
		// Token: 0x06000C26 RID: 3110 RVA: 0x00042F2B File Offset: 0x00041F2B
		public DerTaggedObject(bool explicitly, int tagNo, Asn1Encodable obj)
			: base(explicitly, tagNo, obj)
		{
		}

		/// create an implicitly tagged object that contains a zero
		/// length sequence.
		// Token: 0x06000C27 RID: 3111 RVA: 0x00042F36 File Offset: 0x00041F36
		public DerTaggedObject(int tagNo)
			: base(false, tagNo, DerSequence.Empty)
		{
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x00042F48 File Offset: 0x00041F48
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
