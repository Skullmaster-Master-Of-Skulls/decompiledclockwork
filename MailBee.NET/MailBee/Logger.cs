using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using a;
using a.g;

namespace MailBee
{
	/// <summary>
	/// Provides logging facilities for MailBee components such as <see cref="T:MailBee.SmtpMail.Smtp" />,
	/// <see cref="T:MailBee.Pop3Mail.Pop3" />, and <see cref="T:MailBee.ImapMail.Imap" />.
	/// </summary>
	/// <remarks>
	/// <para>The logging is the first tool to use for troubleshooting. If you
	/// encounter any problems with <see cref="T:MailBee.SmtpMail.Smtp" />, <see cref="T:MailBee.Pop3Mail.Pop3" /> or
	/// <see cref="T:MailBee.ImapMail.Imap" /> component, please enable the logging first, and try again.</para>
	/// <para>The log provides a lot of useful and detailed information on how MailBee communicates
	/// with mail or DNS servers. The logs keeps track of all occurred network connection and protocol errors as well.</para>
	/// <para><see cref="T:MailBee.Logger" /> class also supports logging into memory buffer instead of a file
	/// (useful for those ASP.NET applications which have no permissions to write to disk).</para>
	/// <para>To prevent unlimited growth of the log file/memory buffer, the maximum size of
	/// the log can be restricted to certain value (see <see cref="P:MailBee.Logger.MaxSize" /> property).</para>
	/// <para>The developer has control of adding log messages. Each time the log entry is to
	/// be added into the log, MailBee components raise <b>LogNewEntry</b> event
	/// (see <see cref="E:MailBee.SmtpMail.Smtp.LogNewEntry">Smtp.LogNewEntry</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.LogNewEntry">Pop3.LogNewEntry</see>, and
	/// <see cref="E:MailBee.ImapMail.Imap.LogNewEntry">Imap.LogNewEntry</see>). Also, the developer
	/// can explicitly put new entries into the log using <see cref="M:MailBee.Logger.WriteLine(System.String)" /> method.</para>
	/// </remarks>
	/// <example>This sample enables logging POP3 session into C:\Temp\pop3_log.txt file. The maximum size of
	/// the log file is restricted to 4 Kbytes. If the log file is going to exceed this size, it's renamed
	/// into C:\Temp\pop3_log-bak.txt, and new C:\Temp\pop3_log.txt log is started.
	/// <note>If C:\Temp\pop3_log.txt gets full again, it's again renamed to C:\Temp\pop3_log-bak.txt
	/// (old C:\Temp\pop3_log-bak.txt contents will be lost). Thus, the log will always reflect
	/// the latest activity, however, older data may be lost.</note>
	/// <code lang="C#">
	/// // To use the code below, import MailBee namespaces at the top of your code.
	/// using MailBee;
	/// using MailBee.Pop3Mail;
	/// using MailBee.Mime;
	///
	/// // The actual code (put it into a method of your class)
	/// Pop3 pop = new Pop3();
	///
	/// // Set logging parameters.
	/// pop.Log.Enabled = true;
	/// pop.Log.Filename = @"C:\Temp\pop3_log.txt";
	/// pop.Log.MaxSize = 4096;
	/// pop.Log.OldFilename = @"C:\Temp\pop3_log-bak.txt";
	///
	/// // Download all message headers to produce some log messages.
	/// pop.Connect("mail.domain.com");
	/// pop.Login("user@domain.com", "password");
	/// MailMessageCollection msgs = pop.DownloadMessageHeaders();
	/// pop.Disconnect();
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import MailBee namespaces at the top of your code.
	/// Imports MailBee
	/// Imports MailBee.Pop3Mail
	/// Imports MailBee.Mime
	///
	/// ' The actual code (put it into a method of your class).
	/// Dim pop As New Pop3
	///
	/// ' Set logging parameters.
	/// pop.Log.Enabled = True
	/// pop.Log.Filename = "C:\Temp\pop3_log.txt"
	/// pop.Log.MaxSize = 4096
	/// pop.Log.OldFilename = "C:\Temp\pop3_log-bak.txt"
	///
	/// ' Download all message headers to produce some log messages.
	/// pop.Connect("mail.domain.com")
	/// pop.Login("user@domain.com", "password")
	///
	/// Dim msgs As MailMessageCollection
	/// msgs = pop.DownloadMessageHeaders()
	/// pop.Disconnect()
	/// </code>
	/// </example>
	// Token: 0x02000072 RID: 114
	public class Logger
	{
		// Token: 0x060003C1 RID: 961 RVA: 0x000091E8 File Offset: 0x000081E8
		internal Logger(bo A_0)
		{
			this.d = A_0;
			this.e = null;
			this.f = null;
			this.h = Global.DefaultEncoding;
			this.g = new object();
			this.k = false;
			this.l = false;
			this.m = false;
			this.i = "log.txt";
			this.j = null;
			this.n = false;
			this.p = true;
			this.q = false;
			this.o = false;
			this.r = 0;
			this.s = LogFormatOptions.None;
			this.v = false;
		}

		/// <summary>
		/// Gets or sets whether the logging into a file or memory buffer is enabled.
		/// </summary>
		/// <value><b>true</b> if logging into a file or memory buffer is enabled; otherwise, <b>false</b>.
		/// The default value is <b>false</b>.</value>
		/// <remarks>Use logging only when it's needed. Logging is expensive operation,
		/// it might considerably degrade performance in some cases.</remarks>
		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x0000929F File Offset: 0x0000829F
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x000092A7 File Offset: 0x000082A7
		public bool Enabled
		{
			get
			{
				return this.l;
			}
			set
			{
				this.l = value;
			}
		}

		/// <summary>
		/// Gets or sets whether the logging should be automatically disabled instead of throwing exception when logging error occurs.
		/// </summary>
		/// <value><b>true</b> if logging should be silently disabled when any logging error occurs; <b>false</b> if any logging error should cause an exception to be thrown.
		/// The default value is <b>false</b>.</value>
		/// <remarks>Since logging exists primarily for debug purposes, it's possible to tell MailBee to ignore errors which occur in logging itself.
		/// When <see cref="P:MailBee.Logger.DisableOnException" /> is <b>true</b>, the developer can still determine
		/// if logging error occurred by examining <see cref="P:MailBee.Logger.Enabled" /> property value. If it's now
		/// <b>false</b>, the logging error occurred and the logging was disabled.
		/// </remarks>
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x000092B0 File Offset: 0x000082B0
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x000092B8 File Offset: 0x000082B8
		public bool DisableOnException
		{
			get
			{
				return this.m;
			}
			set
			{
				this.m = value;
			}
		}

		/// <summary>
		/// Gets or sets <see cref="T:System.Text.Encoding" /> to be used when writing into
		/// the log file.
		/// </summary>
		/// <value>A reference to the <see cref="T:System.Text.Encoding" /> object specifying
		/// which character encoding to use when writing data into the log file. The default
		/// value is <see cref="P:MailBee.Global.DefaultEncoding" />.
		/// </value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>If log strings contain international characters which are replaced with ? characters
		/// in the log file, consider setting this property to the appropriate encoding
		/// (such as <see cref="P:System.Text.Encoding.UTF8" />).
		/// <note>This property is ignored when memory log is used (because no character-to-byte
		/// conversion needs to be performed for memory log).</note></remarks>
		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x000092C1 File Offset: 0x000082C1
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x000092C9 File Offset: 0x000082C9
		public Encoding FileEncoding
		{
			get
			{
				return this.h;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				this.h = value;
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x000092E0 File Offset: 0x000082E0
		private bool b(bool A_0)
		{
			if (this.l && !this.n && !this.k && this.i != null)
			{
				try
				{
					this.e = new StreamWriter(this.i, A_0, this.h);
					this.e.AutoFlush = true;
					this.k = true;
					return true;
				}
				catch (UnauthorizedAccessException ex)
				{
					if (this.m)
					{
						this.l = false;
						return false;
					}
					throw new MailBeeIOException(32, ex);
				}
				catch (IOException ex2)
				{
					if (this.m)
					{
						this.l = false;
						return false;
					}
					throw new MailBeeIOException(30, ex2);
				}
				return false;
			}
			return false;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00009398 File Offset: 0x00008398
		internal void a()
		{
			if (this.k)
			{
				this.k = false;
				this.e.Close();
				this.e = null;
			}
		}

		/// <summary>
		/// Gets or sets the log file name.
		/// </summary>
		/// <value>The full path and file name of the log file. The default
		/// value is <i>log.txt</i>.
		/// </value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is an empty string or a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060003CA RID: 970 RVA: 0x000093BB File Offset: 0x000083BB
		// (set) Token: 0x060003CB RID: 971 RVA: 0x000093C4 File Offset: 0x000083C4
		public string Filename
		{
			get
			{
				return this.i;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				value = value.Trim();
				if (value == string.Empty)
				{
					throw new MailBeeInvalidArgumentException(22);
				}
				if (this.i != value)
				{
					this.a();
					this.i = value;
				}
			}
		}

		/// <summary>
		/// Gets or sets the name of a backup file the log must be renamed into when its size
		/// exceeds the maximum allowed limit.
		/// </summary>
		/// <value>The full path and file name of a backup file the log must be renamed into when
		/// its size exceeds the limit set by <see cref="P:MailBee.Logger.MaxSize" /> property value, or a null reference
		/// (<b>Nothing</b> in Visual Basic) to indicate no backup must be created. The default
		/// value is a null reference (the backup file won't be created).
		/// </value>
		/// <remarks>This property makes sense only when using logging into a file is enabled and <see cref="P:MailBee.Logger.MaxSize" />
		/// property value is non-zero (i.e. log size quota is on).</remarks>
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060003CC RID: 972 RVA: 0x00009414 File Offset: 0x00008414
		// (set) Token: 0x060003CD RID: 973 RVA: 0x0000941C File Offset: 0x0000841C
		public string OldFilename
		{
			get
			{
				return this.j;
			}
			set
			{
				if (value == null)
				{
					this.j = null;
					return;
				}
				if (value.Trim() == string.Empty)
				{
					this.j = null;
					return;
				}
				this.j = value;
			}
		}

		/// <summary>
		/// Gets or sets whether the logging must be performed into a log file or into a memory buffer.
		/// </summary>
		/// <value><b>true</b> if logging is performed into the memory buffer; <b>false</b>
		/// if logging is performed into the file. The default value is <b>false</b>.</value>
		/// <remarks>To enable logging (either into memory or into a file), the logging itself
		/// must be enabled as well (<see cref="P:MailBee.Logger.Enabled" /> property value must be set to <b>true</b>).</remarks>
		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060003CE RID: 974 RVA: 0x0000944A File Offset: 0x0000844A
		// (set) Token: 0x060003CF RID: 975 RVA: 0x00009452 File Offset: 0x00008452
		public bool MemoryLog
		{
			get
			{
				return this.n;
			}
			set
			{
				if (this.n != value)
				{
					this.a();
					this.n = value;
				}
				if (this.n && this.f == null)
				{
					this.f = new StringBuilder(65536);
				}
			}
		}

		/// <summary>
		/// Gets or sets whether the log file must be kept open during MailBee session.
		/// </summary>
		/// <value><b>true</b> if the component (such as <see cref="T:MailBee.SmtpMail.Smtp" />, <see cref="T:MailBee.Pop3Mail.Pop3" /> or
		/// <see cref="T:MailBee.ImapMail.Imap" />) will keep the file open during the lifetime of
		/// the instance of the component); <b>false</b> if the component re-opens the log file
		/// and then closes it on each writing into the log. The default value is <b>false</b>.</value>
		/// <remarks>Keeping the log file open increases performance, although it's less reliable
		/// (operating system may cache log data so they might not be placed into the log if some
		/// kind of critical hardware or operating system error occurs). Also, the log contents
		/// won't be available for other applications while the log is still open.
		/// <note>The developer can close the opened log (to make sure all the data
		/// is actually saved) just by setting <see cref="P:MailBee.Logger.KeepLogFileOpen" /> to <b>false</b>.
		/// Then, <see cref="P:MailBee.Logger.KeepLogFileOpen" /> can be set back to <b>true</b> if desired.</note></remarks>
		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x0000948A File Offset: 0x0000848A
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x00009492 File Offset: 0x00008492
		public bool KeepLogFileOpen
		{
			get
			{
				return this.o;
			}
			set
			{
				if (!value)
				{
					this.a();
				}
				this.o = value;
			}
		}

		/// <summary>
		/// Gets or sets whether the actual password data may appear in the log or not.
		/// </summary>
		/// <value><b>true</b> if passwords must be replaced with "********"-like patterns;
		/// <b>false</b> if password data must be preserved. The default value is <b>true</b>.</value>
		/// <remarks>
		/// <para>Only unencrypted passwords get hidden. These include passwords used with regular
		/// POP3 or POP-before-SMTP authentications, SASL LOGIN, and SASL PLAIN authentication methods.
		/// Secure authentication methods (such as APOP or SASL NTLM) do not transmit passwords
		/// over the network, so the password data never appear in the log anyway.</para>
		/// <para>The pattern to replace passwords is taken from <see cref="P:MailBee.Global.PrivateDataCover" /> value.</para>
		/// <note type="caution">Setting this property to <b>false</b> may expose security problems.
		/// Anybody who has access to the log file might be able to see the actual password data which
		/// was trasmitted by the component to the mail server.</note>
		/// </remarks>
		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x000094A4 File Offset: 0x000084A4
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x000094AC File Offset: 0x000084AC
		public bool HidePasswords
		{
			get
			{
				return this.p;
			}
			set
			{
				this.p = value;
			}
		}

		/// <summary>
		/// Gets or sets whether DNS MX lookup query binary data must be added into the log.
		/// </summary>
		/// <value><b>true</b> if log entries containing DNS MX lookup query data are added
		/// into the log; otherwise, <b>false</b>. The default value is <b>false</b>.</value>
		/// <remarks>The developer may set this property to <b>true</b> for debug purposes
		/// (for instance, to keep track of DNS queries sent by <see cref="T:MailBee.SmtpMail.Smtp" />
		/// component in direct send mode.</remarks>
		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x000094B5 File Offset: 0x000084B5
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x000094BD File Offset: 0x000084BD
		public bool LogDnsQueryBody
		{
			get
			{
				return this.q;
			}
			set
			{
				this.q = value;
			}
		}

		/// <summary>
		/// Gets or sets the maximum allowed length (in characters) of the file or memory log.
		/// </summary>
		/// <value>If <paramref name="value" /> is a positive integer, it specifies the maximum
		/// length (in characters) of the log; if 0 or negative, the log size is unlimited. The default value is 0.</value>
		/// <remarks>
		/// <para>This property can be set to prevent unlimited growth of the log file. When
		/// <see cref="P:MailBee.Logger.MaxSize" /> is set to certain positive integer value, the log size will never
		/// exceed this value (unless it's not too small so that even one log entry would not fit).</para>
		/// <para>If the memory log is used and the log size is going to exceed <see cref="P:MailBee.Logger.MaxSize" /> value,
		/// the oldest half of the log is removed (the removal occurs on the entry boundaries so that individual
		/// entries are not splitted).</para>
		/// <para>If the file log is used and the log size is going to exceed <see cref="P:MailBee.Logger.MaxSize" /> value,
		/// the log file is renamed into <see cref="P:MailBee.Logger.OldFilename" /> name and then cleared (or just cleared if
		/// <see cref="P:MailBee.Logger.OldFilename" /> property is not set).</para>
		/// <para>The developer may also call <see cref="M:MailBee.Logger.Clear" /> method to clear the log.</para>
		/// <note>The log size limitation is a character count, not byte count. When using
		/// logging into a file, some characters can be converted into multi-byte sequences
		/// (especially, if UTF8 encoding is used), so that the log file size in bytes may
		/// get larger than <see cref="P:MailBee.Logger.MaxSize" /> value.</note>
		/// </remarks>
		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x000094C6 File Offset: 0x000084C6
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x000094CE File Offset: 0x000084CE
		public int MaxSize
		{
			get
			{
				return this.r;
			}
			set
			{
				this.r = value;
			}
		}

		/// <summary>
		/// Gets or sets flags which specify formatting of log entries placed into the log.
		/// </summary>
		/// <value>A <see cref="T:MailBee.LogFormatOptions" /> value containing bitwise combination
		/// of flags specifying formatting of log entries placed into the log. The default value
		/// is <see cref="F:MailBee.LogFormatOptions.None" />.</value>
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x000094D7 File Offset: 0x000084D7
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x000094DF File Offset: 0x000084DF
		public LogFormatOptions Format
		{
			get
			{
				return this.s;
			}
			set
			{
				this.s = value;
			}
		}

		/// <summary>
		/// Gets or sets the format of full datetime string.
		/// </summary>
		/// <value>The default value is "MM\/dd\/yyyy HH:mm:ss.ff".</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <remarks>Full datetime is used when <see cref="P:MailBee.Logger.Format" /> value includes <see cref="F:MailBee.LogFormatOptions.AddDate" /> flag.</remarks>
		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060003DA RID: 986 RVA: 0x000094E8 File Offset: 0x000084E8
		// (set) Token: 0x060003DB RID: 987 RVA: 0x000094F0 File Offset: 0x000084F0
		public string DateTimeFormatFull
		{
			get
			{
				return this.t;
			}
			set
			{
				if (value == null || value == string.Empty)
				{
					throw new MailBeeInvalidArgumentException(22);
				}
				this.t = value;
			}
		}

		/// <summary>
		/// Gets or sets the format of time-only string.
		/// </summary>
		/// <value>The default value is "HH:mm:ss.ff".</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <remarks>Time-only datetime is used when <see cref="P:MailBee.Logger.Format" /> value does not include <see cref="F:MailBee.LogFormatOptions.AddDate" /> flag.</remarks>
		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00009511 File Offset: 0x00008511
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00009519 File Offset: 0x00008519
		public string DateTimeFormatTimeOnly
		{
			get
			{
				return this.u;
			}
			set
			{
				if (value == null || value == string.Empty)
				{
					throw new MailBeeInvalidArgumentException(22);
				}
				this.u = value;
			}
		}

		/// <summary>
		/// Returns the string containing the memory log contents.
		/// </summary>
		/// <returns>The return value is the string containing the memory log contents if memory logging is enabled;
		/// otherwise, the return value is an empty string.</returns>
		// Token: 0x060003DE RID: 990 RVA: 0x0000953A File Offset: 0x0000853A
		public string GetMemoryLog()
		{
			if (this.f == null)
			{
				return string.Empty;
			}
			return this.f.ToString();
		}

		/// <summary>
		/// Clears the log contents if logging is enabled.
		/// </summary>
		/// <remarks>
		/// If memory logging is used (<see cref="P:MailBee.Logger.MemoryLog" /> is <b>true</b>),
		/// the memory buffer length is set to 0. If file logging is used (<see cref="P:MailBee.Logger.MemoryLog" /> is <b>false</b>),
		/// the log file denoted by <see cref="P:MailBee.Logger.Filename" /> property value is cleared.
		/// <note>In UWP apps, use async version of this method.</note>
		/// </remarks>
		// Token: 0x060003DF RID: 991 RVA: 0x00009558 File Offset: 0x00008558
		public void Clear()
		{
			if (this.l)
			{
				if (this.n)
				{
					this.f.Length = 0;
					return;
				}
				this.a();
				object obj = this.g;
				lock (obj)
				{
					if (this.b(false) && !this.o)
					{
						this.a();
					}
				}
			}
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x000095CC File Offset: 0x000085CC
		private string a(LogMessageType A_0)
		{
			switch (A_0)
			{
			case LogMessageType.Info:
				return Resources.Instance.Log_MessageTypeInfo;
			case LogMessageType.Recv:
				return Resources.Instance.Log_MessageTypeRecv;
			case LogMessageType.Send:
				return Resources.Instance.Log_MessageTypeSend;
			default:
				return Resources.Instance.Log_MessageTypeUser;
			}
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00009618 File Offset: 0x00008618
		private string a(bc A_0)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			for (bc bc = A_0; bc != null; bc = bc.bj())
			{
				string text3 = Convert.ToString(bc.bb(), 16);
				while (text3.Length < 2)
				{
					text3 = "0" + text3;
				}
				text = string.Concat(new string[]
				{
					bc.er(),
					"-",
					text3,
					text2,
					text
				});
				text2 = ".";
			}
			if (23 - text.Length > 0)
			{
				text += new string('.', 23 - text.Length);
			}
			return text;
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x000096B8 File Offset: 0x000086B8
		private string a(string A_0, string A_1, LogMessageType A_2, bc A_3)
		{
			if (!this.q && A_3 is global::a.g.p && (A_2 == LogMessageType.Recv || A_2 == LogMessageType.Send))
			{
				return null;
			}
			if (A_0 == null)
			{
				A_0 = string.Empty;
			}
			if (A_1 == null)
			{
				A_1 = string.Empty;
			}
			else if (A_0 == string.Empty)
			{
				A_1 = "[" + A_1 + "]";
			}
			else
			{
				A_1 = " [" + A_1 + "]";
			}
			string text;
			if ((this.s & LogFormatOptions.AddDate) > LogFormatOptions.None)
			{
				text = this.t;
			}
			else
			{
				text = this.u;
			}
			string text2 = string.Empty;
			if ((this.s & LogFormatOptions.AddContextInfo) == LogFormatOptions.AddContextInfo)
			{
				text2 = string.Concat(new string[]
				{
					"[",
					Thread.CurrentThread.GetHashCode().ToString("X4"),
					"] [",
					this.a(A_3),
					"] "
				});
			}
			DateTime now = DateTime.Now;
			string text3 = string.Concat(new string[]
			{
				"[",
				now.ToString(text),
				"] [",
				this.a(A_2),
				"] ",
				text2
			});
			if (A_3 != null)
			{
				LogEntry logEntry = new LogEntry(now, A_2, text2, text3, A_0, A_1);
				A_3.a(logEntry);
				if (!logEntry.AddThisEntry)
				{
					return null;
				}
				A_0 = logEntry.MessageText;
				A_1 = logEntry.MessageComment;
			}
			return text3 + A_0.Replace("\r\n", "\\r\\n") + A_1;
		}

		/// <summary>
		/// Adds a new log entry containing user-defined message into the log.
		/// </summary>
		/// <param name="messageText">The string to be added in the log as a part of the log entry.</param>
		/// <remarks>
		/// <para>The developer can use this method to add custom messages in the log.
		/// These messages will be formatted to the same rules as any other messages placed into the log.
		/// However, MailBee components (such as <see cref="T:MailBee.SmtpMail.Smtp" />, <see cref="T:MailBee.Pop3Mail.Pop3" />, and <see cref="T:MailBee.ImapMail.Imap" />)
		/// do not raise <b>LogNewEntry</b> event when the log entry is added using this method.
		/// This allows the developer to call this method even inside <b>LogNewEntry</b> event handlers
		/// without getting endless recursion in the code.</para>
		/// <para>Entries added with <see cref="M:MailBee.Logger.WriteLine(System.String)" /> method are marked as <i>[USER]</i> in the log
		/// (as compared to <i>[INFO]</i>, <i>[SEND]</i>, or <i>[RECV]</i> entries produced by MailBee itself).</para>
		/// <note>In UWP apps, use async version of this method.</note>
		/// </remarks>
		/// <example>This sample adds user-defined message into the file log.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		///
		/// // Set logging parameters.
		/// pop.Log.Enabled = true;
		/// pop.Log.Filename = @"C:\Temp\pop3_log.txt";
		/// pop.Log.Clear();
		///
		/// // Print Hello.
		/// pop.Log.WriteLine("Hello");
		///
		/// // After running this code, C:\Temp\pop3_log.txt file should look like below.
		/// [00:05:34.79] [USER] Hello
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		///
		/// ' Set logging parameters.
		/// pop.Log.Enabled = True
		/// pop.Log.Filename = "C:\Temp\pop3_log.txt"
		/// pop.Log.Clear()
		///
		/// ' Print Hello.
		/// pop.Log.WriteLine("Hello")
		///
		/// ' After running this code, C:\Temp\pop3_log.txt file should look like below.
		/// [00:05:34.79] [USER] Hello
		/// </code>
		/// </example>
		// Token: 0x060003E3 RID: 995 RVA: 0x00009830 File Offset: 0x00008830
		public void WriteLine(string messageText)
		{
			this.b(messageText, null, LogMessageType.User, null);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0000983C File Offset: 0x0000883C
		internal void b(string A_0, string A_1, LogMessageType A_2, bc A_3)
		{
			if (this.l)
			{
				string text = this.a(A_0, A_1, A_2, A_3);
				if (text == null)
				{
					return;
				}
				if (!this.v)
				{
					object obj = this.g;
					lock (obj)
					{
						if (!this.v)
						{
							text = this.a(string.Format(Resources.Instance.Log_AssemblyVersion0, "11.2.0 build 590 for .NET 4.5"), null, LogMessageType.Info, A_3) + "\r\n" + text;
							this.v = true;
						}
					}
				}
				if (this.n)
				{
					if (this.r > 0 && this.f.Length + text.Length + 2 > this.r)
					{
						int num = this.f.ToString().IndexOf("\r\n", this.f.Length / 2);
						if (num < 0)
						{
							num = this.f.Length;
						}
						else
						{
							num += 2;
						}
						this.f.Remove(0, num);
					}
					this.f.Append(text + "\r\n");
					return;
				}
				try
				{
					object obj = this.g;
					lock (obj)
					{
						if (this.b(true))
						{
							if (this.r > 0 && this.e.BaseStream.Length + (long)text.Length + 2L > (long)this.r)
							{
								this.a();
								if (this.j != null)
								{
									if (File.Exists(this.j))
									{
										File.Delete(this.j);
									}
									File.Move(this.i, this.j);
								}
								if (!this.b(false))
								{
									return;
								}
							}
							this.e.WriteLine(text);
							if (!this.o)
							{
								this.a();
							}
						}
					}
				}
				catch (IOException ex)
				{
					if (!this.m)
					{
						throw new MailBeeLocalException(30, ex);
					}
					this.l = false;
				}
				catch (UnauthorizedAccessException ex2)
				{
					if (!this.m)
					{
						throw new MailBeeLocalException(32, ex2);
					}
					this.l = false;
				}
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00009A7C File Offset: 0x00008A7C
		internal void a(byte[] A_0, int A_1, int A_2, LogMessageType A_3)
		{
			this.a(A_0, A_1, A_2, A_3, null);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00009A8C File Offset: 0x00008A8C
		internal void a(byte[] A_0, int A_1, int A_2, LogMessageType A_3, bc A_4)
		{
			if ((this.s & LogFormatOptions.BinaryAsText) > LogFormatOptions.None)
			{
				this.b(Global.DefaultEncoding.GetString(A_0, A_1, A_2), null, A_3, A_4);
				return;
			}
			this.b(Convert.ToBase64String(A_0, A_1, A_2), Resources.Instance.Log_Base64Banner, A_3, A_4);
		}

		/// <summary>
		/// Gets or sets the object to be used for synchronized access to the log file.
		/// </summary>
		/// <value>A reference to the object to be used for synchronized access to the log file.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>The developer may need to set this value if the application is multi-threaded
		/// and there are multiple instances of MailBee components which attempt to write to the same log file.
		/// In this case, <see cref="P:MailBee.Logger.SyncRoot" /> should be set to the same object reference for all such instances
		/// of MailBee components.</remarks>
		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x00009AD9 File Offset: 0x00008AD9
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x00009AE1 File Offset: 0x00008AE1
		public object SyncRoot
		{
			get
			{
				return this.g;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				this.g = value;
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00009AF8 File Offset: 0x00008AF8
		private Task<bool> a(bool A_0)
		{
			Logger.d d;
			d.c = this;
			d.d = A_0;
			d.b = AsyncTaskMethodBuilder<bool>.Create();
			d.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = d.b;
			asyncTaskMethodBuilder.Start<Logger.d>(ref d);
			return d.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Logger.Clear" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.</returns>
		// Token: 0x060003EA RID: 1002 RVA: 0x00009B48 File Offset: 0x00008B48
		public Task ClearAsync()
		{
			Logger.b b;
			b.c = this;
			b.b = AsyncTaskMethodBuilder.Create();
			b.a = -1;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = b.b;
			asyncTaskMethodBuilder.Start<Logger.b>(ref b);
			return b.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Logger.WriteLine(System.String)" />.
		/// </summary>
		/// <param name="messageText">The string to be added in the log as a part of the log entry.</param>
		/// <returns>A task that represents the asynchronous operation.</returns>
		// Token: 0x060003EB RID: 1003 RVA: 0x00009B8D File Offset: 0x00008B8D
		public Task WriteLineAsync(string messageText)
		{
			return this.c(messageText, null, LogMessageType.User, null);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00009B9C File Offset: 0x00008B9C
		internal Task c(string A_0, string A_1, LogMessageType A_2, bc A_3)
		{
			Logger.a a;
			a.c = this;
			a.d = A_0;
			a.e = A_1;
			a.f = A_2;
			a.g = A_3;
			a.b = AsyncTaskMethodBuilder.Create();
			a.a = -1;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = a.b;
			asyncTaskMethodBuilder.Start<Logger.a>(ref a);
			return a.b.Task;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00009C02 File Offset: 0x00008C02
		internal Task b(byte[] A_0, int A_1, int A_2, LogMessageType A_3)
		{
			return this.b(A_0, A_1, A_2, A_3, null);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00009C10 File Offset: 0x00008C10
		internal Task b(byte[] A_0, int A_1, int A_2, LogMessageType A_3, bc A_4)
		{
			if ((this.s & LogFormatOptions.BinaryAsText) > LogFormatOptions.None)
			{
				return this.c(Global.DefaultEncoding.GetString(A_0, A_1, A_2), null, A_3, A_4);
			}
			return this.c(Convert.ToBase64String(A_0, A_1, A_2), Resources.Instance.Log_Base64Banner, A_3, A_4);
		}

		// Token: 0x04000183 RID: 387
		private const int a = 65536;

		// Token: 0x04000184 RID: 388
		private const int b = 23;

		// Token: 0x04000185 RID: 389
		private const string c = "log.txt";

		// Token: 0x04000186 RID: 390
		private bo d;

		// Token: 0x04000187 RID: 391
		private StreamWriter e;

		// Token: 0x04000188 RID: 392
		private StringBuilder f;

		// Token: 0x04000189 RID: 393
		private object g;

		// Token: 0x0400018A RID: 394
		private Encoding h;

		// Token: 0x0400018B RID: 395
		private string i;

		// Token: 0x0400018C RID: 396
		private string j;

		// Token: 0x0400018D RID: 397
		private bool k;

		// Token: 0x0400018E RID: 398
		private bool l;

		// Token: 0x0400018F RID: 399
		private bool m;

		// Token: 0x04000190 RID: 400
		private bool n;

		// Token: 0x04000191 RID: 401
		private bool o;

		// Token: 0x04000192 RID: 402
		private bool p;

		// Token: 0x04000193 RID: 403
		private bool q;

		// Token: 0x04000194 RID: 404
		private int r;

		// Token: 0x04000195 RID: 405
		private LogFormatOptions s;

		// Token: 0x04000196 RID: 406
		private string t = "MM\\/dd\\/yyyy HH:mm:ss.ff";

		// Token: 0x04000197 RID: 407
		private string u = "HH:mm:ss.ff";

		// Token: 0x04000198 RID: 408
		private bool v;

		// Token: 0x04000199 RID: 409
		private readonly Logger.c w = new Logger.c();

		// Token: 0x02000073 RID: 115
		private sealed class c
		{
			// Token: 0x060003EF RID: 1007 RVA: 0x00009C5D File Offset: 0x00008C5D
			public c()
			{
				this.b = Task.FromResult<IDisposable>(new Logger.c.a(this));
			}

			// Token: 0x060003F0 RID: 1008 RVA: 0x00009C84 File Offset: 0x00008C84
			public Task<IDisposable> a()
			{
				Task task = this.a.WaitAsync();
				if (!task.IsCompleted)
				{
					return task.ContinueWith<IDisposable>(new Func<Task, object, IDisposable>(Logger.c.<>c.<>9.a), this.b.Result, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
				}
				return this.b;
			}

			// Token: 0x0400019A RID: 410
			private readonly SemaphoreSlim a = new SemaphoreSlim(1, 1);

			// Token: 0x0400019B RID: 411
			private readonly Task<IDisposable> b;

			// Token: 0x02000074 RID: 116
			private sealed class a : IDisposable
			{
				// Token: 0x060003F1 RID: 1009 RVA: 0x00009CEB File Offset: 0x00008CEB
				internal a(Logger.c A_0)
				{
					this.a = A_0;
				}

				// Token: 0x060003F2 RID: 1010 RVA: 0x00009CFA File Offset: 0x00008CFA
				public void Dispose()
				{
					this.a.a.Release();
				}

				// Token: 0x0400019C RID: 412
				private readonly Logger.c a;
			}
		}
	}
}
