using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x0200020D RID: 525
	public abstract class AsymmetricSignatureFormatter : SignatureFormatter
	{
		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000F0F RID: 3855
		// (set) Token: 0x06000F10 RID: 3856
		public abstract AsymmetricAlgorithm Key { get; set; }
	}
}
