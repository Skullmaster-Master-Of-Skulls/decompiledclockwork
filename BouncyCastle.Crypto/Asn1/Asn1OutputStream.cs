using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001BE RID: 446
	public class Asn1OutputStream : DerOutputStream
	{
		// Token: 0x06000B30 RID: 2864 RVA: 0x0002D614 File Offset: 0x0002C614
		public Asn1OutputStream(Stream os)
			: base(os)
		{
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0002D628 File Offset: 0x0002C628
		[Obsolete("Use version taking an Asn1Encodable arg instead")]
		public override void WriteObject(object obj)
		{
			if (obj == null)
			{
				base.WriteNull();
				return;
			}
			if (obj is Asn1Object)
			{
				((Asn1Object)obj).Encode(this);
				return;
			}
			if (obj is Asn1Encodable)
			{
				((Asn1Encodable)obj).ToAsn1Object().Encode(this);
				return;
			}
			throw new IOException("object not Asn1Encodable");
		}
	}
}
