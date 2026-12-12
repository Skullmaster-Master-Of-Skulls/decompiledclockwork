using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an error that occurs when a request cannot be handled due to a service version mismatch.
	/// </summary>
	// Token: 0x02000266 RID: 614
	[Serializable]
	public sealed class ServiceVersionException : ServiceLocalException
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ServiceVersionException" /> class.
		/// </summary>
		// Token: 0x060015C7 RID: 5575 RVA: 0x0003CF62 File Offset: 0x0003BF62
		public ServiceVersionException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ServiceVersionException" /> class.
		/// </summary>
		/// <param name="message">The error message.</param>
		// Token: 0x060015C8 RID: 5576 RVA: 0x0003CF6A File Offset: 0x0003BF6A
		public ServiceVersionException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ServiceVersionException" /> class.
		/// </summary>
		/// <param name="message">The error message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x060015C9 RID: 5577 RVA: 0x0003CF73 File Offset: 0x0003BF73
		public ServiceVersionException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
