using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a remote service exception that has a single response.
	/// </summary>
	// Token: 0x02000260 RID: 608
	[Serializable]
	public class ServiceResponseException : ServiceRemoteException
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ServiceResponseException" /> class.
		/// </summary>
		/// <param name="response">The ServiceResponse when service operation failed remotely.</param>
		// Token: 0x060015B4 RID: 5556 RVA: 0x0003CDB8 File Offset: 0x0003BDB8
		internal ServiceResponseException(ServiceResponse response)
		{
			this.response = response;
		}

		/// <summary>
		/// Gets the ServiceResponse for the exception.
		/// </summary>
		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x060015B5 RID: 5557 RVA: 0x0003CDC7 File Offset: 0x0003BDC7
		public ServiceResponse Response
		{
			get
			{
				return this.response;
			}
		}

		/// <summary>
		/// Gets the service error code.
		/// </summary>
		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x060015B6 RID: 5558 RVA: 0x0003CDCF File Offset: 0x0003BDCF
		public ServiceError ErrorCode
		{
			get
			{
				return this.response.ErrorCode;
			}
		}

		/// <summary>
		/// Gets a message that describes the current exception.
		/// </summary>
		/// <returns>The error message that explains the reason for the exception.</returns>
		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x060015B7 RID: 5559 RVA: 0x0003CDDC File Offset: 0x0003BDDC
		public override string Message
		{
			get
			{
				string text;
				string text2;
				string text3;
				if (this.Response.ErrorCode == ServiceError.ErrorInternalServerError && this.Response.ErrorDetails.TryGetValue("ExceptionClass", out text) && this.Response.ErrorDetails.TryGetValue("ExceptionMessage", out text2) && this.Response.ErrorDetails.TryGetValue("StackTrace", out text3))
				{
					return string.Format(Strings.ServerErrorAndStackTraceDetails, new object[]
					{
						this.Response.ErrorMessage,
						text,
						text2,
						text3
					});
				}
				return this.Response.ErrorMessage;
			}
		}

		/// <summary>
		/// Error details Value keys
		/// </summary>
		// Token: 0x040012B4 RID: 4788
		private const string ExceptionClassKey = "ExceptionClass";

		// Token: 0x040012B5 RID: 4789
		private const string ExceptionMessageKey = "ExceptionMessage";

		// Token: 0x040012B6 RID: 4790
		private const string StackTraceKey = "StackTrace";

		/// <summary>
		/// ServiceResponse when service operation failed remotely.
		/// </summary>
		// Token: 0x040012B7 RID: 4791
		private ServiceResponse response;
	}
}
