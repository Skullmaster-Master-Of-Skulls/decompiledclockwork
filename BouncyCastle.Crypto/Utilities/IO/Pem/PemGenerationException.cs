using System;

namespace Org.BouncyCastle.Utilities.IO.Pem
{
	// Token: 0x02000631 RID: 1585
	[Serializable]
	public class PemGenerationException : Exception
	{
		// Token: 0x060031EE RID: 12782 RVA: 0x0010D094 File Offset: 0x0010C094
		public PemGenerationException()
		{
		}

		// Token: 0x060031EF RID: 12783 RVA: 0x0010D0A8 File Offset: 0x0010C0A8
		public PemGenerationException(string message)
			: base(message)
		{
		}

		// Token: 0x060031F0 RID: 12784 RVA: 0x0010D0BC File Offset: 0x0010C0BC
		public PemGenerationException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
