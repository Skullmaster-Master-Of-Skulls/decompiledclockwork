using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001D9 RID: 473
	public class BerOutputStream : DerOutputStream
	{
		// Token: 0x06000BCE RID: 3022 RVA: 0x0002F558 File Offset: 0x0002E558
		public BerOutputStream(Stream os)
			: base(os)
		{
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x0002F56C File Offset: 0x0002E56C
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
			throw new IOException("object not BerEncodable");
		}
	}
}
