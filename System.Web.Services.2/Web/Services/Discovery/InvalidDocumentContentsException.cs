using System;

namespace System.Web.Services.Discovery
{
	// Token: 0x020000BE RID: 190
	internal class InvalidDocumentContentsException : Exception
	{
		// Token: 0x060006A3 RID: 1699 RVA: 0x00035D08 File Offset: 0x00033F08
		internal InvalidDocumentContentsException(string message, Exception inner)
			: base(message, inner)
		{
		}
	}
}
