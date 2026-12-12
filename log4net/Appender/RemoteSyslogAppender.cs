using System;
using System.Net;
using System.Text;
using log4net.Core;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	/// <summary>
	/// Logs events to a remote syslog daemon.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The BSD syslog protocol is used to remotely log to
	/// a syslog daemon. The syslogd listens for for messages
	/// on UDP port 514.
	/// </para>
	/// <para>
	/// The syslog UDP protocol is not authenticated. Most syslog daemons
	/// do not accept remote log messages because of the security implications.
	/// You may be able to use the LocalSyslogAppender to talk to a local
	/// syslog service.
	/// </para>
	/// <para>
	/// There is an RFC 3164 that claims to document the BSD Syslog Protocol.
	/// This RFC can be seen here: http://www.faqs.org/rfcs/rfc3164.html.
	/// This appender generates what the RFC calls an "Original Device Message",
	/// i.e. does not include the TIMESTAMP or HOSTNAME fields. By observation
	/// this format of message will be accepted by all current syslog daemon
	/// implementations. The daemon will attach the current time and the source
	/// hostname or IP address to any messages received.
	/// </para>
	/// <para>
	/// Syslog messages must have a facility and and a severity. The severity
	/// is derived from the Level of the logging event.
	/// The facility must be chosen from the set of defined syslog 
	/// <see cref="T:log4net.Appender.RemoteSyslogAppender.SyslogFacility" /> values. The facilities list is predefined
	/// and cannot be extended.
	/// </para>
	/// <para>
	/// An identifier is specified with each log message. This can be specified
	/// by setting the <see cref="P:log4net.Appender.RemoteSyslogAppender.Identity" /> property. The identity (also know 
	/// as the tag) must not contain white space. The default value for the
	/// identity is the application name (from <see cref="P:log4net.Core.LoggingEvent.Domain" />).
	/// </para>
	/// </remarks>
	/// <author>Rob Lyon</author>
	/// <author>Nicko Cadell</author>
	// Token: 0x02000035 RID: 53
	public class RemoteSyslogAppender : UdpAppender
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Appender.RemoteSyslogAppender" /> class.
		/// </summary>
		/// <remarks>
		/// This instance of the <see cref="T:log4net.Appender.RemoteSyslogAppender" /> class is set up to write 
		/// to a remote syslog daemon.
		/// </remarks>
		// Token: 0x060001E8 RID: 488 RVA: 0x000066E4 File Offset: 0x000048E4
		public RemoteSyslogAppender()
		{
			base.RemotePort = 514;
			base.RemoteAddress = IPAddress.Parse("127.0.0.1");
			base.Encoding = Encoding.ASCII;
		}

		/// <summary>
		/// Message identity
		/// </summary>
		/// <remarks>
		/// <para>
		/// An identifier is specified with each log message. This can be specified
		/// by setting the <see cref="P:log4net.Appender.RemoteSyslogAppender.Identity" /> property. The identity (also know 
		/// as the tag) must not contain white space. The default value for the
		/// identity is the application name (from <see cref="P:log4net.Core.LoggingEvent.Domain" />).
		/// </para>
		/// </remarks>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00006724 File Offset: 0x00004924
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000672C File Offset: 0x0000492C
		public PatternLayout Identity
		{
			get
			{
				return this.m_identity;
			}
			set
			{
				this.m_identity = value;
			}
		}

		/// <summary>
		/// Syslog facility
		/// </summary>
		/// <remarks>
		/// Set to one of the <see cref="T:log4net.Appender.RemoteSyslogAppender.SyslogFacility" /> values. The list of
		/// facilities is predefined and cannot be extended. The default value
		/// is <see cref="F:log4net.Appender.RemoteSyslogAppender.SyslogFacility.User" />.
		/// </remarks>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00006735 File Offset: 0x00004935
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000673D File Offset: 0x0000493D
		public RemoteSyslogAppender.SyslogFacility Facility
		{
			get
			{
				return this.m_facility;
			}
			set
			{
				this.m_facility = value;
			}
		}

		/// <summary>
		/// Add a mapping of level to severity
		/// </summary>
		/// <param name="mapping">The mapping to add</param>
		/// <remarks>
		/// <para>
		/// Add a <see cref="T:log4net.Appender.RemoteSyslogAppender.LevelSeverity" /> mapping to this appender.
		/// </para>
		/// </remarks>
		// Token: 0x060001ED RID: 493 RVA: 0x00006746 File Offset: 0x00004946
		public void AddMapping(RemoteSyslogAppender.LevelSeverity mapping)
		{
			this.m_levelMapping.Add(mapping);
		}

		/// <summary>
		/// This method is called by the <see cref="M:AppenderSkeleton.DoAppend(LoggingEvent)" /> method.
		/// </summary>
		/// <param name="loggingEvent">The event to log.</param>
		/// <remarks>
		/// <para>
		/// Writes the event to a remote syslog daemon.
		/// </para>
		/// <para>
		/// The format of the output will depend on the appender's layout.
		/// </para>
		/// </remarks>
		// Token: 0x060001EE RID: 494 RVA: 0x00006754 File Offset: 0x00004954
		protected override void Append(LoggingEvent loggingEvent)
		{
			try
			{
				int num = RemoteSyslogAppender.GeneratePriority(this.m_facility, this.GetSeverity(loggingEvent.Level));
				string text;
				if (this.m_identity != null)
				{
					text = this.m_identity.Format(loggingEvent);
				}
				else
				{
					text = loggingEvent.Domain;
				}
				string text2 = base.RenderLoggingEvent(loggingEvent);
				int i = 0;
				StringBuilder stringBuilder = new StringBuilder();
				while (i < text2.Length)
				{
					stringBuilder.Length = 0;
					stringBuilder.Append('<');
					stringBuilder.Append(num);
					stringBuilder.Append('>');
					stringBuilder.Append(text);
					stringBuilder.Append(": ");
					while (i < text2.Length)
					{
						char c = text2[i];
						if (c >= ' ' && c <= '~')
						{
							stringBuilder.Append(c);
						}
						else if (c == '\r' || c == '\n')
						{
							if (text2.Length > i + 1 && (text2[i + 1] == '\r' || text2[i + 1] == '\n'))
							{
								i++;
							}
							i++;
							break;
						}
						i++;
					}
					byte[] bytes = base.Encoding.GetBytes(stringBuilder.ToString());
					base.Client.Send(bytes, bytes.Length, base.RemoteEndPoint);
				}
			}
			catch (Exception ex)
			{
				this.ErrorHandler.Error(string.Concat(new object[]
				{
					"Unable to send logging event to remote syslog ",
					base.RemoteAddress.ToString(),
					" on port ",
					base.RemotePort,
					"."
				}), ex, ErrorCode.WriteFailure);
			}
		}

		/// <summary>
		/// Initialize the options for this appender
		/// </summary>
		/// <remarks>
		/// <para>
		/// Initialize the level to syslog severity mappings set on this appender.
		/// </para>
		/// </remarks>
		// Token: 0x060001EF RID: 495 RVA: 0x00006910 File Offset: 0x00004B10
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			this.m_levelMapping.ActivateOptions();
		}

		/// <summary>
		/// Translates a log4net level to a syslog severity.
		/// </summary>
		/// <param name="level">A log4net level.</param>
		/// <returns>A syslog severity.</returns>
		/// <remarks>
		/// <para>
		/// Translates a log4net level to a syslog severity.
		/// </para>
		/// </remarks>
		// Token: 0x060001F0 RID: 496 RVA: 0x00006924 File Offset: 0x00004B24
		protected virtual RemoteSyslogAppender.SyslogSeverity GetSeverity(Level level)
		{
			RemoteSyslogAppender.LevelSeverity levelSeverity = this.m_levelMapping.Lookup(level) as RemoteSyslogAppender.LevelSeverity;
			if (levelSeverity != null)
			{
				return levelSeverity.Severity;
			}
			if (level >= Level.Alert)
			{
				return RemoteSyslogAppender.SyslogSeverity.Alert;
			}
			if (level >= Level.Critical)
			{
				return RemoteSyslogAppender.SyslogSeverity.Critical;
			}
			if (level >= Level.Error)
			{
				return RemoteSyslogAppender.SyslogSeverity.Error;
			}
			if (level >= Level.Warn)
			{
				return RemoteSyslogAppender.SyslogSeverity.Warning;
			}
			if (level >= Level.Notice)
			{
				return RemoteSyslogAppender.SyslogSeverity.Notice;
			}
			if (level >= Level.Info)
			{
				return RemoteSyslogAppender.SyslogSeverity.Informational;
			}
			return RemoteSyslogAppender.SyslogSeverity.Debug;
		}

		/// <summary>
		/// Generate a syslog priority.
		/// </summary>
		/// <param name="facility">The syslog facility.</param>
		/// <param name="severity">The syslog severity.</param>
		/// <returns>A syslog priority.</returns>
		/// <remarks>
		/// <para>
		/// Generate a syslog priority.
		/// </para>
		/// </remarks>
		// Token: 0x060001F1 RID: 497 RVA: 0x000069A8 File Offset: 0x00004BA8
		public static int GeneratePriority(RemoteSyslogAppender.SyslogFacility facility, RemoteSyslogAppender.SyslogSeverity severity)
		{
			if (facility < RemoteSyslogAppender.SyslogFacility.Kernel || facility > RemoteSyslogAppender.SyslogFacility.Local7)
			{
				throw new ArgumentException("SyslogFacility out of range", "facility");
			}
			if (severity < RemoteSyslogAppender.SyslogSeverity.Emergency || severity > RemoteSyslogAppender.SyslogSeverity.Debug)
			{
				throw new ArgumentException("SyslogSeverity out of range", "severity");
			}
			return (int)(facility * RemoteSyslogAppender.SyslogFacility.Uucp + (int)severity);
		}

		/// <summary>
		/// Syslog port 514
		/// </summary>
		// Token: 0x040000D3 RID: 211
		private const int DefaultSyslogPort = 514;

		/// <summary>
		/// Initial buffer size
		/// </summary>
		// Token: 0x040000D4 RID: 212
		private const int c_renderBufferSize = 256;

		/// <summary>
		/// Maximum buffer size before it is recycled
		/// </summary>
		// Token: 0x040000D5 RID: 213
		private const int c_renderBufferMaxCapacity = 1024;

		/// <summary>
		/// The facility. The default facility is <see cref="F:log4net.Appender.RemoteSyslogAppender.SyslogFacility.User" />.
		/// </summary>
		// Token: 0x040000D6 RID: 214
		private RemoteSyslogAppender.SyslogFacility m_facility = RemoteSyslogAppender.SyslogFacility.User;

		/// <summary>
		/// The message identity
		/// </summary>
		// Token: 0x040000D7 RID: 215
		private PatternLayout m_identity;

		/// <summary>
		/// Mapping from level object to syslog severity
		/// </summary>
		// Token: 0x040000D8 RID: 216
		private LevelMapping m_levelMapping = new LevelMapping();

		/// <summary>
		/// syslog severities
		/// </summary>
		/// <remarks>
		/// <para>
		/// The syslog severities.
		/// </para>
		/// </remarks>
		// Token: 0x02000036 RID: 54
		public enum SyslogSeverity
		{
			/// <summary>
			/// system is unusable
			/// </summary>
			// Token: 0x040000DA RID: 218
			Emergency,
			/// <summary>
			/// action must be taken immediately
			/// </summary>
			// Token: 0x040000DB RID: 219
			Alert,
			/// <summary>
			/// critical conditions
			/// </summary>
			// Token: 0x040000DC RID: 220
			Critical,
			/// <summary>
			/// error conditions
			/// </summary>
			// Token: 0x040000DD RID: 221
			Error,
			/// <summary>
			/// warning conditions
			/// </summary>
			// Token: 0x040000DE RID: 222
			Warning,
			/// <summary>
			/// normal but significant condition
			/// </summary>
			// Token: 0x040000DF RID: 223
			Notice,
			/// <summary>
			/// informational
			/// </summary>
			// Token: 0x040000E0 RID: 224
			Informational,
			/// <summary>
			/// debug-level messages
			/// </summary>
			// Token: 0x040000E1 RID: 225
			Debug
		}

		/// <summary>
		/// syslog facilities
		/// </summary>
		/// <remarks>
		/// <para>
		/// The syslog facilities
		/// </para>
		/// </remarks>
		// Token: 0x02000037 RID: 55
		public enum SyslogFacility
		{
			/// <summary>
			/// kernel messages
			/// </summary>
			// Token: 0x040000E3 RID: 227
			Kernel,
			/// <summary>
			/// random user-level messages
			/// </summary>
			// Token: 0x040000E4 RID: 228
			User,
			/// <summary>
			/// mail system
			/// </summary>
			// Token: 0x040000E5 RID: 229
			Mail,
			/// <summary>
			/// system daemons
			/// </summary>
			// Token: 0x040000E6 RID: 230
			Daemons,
			/// <summary>
			/// security/authorization messages
			/// </summary>
			// Token: 0x040000E7 RID: 231
			Authorization,
			/// <summary>
			/// messages generated internally by syslogd
			/// </summary>
			// Token: 0x040000E8 RID: 232
			Syslog,
			/// <summary>
			/// line printer subsystem
			/// </summary>
			// Token: 0x040000E9 RID: 233
			Printer,
			/// <summary>
			/// network news subsystem
			/// </summary>
			// Token: 0x040000EA RID: 234
			News,
			/// <summary>
			/// UUCP subsystem
			/// </summary>
			// Token: 0x040000EB RID: 235
			Uucp,
			/// <summary>
			/// clock (cron/at) daemon
			/// </summary>
			// Token: 0x040000EC RID: 236
			Clock,
			/// <summary>
			/// security/authorization  messages (private)
			/// </summary>
			// Token: 0x040000ED RID: 237
			Authorization2,
			/// <summary>
			/// ftp daemon
			/// </summary>
			// Token: 0x040000EE RID: 238
			Ftp,
			/// <summary>
			/// NTP subsystem
			/// </summary>
			// Token: 0x040000EF RID: 239
			Ntp,
			/// <summary>
			/// log audit
			/// </summary>
			// Token: 0x040000F0 RID: 240
			Audit,
			/// <summary>
			/// log alert
			/// </summary>
			// Token: 0x040000F1 RID: 241
			Alert,
			/// <summary>
			/// clock daemon
			/// </summary>
			// Token: 0x040000F2 RID: 242
			Clock2,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000F3 RID: 243
			Local0,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000F4 RID: 244
			Local1,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000F5 RID: 245
			Local2,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000F6 RID: 246
			Local3,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000F7 RID: 247
			Local4,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000F8 RID: 248
			Local5,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000F9 RID: 249
			Local6,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000FA RID: 250
			Local7
		}

		/// <summary>
		/// A class to act as a mapping between the level that a logging call is made at and
		/// the syslog severity that is should be logged at.
		/// </summary>
		/// <remarks>
		/// <para>
		/// A class to act as a mapping between the level that a logging call is made at and
		/// the syslog severity that is should be logged at.
		/// </para>
		/// </remarks>
		// Token: 0x02000038 RID: 56
		public class LevelSeverity : LevelMappingEntry
		{
			/// <summary>
			/// The mapped syslog severity for the specified level
			/// </summary>
			/// <remarks>
			/// <para>
			/// Required property.
			/// The mapped syslog severity for the specified level
			/// </para>
			/// </remarks>
			// Token: 0x17000079 RID: 121
			// (get) Token: 0x060001F2 RID: 498 RVA: 0x000069E0 File Offset: 0x00004BE0
			// (set) Token: 0x060001F3 RID: 499 RVA: 0x000069E8 File Offset: 0x00004BE8
			public RemoteSyslogAppender.SyslogSeverity Severity
			{
				get
				{
					return this.m_severity;
				}
				set
				{
					this.m_severity = value;
				}
			}

			// Token: 0x040000FB RID: 251
			private RemoteSyslogAppender.SyslogSeverity m_severity;
		}
	}
}
