using System;

namespace Telerik.Web.UI.AsyncUpload
{
	/// <summary>
	/// This Class sets the Exception message in the AsyncUpload Handler
	/// </summary>
	// Token: 0x0200006F RID: 111
	public class AsyncUploadHandlerExeption : Exception
	{
		// Token: 0x0600047A RID: 1146 RVA: 0x0000B9FB File Offset: 0x00009BFB
		public AsyncUploadHandlerExeption(string msg)
			: base(msg)
		{
		}
	}
}
