using System;
using System.Runtime.Serialization;

namespace MailBee
{
	/// <summary>
	/// The exception that is thrown after <b>Abort</b> method of MailBee component has been called.
	/// </summary>
	/// <remarks>For instance, if the <see cref="T:MailBee.Pop3Mail.Pop3" /> component is downloading
	/// mail (<see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessage(System.Int32)" /> method is in progress),
	/// and <see cref="M:MailBee.Pop3Mail.Pop3.Abort" /> is called, <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessage(System.Int32)" /> method
	/// will throw this exception.</remarks>
	// Token: 0x02000022 RID: 34
	[Serializable]
	public class MailBeeUserAbortException : MailBeeLocalException, IMailBeeFatalException
	{
		// Token: 0x0600010E RID: 270 RVA: 0x000077ED File Offset: 0x000067ED
		internal MailBeeUserAbortException(int A_0)
			: base(A_0)
		{
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000077F6 File Offset: 0x000067F6
		protected MailBeeUserAbortException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
