using System;
using System.Runtime.Serialization;

namespace MailBee
{
	/// <summary>
	/// The exception that is thrown when an attempt to request certain information from the system failed.
	/// </summary>
	/// <remarks>
	/// For instance, this exception can be thrown on direct send attempt using <see cref="M:MailBee.SmtpMail.Smtp.QuickSend(MailBee.Mime.MailMessage)" /> method when
	/// there are no DNS servers registered in the system.
	/// </remarks>
	// Token: 0x02000029 RID: 41
	[Serializable]
	public class MailBeeSystemSettingsException : MailBeeLocalException
	{
		// Token: 0x0600011F RID: 287 RVA: 0x000079A0 File Offset: 0x000069A0
		internal MailBeeSystemSettingsException(int A_0)
			: base(A_0)
		{
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000079A9 File Offset: 0x000069A9
		protected MailBeeSystemSettingsException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
