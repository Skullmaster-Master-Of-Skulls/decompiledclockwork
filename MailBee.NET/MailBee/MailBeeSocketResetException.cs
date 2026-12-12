using System;
using System.Runtime.Serialization;
using a;

namespace MailBee
{
	/// <summary>
	/// The exception that is thrown when the connection was forcibly closed by the remote host so that underlying socket implementation
	/// throws <see cref="T:System.Net.Sockets.SocketException" />.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This error corresponds to WSAECONNABORTED Win32 error. <see cref="P:System.Exception.InnerException" /> property
	/// contains the original <see cref="T:System.Net.Sockets.SocketException" />.
	/// </para>
	/// <para>
	/// Getting this exception during TLS/SSL negotiation often indicates the server does not support
	/// the selected security protocol (see <see cref="T:MailBee.Security.SecurityProtocol" /> topic for details).
	/// </para>
	/// </remarks>
	// Token: 0x0200004E RID: 78
	[Serializable]
	public class MailBeeSocketResetException : MailBeeSocketException
	{
		// Token: 0x060001C3 RID: 451 RVA: 0x000081EB File Offset: 0x000071EB
		internal MailBeeSocketResetException(Exception A_0, ai A_1)
			: base(59, A_0, A_1)
		{
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x000081F7 File Offset: 0x000071F7
		protected MailBeeSocketResetException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
