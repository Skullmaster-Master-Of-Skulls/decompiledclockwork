using System;
using Microsoft.Exchange.WebServices.Data;

namespace Microsoft.Exchange.WebServices.Autodiscover
{
	/// <summary>
	/// Represents an exception from an autodiscover error response.
	/// </summary>
	// Token: 0x02000258 RID: 600
	[Serializable]
	public class AutodiscoverResponseException : ServiceRemoteException
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Autodiscover.AutodiscoverResponseException" /> class.
		/// </summary>
		/// <param name="errorCode">The error code.</param>
		/// <param name="message">The message.</param>
		// Token: 0x060015A3 RID: 5539 RVA: 0x0003CCB3 File Offset: 0x0003BCB3
		internal AutodiscoverResponseException(AutodiscoverErrorCode errorCode, string message)
			: base(message)
		{
			this.errorCode = errorCode;
		}

		/// <summary>
		/// Gets the ErrorCode for the exception.
		/// </summary>
		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x060015A4 RID: 5540 RVA: 0x0003CCC3 File Offset: 0x0003BCC3
		public AutodiscoverErrorCode ErrorCode
		{
			get
			{
				return this.errorCode;
			}
		}

		/// <summary>
		/// Error code when Autodiscover service operation failed remotely.
		/// </summary>
		// Token: 0x040012B1 RID: 4785
		private AutodiscoverErrorCode errorCode;
	}
}
