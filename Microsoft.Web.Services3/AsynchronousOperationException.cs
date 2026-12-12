using System;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000025 RID: 37
	[Serializable]
	public class AsynchronousOperationException : Exception
	{
		// Token: 0x06000164 RID: 356 RVA: 0x00006CFC File Offset: 0x00005CFC
		public AsynchronousOperationException(Exception wrapped)
			: base(SR.GetString("WSE101"), wrapped)
		{
		}
	}
}
