using System;
using System.Runtime.Serialization;

namespace MailBee
{
	/// <summary>
	/// The exception that is thrown when an invalid argument value is passed to a method or property.
	/// </summary>
	/// <remarks>
	/// <para>This exception can be thrown even if <b>ThrowExceptions</b> property value of MailBee
	/// component (such as <see cref="T:MailBee.SmtpMail.Smtp" />, <see cref="T:MailBee.Pop3Mail.Pop3" />, and <see cref="T:MailBee.ImapMail.Imap" />) is set to
	/// <b>false</b> because it may indicate there is an error in the application code (for instance,
	/// network port to connect to cannot be a negative value).</para>
	/// </remarks>
	// Token: 0x02000027 RID: 39
	[Serializable]
	public class MailBeeInvalidArgumentException : MailBeeException
	{
		// Token: 0x0600011A RID: 282 RVA: 0x00007970 File Offset: 0x00006970
		internal MailBeeInvalidArgumentException(string A_0, int A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000797A File Offset: 0x0000697A
		internal MailBeeInvalidArgumentException(int A_0)
			: base(A_0)
		{
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00007983 File Offset: 0x00006983
		protected MailBeeInvalidArgumentException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
