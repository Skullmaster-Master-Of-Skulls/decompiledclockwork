using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Operators
{
	// Token: 0x0200038C RID: 908
	internal class VerifierCalculator : IStreamCalculator
	{
		// Token: 0x060018BC RID: 6332 RVA: 0x0008BF90 File Offset: 0x0008AF90
		internal VerifierCalculator(ISigner sig)
		{
			this.sig = sig;
			this.stream = new SignerBucket(sig);
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x060018BD RID: 6333 RVA: 0x0008BFB8 File Offset: 0x0008AFB8
		public Stream Stream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x0008BFCC File Offset: 0x0008AFCC
		public object GetResult()
		{
			return new VerifierResult(this.sig);
		}

		// Token: 0x04000F5E RID: 3934
		private readonly ISigner sig;

		// Token: 0x04000F5F RID: 3935
		private readonly Stream stream;
	}
}
