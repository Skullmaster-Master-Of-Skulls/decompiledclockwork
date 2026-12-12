using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an exception that is thrown when the Autodiscover service could not be contacted.
	/// </summary>
	// Token: 0x02000256 RID: 598
	[Serializable]
	public class AutodiscoverLocalException : ServiceLocalException
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AutodiscoverLocalException" /> class.
		/// </summary>
		// Token: 0x0600159C RID: 5532 RVA: 0x0003CC60 File Offset: 0x0003BC60
		public AutodiscoverLocalException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AutodiscoverLocalException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		// Token: 0x0600159D RID: 5533 RVA: 0x0003CC68 File Offset: 0x0003BC68
		public AutodiscoverLocalException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AutodiscoverLocalException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x0600159E RID: 5534 RVA: 0x0003CC71 File Offset: 0x0003BC71
		public AutodiscoverLocalException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
