using System;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace System.Data.Services.Client
{
	/// <summary>Represents the error thrown if the data service returns a response code less than 200 or greater than 299, or the top-level element in the response is &lt;error&gt;. This class cannot be inherited.</summary>
	// Token: 0x020000FF RID: 255
	[DebuggerDisplay("{Message}")]
	[Serializable]
	public sealed class DataServiceRequestException : InvalidOperationException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceRequestException" /> class with a system-supplied message that describes the error. </summary>
		// Token: 0x06000862 RID: 2146 RVA: 0x000234EF File Offset: 0x000216EF
		public DataServiceRequestException()
			: base(Strings.DataServiceException_GeneralError)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceRequestException" /> class with a specified message that describes the error. </summary>
		/// <param name="message">The message that describes the exception. The caller of this constructor is required to ensure that this string has been localized for the current system culture.The error message text.</param>
		// Token: 0x06000863 RID: 2147 RVA: 0x000234FC File Offset: 0x000216FC
		public DataServiceRequestException(string message)
			: base(message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceRequestException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception. </summary>
		/// <param name="message">The message that describes the exception. The caller of this constructor is required to ensure that this string has been localized for the current system culture. </param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not null, the current exception is raised in a catch block that handles the inner exception. </param>
		// Token: 0x06000864 RID: 2148 RVA: 0x00023505 File Offset: 0x00021705
		public DataServiceRequestException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceRequestException" /> class. </summary>
		/// <param name="message">Error message text.</param>
		/// <param name="innerException">Exception object that contains the inner exception.</param>
		/// <param name="response"><see cref="T:System.Data.Services.Client.DataServiceResponse" /> object.</param>
		// Token: 0x06000865 RID: 2149 RVA: 0x0002350F File Offset: 0x0002170F
		public DataServiceRequestException(string message, Exception innerException, DataServiceResponse response)
			: base(message, innerException)
		{
			this.response = response;
		}

		/// <summary>
		/// Initializes a new instance of the DataServiceQueryException class from the 
		/// specified SerializationInfo and StreamingContext instances.
		/// </summary>
		/// <param name="info">
		/// A SerializationInfo containing the information required to serialize 
		/// the new DataServiceException.</param>
		/// <param name="context">
		/// A StreamingContext containing the source of the serialized stream 
		/// associated with the new DataServiceException.</param>
		// Token: 0x06000866 RID: 2150 RVA: 0x00023520 File Offset: 0x00021720
		protected DataServiceRequestException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>Gets the response as a <see cref="T:System.Data.Services.Client.DataServiceResponse" /> object. </summary>
		/// <returns>A <see cref="T:System.Data.Services.Client.DataServiceResponse" /> object.</returns>
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x0002352A File Offset: 0x0002172A
		public DataServiceResponse Response
		{
			get
			{
				return this.response;
			}
		}

		/// <summary>Actual response object.</summary>
		// Token: 0x040004EE RID: 1262
		[NonSerialized]
		private readonly DataServiceResponse response;
	}
}
