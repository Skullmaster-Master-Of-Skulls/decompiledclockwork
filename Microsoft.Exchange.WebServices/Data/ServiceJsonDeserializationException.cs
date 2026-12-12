using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an error that occurs when the XML for a response cannot be deserialized.
	/// </summary>
	// Token: 0x02000262 RID: 610
	[Serializable]
	public sealed class ServiceJsonDeserializationException : ServiceLocalException
	{
		/// <summary>
		/// ServiceJsonDeserializationException Constructor.
		/// </summary>
		// Token: 0x060015BA RID: 5562 RVA: 0x0003CEC7 File Offset: 0x0003BEC7
		public ServiceJsonDeserializationException()
		{
		}

		/// <summary>
		/// ServiceJsonDeserializationException Constructor.
		/// </summary>
		/// <param name="message">Error message text.</param>
		// Token: 0x060015BB RID: 5563 RVA: 0x0003CECF File Offset: 0x0003BECF
		public ServiceJsonDeserializationException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// ServiceJsonDeserializationException Constructor.
		/// </summary>
		/// <param name="message">Error message text.</param>
		/// <param name="innerException">Inner exception.</param>
		// Token: 0x060015BC RID: 5564 RVA: 0x0003CED8 File Offset: 0x0003BED8
		public ServiceJsonDeserializationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
