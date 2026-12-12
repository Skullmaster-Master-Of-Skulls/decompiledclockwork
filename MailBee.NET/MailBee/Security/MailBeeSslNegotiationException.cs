using System;
using System.Runtime.Serialization;

namespace MailBee.Security
{
	/// <summary>
	/// The exception that is thrown when the underlying <see cref="T:System.Net.Security.SslStream" /> throws an exception during SSL negotiation.
	/// </summary>
	/// <remarks>Typical reasons of this exception is when the selected SSL protocol is not supported by the client or server. For instance, SSL 2.0 and SSL 3.0 may often be
	/// not supported nowadays.</remarks>
	// Token: 0x02000110 RID: 272
	[Serializable]
	public class MailBeeSslNegotiationException : MailBeeSslException, IMailBeeSocketMustCloseException
	{
		// Token: 0x06000906 RID: 2310 RVA: 0x00029F5F File Offset: 0x00028F5F
		internal MailBeeSslNegotiationException(int A_0, Exception A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00029F69 File Offset: 0x00028F69
		protected MailBeeSslNegotiationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
