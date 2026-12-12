using System;
using System.Runtime.Serialization;
using a;

namespace MailBee
{
	/// <summary>
	/// The exception that is thrown when the remote host returns the response so slowly that it cannot be tolerated by the client.
	/// </summary>
	/// <remarks>
	/// <para>This exception is thrown when the server does return data (and technically, there is no socket timeout because each new chunk
	/// arrives in the time less than socket timeout interval) but the overall performance is not satisfactory.</para>
	/// <para>In other words, socket timeouts occur when the time of waiting for next data chunk of the response exceeds certain limit
	/// while the current exception indicates the total summed time of receiving all data chunks of the server response
	/// to the current command exceeds the limit.</para>
	/// <para>Currently, this exception can only be thrown during making SMTP connections. There are servers which start responding, but very slowly.
	/// They send something like "220 Hello, I'm Server ZYZ, nice to meet you" in 1-byte chunks, each one takes 10-20 seconds, thus the total reply may take 10-15 minutes.
	/// MailBee won't let your application hang for such a long time and will disconnect throwing the current exception.</para>
	/// <para>The error code associated with this exception is <see cref="F:MailBee.ErrorCodes.ResponseTimeout" />.</para>
	/// </remarks>
	// Token: 0x0200004A RID: 74
	[Serializable]
	public class MailBeeRemoteHostResponseTimeoutException : MailBeeConnectionException
	{
		// Token: 0x060001BB RID: 443 RVA: 0x00008197 File Offset: 0x00007197
		internal MailBeeRemoteHostResponseTimeoutException(int A_0, ai A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x060001BC RID: 444 RVA: 0x000081A1 File Offset: 0x000071A1
		protected MailBeeRemoteHostResponseTimeoutException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
