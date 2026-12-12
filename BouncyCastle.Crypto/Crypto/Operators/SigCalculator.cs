using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Operators
{
	// Token: 0x02000387 RID: 903
	internal class SigCalculator : IStreamCalculator
	{
		// Token: 0x060018AE RID: 6318 RVA: 0x0008BE48 File Offset: 0x0008AE48
		internal SigCalculator(ISigner sig)
		{
			this.sig = sig;
			this.stream = new SignerBucket(sig);
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x060018AF RID: 6319 RVA: 0x0008BE70 File Offset: 0x0008AE70
		public Stream Stream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x0008BE84 File Offset: 0x0008AE84
		public object GetResult()
		{
			return new SigResult(this.sig);
		}

		// Token: 0x04000F59 RID: 3929
		private readonly ISigner sig;

		// Token: 0x04000F5A RID: 3930
		private readonly Stream stream;
	}
}
