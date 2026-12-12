using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using NLog.Common;
using NLog.Config;
using NLog.Internal;
using NLog.Internal.Fakeables;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Writes log message to the Event Log.
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/EventLog-target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/EventLog/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/EventLog/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000158 RID: 344
	[Target("EventLog")]
	public class EventLogTarget : TargetWithLayout, IInstallable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.EventLogTarget" /> class.
		/// </summary>
		// Token: 0x06000C7B RID: 3195 RVA: 0x0001CF4F File Offset: 0x0001B14F
		public EventLogTarget()
			: this(AppDomainWrapper.CurrentDomain)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.EventLogTarget" /> class.
		/// </summary>
		// Token: 0x06000C7C RID: 3196 RVA: 0x0001CF5C File Offset: 0x0001B15C
		public EventLogTarget(IAppDomain appDomain)
		{
			this.Source = appDomain.FriendlyName;
			this.Log = "Application";
			this.MachineName = ".";
			this.MaxMessageLength = 16384;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.EventLogTarget" /> class.
		/// </summary>
		/// <param name="name">Name of the target.</param>
		// Token: 0x06000C7D RID: 3197 RVA: 0x0001CF96 File Offset: 0x0001B196
		public EventLogTarget(string name)
			: this(AppDomainWrapper.CurrentDomain)
		{
			base.Name = name;
		}

		/// <summary>
		/// Gets or sets the name of the machine on which Event Log service is running.
		/// </summary>
		/// <docgen category="Event Log Options" order="10" />
		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000C7E RID: 3198 RVA: 0x0001CFAA File Offset: 0x0001B1AA
		// (set) Token: 0x06000C7F RID: 3199 RVA: 0x0001CFB2 File Offset: 0x0001B1B2
		[DefaultValue(".")]
		public string MachineName { get; set; }

		/// <summary>
		/// Gets or sets the layout that renders event ID.
		/// </summary>
		/// <docgen category="Event Log Options" order="10" />
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000C80 RID: 3200 RVA: 0x0001CFBB File Offset: 0x0001B1BB
		// (set) Token: 0x06000C81 RID: 3201 RVA: 0x0001CFC3 File Offset: 0x0001B1C3
		public Layout EventId { get; set; }

		/// <summary>
		/// Gets or sets the layout that renders event Category.
		/// </summary>
		/// <docgen category="Event Log Options" order="10" />
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x0001CFCC File Offset: 0x0001B1CC
		// (set) Token: 0x06000C83 RID: 3203 RVA: 0x0001CFD4 File Offset: 0x0001B1D4
		public Layout Category { get; set; }

		/// <summary>
		/// Optional entrytype. When not set, or when not convertable to <see cref="T:NLog.LogLevel" /> then determined by <see cref="T:NLog.LogLevel" />
		/// </summary>
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x0001CFDD File Offset: 0x0001B1DD
		// (set) Token: 0x06000C85 RID: 3205 RVA: 0x0001CFE5 File Offset: 0x0001B1E5
		public Layout EntryType { get; set; }

		/// <summary>
		/// Gets or sets the value to be used as the event Source.
		/// </summary>
		/// <remarks>
		/// By default this is the friendly name of the current AppDomain.
		/// </remarks>
		/// <docgen category="Event Log Options" order="10" />
		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x0001CFEE File Offset: 0x0001B1EE
		// (set) Token: 0x06000C87 RID: 3207 RVA: 0x0001CFF6 File Offset: 0x0001B1F6
		public Layout Source { get; set; }

		/// <summary>
		/// Gets or sets the name of the Event Log to write to. This can be System, Application or 
		/// any user-defined name.
		/// </summary>
		/// <docgen category="Event Log Options" order="10" />
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x0001CFFF File Offset: 0x0001B1FF
		// (set) Token: 0x06000C89 RID: 3209 RVA: 0x0001D007 File Offset: 0x0001B207
		[DefaultValue("Application")]
		public string Log { get; set; }

		/// <summary>
		/// Gets or sets the message length limit to write to the Event Log.
		/// </summary>
		/// <remarks><value>MaxMessageLength</value> cannot be zero or negative</remarks>
		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x0001D010 File Offset: 0x0001B210
		// (set) Token: 0x06000C8B RID: 3211 RVA: 0x0001D018 File Offset: 0x0001B218
		[DefaultValue(16384)]
		public int MaxMessageLength
		{
			get
			{
				return this.maxMessageLength;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentException("MaxMessageLength cannot be zero or negative.");
				}
				this.maxMessageLength = value;
			}
		}

		/// <summary>
		/// Gets or sets the action to take if the message is larger than the <see cref="P:NLog.Targets.EventLogTarget.MaxMessageLength" /> option.
		/// </summary>
		/// <docgen category="Event Log Overflow Action" order="10" />
		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x0001D030 File Offset: 0x0001B230
		// (set) Token: 0x06000C8D RID: 3213 RVA: 0x0001D038 File Offset: 0x0001B238
		[DefaultValue(EventLogTargetOverflowAction.Truncate)]
		public EventLogTargetOverflowAction OnOverflow { get; set; }

		/// <summary>
		/// Performs installation which requires administrative permissions.
		/// </summary>
		/// <param name="installationContext">The installation context.</param>
		// Token: 0x06000C8E RID: 3214 RVA: 0x0001D044 File Offset: 0x0001B244
		public void Install(InstallationContext installationContext)
		{
			string fixedSource = this.GetFixedSource();
			this.CreateEventSourceIfNeeded(fixedSource, true);
		}

		/// <summary>
		/// Performs uninstallation which requires administrative permissions.
		/// </summary>
		/// <param name="installationContext">The installation context.</param>
		// Token: 0x06000C8F RID: 3215 RVA: 0x0001D060 File Offset: 0x0001B260
		public void Uninstall(InstallationContext installationContext)
		{
			string fixedSource = this.GetFixedSource();
			if (string.IsNullOrEmpty(fixedSource))
			{
				InternalLogger.Debug("Skipping removing of event source because it contains layout renderers");
				return;
			}
			EventLog.DeleteEventSource(fixedSource, this.MachineName);
		}

		/// <summary>
		/// Determines whether the item is installed.
		/// </summary>
		/// <param name="installationContext">The installation context.</param>
		/// <returns>
		/// Value indicating whether the item is installed or null if it is not possible to determine.
		/// </returns>
		// Token: 0x06000C90 RID: 3216 RVA: 0x0001D094 File Offset: 0x0001B294
		public bool? IsInstalled(InstallationContext installationContext)
		{
			string fixedSource = this.GetFixedSource();
			if (!string.IsNullOrEmpty(fixedSource))
			{
				return new bool?(EventLog.SourceExists(fixedSource, this.MachineName));
			}
			InternalLogger.Debug("Unclear if event source exists because it contains layout renderers");
			return null;
		}

		/// <summary>
		/// Initializes the target.
		/// </summary>
		// Token: 0x06000C91 RID: 3217 RVA: 0x0001D0D8 File Offset: 0x0001B2D8
		protected override void InitializeTarget()
		{
			base.InitializeTarget();
			string fixedSource = this.GetFixedSource();
			if (string.IsNullOrEmpty(fixedSource))
			{
				InternalLogger.Debug("Skipping creation of event source because it contains layout renderers");
				return;
			}
			string text = EventLog.LogNameFromSourceName(fixedSource, this.MachineName);
			if (!text.Equals(this.Log, StringComparison.CurrentCultureIgnoreCase))
			{
				this.CreateEventSourceIfNeeded(fixedSource, false);
			}
		}

		/// <summary>
		/// Writes the specified logging event to the event log. 
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x06000C92 RID: 3218 RVA: 0x0001D12C File Offset: 0x0001B32C
		protected override void Write(LogEventInfo logEvent)
		{
			string text = this.Layout.Render(logEvent);
			EventLogEntryType entryType = this.GetEntryType(logEvent);
			int num = 0;
			if (this.EventId != null)
			{
				num = Convert.ToInt32(this.EventId.Render(logEvent), CultureInfo.InvariantCulture);
			}
			short num2 = 0;
			if (this.Category != null)
			{
				num2 = Convert.ToInt16(this.Category.Render(logEvent), CultureInfo.InvariantCulture);
			}
			EventLog eventLog = this.GetEventLog(logEvent);
			if (text.Length > this.MaxMessageLength)
			{
				if (this.OnOverflow == EventLogTargetOverflowAction.Truncate)
				{
					text = text.Substring(0, this.MaxMessageLength);
					eventLog.WriteEntry(text, entryType, num, num2);
					return;
				}
				if (this.OnOverflow == EventLogTargetOverflowAction.Split)
				{
					for (int i = 0; i < text.Length; i += this.MaxMessageLength)
					{
						string text2 = text.Substring(i, Math.Min(this.MaxMessageLength, text.Length - i));
						eventLog.WriteEntry(text2, entryType, num, num2);
					}
					return;
				}
				if (this.OnOverflow == EventLogTargetOverflowAction.Discard)
				{
					return;
				}
			}
			else
			{
				eventLog.WriteEntry(text, entryType, num, num2);
			}
		}

		/// <summary>
		/// Get the entry type for logging the message.
		/// </summary>
		/// <param name="logEvent">The logging event - for rendering the <see cref="P:NLog.Targets.EventLogTarget.EntryType" /></param>
		/// <returns></returns>
		// Token: 0x06000C93 RID: 3219 RVA: 0x0001D22C File Offset: 0x0001B42C
		private EventLogEntryType GetEntryType(LogEventInfo logEvent)
		{
			if (this.EntryType != null)
			{
				string text = this.EntryType.Render(logEvent);
				EventLogEntryType eventLogEntryType;
				if (EnumHelpers.TryParse<EventLogEntryType>(text, true, out eventLogEntryType))
				{
					return eventLogEntryType;
				}
			}
			if (logEvent.Level >= LogLevel.Error)
			{
				return EventLogEntryType.Error;
			}
			if (logEvent.Level >= LogLevel.Warn)
			{
				return EventLogEntryType.Warning;
			}
			return EventLogEntryType.Information;
		}

		/// <summary>
		/// Get the source, if and only if the source is fixed. 
		/// </summary>
		/// <returns><c>null</c> when not <see cref="P:NLog.Layouts.SimpleLayout.IsFixedText" /></returns>
		/// <remarks>Internal for unit tests</remarks>
		// Token: 0x06000C94 RID: 3220 RVA: 0x0001D284 File Offset: 0x0001B484
		internal string GetFixedSource()
		{
			if (this.Source == null)
			{
				return null;
			}
			SimpleLayout simpleLayout = this.Source as SimpleLayout;
			if (simpleLayout != null && simpleLayout.IsFixedText)
			{
				return simpleLayout.FixedText;
			}
			return null;
		}

		/// <summary>
		/// Get the eventlog to write to.
		/// </summary>
		/// <param name="logEvent">Event if the source needs to be rendered.</param>
		/// <returns></returns>
		// Token: 0x06000C95 RID: 3221 RVA: 0x0001D2BC File Offset: 0x0001B4BC
		private EventLog GetEventLog(LogEventInfo logEvent)
		{
			string text = ((this.Source != null) ? this.Source.Render(logEvent) : null);
			if (this.eventLogInstance == null || !(text == this.eventLogInstance.Source) || !(this.eventLogInstance.Log == this.Log) || !(this.eventLogInstance.MachineName == this.MachineName))
			{
				this.eventLogInstance = new EventLog(this.Log, this.MachineName, text);
			}
			return this.eventLogInstance;
		}

		/// <summary>
		/// (re-)create a event source, if it isn't there. Works only with fixed sourcenames.
		/// </summary>
		/// <param name="fixedSource">sourcenaam. If source is not fixed (see <see cref="P:NLog.Layouts.SimpleLayout.IsFixedText" />, then pass <c>null</c> or emptystring.</param>
		/// <param name="alwaysThrowError">always throw an Exception when there is an error</param>
		// Token: 0x06000C96 RID: 3222 RVA: 0x0001D350 File Offset: 0x0001B550
		private void CreateEventSourceIfNeeded(string fixedSource, bool alwaysThrowError)
		{
			if (string.IsNullOrEmpty(fixedSource))
			{
				InternalLogger.Debug("Skipping creation of event source because it contains layout renderers");
				return;
			}
			try
			{
				if (EventLog.SourceExists(fixedSource, this.MachineName))
				{
					string text = EventLog.LogNameFromSourceName(fixedSource, this.MachineName);
					if (!text.Equals(this.Log, StringComparison.CurrentCultureIgnoreCase))
					{
						EventLog.DeleteEventSource(fixedSource, this.MachineName);
						EventSourceCreationData eventSourceCreationData = new EventSourceCreationData(fixedSource, this.Log)
						{
							MachineName = this.MachineName
						};
						EventLog.CreateEventSource(eventSourceCreationData);
					}
				}
				else
				{
					EventSourceCreationData eventSourceCreationData2 = new EventSourceCreationData(fixedSource, this.Log)
					{
						MachineName = this.MachineName
					};
					EventLog.CreateEventSource(eventSourceCreationData2);
				}
			}
			catch (Exception ex)
			{
				InternalLogger.Error(ex, "Error when connecting to EventLog.");
				if (alwaysThrowError || ex.MustBeRethrown())
				{
					throw;
				}
			}
		}

		// Token: 0x0400032E RID: 814
		private EventLog eventLogInstance;

		// Token: 0x0400032F RID: 815
		private int maxMessageLength;
	}
}
