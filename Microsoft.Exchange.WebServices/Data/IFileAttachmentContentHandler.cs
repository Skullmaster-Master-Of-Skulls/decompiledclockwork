using System;
using System.IO;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines a file attachment content handler. Application can implement IFileAttachmentContentHandler
	/// to provide a stream in which the content of file attachment should be written.
	/// </summary>
	// Token: 0x0200026B RID: 619
	public interface IFileAttachmentContentHandler
	{
		/// <summary>
		/// Provides a stream to which the content of the attachment with the specified Id should be written.
		/// </summary>
		/// <param name="attachmentId">The Id of the attachment that is being loaded.</param>
		/// <returns>A Stream to which the content of the attachment will be written.</returns>
		// Token: 0x060015D8 RID: 5592
		Stream GetOutputStream(string attachmentId);
	}
}
