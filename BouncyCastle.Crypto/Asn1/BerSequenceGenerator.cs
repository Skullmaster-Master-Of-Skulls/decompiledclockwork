using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001DC RID: 476
	public class BerSequenceGenerator : BerGenerator
	{
		// Token: 0x06000BDE RID: 3038 RVA: 0x0002F87C File Offset: 0x0002E87C
		public BerSequenceGenerator(Stream outStream)
			: base(outStream)
		{
			base.WriteBerHeader(48);
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0002F898 File Offset: 0x0002E898
		public BerSequenceGenerator(Stream outStream, int tagNo, bool isExplicit)
			: base(outStream, tagNo, isExplicit)
		{
			base.WriteBerHeader(48);
		}
	}
}
