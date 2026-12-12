using System;

namespace Org.BouncyCastle.Crypto.Operators
{
	// Token: 0x0200038E RID: 910
	internal class VerifierResult : IVerifier
	{
		// Token: 0x060018C1 RID: 6337 RVA: 0x0008BFE4 File Offset: 0x0008AFE4
		internal VerifierResult(ISigner sig)
		{
			this.sig = sig;
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x0008C000 File Offset: 0x0008B000
		public bool IsVerified(byte[] signature)
		{
			return this.sig.VerifySignature(signature);
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x0008C01C File Offset: 0x0008B01C
		public bool IsVerified(byte[] signature, int off, int length)
		{
			byte[] array = new byte[length];
			Array.Copy(signature, 0, array, off, array.Length);
			return this.sig.VerifySignature(signature);
		}

		// Token: 0x04000F60 RID: 3936
		private readonly ISigner sig;
	}
}
