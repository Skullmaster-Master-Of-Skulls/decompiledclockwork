using System;
using System.Diagnostics;
using System.Security;
using System.Threading;
using log4net.Core;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	/// <summary>
	/// Writes events to the system event log.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The appender will fail if you try to write using an event source that doesn't exist unless it is running with local administrator privileges.
	/// See also http://logging.apache.org/log4net/release/faq.html#trouble-EventLog
	/// </para>
	/// <para>
	/// The <c>EventID</c> of the event log entry can be
	/// set using the <c>EventID</c> property (<see cref="P:log4net.Core.LoggingEvent.Properties" />)
	/// on the <see cref="T:log4net.Core.LoggingEvent" />.
	/// </para>
	/// <para>
	/// The <c>Category</c> of the event log entry can be
	/// set using the <c>Category</c> property (<see cref="P:log4net.Core.LoggingEvent.Properties" />)
	/// on the <see cref="T:log4net.Core.LoggingEvent" />.
	/// </para>
	/// <para>
	/// There is a limit of 32K characters for an event log message
	/// </para>
	/// <para>
	/// When configuring the EventLogAppender a mapping can be
	/// specified to map a logging level to an event log entry type. For example:
	/// </para>
	/// <code lang="XML">
	/// &lt;mapping&gt;
	/// 	&lt;level value="ERROR" /&gt;
	/// 	&lt;eventLogEntryType value="Error" /&gt;
	/// &lt;/mapping&gt;
	/// &lt;mapping&gt;
	/// 	&lt;level value="DEBUG" /&gt;
	/// 	&lt;eventLogEntryType value="Information" /&gt;
	/// &lt;/mapping&gt;
	/// </code>
	/// <para>
	/// The Level is the standard log4net logging level and eventLogEntryType can be any value
	/// from the <see cref="T:System.Diagnostics.EventLogEntryType" /> enum, i.e.:
	/// <list type="bullet">
	/// <item><term>Error</term><description>an error event</description></item>
	/// <item><term>Warning</term><description>a warning event</description></item>
	/// <item><term>Information</term><description>an informational event</description></item>
	/// </list>
	/// </para>
	/// </remarks>
	/// <author>Aspi Havewala</author>
	/// <author>Douglas de la Torre</author>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	/// <author>Thomas Voss</author>
	// Token: 0x0200001F RID: 31
	public class EventLogAppender : AppenderSkeleton
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Appender.EventLogAppender" /> class.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Default constructor.
		/// </para>
		/// </remarks>
		// Token: 0x06000106 RID: 262 RVA: 0x0000445F File Offset: 0x0000265F
		public EventLogAppender()
		{
			this.m_applicationName = Thread.GetDomain().FriendlyName;
			this.m_logName = "Application";
			this.m_machineName = ".";
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Appender.EventLogAppender" /> class
		/// with the specified <see cref="T:log4net.Layout.ILayout" />.
		/// </summary>
		/// <param name="layout">The <see cref="T:log4net.Layout.ILayout" /> to use with this appender.</param>
		/// <remarks>
		/// <para>
		/// Obsolete constructor.
		/// </para>
		/// </remarks>
		// Token: 0x06000107 RID: 263 RVA: 0x00004498 File Offset: 0x00002698
		[Obsolete("Instead use the default constructor and set the Layout property")]
		public EventLogAppender(ILayout layout)
			: this()
		{
			this.Layout = layout;
		}

		/// <summary>
		/// The name of the log where messages will be stored.
		/// </summary>
		/// <value>
		/// The string name of the log where messages will be stored.
		/// </value>
		/// <remarks>
		/// <para>This is the name of the log as it appears in the Event Viewer
		/// tree. The default value is to log into the <c>Application</c>
		/// log, this is where most applications write their events. However
		/// if you need a separate log for your application (or applications)
		/// then you should set the <see cref="P:log4net.Appender.EventLogAppender.LogName" /> appropriately.</para>
		/// <para>This should not be used to distinguish your event log messages
		/// from those of other applications, the <see cref="P:log4net.Appender.EventLogAppender.ApplicationName" />
		/// property should be used to distinguish events. This property should be 
		/// used to group together events into a single log.
		/// </para>
		/// </remarks>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000108 RID: 264 RVA: 0x000044A7 File Offset: 0x000026A7
		// (set) Token: 0x06000109 RID: 265 RVA: 0x000044AF File Offset: 0x000026AF
		public string LogName
		{
			get
			{
				return this.m_logName;
			}
			set
			{
				this.m_logName = value;
			}
		}

		/// <summary>
		/// Property used to set the Application name.  This appears in the
		/// event logs when logging.
		/// </summary>
		/// <value>
		/// The string used to distinguish events from different sources.
		/// </value>
		/// <remarks>
		/// Sets the event log source property.
		/// </remarks>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600010A RID: 266 RVA: 0x000044B8 File Offset: 0x000026B8
		// (set) Token: 0x0600010B RID: 267 RVA: 0x000044C0 File Offset: 0x000026C0
		public string ApplicationName
		{
			get
			{
				return this.m_applicationName;
			}
			set
			{
				this.m_applicationName = value;
			}
		}

		/// <summary>
		/// This property is used to return the name of the computer to use
		/// when accessing the event logs.  Currently, this is the current
		/// computer, denoted by a dot "."
		/// </summary>
		/// <value>
		/// The string name of the machine holding the event log that 
		/// will be logged into.
		/// </value>
		/// <remarks>
		/// This property cannot be changed. It is currently set to '.'
		/// i.e. the local machine. This may be changed in future.
		/// </remarks>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600010C RID: 268 RVA: 0x000044C9 File Offset: 0x000026C9
		// (set) Token: 0x0600010D RID: 269 RVA: 0x000044D1 File Offset: 0x000026D1
		public string MachineName
		{
			get
			{
				return this.m_machineName;
			}
			set
			{
			}
		}

		/// <summary>
		/// Add a mapping of level to <see cref="T:System.Diagnostics.EventLogEntryType" /> - done by the config file
		/// </summary>
		/// <param name="mapping">The mapping to add</param>
		/// <remarks>
		/// <para>
		/// Add a <see cref="T:log4net.Appender.EventLogAppender.Level2EventLogEntryType" /> mapping to this appender.
		/// Each mapping defines the event log entry type for a level.
		/// </para>
		/// </remarks>
		// Token: 0x0600010E RID: 270 RVA: 0x000044D3 File Offset: 0x000026D3
		public void AddMapping(EventLogAppender.Level2EventLogEntryType mapping)
		{
			this.m_levelMapping.Add(mapping);
		}

		/// <summary>
		/// Gets or sets the <see cref="P:log4net.Appender.EventLogAppender.SecurityContext" /> used to write to the EventLog.
		/// </summary>
		/// <value>
		/// The <see cref="P:log4net.Appender.EventLogAppender.SecurityContext" /> used to write to the EventLog.
		/// </value>
		/// <remarks>
		/// <para>
		/// The system security context used to write to the EventLog.
		/// </para>
		/// <para>
		/// Unless a <see cref="P:log4net.Appender.EventLogAppender.SecurityContext" /> specified here for this appender
		/// the <see cref="P:log4net.Core.SecurityContextProvider.DefaultProvider" /> is queried for the
		/// security context to use. The default behavior is to use the security context
		/// of the current thread.
		/// </para>
		/// </remarks>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600010F RID: 271 RVA: 0x000044E1 File Offset: 0x000026E1
		// (set) Token: 0x06000110 RID: 272 RVA: 0x000044E9 File Offset: 0x000026E9
		public log4net.Core.SecurityContext SecurityContext
		{
			get
			{
				return this.m_securityContext;
			}
			set
			{
				this.m_securityContext = value;
			}
		}

		/// <summary>
		/// Gets or sets the <c>EventId</c> to use unless one is explicitly specified via the <c>LoggingEvent</c>'s properties.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <c>EventID</c> of the event log entry will normally be
		/// set using the <c>EventID</c> property (<see cref="P:log4net.Core.LoggingEvent.Properties" />)
		/// on the <see cref="T:log4net.Core.LoggingEvent" />.
		/// This property provides the fallback value which defaults to 0.
		/// </para>
		/// </remarks>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000111 RID: 273 RVA: 0x000044F2 File Offset: 0x000026F2
		// (set) Token: 0x06000112 RID: 274 RVA: 0x000044FA File Offset: 0x000026FA
		public int EventId
		{
			get
			{
				return this.m_eventId;
			}
			set
			{
				this.m_eventId = value;
			}
		}

		/// <summary>
		/// Gets or sets the <c>Category</c> to use unless one is explicitly specified via the <c>LoggingEvent</c>'s properties.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <c>Category</c> of the event log entry will normally be
		/// set using the <c>Category</c> property (<see cref="P:log4net.Core.LoggingEvent.Properties" />)
		/// on the <see cref="T:log4net.Core.LoggingEvent" />.
		/// This property provides the fallback value which defaults to 0.
		/// </para>
		/// </remarks>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00004503 File Offset: 0x00002703
		// (set) Token: 0x06000114 RID: 276 RVA: 0x0000450B File Offset: 0x0000270B
		public short Category
		{
			get
			{
				return this.m_category;
			}
			set
			{
				this.m_category = value;
			}
		}

		/// <summary>
		/// Initialize the appender based on the options set
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is part of the <see cref="T:log4net.Core.IOptionHandler" /> delayed object
		/// activation scheme. The <see cref="M:log4net.Appender.EventLogAppender.ActivateOptions" /> method must 
		/// be called on this object after the configuration properties have
		/// been set. Until <see cref="M:log4net.Appender.EventLogAppender.ActivateOptions" /> is called this
		/// object is in an undefined state and must not be used. 
		/// </para>
		/// <para>
		/// If any of the configuration properties are modified then 
		/// <see cref="M:log4net.Appender.EventLogAppender.ActivateOptions" /> must be called again.
		/// </para>
		/// </remarks>
		// Token: 0x06000115 RID: 277 RVA: 0x00004514 File Offset: 0x00002714
		public override void ActivateOptions()
		{
			try
			{
				base.ActivateOptions();
				if (this.m_securityContext == null)
				{
					this.m_securityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
				}
				bool flag = false;
				string text = null;
				using (this.SecurityContext.Impersonate(this))
				{
					flag = EventLog.SourceExists(this.m_applicationName);
					if (flag)
					{
						text = EventLog.LogNameFromSourceName(this.m_applicationName, this.m_machineName);
					}
				}
				if (flag && text != this.m_logName)
				{
					LogLog.Debug(EventLogAppender.declaringType, string.Concat(new string[] { "Changing event source [", this.m_applicationName, "] from log [", text, "] to log [", this.m_logName, "]" }));
				}
				else if (!flag)
				{
					LogLog.Debug(EventLogAppender.declaringType, string.Concat(new string[] { "Creating event source Source [", this.m_applicationName, "] in log ", this.m_logName, "]" }));
				}
				string text2 = null;
				using (this.SecurityContext.Impersonate(this))
				{
					if (flag && text != this.m_logName)
					{
						EventLog.DeleteEventSource(this.m_applicationName, this.m_machineName);
						EventLogAppender.CreateEventSource(this.m_applicationName, this.m_logName, this.m_machineName);
						text2 = EventLog.LogNameFromSourceName(this.m_applicationName, this.m_machineName);
					}
					else if (!flag)
					{
						EventLogAppender.CreateEventSource(this.m_applicationName, this.m_logName, this.m_machineName);
						text2 = EventLog.LogNameFromSourceName(this.m_applicationName, this.m_machineName);
					}
				}
				this.m_levelMapping.ActivateOptions();
				LogLog.Debug(EventLogAppender.declaringType, string.Concat(new string[] { "Source [", this.m_applicationName, "] is registered to log [", text2, "]" }));
			}
			catch (SecurityException ex)
			{
				this.ErrorHandler.Error("Caught a SecurityException trying to access the EventLog.  Most likely the event source " + this.m_applicationName + " doesn't exist and must be created by a local administrator.  Will disable EventLogAppender.  See http://logging.apache.org/log4net/release/faq.html#trouble-EventLog", ex);
				base.Threshold = Level.Off;
			}
		}

		/// <summary>
		/// Create an event log source
		/// </summary>
		/// <remarks>
		/// Uses different API calls under NET_2_0
		/// </remarks>
		// Token: 0x06000116 RID: 278 RVA: 0x00004798 File Offset: 0x00002998
		private static void CreateEventSource(string source, string logName, string machineName)
		{
			EventLog.CreateEventSource(new EventSourceCreationData(source, logName)
			{
				MachineName = machineName
			});
		}

		/// <summary>
		/// This method is called by the <see cref="M:AppenderSkeleton.DoAppend(LoggingEvent)" />
		/// method. 
		/// </summary>
		/// <param name="loggingEvent">the event to log</param>
		/// <remarks>
		/// <para>Writes the event to the system event log using the 
		/// <see cref="P:log4net.Appender.EventLogAppender.ApplicationName" />.</para>
		///
		/// <para>If the event has an <c>EventID</c> property (see <see cref="P:log4net.Core.LoggingEvent.Properties" />)
		/// set then this integer will be used as the event log event id.</para>
		///
		/// <para>
		/// There is a limit of 32K characters for an event log message
		/// </para>
		/// </remarks>
		// Token: 0x06000117 RID: 279 RVA: 0x000047BC File Offset: 0x000029BC
		protected override void Append(LoggingEvent loggingEvent)
		{
			int num = this.m_eventId;
			object obj = loggingEvent.LookupProperty("EventID");
			if (obj != null)
			{
				if (obj is int)
				{
					num = (int)obj;
				}
				else
				{
					string text = obj as string;
					if (text == null)
					{
						text = obj.ToString();
					}
					if (text != null && text.Length > 0)
					{
						int num2;
						if (SystemInfo.TryParse(text, out num2))
						{
							num = num2;
						}
						else
						{
							this.ErrorHandler.Error("Unable to parse event ID property [" + text + "].");
						}
					}
				}
			}
			short num3 = this.m_category;
			object obj2 = loggingEvent.LookupProperty("Category");
			if (obj2 != null)
			{
				if (obj2 is short)
				{
					num3 = (short)obj2;
				}
				else
				{
					string text2 = obj2 as string;
					if (text2 == null)
					{
						text2 = obj2.ToString();
					}
					if (text2 != null && text2.Length > 0)
					{
						short num4;
						if (SystemInfo.TryParse(text2, out num4))
						{
							num3 = num4;
						}
						else
						{
							this.ErrorHandler.Error("Unable to parse event category property [" + text2 + "].");
						}
					}
				}
			}
			try
			{
				string text3 = base.RenderLoggingEvent(loggingEvent);
				if (text3.Length > EventLogAppender.MAX_EVENTLOG_MESSAGE_SIZE)
				{
					text3 = text3.Substring(0, EventLogAppender.MAX_EVENTLOG_MESSAGE_SIZE);
				}
				EventLogEntryType entryType = this.GetEntryType(loggingEvent.Level);
				using (this.SecurityContext.Impersonate(this))
				{
					EventLog.WriteEntry(this.m_applicationName, text3, entryType, num, num3);
				}
			}
			catch (Exception ex)
			{
				this.ErrorHandler.Error(string.Concat(new string[] { "Unable to write to event log [", this.m_logName, "] using source [", this.m_applicationName, "]" }), ex);
			}
		}

		/// <summary>
		/// This appender requires a <see cref="N:log4net.Layout" /> to be set.
		/// </summary>
		/// <value><c>true</c></value>
		/// <remarks>
		/// <para>
		/// This appender requires a <see cref="N:log4net.Layout" /> to be set.
		/// </para>
		/// </remarks>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00004984 File Offset: 0x00002B84
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Get the equivalent <see cref="T:System.Diagnostics.EventLogEntryType" /> for a <see cref="T:log4net.Core.Level" /> <paramref name="level" />
		/// </summary>
		/// <param name="level">the Level to convert to an EventLogEntryType</param>
		/// <returns>The equivalent <see cref="T:System.Diagnostics.EventLogEntryType" /> for a <see cref="T:log4net.Core.Level" /> <paramref name="level" /></returns>
		/// <remarks>
		/// Because there are fewer applicable <see cref="T:System.Diagnostics.EventLogEntryType" />
		/// values to use in logging levels than there are in the 
		/// <see cref="T:log4net.Core.Level" /> this is a one way mapping. There is
		/// a loss of information during the conversion.
		/// </remarks>
		// Token: 0x06000119 RID: 281 RVA: 0x00004988 File Offset: 0x00002B88
		protected virtual EventLogEntryType GetEntryType(Level level)
		{
			EventLogAppender.Level2EventLogEntryType level2EventLogEntryType = this.m_levelMapping.Lookup(level) as EventLogAppender.Level2EventLogEntryType;
			if (level2EventLogEntryType != null)
			{
				return level2EventLogEntryType.EventLogEntryType;
			}
			if (level >= Level.Error)
			{
				return EventLogEntryType.Error;
			}
			if (level == Level.Warn)
			{
				return EventLogEntryType.Warning;
			}
			return EventLogEntryType.Information;
		}

		/// <summary>
		/// This method determines the maximum event log message size allowed for
		/// the current environment.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600011A RID: 282 RVA: 0x000049D0 File Offset: 0x00002BD0
		private static int GetMaxEventLogMessageSize()
		{
			if (Environment.OSVersion.Platform == PlatformID.Win32NT && Environment.OSVersion.Version.Major >= 6)
			{
				return EventLogAppender.MAX_EVENTLOG_MESSAGE_SIZE_VISTA_OR_NEWER;
			}
			return EventLogAppender.MAX_EVENTLOG_MESSAGE_SIZE_DEFAULT;
		}

		/// <summary>
		/// The log name is the section in the event logs where the messages
		/// are stored.
		/// </summary>
		// Token: 0x04000075 RID: 117
		private string m_logName;

		/// <summary>
		/// Name of the application to use when logging.  This appears in the
		/// application column of the event log named by <see cref="F:log4net.Appender.EventLogAppender.m_logName" />.
		/// </summary>
		// Token: 0x04000076 RID: 118
		private string m_applicationName;

		/// <summary>
		/// The name of the machine which holds the event log. This is
		/// currently only allowed to be '.' i.e. the current machine.
		/// </summary>
		// Token: 0x04000077 RID: 119
		private string m_machineName;

		/// <summary>
		/// Mapping from level object to EventLogEntryType
		/// </summary>
		// Token: 0x04000078 RID: 120
		private LevelMapping m_levelMapping = new LevelMapping();

		/// <summary>
		/// The security context to use for privileged calls
		/// </summary>
		// Token: 0x04000079 RID: 121
		private log4net.Core.SecurityContext m_securityContext;

		/// <summary>
		/// The event ID to use unless one is explicitly specified via the <c>LoggingEvent</c>'s properties.
		/// </summary>
		// Token: 0x0400007A RID: 122
		private int m_eventId;

		/// <summary>
		/// The event category to use unless one is explicitly specified via the <c>LoggingEvent</c>'s properties.
		/// </summary>
		// Token: 0x0400007B RID: 123
		private short m_category;

		/// <summary>
		/// The fully qualified type of the EventLogAppender class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x0400007C RID: 124
		private static readonly Type declaringType = typeof(EventLogAppender);

		/// <summary>
		/// The maximum size supported by default.
		/// </summary>
		/// <remarks>
		/// http://msdn.microsoft.com/en-us/library/xzwc042w(v=vs.100).aspx
		/// The 32766 documented max size is two bytes shy of 32K (I'm assuming 32766 
		/// may leave space for a two byte null terminator of #0#0). The 32766 max 
		/// length is what the .NET 4.0 source code checks for, but this is WRONG! 
		/// Strings with a length &gt; 31839 on Windows Vista or higher can CORRUPT 
		/// the event log! See: System.Diagnostics.EventLogInternal.InternalWriteEvent() 
		/// for the use of the 32766 max size.
		/// </remarks>
		// Token: 0x0400007D RID: 125
		private static readonly int MAX_EVENTLOG_MESSAGE_SIZE_DEFAULT = 32766;

		/// <summary>
		/// The maximum size supported by a windows operating system that is vista
		/// or newer.
		/// </summary>
		/// <remarks>
		/// See ReportEvent API:
		/// 	http://msdn.microsoft.com/en-us/library/aa363679(VS.85).aspx
		/// ReportEvent's lpStrings parameter:
		/// "A pointer to a buffer containing an array of 
		/// null-terminated strings that are merged into the message before Event Viewer 
		/// displays the string to the user. This parameter must be a valid pointer 
		/// (or NULL), even if wNumStrings is zero. Each string is limited to 31,839 characters."
		///
		/// Going beyond the size of 31839 will (at some point) corrupt the event log on Windows
		/// Vista or higher! It may succeed for a while...but you will eventually run into the
		/// error: "System.ComponentModel.Win32Exception : A device attached to the system is
		/// not functioning", and the event log will then be corrupt (I was able to corrupt 
		/// an event log using a length of 31877 on Windows 7).
		///
		/// The max size for Windows Vista or higher is documented here:
		/// 	http://msdn.microsoft.com/en-us/library/xzwc042w(v=vs.100).aspx.
		/// Going over this size may succeed a few times but the buffer will overrun and 
		/// eventually corrupt the log (based on testing).
		///
		/// The maxEventMsgSize size is based on the max buffer size of the lpStrings parameter of the ReportEvent API.
		/// The documented max size for EventLog.WriteEntry for Windows Vista and higher is 31839, but I'm leaving room for a
		/// terminator of #0#0, as we cannot see the source of ReportEvent (though we could use an API monitor to examine the
		/// buffer, given enough time).
		/// </remarks>
		// Token: 0x0400007E RID: 126
		private static readonly int MAX_EVENTLOG_MESSAGE_SIZE_VISTA_OR_NEWER = 31837;

		/// <summary>
		/// The maximum size that the operating system supports for
		/// a event log message.
		/// </summary>
		/// <remarks>
		/// Used to determine the maximum string length that can be written
		/// to the operating system event log and eventually truncate a string
		/// that exceeds the limits.
		/// </remarks>
		// Token: 0x0400007F RID: 127
		private static readonly int MAX_EVENTLOG_MESSAGE_SIZE = EventLogAppender.GetMaxEventLogMessageSize();

		/// <summary>
		/// A class to act as a mapping between the level that a logging call is made at and
		/// the color it should be displayed as.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Defines the mapping between a level and its event log entry type.
		/// </para>
		/// </remarks>
		// Token: 0x02000020 RID: 32
		public class Level2EventLogEntryType : LevelMappingEntry
		{
			/// <summary>
			/// The <see cref="P:log4net.Appender.EventLogAppender.Level2EventLogEntryType.EventLogEntryType" /> for this entry
			/// </summary>
			/// <remarks>
			/// <para>
			/// Required property.
			/// The <see cref="P:log4net.Appender.EventLogAppender.Level2EventLogEntryType.EventLogEntryType" /> for this entry
			/// </para>
			/// </remarks>
			// Token: 0x1700004C RID: 76
			// (get) Token: 0x0600011C RID: 284 RVA: 0x00004A2B File Offset: 0x00002C2B
			// (set) Token: 0x0600011D RID: 285 RVA: 0x00004A33 File Offset: 0x00002C33
			public EventLogEntryType EventLogEntryType
			{
				get
				{
					return this.m_entryType;
				}
				set
				{
					this.m_entryType = value;
				}
			}

			// Token: 0x04000080 RID: 128
			private EventLogEntryType m_entryType;
		}
	}
}
