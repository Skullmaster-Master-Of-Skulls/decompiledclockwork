using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an error that occurs when a call to the CreateAttachment web method fails.
	/// </summary>
	// Token: 0x0200025A RID: 602
	[Serializable]
	public sealed class CreateAttachmentException : BatchServiceResponseException<CreateAttachmentResponse>
	{
		/// <summary>
		/// Initializes a new instance of CreateAttachmentException.
		/// </summary>
		/// <param name="serviceResponses">The list of responses to be associated with this exception.</param>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x060015A8 RID: 5544 RVA: 0x0003CD20 File Offset: 0x0003BD20
		internal CreateAttachmentException(ServiceResponseCollection<CreateAttachmentResponse> serviceResponses, string message)
			: base(serviceResponses, message)
		{
		}

		/// <summary>
		/// Initializes a new instance of CreateAttachmentException.
		/// </summary>
		/// <param name="serviceResponses">The list of responses to be associated with this exception.</param>
		/// <param name="message">The message that describes the error.</param>
		/// <param name="innerException">The exception that is the cause of the current exception.</param>
		// Token: 0x060015A9 RID: 5545 RVA: 0x0003CD2A File Offset: 0x0003BD2A
		internal CreateAttachmentException(ServiceResponseCollection<CreateAttachmentResponse> serviceResponses, string message, Exception innerException)
			: base(serviceResponses, message, innerException)
		{
		}
	}
}
