using System;
using System.Runtime.Serialization;
using a;

namespace MailBee
{
	/// <summary>
	/// The exception that is thrown when underlying socket operation detects the remote machine refused
	/// the connection (which usually means no server program is running on the remote host)
	/// and throws <see cref="T:System.Net.Sockets.SocketException" />.
	/// </summary>
	/// <remarks>This error corresponds to WSAECONNREFUSED Win32 error. <see cref="P:System.Exception.InnerException" /> property
	/// contains the original <see cref="T:System.Net.Sockets.SocketException" />.</remarks>
	// Token: 0x02000050 RID: 80
	[Serializable]
	public class MailBeeSocketRefusedException : MailBeeSocketException
	{
		// Token: 0x060001C7 RID: 455 RVA: 0x00008217 File Offset: 0x00007217
		internal MailBeeSocketRefusedException(Exception A_0, ai A_1)
			: base(54, A_0, A_1)
		{
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00008223 File Offset: 0x00007223
		protected MailBeeSocketRefusedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
