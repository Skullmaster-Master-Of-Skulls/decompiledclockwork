using System;

namespace MailBee
{
	// Token: 0x02000056 RID: 86
	[Serializable]
	internal class EncryptedDocumentException : InvalidOperationException
	{
		// Token: 0x060001D8 RID: 472 RVA: 0x000082D0 File Offset: 0x000072D0
		public EncryptedDocumentException(string A_0)
			: base(A_0)
		{
		}
	}
}
