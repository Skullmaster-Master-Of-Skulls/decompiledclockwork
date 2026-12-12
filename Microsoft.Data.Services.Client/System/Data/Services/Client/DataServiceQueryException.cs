using System;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace System.Data.Services.Client
{
	/// <summary>Exception that indicates an error occurred while querying the data service. </summary>
	// Token: 0x020000FD RID: 253
	[DebuggerDisplay("{Message}")]
	[Serializable]
	public sealed class DataServiceQueryException : InvalidOperationException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceQueryException" /> class with a system-supplied message that describes the error. </summary>
		// Token: 0x06000851 RID: 2129 RVA: 0x000233F9 File Offset: 0x000215F9
		public DataServiceQueryException()
			: base(Strings.DataServiceException_GeneralError)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceQueryException" /> class with a specified message that describes the error. </summary>
		/// <param name="message">The message that describes the exception. The caller of this constructor is required to ensure that this string has been localized for the current system culture.The string value that the contains error message.</param>
		// Token: 0x06000852 RID: 2130 RVA: 0x00023406 File Offset: 0x00021606
		public DataServiceQueryException(string message)
			: base(message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceQueryException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception. </summary>
		/// <param name="message">The message that describes the exception. The caller of this constructor is required to ensure that this string has been localized for the current system culture. The string value that contains the error message.</param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not null, the current exception is raised in a catch block that handles the inner exception. The inner exception object.</param>
		// Token: 0x06000853 RID: 2131 RVA: 0x0002340F File Offset: 0x0002160F
		public DataServiceQueryException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceQueryException" /> class. </summary>
		/// <param name="message">The string value that contains the error message.</param>
		/// <param name="innerException">The inner exception object.</param>
		/// <param name="response">The <see cref="T:System.Data.Services.Client.QueryOperationResponse" /> object.</param>
		// Token: 0x06000854 RID: 2132 RVA: 0x00023419 File Offset: 0x00021619
		public DataServiceQueryException(string message, Exception innerException, QueryOperationResponse response)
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
		/// the new DataServiceQueryException.</param>
		/// <param name="context">
		/// A StreamingContext containing the source of the serialized stream 
		/// associated with the new DataServiceQueryException.</param>
		// Token: 0x06000855 RID: 2133 RVA: 0x0002342A File Offset: 0x0002162A
		protected DataServiceQueryException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>Gets the <see cref="T:System.Data.Services.Client.QueryOperationResponse" /> that indicates the exception results.</summary>
		/// <returns>A <see cref="T:System.Data.Services.Client.QueryOperationResponse" /> object that indicates the exception results.</returns>
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x00023434 File Offset: 0x00021634
		public QueryOperationResponse Response
		{
			get
			{
				return this.response;
			}
		}

		/// <summary>Actual response object.</summary>
		// Token: 0x040004EC RID: 1260
		[NonSerialized]
		private readonly QueryOperationResponse response;
	}
}
