using System;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000127 RID: 295
	internal static class MessageProtectionOrderHelper
	{
		// Token: 0x06000983 RID: 2435 RVA: 0x00027F34 File Offset: 0x00026F34
		public static bool IsDefined(MessageProtectionOrder value)
		{
			return value == MessageProtectionOrder.SignBeforeEncrypt || value == MessageProtectionOrder.SignBeforeEncryptAndEncryptSignature || value == MessageProtectionOrder.EncryptBeforeSign;
		}
	}
}
