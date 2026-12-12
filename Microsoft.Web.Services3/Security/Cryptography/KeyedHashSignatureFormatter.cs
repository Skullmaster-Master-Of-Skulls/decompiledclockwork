using System;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000210 RID: 528
	public abstract class KeyedHashSignatureFormatter : SignatureFormatter
	{
		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000F1C RID: 3868
		// (set) Token: 0x06000F1D RID: 3869
		public abstract byte[] Key { get; set; }
	}
}
