using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020004BC RID: 1212
	[Serializable]
	public class OutputLengthException : DataLengthException
	{
		// Token: 0x0600211A RID: 8474 RVA: 0x000AC440 File Offset: 0x000AB440
		public OutputLengthException()
		{
		}

		// Token: 0x0600211B RID: 8475 RVA: 0x000AC454 File Offset: 0x000AB454
		public OutputLengthException(string message)
			: base(message)
		{
		}

		// Token: 0x0600211C RID: 8476 RVA: 0x000AC468 File Offset: 0x000AB468
		public OutputLengthException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
