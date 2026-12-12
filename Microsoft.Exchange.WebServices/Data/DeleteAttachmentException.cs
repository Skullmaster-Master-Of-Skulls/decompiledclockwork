using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an error that occurs when a call to the DeleteAttachment web method fails.
	/// </summary>
	// Token: 0x0200025B RID: 603
	[Serializable]
	public sealed class DeleteAttachmentException : BatchServiceResponseException<DeleteAttachmentResponse>
	{
		/// <summary>
		/// Initializes a new instance of DeleteAttachmentException.
		/// </summary>
		/// <param name="serviceResponses">The list of responses to be associated with this exception.</param>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x060015AA RID: 5546 RVA: 0x0003CD35 File Offset: 0x0003BD35
		internal DeleteAttachmentException(ServiceResponseCollection<DeleteAttachmentResponse> serviceResponses, string message)
			: base(serviceResponses, message)
		{
		}

		/// <summary>
		/// Initializes a new instance of DeleteAttachmentException.
		/// </summary>
		/// <param name="serviceResponses">The list of responses to be associated with this exception.</param>
		/// <param name="message">The message that describes the error.</param>
		/// <param name="innerException">The exception that is the cause of the current exception.</param>
		// Token: 0x060015AB RID: 5547 RVA: 0x0003CD3F File Offset: 0x0003BD3F
		internal DeleteAttachmentException(ServiceResponseCollection<DeleteAttachmentResponse> serviceResponses, string message, Exception innerException)
			: base(serviceResponses, message, innerException)
		{
		}
	}
}
