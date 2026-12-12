using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Default implementation of <see cref="T:Telerik.Web.UI.IAsyncUploadResult">IAsyncUploadResult</see>.
	/// Inherit this class and add additional fields to be returned from the upload handler.
	/// </summary>
	// Token: 0x02000078 RID: 120
	public class AsyncUploadResult : IAsyncUploadResult
	{
		/// <summary>
		/// Gets the fully-qualified name of the file on the client's computer (for example
		/// "C:\MyFiles\Test.txt").
		/// </summary>
		/// <value>
		/// A string containing the fully-qualified name of the file on the client's computer.
		/// </value>
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0000C7E0 File Offset: 0x0000A9E0
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x0000C7E8 File Offset: 0x0000A9E8
		public string FileName { get; set; }

		/// <summary>
		/// Gets the MIME content type of a file sent by a client.
		/// </summary>
		/// <value>The MIME content type of the uploaded file.</value>
		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x0000C7F1 File Offset: 0x0000A9F1
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x0000C7F9 File Offset: 0x0000A9F9
		public string ContentType { get; set; }

		/// <summary>
		/// Gets the size in bytes of an uploaded file.
		/// </summary>
		/// <value>The length of the file.</value>
		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0000C802 File Offset: 0x0000AA02
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x0000C80A File Offset: 0x0000AA0A
		public long ContentLength { get; set; }
	}
}
