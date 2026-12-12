using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a remote service exception that can have multiple service responses.
	/// </summary>
	/// <typeparam name="TResponse">The type of the response.</typeparam>
	// Token: 0x02000259 RID: 601
	[Serializable]
	public abstract class BatchServiceResponseException<TResponse> : ServiceRemoteException where TResponse : ServiceResponse
	{
		/// <summary>
		/// Initializes a new instance of MultiServiceResponseException.
		/// </summary>
		/// <param name="serviceResponses">The list of responses to be associated with this exception.</param>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x060015A5 RID: 5541 RVA: 0x0003CCCB File Offset: 0x0003BCCB
		internal BatchServiceResponseException(ServiceResponseCollection<TResponse> serviceResponses, string message)
			: base(message)
		{
			EwsUtilities.Assert(serviceResponses != null, "MultiServiceResponseException.ctor", "serviceResponses is null");
			this.responses = serviceResponses;
		}

		/// <summary>
		/// Initializes a new instance of MultiServiceResponseException.
		/// </summary>
		/// <param name="serviceResponses">The list of responses to be associated with this exception.</param>
		/// <param name="message">The message that describes the error.</param>
		/// <param name="innerException">The exception that is the cause of the current exception.</param>
		// Token: 0x060015A6 RID: 5542 RVA: 0x0003CCF1 File Offset: 0x0003BCF1
		internal BatchServiceResponseException(ServiceResponseCollection<TResponse> serviceResponses, string message, Exception innerException)
			: base(message, innerException)
		{
			EwsUtilities.Assert(serviceResponses != null, "MultiServiceResponseException.ctor", "serviceResponses is null");
			this.responses = serviceResponses;
		}

		/// <summary>
		/// Gets a list of responses returned by the web method.
		/// </summary>
		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x060015A7 RID: 5543 RVA: 0x0003CD18 File Offset: 0x0003BD18
		public ServiceResponseCollection<TResponse> ServiceResponses
		{
			get
			{
				return this.responses;
			}
		}

		/// <summary>
		/// The list of responses returned by the web method.
		/// </summary>
		// Token: 0x040012B2 RID: 4786
		private ServiceResponseCollection<TResponse> responses;
	}
}
