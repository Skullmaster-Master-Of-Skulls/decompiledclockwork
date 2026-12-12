using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001B6 RID: 438
	[Serializable]
	public class Asn1Exception : IOException
	{
		// Token: 0x06000AF3 RID: 2803 RVA: 0x0002CA10 File Offset: 0x0002BA10
		public Asn1Exception()
		{
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x0002CA24 File Offset: 0x0002BA24
		public Asn1Exception(string message)
			: base(message)
		{
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x0002CA38 File Offset: 0x0002BA38
		public Asn1Exception(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
