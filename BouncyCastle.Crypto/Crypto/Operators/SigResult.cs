using System;

namespace Org.BouncyCastle.Crypto.Operators
{
	// Token: 0x02000389 RID: 905
	internal class SigResult : IBlockResult
	{
		// Token: 0x060018B3 RID: 6323 RVA: 0x0008BE9C File Offset: 0x0008AE9C
		internal SigResult(ISigner sig)
		{
			this.sig = sig;
		}

		// Token: 0x060018B4 RID: 6324 RVA: 0x0008BEB8 File Offset: 0x0008AEB8
		public byte[] Collect()
		{
			return this.sig.GenerateSignature();
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x0008BED0 File Offset: 0x0008AED0
		public int Collect(byte[] destination, int offset)
		{
			byte[] array = this.Collect();
			Array.Copy(array, 0, destination, offset, array.Length);
			return array.Length;
		}

		// Token: 0x04000F5B RID: 3931
		private readonly ISigner sig;
	}
}
