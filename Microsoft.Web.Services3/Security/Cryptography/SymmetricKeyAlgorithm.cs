using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x020001FA RID: 506
	public abstract class SymmetricKeyAlgorithm : KeyAlgorithm
	{
		// Token: 0x06000E97 RID: 3735 RVA: 0x000418FE File Offset: 0x000408FE
		protected SymmetricKeyAlgorithm()
		{
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x00041906 File Offset: 0x00040906
		protected SymmetricKeyAlgorithm(SymmetricAlgorithm key)
		{
			this.Key = key;
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x00041915 File Offset: 0x00040915
		protected SymmetricKeyAlgorithm(byte[] key)
		{
			this.KeyBytes = key;
		}

		// Token: 0x06000E9A RID: 3738
		public abstract void GenerateKey();

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000E9B RID: 3739
		// (set) Token: 0x06000E9C RID: 3740
		public abstract SymmetricAlgorithm Key { get; set; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000E9D RID: 3741
		// (set) Token: 0x06000E9E RID: 3742
		public abstract byte[] KeyBytes { get; set; }

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000E9F RID: 3743
		public abstract int KeySize { get; }
	}
}
