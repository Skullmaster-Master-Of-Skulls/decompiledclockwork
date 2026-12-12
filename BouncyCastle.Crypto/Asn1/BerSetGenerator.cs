using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001E0 RID: 480
	public class BerSetGenerator : BerGenerator
	{
		// Token: 0x06000BF4 RID: 3060 RVA: 0x0002FC44 File Offset: 0x0002EC44
		public BerSetGenerator(Stream outStream)
			: base(outStream)
		{
			base.WriteBerHeader(49);
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x0002FC60 File Offset: 0x0002EC60
		public BerSetGenerator(Stream outStream, int tagNo, bool isExplicit)
			: base(outStream, tagNo, isExplicit)
		{
			base.WriteBerHeader(49);
		}
	}
}
