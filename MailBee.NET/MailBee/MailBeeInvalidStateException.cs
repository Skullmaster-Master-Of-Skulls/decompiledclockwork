using System;
using System.Runtime.Serialization;

namespace MailBee
{
	/// <summary>
	/// The exception that is thrown when the requested operation cannot be performed in the current state.
	/// </summary>
	/// <remarks>
	/// <para>This exception is thrown even if <b>ThrowExceptions</b> property value of MailBee
	/// component (such as <see cref="T:MailBee.SmtpMail.Smtp" />, <see cref="T:MailBee.Pop3Mail.Pop3" />, and <see cref="T:MailBee.ImapMail.Imap" />) is set to
	/// <b>false</b> because it indicates there is an error in the application code (for instance,
	/// <b>Connect</b> method is called when already connected).</para>
	/// <para><see cref="T:MailBee.MailBeeInvalidStateException" /> should never occur if the application is written
	/// correctly.</para>
	/// </remarks>
	// Token: 0x02000026 RID: 38
	[Serializable]
	public class MailBeeInvalidStateException : MailBeeException
	{
		// Token: 0x06000118 RID: 280 RVA: 0x0000795D File Offset: 0x0000695D
		internal MailBeeInvalidStateException(int A_0)
			: base(A_0)
		{
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00007966 File Offset: 0x00006966
		protected MailBeeInvalidStateException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
