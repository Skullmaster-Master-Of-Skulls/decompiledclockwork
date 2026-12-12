using System;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000126 RID: 294
	public enum MessageProtectionOrder
	{
		// Token: 0x04000696 RID: 1686
		SignBeforeEncrypt,
		// Token: 0x04000697 RID: 1687
		SignBeforeEncryptAndEncryptSignature,
		// Token: 0x04000698 RID: 1688
		EncryptBeforeSign
	}
}
