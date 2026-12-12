using System;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace System.Data.Services.Client
{
	/// <summary>
	/// The exception that is thrown when the server returns an error.
	/// </summary>
	// Token: 0x02000108 RID: 264
	[DebuggerDisplay("{Message}")]
	[Serializable]
	public sealed class DataServiceClientException : InvalidOperationException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceClientException" /> class with a system-supplied message that describes the error. </summary>
		// Token: 0x060008A7 RID: 2215 RVA: 0x00024304 File Offset: 0x00022504
		public DataServiceClientException()
			: this(Strings.DataServiceException_GeneralError)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceClientException" /> class with a specified message that describes the error. </summary>
		/// <param name="message">The message that describes the exception. The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		// Token: 0x060008A8 RID: 2216 RVA: 0x00024311 File Offset: 0x00022511
		public DataServiceClientException(string message)
			: this(message, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceClientException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception. </summary>
		/// <param name="message">The message that describes the exception. The caller of this constructor is required to ensure that this string has been localized for the current system culture. </param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not null, the current exception is raised in a catch block that handles the inner exception. </param>
		// Token: 0x060008A9 RID: 2217 RVA: 0x0002431B File Offset: 0x0002251B
		public DataServiceClientException(string message, Exception innerException)
			: this(message, innerException, 500)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceClientException" /> class. </summary>
		/// <param name="message">The string value that contains the error message.</param>
		/// <param name="statusCode">The integer value that contains status code.</param>
		// Token: 0x060008AA RID: 2218 RVA: 0x0002432A File Offset: 0x0002252A
		public DataServiceClientException(string message, int statusCode)
			: this(message, null, statusCode)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceClientException" /> class. </summary>
		/// <param name="message">The string value that contains the error message.</param>
		/// <param name="innerException">The System.Exception object that contains the inner exception.</param>
		/// <param name="statusCode">The integer value that contains status code.</param>
		// Token: 0x060008AB RID: 2219 RVA: 0x00024348 File Offset: 0x00022548
		public DataServiceClientException(string message, Exception innerException, int statusCode)
			: base(message, innerException)
		{
			this.state.StatusCode = statusCode;
			base.SerializeObjectState += delegate(object sender, SafeSerializationEventArgs e)
			{
				e.AddSerializedState(this.state);
			};
		}

		/// <summary>Gets the HTTP error status code returned after <see cref="T:System.Data.Services.Client.DataServiceClientException" />.</summary>
		/// <returns>An integer value that represents the exception.</returns>
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x00024382 File Offset: 0x00022582
		public int StatusCode
		{
			get
			{
				return this.state.StatusCode;
			}
		}

		/// <summary>
		/// Contains the state for this exception.
		/// </summary>
		// Token: 0x0400050D RID: 1293
		[NonSerialized]
		private DataServiceClientException.DataServiceClientExceptionSerializationState state;

		/// <summary>
		/// Contains the state of the exception, used for serialization in security transparent code.
		/// </summary>
		// Token: 0x02000109 RID: 265
		[Serializable]
		private struct DataServiceClientExceptionSerializationState : ISafeSerializationData
		{
			/// <summary>
			/// Gets or sets the status code as returned by the server.
			/// </summary>
			// Token: 0x170001FF RID: 511
			// (get) Token: 0x060008AE RID: 2222 RVA: 0x0002438F File Offset: 0x0002258F
			// (set) Token: 0x060008AF RID: 2223 RVA: 0x00024397 File Offset: 0x00022597
			public int StatusCode { get; set; }

			/// <summary>
			/// Called when deserialization of the exception is complete.
			/// </summary>
			/// <param name="deserialized">The deserialized exception.</param>
			// Token: 0x060008B0 RID: 2224 RVA: 0x000243A0 File Offset: 0x000225A0
			void ISafeSerializationData.CompleteDeserialization(object deserialized)
			{
				DataServiceClientException ex = (DataServiceClientException)deserialized;
				ex.state = this;
			}
		}
	}
}
