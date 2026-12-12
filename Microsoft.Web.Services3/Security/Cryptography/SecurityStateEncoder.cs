using System;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x0200020E RID: 526
	internal abstract class SecurityStateEncoder
	{
		// Token: 0x06000F13 RID: 3859
		protected internal abstract byte[] DecodeSecurityState(byte[] data);

		// Token: 0x06000F14 RID: 3860
		protected internal abstract byte[] EncodeSecurityState(byte[] data);
	}
}
