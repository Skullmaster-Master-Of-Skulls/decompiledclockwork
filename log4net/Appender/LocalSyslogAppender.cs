using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	/// <summary>
	/// Logs events to a local syslog service.
	/// </summary>
	/// <remarks>
	/// <note>
	/// This appender uses the POSIX libc library functions <c>openlog</c>, <c>syslog</c>, and <c>closelog</c>.
	/// If these functions are not available on the local system then this appender will not work!
	/// </note>
	/// <para>
	/// The functions <c>openlog</c>, <c>syslog</c>, and <c>closelog</c> are specified in SUSv2 and 
	/// POSIX 1003.1-2001 standards. These are used to log messages to the local syslog service.
	/// </para>
	/// <para>
	/// This appender talks to a local syslog service. If you need to log to a remote syslog
	/// daemon and you cannot configure your local syslog service to do this you may be
	/// able to use the <see cref="T:log4net.Appender.RemoteSyslogAppender" /> to log via UDP.
	/// </para>
	/// <para>
	/// Syslog messages must have a facility and and a severity. The severity
	/// is derived from the Level of the logging event.
	/// The facility must be chosen from the set of defined syslog 
	/// <see cref="T:log4net.Appender.LocalSyslogAppender.SyslogFacility" /> values. The facilities list is predefined
	/// and cannot be extended.
	/// </para>
	/// <para>
	/// An identifier is specified with each log message. This can be specified
	/// by setting the <see cref="P:log4net.Appender.LocalSyslogAppender.Identity" /> property. The identity (also know 
	/// as the tag) must not contain white space. The default value for the
	/// identity is the application name (from <see cref="P:log4net.Util.SystemInfo.ApplicationFriendlyName" />).
	/// </para>
	/// </remarks>
	/// <author>Rob Lyon</author>
	/// <author>Nicko Cadell</author>
	// Token: 0x0200002B RID: 43
	public class LocalSyslogAppender : AppenderSkeleton
	{
		/// <summary>
		/// Message identity
		/// </summary>
		/// <remarks>
		/// <para>
		/// An identifier is specified with each log message. This can be specified
		/// by setting the <see cref="P:log4net.Appender.LocalSyslogAppender.Identity" /> property. The identity (also know 
		/// as the tag) must not contain white space. The default value for the
		/// identity is the application name (from <see cref="P:log4net.Util.SystemInfo.ApplicationFriendlyName" />).
		/// </para>
		/// </remarks>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00005CB9 File Offset: 0x00003EB9
		// (set) Token: 0x0600019E RID: 414 RVA: 0x00005CC1 File Offset: 0x00003EC1
		public string Identity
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
		/// Set to one of the <see cref="T:log4net.Appender.LocalSyslogAppender.SyslogFacility" /> values. The list of
		/// facilities is predefined and cannot be extended. The default value
		/// is <see cref="F:log4net.Appender.LocalSyslogAppender.SyslogFacility.User" />.
		/// </remarks>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00005CCA File Offset: 0x00003ECA
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00005CD2 File Offset: 0x00003ED2
		public LocalSyslogAppender.SyslogFacility Facility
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
		/// Adds a <see cref="T:log4net.Appender.LocalSyslogAppender.LevelSeverity" /> to this appender.
		/// </para>
		/// </remarks>
		// Token: 0x060001A1 RID: 417 RVA: 0x00005CDB File Offset: 0x00003EDB
		public void AddMapping(LocalSyslogAppender.LevelSeverity mapping)
		{
			this.m_levelMapping.Add(mapping);
		}

		/// <summary>
		/// Initialize the appender based on the options set.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is part of the <see cref="T:log4net.Core.IOptionHandler" /> delayed object
		/// activation scheme. The <see cref="M:log4net.Appender.LocalSyslogAppender.ActivateOptions" /> method must 
		/// be called on this object after the configuration properties have
		/// been set. Until <see cref="M:log4net.Appender.LocalSyslogAppender.ActivateOptions" /> is called this
		/// object is in an undefined state and must not be used. 
		/// </para>
		/// <para>
		/// If any of the configuration properties are modified then 
		/// <see cref="M:log4net.Appender.LocalSyslogAppender.ActivateOptions" /> must be called again.
		/// </para>
		/// </remarks>
		// Token: 0x060001A2 RID: 418 RVA: 0x00005CEC File Offset: 0x00003EEC
		[SecuritySafeCritical]
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			this.m_levelMapping.ActivateOptions();
			string text = this.m_identity;
			if (text == null)
			{
				text = SystemInfo.ApplicationFriendlyName;
			}
			this.m_handleToIdentity = Marshal.StringToHGlobalAnsi(text);
			LocalSyslogAppender.openlog(this.m_handleToIdentity, 1, this.m_facility);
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
		// Token: 0x060001A3 RID: 419 RVA: 0x00005D38 File Offset: 0x00003F38
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		protected override void Append(LoggingEvent loggingEvent)
		{
			int num = LocalSyslogAppender.GeneratePriority(this.m_facility, this.GetSeverity(loggingEvent.Level));
			string text = base.RenderLoggingEvent(loggingEvent);
			LocalSyslogAppender.syslog(num, "%s", text);
		}

		/// <summary>
		/// Close the syslog when the appender is closed
		/// </summary>
		/// <remarks>
		/// <para>
		/// Close the syslog when the appender is closed
		/// </para>
		/// </remarks>
		// Token: 0x060001A4 RID: 420 RVA: 0x00005D74 File Offset: 0x00003F74
		[SecuritySafeCritical]
		protected override void OnClose()
		{
			base.OnClose();
			try
			{
				LocalSyslogAppender.closelog();
			}
			catch (DllNotFoundException)
			{
			}
			if (this.m_handleToIdentity != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.m_handleToIdentity);
			}
		}

		/// <summary>
		/// This appender requires a <see cref="P:log4net.Appender.AppenderSkeleton.Layout" /> to be set.
		/// </summary>
		/// <value><c>true</c></value>
		/// <remarks>
		/// <para>
		/// This appender requires a <see cref="P:log4net.Appender.AppenderSkeleton.Layout" /> to be set.
		/// </para>
		/// </remarks>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00005DC0 File Offset: 0x00003FC0
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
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
		// Token: 0x060001A6 RID: 422 RVA: 0x00005DC4 File Offset: 0x00003FC4
		protected virtual LocalSyslogAppender.SyslogSeverity GetSeverity(Level level)
		{
			LocalSyslogAppender.LevelSeverity levelSeverity = this.m_levelMapping.Lookup(level) as LocalSyslogAppender.LevelSeverity;
			if (levelSeverity != null)
			{
				return levelSeverity.Severity;
			}
			if (level >= Level.Alert)
			{
				return LocalSyslogAppender.SyslogSeverity.Alert;
			}
			if (level >= Level.Critical)
			{
				return LocalSyslogAppender.SyslogSeverity.Critical;
			}
			if (level >= Level.Error)
			{
				return LocalSyslogAppender.SyslogSeverity.Error;
			}
			if (level >= Level.Warn)
			{
				return LocalSyslogAppender.SyslogSeverity.Warning;
			}
			if (level >= Level.Notice)
			{
				return LocalSyslogAppender.SyslogSeverity.Notice;
			}
			if (level >= Level.Info)
			{
				return LocalSyslogAppender.SyslogSeverity.Informational;
			}
			return LocalSyslogAppender.SyslogSeverity.Debug;
		}

		/// <summary>
		/// Generate a syslog priority.
		/// </summary>
		/// <param name="facility">The syslog facility.</param>
		/// <param name="severity">The syslog severity.</param>
		/// <returns>A syslog priority.</returns>
		// Token: 0x060001A7 RID: 423 RVA: 0x00005E48 File Offset: 0x00004048
		private static int GeneratePriority(LocalSyslogAppender.SyslogFacility facility, LocalSyslogAppender.SyslogSeverity severity)
		{
			return (int)(facility * LocalSyslogAppender.SyslogFacility.Uucp + (int)severity);
		}

		/// <summary>
		/// Open connection to system logger.
		/// </summary>
		// Token: 0x060001A8 RID: 424
		[DllImport("libc")]
		private static extern void openlog(IntPtr ident, int option, LocalSyslogAppender.SyslogFacility facility);

		/// <summary>
		/// Generate a log message.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The libc syslog method takes a format string and a variable argument list similar
		/// to the classic printf function. As this type of vararg list is not supported
		/// by C# we need to specify the arguments explicitly. Here we have specified the
		/// format string with a single message argument. The caller must set the format 
		/// string to <c>"%s"</c>.
		/// </para>
		/// </remarks>
		// Token: 0x060001A9 RID: 425
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern void syslog(int priority, string format, string message);

		/// <summary>
		/// Close descriptor used to write to system logger.
		/// </summary>
		// Token: 0x060001AA RID: 426
		[DllImport("libc")]
		private static extern void closelog();

		/// <summary>
		/// The facility. The default facility is <see cref="F:log4net.Appender.LocalSyslogAppender.SyslogFacility.User" />.
		/// </summary>
		// Token: 0x04000098 RID: 152
		private LocalSyslogAppender.SyslogFacility m_facility = LocalSyslogAppender.SyslogFacility.User;

		/// <summary>
		/// The message identity
		/// </summary>
		// Token: 0x04000099 RID: 153
		private string m_identity;

		/// <summary>
		/// Marshaled handle to the identity string. We have to hold on to the
		/// string as the <c>openlog</c> and <c>syslog</c> APIs just hold the
		/// pointer to the ident and dereference it for each log message.
		/// </summary>
		// Token: 0x0400009A RID: 154
		private IntPtr m_handleToIdentity = IntPtr.Zero;

		/// <summary>
		/// Mapping from level object to syslog severity
		/// </summary>
		// Token: 0x0400009B RID: 155
		private LevelMapping m_levelMapping = new LevelMapping();

		/// <summary>
		/// syslog severities
		/// </summary>
		/// <remarks>
		/// <para>
		/// The log4net Level maps to a syslog severity using the
		/// <see cref="M:log4net.Appender.LocalSyslogAppender.AddMapping(log4net.Appender.LocalSyslogAppender.LevelSeverity)" /> method and the <see cref="T:log4net.Appender.LocalSyslogAppender.LevelSeverity" />
		/// class. The severity is set on <see cref="P:log4net.Appender.LocalSyslogAppender.LevelSeverity.Severity" />.
		/// </para>
		/// </remarks>
		// Token: 0x0200002C RID: 44
		public enum SyslogSeverity
		{
			/// <summary>
			/// system is unusable
			/// </summary>
			// Token: 0x0400009D RID: 157
			Emergency,
			/// <summary>
			/// action must be taken immediately
			/// </summary>
			// Token: 0x0400009E RID: 158
			Alert,
			/// <summary>
			/// critical conditions
			/// </summary>
			// Token: 0x0400009F RID: 159
			Critical,
			/// <summary>
			/// error conditions
			/// </summary>
			// Token: 0x040000A0 RID: 160
			Error,
			/// <summary>
			/// warning conditions
			/// </summary>
			// Token: 0x040000A1 RID: 161
			Warning,
			/// <summary>
			/// normal but significant condition
			/// </summary>
			// Token: 0x040000A2 RID: 162
			Notice,
			/// <summary>
			/// informational
			/// </summary>
			// Token: 0x040000A3 RID: 163
			Informational,
			/// <summary>
			/// debug-level messages
			/// </summary>
			// Token: 0x040000A4 RID: 164
			Debug
		}

		/// <summary>
		/// syslog facilities
		/// </summary>
		/// <remarks>
		/// <para>
		/// The syslog facility defines which subsystem the logging comes from.
		/// This is set on the <see cref="P:log4net.Appender.LocalSyslogAppender.Facility" /> property.
		/// </para>
		/// </remarks>
		// Token: 0x0200002D RID: 45
		public enum SyslogFacility
		{
			/// <summary>
			/// kernel messages
			/// </summary>
			// Token: 0x040000A6 RID: 166
			Kernel,
			/// <summary>
			/// random user-level messages
			/// </summary>
			// Token: 0x040000A7 RID: 167
			User,
			/// <summary>
			/// mail system
			/// </summary>
			// Token: 0x040000A8 RID: 168
			Mail,
			/// <summary>
			/// system daemons
			/// </summary>
			// Token: 0x040000A9 RID: 169
			Daemons,
			/// <summary>
			/// security/authorization messages
			/// </summary>
			// Token: 0x040000AA RID: 170
			Authorization,
			/// <summary>
			/// messages generated internally by syslogd
			/// </summary>
			// Token: 0x040000AB RID: 171
			Syslog,
			/// <summary>
			/// line printer subsystem
			/// </summary>
			// Token: 0x040000AC RID: 172
			Printer,
			/// <summary>
			/// network news subsystem
			/// </summary>
			// Token: 0x040000AD RID: 173
			News,
			/// <summary>
			/// UUCP subsystem
			/// </summary>
			// Token: 0x040000AE RID: 174
			Uucp,
			/// <summary>
			/// clock (cron/at) daemon
			/// </summary>
			// Token: 0x040000AF RID: 175
			Clock,
			/// <summary>
			/// security/authorization  messages (private)
			/// </summary>
			// Token: 0x040000B0 RID: 176
			Authorization2,
			/// <summary>
			/// ftp daemon
			/// </summary>
			// Token: 0x040000B1 RID: 177
			Ftp,
			/// <summary>
			/// NTP subsystem
			/// </summary>
			// Token: 0x040000B2 RID: 178
			Ntp,
			/// <summary>
			/// log audit
			/// </summary>
			// Token: 0x040000B3 RID: 179
			Audit,
			/// <summary>
			/// log alert
			/// </summary>
			// Token: 0x040000B4 RID: 180
			Alert,
			/// <summary>
			/// clock daemon
			/// </summary>
			// Token: 0x040000B5 RID: 181
			Clock2,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000B6 RID: 182
			Local0,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000B7 RID: 183
			Local1,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000B8 RID: 184
			Local2,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000B9 RID: 185
			Local3,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000BA RID: 186
			Local4,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000BB RID: 187
			Local5,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000BC RID: 188
			Local6,
			/// <summary>
			/// reserved for local use
			/// </summary>
			// Token: 0x040000BD RID: 189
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
		// Token: 0x0200002E RID: 46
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
			// Token: 0x17000061 RID: 97
			// (get) Token: 0x060001AB RID: 427 RVA: 0x00005E4F File Offset: 0x0000404F
			// (set) Token: 0x060001AC RID: 428 RVA: 0x00005E57 File Offset: 0x00004057
			public LocalSyslogAppender.SyslogSeverity Severity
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

			// Token: 0x040000BE RID: 190
			private LocalSyslogAppender.SyslogSeverity m_severity;
		}
	}
}
