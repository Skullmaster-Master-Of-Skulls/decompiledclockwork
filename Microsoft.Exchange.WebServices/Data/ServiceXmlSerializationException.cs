using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an error that occurs when the XML for a request cannot be serialized.
	/// </summary>
	// Token: 0x02000268 RID: 616
	[Serializable]
	public class ServiceXmlSerializationException : ServiceLocalException
	{
		/// <summary>
		/// ServiceXmlSerializationException Constructor.
		/// </summary>
		// Token: 0x060015CD RID: 5581 RVA: 0x0003CF98 File Offset: 0x0003BF98
		public ServiceXmlSerializationException()
		{
		}

		/// <summary>
		/// ServiceXmlSerializationException Constructor.
		/// </summary>
		/// <param name="message">Error message text.</param>
		// Token: 0x060015CE RID: 5582 RVA: 0x0003CFA0 File Offset: 0x0003BFA0
		public ServiceXmlSerializationException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// ServiceXmlSerializationException Constructor.
		/// </summary>
		/// <param name="message">Error message text.</param>
		/// <param name="innerException">Inner exception.</param>
		// Token: 0x060015CF RID: 5583 RVA: 0x0003CFA9 File Offset: 0x0003BFA9
		public ServiceXmlSerializationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
