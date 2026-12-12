using System;
using a;

namespace MailBee
{
	/// <summary>
	/// Contains the event data for <b>LogNewEntry</b> events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.LogNewEntry">Smtp.LogNewEntry</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.LogNewEntry">Pop3.LogNewEntry</see> or
	/// <see cref="E:MailBee.ImapMail.Imap.LogNewEntry">Imap.LogNewEntry</see>).
	/// </summary>
	/// <remarks>The developer can cancel adding the log entry to the log file by setting
	/// <see cref="P:MailBee.LogEntry.AddThisEntry" /> to <b>false</b>.</remarks>
	// Token: 0x02000035 RID: 53
	public class LogNewEntryEventArgs : CommonEventArgs
	{
		// Token: 0x0600016F RID: 367 RVA: 0x00007DBE File Offset: 0x00006DBE
		internal LogNewEntryEventArgs(LogEntry A_0, bc A_1)
			: base(A_1)
		{
			this.a = A_0;
		}

		/// <summary>
		/// Gets a reference to the log entry MailBee is going to put into the log file
		/// (or into the memory buffer if <see cref="P:MailBee.Logger.MemoryLog" /> is <b>true</b>).
		/// </summary>
		/// <value>Returns a reference to the log entry.</value>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00007DCE File Offset: 0x00006DCE
		public LogEntry NewEntry
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000151 RID: 337
		private LogEntry a;
	}
}
