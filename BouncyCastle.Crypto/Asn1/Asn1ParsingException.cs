using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001BF RID: 447
	[Serializable]
	public class Asn1ParsingException : InvalidOperationException
	{
		// Token: 0x06000B32 RID: 2866 RVA: 0x0002D678 File Offset: 0x0002C678
		public Asn1ParsingException()
		{
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0002D68C File Offset: 0x0002C68C
		public Asn1ParsingException(string message)
			: base(message)
		{
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x0002D6A0 File Offset: 0x0002C6A0
		public Asn1ParsingException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
