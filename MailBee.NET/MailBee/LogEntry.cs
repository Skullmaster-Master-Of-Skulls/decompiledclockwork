using System;

namespace MailBee
{
	/// <summary>
	/// Represents an entry to be added into the log file or memory log buffer. 
	/// </summary>
	/// <remarks>
	/// The instance of this class is passed as <see cref="P:MailBee.LogNewEntryEventArgs.NewEntry" />
	/// property value of <b>LogNewEntry</b> event which can be raised by <see cref="T:MailBee.SmtpMail.Smtp" />,
	/// <see cref="T:MailBee.Pop3Mail.Pop3" />, and <see cref="T:MailBee.ImapMail.Imap" /> components.
	/// <note>The developer can set <see cref="P:MailBee.LogEntry.AddThisEntry" /> property value to <b>false</b>
	/// to cancel adding a particular entry into the log.</note></remarks>
	// Token: 0x02000071 RID: 113
	public class LogEntry
	{
		// Token: 0x060003B6 RID: 950 RVA: 0x00009138 File Offset: 0x00008138
		internal LogEntry(DateTime A_0, LogMessageType A_1, string A_2, string A_3, string A_4, string A_5)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = A_3;
			this.e = A_4;
			this.f = A_5;
			this.g = true;
		}

		/// <summary>
		/// Gets the date and time when this log entry was created.
		/// </summary>
		/// <value>A <see cref="T:System.DateTime" /> value specifying the date and time of the
		/// moment when the log entry was created.</value>
		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x00009174 File Offset: 0x00008174
		public DateTime Time
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the type of the log entry.
		/// </summary>
		/// <value>A <see cref="T:MailBee.LogMessageType" /> value specifying the type of the log entry
		/// (such as user-defined log message, informational message, etc).</value>
		/// <remarks>Since user-defined log entries (<see cref="F:MailBee.LogMessageType.User" />), which
		/// are produced when the developer explicitly adds an entry to the log using <see cref="M:MailBee.Logger.WriteLine(System.String)" />
		/// method, do not cause <b>LogNewEntry</b> events to occur, the <see cref="T:MailBee.LogMessageType" />
		/// property never returns <see cref="F:MailBee.LogMessageType.User" />.</remarks>
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0000917C File Offset: 0x0000817C
		public LogMessageType MessageType
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the string containing fully-qualified name of the current context.
		/// </summary>
		/// <value>The string containing dot-separated names of all MailBee contexts
		/// which participate in the current operation.
		/// </value>
		/// <remarks>
		/// <para>This property is useful when using the <see cref="T:MailBee.SmtpMail.Smtp" /> component.
		/// Unlike <see cref="T:MailBee.Pop3Mail.Pop3" /> and <see cref="T:MailBee.ImapMail.Imap" /> components, <see cref="T:MailBee.SmtpMail.Smtp" /> component can operate
		/// in multiple contexts</para>
		/// <para>When <see cref="T:MailBee.Pop3Mail.Pop3" /> component is used, the context is always POP3.</para>
		/// <para>However, when <see cref="T:MailBee.SmtpMail.Smtp" /> component is used, the context may be somewhat
		/// like SEND-00.SMTP-04, which indicates the component is sending a mail message using multiple
		/// threads, and the current log entry corresponds to thread #4 (starting from zero).
		/// Another example is SEND-00.SMTP-00.POP3 which means the component currently operates in send mail
		/// mode, the connection to SMTP server on thread #0 is in progress, and POP-before-SMTP authentication
		/// is currently performed as a part of this connection procedure.</para>
		/// <para><see cref="P:MailBee.LogEntry.ContextInfo" /> value is especially useful when <see cref="T:MailBee.SmtpMail.Smtp" />
		/// component operates in multi-thread mode (<see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> is not 1).
		/// In this case, many log entries are simultaneously added into the log by multiple threads. In this case,
		/// <see cref="P:MailBee.LogEntry.ContextInfo" /> allows the person who's viewing the log to group the log entries
		/// by their <see cref="P:MailBee.LogEntry.ContextInfo" /> values.
		/// </para>
		/// </remarks>
		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00009184 File Offset: 0x00008184
		public string ContextInfo
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets or sets the string containing the message text or data.
		/// </summary>
		/// <value>The string containing the texual or binary data representing the information
		/// this log entry is about.</value>
		/// <remarks>
		/// <para>This property value contains either data received from or sent to the network
		/// (when <see cref="P:MailBee.LogEntry.MessageType" /> is <see cref="F:MailBee.LogMessageType.Send" /> or <see cref="F:MailBee.LogMessageType.Recv" />)
		/// or informational/error/warning messages from MailBee.</para>
		/// <para>In the following example, the message text is marked bold:</para>
		/// <para>[18:28:34.22] [SEND] [SEND-00.SMTP-00........] <b>MAIL FROM:&lt;user@domain.com&gt;\r\n</b></para>
		/// </remarks>
		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0000918C File Offset: 0x0000818C
		// (set) Token: 0x060003BB RID: 955 RVA: 0x00009194 File Offset: 0x00008194
		public string MessageText
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		/// <summary>
		/// Gets or sets the string containing any additional information about the message text or data.
		/// </summary>
		/// <value>The string containing any additional information about the message text or data, or an empty
		/// string if no additional information is available.</value>
		/// <remarks>
		/// <para>The comment is usually added if <see cref="P:MailBee.LogEntry.MessageText" /> contains incomplete
		/// information. For instance, if large block of data has been received from the network so
		/// only the part of this data has been placed into <see cref="P:MailBee.LogEntry.MessageText" />, <see cref="P:MailBee.LogEntry.MessageComment" />
		/// will return the string specifying the entire length of the received data.</para>
		/// <para>In the log file or memory log, the comment (if any) is enclosed in [].</para>
		/// <para>In the following example, the message comment is marked bold:</para>
		/// <para>[21:13:32.92] [RECV] +OK 117 messages\r\n [<b>Total 1074 bytes received.</b>]</para>
		/// </remarks>
		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0000919D File Offset: 0x0000819D
		// (set) Token: 0x060003BD RID: 957 RVA: 0x000091A5 File Offset: 0x000081A5
		public string MessageComment
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		/// <summary>
		/// Gets or sets whether this log entry must be added into the log.
		/// </summary>
		/// <value>A boolean value specifying whether this log entry must be added into the log. The default value
		/// is <b>true</b>.</value>
		/// <remarks>The developer may set it to <b>false</b> to force MailBee ignore this log entry
		/// and do not put it into the log.</remarks>
		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060003BE RID: 958 RVA: 0x000091AE File Offset: 0x000081AE
		// (set) Token: 0x060003BF RID: 959 RVA: 0x000091B6 File Offset: 0x000081B6
		public bool AddThisEntry
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		/// <summary>
		/// Returns formatted log string.
		/// </summary>
		/// <returns>A formatted log string, like "[18:28:34.22] [SEND] [SEND-00.SMTP-00........] MAIL FROM:&lt;user@domain.com&gt;\r\n".</returns>
		// Token: 0x060003C0 RID: 960 RVA: 0x000091BF File Offset: 0x000081BF
		public override string ToString()
		{
			return this.d + this.e.Replace("\r\n", "\\r\\n") + this.f;
		}

		// Token: 0x0400017C RID: 380
		private DateTime a;

		// Token: 0x0400017D RID: 381
		private LogMessageType b;

		// Token: 0x0400017E RID: 382
		private string c;

		// Token: 0x0400017F RID: 383
		private string d;

		// Token: 0x04000180 RID: 384
		private string e;

		// Token: 0x04000181 RID: 385
		private string f;

		// Token: 0x04000182 RID: 386
		private bool g;
	}
}
