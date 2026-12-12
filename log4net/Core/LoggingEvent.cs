using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Principal;
using System.Threading;
using log4net.Repository;
using log4net.Util;

namespace log4net.Core
{
	/// <summary>
	/// The internal representation of logging events. 
	/// </summary>
	/// <remarks>
	/// <para>
	/// When an affirmative decision is made to log then a 
	/// <see cref="T:log4net.Core.LoggingEvent" /> instance is created. This instance 
	/// is passed around to the different log4net components.
	/// </para>
	/// <para>
	/// This class is of concern to those wishing to extend log4net.
	/// </para>
	/// <para>
	/// Some of the values in instances of <see cref="T:log4net.Core.LoggingEvent" />
	/// are considered volatile, that is the values are correct at the
	/// time the event is delivered to appenders, but will not be consistent
	/// at any time afterwards. If an event is to be stored and then processed
	/// at a later time these volatile values must be fixed by calling
	/// <see cref="M:FixVolatileData()" />. There is a performance penalty
	/// for incurred by calling <see cref="M:FixVolatileData()" /> but it
	/// is essential to maintaining data consistency.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	/// <author>Douglas de la Torre</author>
	/// <author>Daniel Cazzulino</author>
	// Token: 0x02000070 RID: 112
	[Serializable]
	public class LoggingEvent : ISerializable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Core.LoggingEvent" /> class
		/// from the supplied parameters.
		/// </summary>
		/// <param name="callerStackBoundaryDeclaringType">The declaring type of the method that is
		/// the stack boundary into the logging system for this call.</param>
		/// <param name="repository">The repository this event is logged in.</param>
		/// <param name="loggerName">The name of the logger of this event.</param>
		/// <param name="level">The level of this event.</param>
		/// <param name="message">The message of this event.</param>
		/// <param name="exception">The exception for this event.</param>
		/// <remarks>
		/// <para>
		/// Except <see cref="P:log4net.Core.LoggingEvent.TimeStamp" />, <see cref="P:log4net.Core.LoggingEvent.Level" /> and <see cref="P:log4net.Core.LoggingEvent.LoggerName" />, 
		/// all fields of <c>LoggingEvent</c> are filled when actually needed. Call
		/// <see cref="M:FixVolatileData()" /> to cache all data locally
		/// to prevent inconsistencies.
		/// </para>
		/// <para>This method is called by the log4net framework
		/// to create a logging event.
		/// </para>
		/// </remarks>
		// Token: 0x060003B3 RID: 947 RVA: 0x0000CA5C File Offset: 0x0000AC5C
		public LoggingEvent(Type callerStackBoundaryDeclaringType, ILoggerRepository repository, string loggerName, Level level, object message, Exception exception)
		{
			this.m_callerStackBoundaryDeclaringType = callerStackBoundaryDeclaringType;
			this.m_message = message;
			this.m_repository = repository;
			this.m_thrownException = exception;
			this.m_data.LoggerName = loggerName;
			this.m_data.Level = level;
			this.m_data.TimeStampUtc = DateTime.UtcNow;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Core.LoggingEvent" /> class 
		/// using specific data.
		/// </summary>
		/// <param name="callerStackBoundaryDeclaringType">The declaring type of the method that is
		/// the stack boundary into the logging system for this call.</param>
		/// <param name="repository">The repository this event is logged in.</param>
		/// <param name="data">Data used to initialize the logging event.</param>
		/// <param name="fixedData">The fields in the <paranref name="data" /> struct that have already been fixed.</param>
		/// <remarks>
		/// <para>
		/// This constructor is provided to allow a <see cref="T:log4net.Core.LoggingEvent" />
		/// to be created independently of the log4net framework. This can
		/// be useful if you require a custom serialization scheme.
		/// </para>
		/// <para>
		/// Use the <see cref="M:GetLoggingEventData(FixFlags)" /> method to obtain an 
		/// instance of the <see cref="T:log4net.Core.LoggingEventData" /> class.
		/// </para>
		/// <para>
		/// The <paramref name="fixedData" /> parameter should be used to specify which fields in the
		/// <paramref name="data" /> struct have been preset. Fields not specified in the <paramref name="fixedData" />
		/// will be captured from the environment if requested or fixed.
		/// </para>
		/// </remarks>
		// Token: 0x060003B4 RID: 948 RVA: 0x0000CABD File Offset: 0x0000ACBD
		public LoggingEvent(Type callerStackBoundaryDeclaringType, ILoggerRepository repository, LoggingEventData data, FixFlags fixedData)
		{
			this.m_callerStackBoundaryDeclaringType = callerStackBoundaryDeclaringType;
			this.m_repository = repository;
			this.m_data = data;
			this.m_fixFlags = fixedData;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Core.LoggingEvent" /> class 
		/// using specific data.
		/// </summary>
		/// <param name="callerStackBoundaryDeclaringType">The declaring type of the method that is
		/// the stack boundary into the logging system for this call.</param>
		/// <param name="repository">The repository this event is logged in.</param>
		/// <param name="data">Data used to initialize the logging event.</param>
		/// <remarks>
		/// <para>
		/// This constructor is provided to allow a <see cref="T:log4net.Core.LoggingEvent" />
		/// to be created independently of the log4net framework. This can
		/// be useful if you require a custom serialization scheme.
		/// </para>
		/// <para>
		/// Use the <see cref="M:GetLoggingEventData(FixFlags)" /> method to obtain an 
		/// instance of the <see cref="T:log4net.Core.LoggingEventData" /> class.
		/// </para>
		/// <para>
		/// This constructor sets this objects <see cref="P:log4net.Core.LoggingEvent.Fix" /> flags to <see cref="F:log4net.Core.FixFlags.All" />,
		/// this assumes that all the data relating to this event is passed in via the <paramref name="data" />
		/// parameter and no other data should be captured from the environment.
		/// </para>
		/// </remarks>
		// Token: 0x060003B5 RID: 949 RVA: 0x0000CAE9 File Offset: 0x0000ACE9
		public LoggingEvent(Type callerStackBoundaryDeclaringType, ILoggerRepository repository, LoggingEventData data)
			: this(callerStackBoundaryDeclaringType, repository, data, FixFlags.All)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Core.LoggingEvent" /> class 
		/// using specific data.
		/// </summary>
		/// <param name="data">Data used to initialize the logging event.</param>
		/// <remarks>
		/// <para>
		/// This constructor is provided to allow a <see cref="T:log4net.Core.LoggingEvent" />
		/// to be created independently of the log4net framework. This can
		/// be useful if you require a custom serialization scheme.
		/// </para>
		/// <para>
		/// Use the <see cref="M:GetLoggingEventData(FixFlags)" /> method to obtain an 
		/// instance of the <see cref="T:log4net.Core.LoggingEventData" /> class.
		/// </para>
		/// <para>
		/// This constructor sets this objects <see cref="P:log4net.Core.LoggingEvent.Fix" /> flags to <see cref="F:log4net.Core.FixFlags.All" />,
		/// this assumes that all the data relating to this event is passed in via the <paramref name="data" />
		/// parameter and no other data should be captured from the environment.
		/// </para>
		/// </remarks>
		// Token: 0x060003B6 RID: 950 RVA: 0x0000CAF9 File Offset: 0x0000ACF9
		public LoggingEvent(LoggingEventData data)
			: this(null, null, data)
		{
		}

		/// <summary>
		/// Serialization constructor
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Core.LoggingEvent" /> class 
		/// with serialized data.
		/// </para>
		/// </remarks>
		// Token: 0x060003B7 RID: 951 RVA: 0x0000CB04 File Offset: 0x0000AD04
		protected LoggingEvent(SerializationInfo info, StreamingContext context)
		{
			this.m_data.LoggerName = info.GetString("LoggerName");
			this.m_data.Level = (Level)info.GetValue("Level", typeof(Level));
			this.m_data.Message = info.GetString("Message");
			this.m_data.ThreadName = info.GetString("ThreadName");
			this.m_data.TimeStampUtc = info.GetDateTime("TimeStamp").ToUniversalTime();
			this.m_data.LocationInfo = (LocationInfo)info.GetValue("LocationInfo", typeof(LocationInfo));
			this.m_data.UserName = info.GetString("UserName");
			this.m_data.ExceptionString = info.GetString("ExceptionString");
			this.m_data.Properties = (PropertiesDictionary)info.GetValue("Properties", typeof(PropertiesDictionary));
			this.m_data.Domain = info.GetString("Domain");
			this.m_data.Identity = info.GetString("Identity");
			this.m_fixFlags = FixFlags.All;
		}

		/// <summary>
		/// Gets the time when the current process started.
		/// </summary>
		/// <value>
		/// This is the time when this process started.
		/// </value>
		/// <remarks>
		/// <para>
		/// The TimeStamp is stored internally in UTC and converted to the local time zone for this computer.
		/// </para>
		/// <para>
		/// Tries to get the start time for the current process.
		/// Failing that it returns the time of the first call to
		/// this property.
		/// </para>
		/// <para>
		/// Note that AppDomains may be loaded and unloaded within the
		/// same process without the process terminating and therefore
		/// without the process start time being reset.
		/// </para>
		/// </remarks>
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0000CC50 File Offset: 0x0000AE50
		public static DateTime StartTime
		{
			get
			{
				return SystemInfo.ProcessStartTimeUtc.ToLocalTime();
			}
		}

		/// <summary>
		/// Gets the UTC time when the current process started.
		/// </summary>
		/// <value>
		/// This is the UTC time when this process started.
		/// </value>
		/// <remarks>
		/// <para>
		/// Tries to get the start time for the current process.
		/// Failing that it returns the time of the first call to
		/// this property.
		/// </para>
		/// <para>
		/// Note that AppDomains may be loaded and unloaded within the
		/// same process without the process terminating and therefore
		/// without the process start time being reset.
		/// </para>
		/// </remarks>
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x0000CC6A File Offset: 0x0000AE6A
		public static DateTime StartTimeUtc
		{
			get
			{
				return SystemInfo.ProcessStartTimeUtc;
			}
		}

		/// <summary>
		/// Gets the <see cref="P:log4net.Core.LoggingEvent.Level" /> of the logging event.
		/// </summary>
		/// <value>
		/// The <see cref="P:log4net.Core.LoggingEvent.Level" /> of the logging event.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets the <see cref="P:log4net.Core.LoggingEvent.Level" /> of the logging event.
		/// </para>
		/// </remarks>
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0000CC71 File Offset: 0x0000AE71
		public Level Level
		{
			get
			{
				return this.m_data.Level;
			}
		}

		/// <summary>
		/// Gets the time of the logging event.
		/// </summary>
		/// <value>
		/// The time of the logging event.
		/// </value>
		/// <remarks>
		/// <para>
		/// The TimeStamp is stored in UTC and converted to the local time zone for this computer.
		/// </para>
		/// </remarks>
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060003BB RID: 955 RVA: 0x0000CC80 File Offset: 0x0000AE80
		public DateTime TimeStamp
		{
			get
			{
				return this.m_data.TimeStampUtc.ToLocalTime();
			}
		}

		/// <summary>
		/// Gets UTC the time of the logging event.
		/// </summary>
		/// <value>
		/// The UTC time of the logging event.
		/// </value>
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0000CCA0 File Offset: 0x0000AEA0
		public DateTime TimeStampUtc
		{
			get
			{
				return this.m_data.TimeStampUtc;
			}
		}

		/// <summary>
		/// Gets the name of the logger that logged the event.
		/// </summary>
		/// <value>
		/// The name of the logger that logged the event.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets the name of the logger that logged the event.
		/// </para>
		/// </remarks>
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060003BD RID: 957 RVA: 0x0000CCAD File Offset: 0x0000AEAD
		public string LoggerName
		{
			get
			{
				return this.m_data.LoggerName;
			}
		}

		/// <summary>
		/// Gets the location information for this logging event.
		/// </summary>
		/// <value>
		/// The location information for this logging event.
		/// </value>
		/// <remarks>
		/// <para>
		/// The collected information is cached for future use.
		/// </para>
		/// <para>
		/// See the <see cref="T:log4net.Core.LocationInfo" /> class for more information on
		/// supported frameworks and the different behavior in Debug and
		/// Release builds.
		/// </para>
		/// </remarks>
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060003BE RID: 958 RVA: 0x0000CCBA File Offset: 0x0000AEBA
		public LocationInfo LocationInformation
		{
			get
			{
				if (this.m_data.LocationInfo == null && this.m_cacheUpdatable)
				{
					this.m_data.LocationInfo = new LocationInfo(this.m_callerStackBoundaryDeclaringType);
				}
				return this.m_data.LocationInfo;
			}
		}

		/// <summary>
		/// Gets the message object used to initialize this event.
		/// </summary>
		/// <value>
		/// The message object used to initialize this event.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets the message object used to initialize this event.
		/// Note that this event may not have a valid message object.
		/// If the event is serialized the message object will not 
		/// be transferred. To get the text of the message the
		/// <see cref="P:log4net.Core.LoggingEvent.RenderedMessage" /> property must be used 
		/// not this property.
		/// </para>
		/// <para>
		/// If there is no defined message object for this event then
		/// null will be returned.
		/// </para>
		/// </remarks>
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060003BF RID: 959 RVA: 0x0000CCF2 File Offset: 0x0000AEF2
		public object MessageObject
		{
			get
			{
				return this.m_message;
			}
		}

		/// <summary>
		/// Gets the exception object used to initialize this event.
		/// </summary>
		/// <value>
		/// The exception object used to initialize this event.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets the exception object used to initialize this event.
		/// Note that this event may not have a valid exception object.
		/// If the event is serialized the exception object will not 
		/// be transferred. To get the text of the exception the
		/// <see cref="M:log4net.Core.LoggingEvent.GetExceptionString" /> method must be used 
		/// not this property.
		/// </para>
		/// <para>
		/// If there is no defined exception object for this event then
		/// null will be returned.
		/// </para>
		/// </remarks>
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x0000CCFA File Offset: 0x0000AEFA
		public Exception ExceptionObject
		{
			get
			{
				return this.m_thrownException;
			}
		}

		/// <summary>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> that this event was created in.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> that this event was created in.
		/// </para>
		/// </remarks>
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x0000CD02 File Offset: 0x0000AF02
		public ILoggerRepository Repository
		{
			get
			{
				return this.m_repository;
			}
		}

		/// <summary>
		/// Ensure that the repository is set.
		/// </summary>
		/// <param name="repository">the value for the repository</param>
		// Token: 0x060003C2 RID: 962 RVA: 0x0000CD0A File Offset: 0x0000AF0A
		internal void EnsureRepository(ILoggerRepository repository)
		{
			if (repository != null)
			{
				this.m_repository = repository;
			}
		}

		/// <summary>
		/// Gets the message, rendered through the <see cref="P:log4net.Repository.ILoggerRepository.RendererMap" />.
		/// </summary>
		/// <value>
		/// The message rendered through the <see cref="P:log4net.Repository.ILoggerRepository.RendererMap" />.
		/// </value>
		/// <remarks>
		/// <para>
		/// The collected information is cached for future use.
		/// </para>
		/// </remarks>
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x0000CD18 File Offset: 0x0000AF18
		public string RenderedMessage
		{
			get
			{
				if (this.m_data.Message == null && this.m_cacheUpdatable)
				{
					if (this.m_message == null)
					{
						this.m_data.Message = "";
					}
					else if (this.m_message is string)
					{
						this.m_data.Message = this.m_message as string;
					}
					else if (this.m_repository != null)
					{
						this.m_data.Message = this.m_repository.RendererMap.FindAndRender(this.m_message);
					}
					else
					{
						this.m_data.Message = this.m_message.ToString();
					}
				}
				return this.m_data.Message;
			}
		}

		/// <summary>
		/// Write the rendered message to a TextWriter
		/// </summary>
		/// <param name="writer">the writer to write the message to</param>
		/// <remarks>
		/// <para>
		/// Unlike the <see cref="P:log4net.Core.LoggingEvent.RenderedMessage" /> property this method
		/// does store the message data in the internal cache. Therefore 
		/// if called only once this method should be faster than the
		/// <see cref="P:log4net.Core.LoggingEvent.RenderedMessage" /> property, however if the message is
		/// to be accessed multiple times then the property will be more efficient.
		/// </para>
		/// </remarks>
		// Token: 0x060003C4 RID: 964 RVA: 0x0000CDCC File Offset: 0x0000AFCC
		public void WriteRenderedMessage(TextWriter writer)
		{
			if (this.m_data.Message != null)
			{
				writer.Write(this.m_data.Message);
				return;
			}
			if (this.m_message != null)
			{
				if (this.m_message is string)
				{
					writer.Write(this.m_message as string);
					return;
				}
				if (this.m_repository != null)
				{
					this.m_repository.RendererMap.FindAndRender(this.m_message, writer);
					return;
				}
				writer.Write(this.m_message.ToString());
			}
		}

		/// <summary>
		/// Gets the name of the current thread.  
		/// </summary>
		/// <value>
		/// The name of the current thread, or the thread ID when 
		/// the name is not available.
		/// </value>
		/// <remarks>
		/// <para>
		/// The collected information is cached for future use.
		/// </para>
		/// </remarks>
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x0000CE50 File Offset: 0x0000B050
		public string ThreadName
		{
			get
			{
				if (this.m_data.ThreadName == null && this.m_cacheUpdatable)
				{
					this.m_data.ThreadName = Thread.CurrentThread.Name;
					if (this.m_data.ThreadName != null)
					{
						if (this.m_data.ThreadName.Length != 0)
						{
							goto IL_00A2;
						}
					}
					try
					{
						this.m_data.ThreadName = SystemInfo.CurrentThreadId.ToString(NumberFormatInfo.InvariantInfo);
					}
					catch (SecurityException)
					{
						LogLog.Debug(LoggingEvent.declaringType, "Security exception while trying to get current thread ID. Error Ignored. Empty thread name.");
						this.m_data.ThreadName = Thread.CurrentThread.GetHashCode().ToString(CultureInfo.InvariantCulture);
					}
				}
				IL_00A2:
				return this.m_data.ThreadName;
			}
		}

		/// <summary>
		/// Gets the name of the current user.
		/// </summary>
		/// <value>
		/// The name of the current user, or <c>NOT AVAILABLE</c> when the 
		/// underlying runtime has no support for retrieving the name of the 
		/// current user.
		/// </value>
		/// <remarks>
		/// <para>
		/// Calls <c>WindowsIdentity.GetCurrent().Name</c> to get the name of
		/// the current windows user.
		/// </para>
		/// <para>
		/// To improve performance, we could cache the string representation of 
		/// the name, and reuse that as long as the identity stayed constant.  
		/// Once the identity changed, we would need to re-assign and re-render 
		/// the string.
		/// </para>
		/// <para>
		/// However, the <c>WindowsIdentity.GetCurrent()</c> call seems to 
		/// return different objects every time, so the current implementation 
		/// doesn't do this type of caching.
		/// </para>
		/// <para>
		/// Timing for these operations:
		/// </para>
		/// <list type="table">
		///   <listheader>
		///     <term>Method</term>
		///     <description>Results</description>
		///   </listheader>
		///   <item>
		///     <term><c>WindowsIdentity.GetCurrent()</c></term>
		///     <description>10000 loops, 00:00:00.2031250 seconds</description>
		///   </item>
		///   <item>
		///     <term><c>WindowsIdentity.GetCurrent().Name</c></term>
		///     <description>10000 loops, 00:00:08.0468750 seconds</description>
		///   </item>
		/// </list>
		/// <para>
		/// This means we could speed things up almost 40 times by caching the 
		/// value of the <c>WindowsIdentity.GetCurrent().Name</c> property, since 
		/// this takes (8.04-0.20) = 7.84375 seconds.
		/// </para>
		/// </remarks>
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0000CF1C File Offset: 0x0000B11C
		public string UserName
		{
			get
			{
				if (this.m_data.UserName == null && this.m_cacheUpdatable)
				{
					try
					{
						WindowsIdentity current = WindowsIdentity.GetCurrent();
						if (current != null && current.Name != null)
						{
							this.m_data.UserName = current.Name;
						}
						else
						{
							this.m_data.UserName = "";
						}
					}
					catch (SecurityException)
					{
						LogLog.Debug(LoggingEvent.declaringType, "Security exception while trying to get current windows identity. Error Ignored. Empty user name.");
						this.m_data.UserName = "";
					}
				}
				return this.m_data.UserName;
			}
		}

		/// <summary>
		/// Gets the identity of the current thread principal.
		/// </summary>
		/// <value>
		/// The string name of the identity of the current thread principal.
		/// </value>
		/// <remarks>
		/// <para>
		/// Calls <c>System.Threading.Thread.CurrentPrincipal.Identity.Name</c> to get
		/// the name of the current thread principal.
		/// </para>
		/// </remarks>
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0000CFB4 File Offset: 0x0000B1B4
		public string Identity
		{
			get
			{
				if (this.m_data.Identity == null && this.m_cacheUpdatable)
				{
					try
					{
						if (Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity != null && Thread.CurrentPrincipal.Identity.Name != null)
						{
							this.m_data.Identity = Thread.CurrentPrincipal.Identity.Name;
						}
						else
						{
							this.m_data.Identity = "";
						}
					}
					catch (ObjectDisposedException)
					{
						LogLog.Debug(LoggingEvent.declaringType, "Object disposed exception while trying to get current thread principal. Error Ignored. Empty identity name.");
						this.m_data.Identity = "";
					}
					catch (SecurityException)
					{
						LogLog.Debug(LoggingEvent.declaringType, "Security exception while trying to get current thread principal. Error Ignored. Empty identity name.");
						this.m_data.Identity = "";
					}
				}
				return this.m_data.Identity;
			}
		}

		/// <summary>
		/// Gets the AppDomain friendly name.
		/// </summary>
		/// <value>
		/// The AppDomain friendly name.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets the AppDomain friendly name.
		/// </para>
		/// </remarks>
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x0000D09C File Offset: 0x0000B29C
		public string Domain
		{
			get
			{
				if (this.m_data.Domain == null && this.m_cacheUpdatable)
				{
					this.m_data.Domain = SystemInfo.ApplicationFriendlyName;
				}
				return this.m_data.Domain;
			}
		}

		/// <summary>
		/// Additional event specific properties.
		/// </summary>
		/// <value>
		/// Additional event specific properties.
		/// </value>
		/// <remarks>
		/// <para>
		/// A logger or an appender may attach additional
		/// properties to specific events. These properties
		/// have a string key and an object value.
		/// </para>
		/// <para>
		/// This property is for events that have been added directly to
		/// this event. The aggregate properties (which include these
		/// event properties) can be retrieved using <see cref="M:log4net.Core.LoggingEvent.LookupProperty(System.String)" />
		/// and <see cref="M:log4net.Core.LoggingEvent.GetProperties" />.
		/// </para>
		/// <para>
		/// Once the properties have been fixed <see cref="P:log4net.Core.LoggingEvent.Fix" /> this property
		/// returns the combined cached properties. This ensures that updates to
		/// this property are always reflected in the underlying storage. When
		/// returning the combined properties there may be more keys in the
		/// Dictionary than expected.
		/// </para>
		/// </remarks>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x0000D0CE File Offset: 0x0000B2CE
		public PropertiesDictionary Properties
		{
			get
			{
				if (this.m_data.Properties != null)
				{
					return this.m_data.Properties;
				}
				if (this.m_eventProperties == null)
				{
					this.m_eventProperties = new PropertiesDictionary();
				}
				return this.m_eventProperties;
			}
		}

		/// <summary>
		/// The fixed fields in this event
		/// </summary>
		/// <value>
		/// The set of fields that are fixed in this event
		/// </value>
		/// <remarks>
		/// <para>
		/// Fields will not be fixed if they have previously been fixed.
		/// It is not possible to 'unfix' a field.
		/// </para>
		/// </remarks>
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0000D102 File Offset: 0x0000B302
		// (set) Token: 0x060003CB RID: 971 RVA: 0x0000D10A File Offset: 0x0000B30A
		public FixFlags Fix
		{
			get
			{
				return this.m_fixFlags;
			}
			set
			{
				this.FixVolatileData(value);
			}
		}

		/// <summary>
		/// Serializes this object into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> provided.
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="context">The destination for this serialization.</param>
		/// <remarks>
		/// <para>
		/// The data in this event must be fixed before it can be serialized.
		/// </para>
		/// <para>
		/// The <see cref="M:FixVolatileData()" /> method must be called during the
		/// <see cref="M:log4net.Appender.IAppender.DoAppend(log4net.Core.LoggingEvent)" /> method call if this event 
		/// is to be used outside that method.
		/// </para>
		/// </remarks>
		// Token: 0x060003CC RID: 972 RVA: 0x0000D114 File Offset: 0x0000B314
		[SecurityCritical]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("LoggerName", this.m_data.LoggerName);
			info.AddValue("Level", this.m_data.Level);
			info.AddValue("Message", this.m_data.Message);
			info.AddValue("ThreadName", this.m_data.ThreadName);
			info.AddValue("TimeStamp", this.m_data.TimeStamp);
			info.AddValue("LocationInfo", this.m_data.LocationInfo);
			info.AddValue("UserName", this.m_data.UserName);
			info.AddValue("ExceptionString", this.m_data.ExceptionString);
			info.AddValue("Properties", this.m_data.Properties);
			info.AddValue("Domain", this.m_data.Domain);
			info.AddValue("Identity", this.m_data.Identity);
		}

		/// <summary>
		/// Gets the portable data for this <see cref="T:log4net.Core.LoggingEvent" />.
		/// </summary>
		/// <returns>The <see cref="T:log4net.Core.LoggingEventData" /> for this event.</returns>
		/// <remarks>
		/// <para>
		/// A new <see cref="T:log4net.Core.LoggingEvent" /> can be constructed using a
		/// <see cref="T:log4net.Core.LoggingEventData" /> instance.
		/// </para>
		/// <para>
		/// Does a <see cref="F:log4net.Core.FixFlags.Partial" /> fix of the data
		/// in the logging event before returning the event data.
		/// </para>
		/// </remarks>
		// Token: 0x060003CD RID: 973 RVA: 0x0000D213 File Offset: 0x0000B413
		public LoggingEventData GetLoggingEventData()
		{
			return this.GetLoggingEventData(FixFlags.Partial);
		}

		/// <summary>
		/// Gets the portable data for this <see cref="T:log4net.Core.LoggingEvent" />.
		/// </summary>
		/// <param name="fixFlags">The set of data to ensure is fixed in the LoggingEventData</param>
		/// <returns>The <see cref="T:log4net.Core.LoggingEventData" /> for this event.</returns>
		/// <remarks>
		/// <para>
		/// A new <see cref="T:log4net.Core.LoggingEvent" /> can be constructed using a
		/// <see cref="T:log4net.Core.LoggingEventData" /> instance.
		/// </para>
		/// </remarks>
		// Token: 0x060003CE RID: 974 RVA: 0x0000D220 File Offset: 0x0000B420
		public LoggingEventData GetLoggingEventData(FixFlags fixFlags)
		{
			this.Fix = fixFlags;
			return this.m_data;
		}

		/// <summary>
		/// Returns this event's exception's rendered using the 
		/// <see cref="P:log4net.Repository.ILoggerRepository.RendererMap" />.
		/// </summary>
		/// <returns>
		/// This event's exception's rendered using the <see cref="P:log4net.Repository.ILoggerRepository.RendererMap" />.
		/// </returns>
		/// <remarks>
		/// <para>
		/// <b>Obsolete. Use <see cref="M:log4net.Core.LoggingEvent.GetExceptionString" /> instead.</b>
		/// </para>
		/// </remarks>
		// Token: 0x060003CF RID: 975 RVA: 0x0000D22F File Offset: 0x0000B42F
		[Obsolete("Use GetExceptionString instead")]
		public string GetExceptionStrRep()
		{
			return this.GetExceptionString();
		}

		/// <summary>
		/// Returns this event's exception's rendered using the 
		/// <see cref="P:log4net.Repository.ILoggerRepository.RendererMap" />.
		/// </summary>
		/// <returns>
		/// This event's exception's rendered using the <see cref="P:log4net.Repository.ILoggerRepository.RendererMap" />.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Returns this event's exception's rendered using the 
		/// <see cref="P:log4net.Repository.ILoggerRepository.RendererMap" />.
		/// </para>
		/// </remarks>
		// Token: 0x060003D0 RID: 976 RVA: 0x0000D238 File Offset: 0x0000B438
		public string GetExceptionString()
		{
			if (this.m_data.ExceptionString == null && this.m_cacheUpdatable)
			{
				if (this.m_thrownException != null)
				{
					if (this.m_repository != null)
					{
						this.m_data.ExceptionString = this.m_repository.RendererMap.FindAndRender(this.m_thrownException);
					}
					else
					{
						this.m_data.ExceptionString = this.m_thrownException.ToString();
					}
				}
				else
				{
					this.m_data.ExceptionString = "";
				}
			}
			return this.m_data.ExceptionString;
		}

		/// <summary>
		/// Fix instance fields that hold volatile data.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Some of the values in instances of <see cref="T:log4net.Core.LoggingEvent" />
		/// are considered volatile, that is the values are correct at the
		/// time the event is delivered to appenders, but will not be consistent
		/// at any time afterwards. If an event is to be stored and then processed
		/// at a later time these volatile values must be fixed by calling
		/// <see cref="M:FixVolatileData()" />. There is a performance penalty
		/// incurred by calling <see cref="M:FixVolatileData()" /> but it
		/// is essential to maintaining data consistency.
		/// </para>
		/// <para>
		/// Calling <see cref="M:FixVolatileData()" /> is equivalent to
		/// calling <see cref="M:FixVolatileData(bool)" /> passing the parameter
		/// <c>false</c>.
		/// </para>
		/// <para>
		/// See <see cref="M:FixVolatileData(bool)" /> for more
		/// information.
		/// </para>
		/// </remarks>
		// Token: 0x060003D1 RID: 977 RVA: 0x0000D2C0 File Offset: 0x0000B4C0
		[Obsolete("Use Fix property")]
		public void FixVolatileData()
		{
			this.Fix = FixFlags.All;
		}

		/// <summary>
		/// Fixes instance fields that hold volatile data.
		/// </summary>
		/// <param name="fastButLoose">Set to <c>true</c> to not fix data that takes a long time to fix.</param>
		/// <remarks>
		/// <para>
		/// Some of the values in instances of <see cref="T:log4net.Core.LoggingEvent" />
		/// are considered volatile, that is the values are correct at the
		/// time the event is delivered to appenders, but will not be consistent
		/// at any time afterwards. If an event is to be stored and then processed
		/// at a later time these volatile values must be fixed by calling
		/// <see cref="M:FixVolatileData()" />. There is a performance penalty
		/// for incurred by calling <see cref="M:FixVolatileData()" /> but it
		/// is essential to maintaining data consistency.
		/// </para>
		/// <para>
		/// The <paramref name="fastButLoose" /> param controls the data that
		/// is fixed. Some of the data that can be fixed takes a long time to 
		/// generate, therefore if you do not require those settings to be fixed
		/// they can be ignored by setting the <paramref name="fastButLoose" /> param
		/// to <c>true</c>. This setting will ignore the <see cref="P:log4net.Core.LoggingEvent.LocationInformation" />
		/// and <see cref="P:log4net.Core.LoggingEvent.UserName" /> settings.
		/// </para>
		/// <para>
		/// Set <paramref name="fastButLoose" /> to <c>false</c> to ensure that all 
		/// settings are fixed.
		/// </para>
		/// </remarks>
		// Token: 0x060003D2 RID: 978 RVA: 0x0000D2CD File Offset: 0x0000B4CD
		[Obsolete("Use Fix property")]
		public void FixVolatileData(bool fastButLoose)
		{
			if (fastButLoose)
			{
				this.Fix = FixFlags.Partial;
				return;
			}
			this.Fix = FixFlags.All;
		}

		/// <summary>
		/// Fix the fields specified by the <see cref="T:log4net.Core.FixFlags" /> parameter
		/// </summary>
		/// <param name="flags">the fields to fix</param>
		/// <remarks>
		/// <para>
		/// Only fields specified in the <paramref name="flags" /> will be fixed.
		/// Fields will not be fixed if they have previously been fixed.
		/// It is not possible to 'unfix' a field.
		/// </para>
		/// </remarks>
		// Token: 0x060003D3 RID: 979 RVA: 0x0000D2EC File Offset: 0x0000B4EC
		protected void FixVolatileData(FixFlags flags)
		{
			this.m_cacheUpdatable = true;
			FixFlags fixFlags = (flags ^ this.m_fixFlags) & flags;
			if (fixFlags > FixFlags.None)
			{
				if ((fixFlags & FixFlags.Message) != FixFlags.None)
				{
					object obj = this.RenderedMessage;
					this.m_fixFlags |= FixFlags.Message;
				}
				if ((fixFlags & FixFlags.ThreadName) != FixFlags.None)
				{
					object obj = this.ThreadName;
					this.m_fixFlags |= FixFlags.ThreadName;
				}
				if ((fixFlags & FixFlags.LocationInfo) != FixFlags.None)
				{
					object obj = this.LocationInformation;
					this.m_fixFlags |= FixFlags.LocationInfo;
				}
				if ((fixFlags & FixFlags.UserName) != FixFlags.None)
				{
					object obj = this.UserName;
					this.m_fixFlags |= FixFlags.UserName;
				}
				if ((fixFlags & FixFlags.Domain) != FixFlags.None)
				{
					object obj = this.Domain;
					this.m_fixFlags |= FixFlags.Domain;
				}
				if ((fixFlags & FixFlags.Identity) != FixFlags.None)
				{
					object obj = this.Identity;
					this.m_fixFlags |= FixFlags.Identity;
				}
				if ((fixFlags & FixFlags.Exception) != FixFlags.None)
				{
					object obj = this.GetExceptionString();
					this.m_fixFlags |= FixFlags.Exception;
				}
				if ((fixFlags & FixFlags.Properties) != FixFlags.None)
				{
					this.CacheProperties();
					this.m_fixFlags |= FixFlags.Properties;
				}
			}
			this.m_cacheUpdatable = false;
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0000D40C File Offset: 0x0000B60C
		private void CreateCompositeProperties()
		{
			CompositeProperties compositeProperties = new CompositeProperties();
			if (this.m_eventProperties != null)
			{
				compositeProperties.Add(this.m_eventProperties);
			}
			PropertiesDictionary properties = LogicalThreadContext.Properties.GetProperties(false);
			if (properties != null)
			{
				compositeProperties.Add(properties);
			}
			PropertiesDictionary properties2 = ThreadContext.Properties.GetProperties(false);
			if (properties2 != null)
			{
				compositeProperties.Add(properties2);
			}
			PropertiesDictionary propertiesDictionary = new PropertiesDictionary();
			propertiesDictionary["log4net:UserName"] = this.UserName;
			propertiesDictionary["log4net:Identity"] = this.Identity;
			compositeProperties.Add(propertiesDictionary);
			compositeProperties.Add(GlobalContext.Properties.GetReadOnlyProperties());
			this.m_compositeProperties = compositeProperties;
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0000D4A8 File Offset: 0x0000B6A8
		private void CacheProperties()
		{
			if (this.m_data.Properties == null && this.m_cacheUpdatable)
			{
				if (this.m_compositeProperties == null)
				{
					this.CreateCompositeProperties();
				}
				PropertiesDictionary propertiesDictionary = this.m_compositeProperties.Flatten();
				PropertiesDictionary propertiesDictionary2 = new PropertiesDictionary();
				foreach (object obj in ((IEnumerable)propertiesDictionary))
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string text = dictionaryEntry.Key as string;
					if (text != null)
					{
						object obj2 = dictionaryEntry.Value;
						IFixingRequired fixingRequired = obj2 as IFixingRequired;
						if (fixingRequired != null)
						{
							obj2 = fixingRequired.GetFixedObject();
						}
						if (obj2 != null)
						{
							propertiesDictionary2[text] = obj2;
						}
					}
				}
				this.m_data.Properties = propertiesDictionary2;
			}
		}

		/// <summary>
		/// Lookup a composite property in this event
		/// </summary>
		/// <param name="key">the key for the property to lookup</param>
		/// <returns>the value for the property</returns>
		/// <remarks>
		/// <para>
		/// This event has composite properties that combine together properties from
		/// several different contexts in the following order:
		/// <list type="definition">
		/// 	<item>
		/// 		<term>this events properties</term>
		/// 		<description>
		/// 		This event has <see cref="P:log4net.Core.LoggingEvent.Properties" /> that can be set. These 
		/// 		properties are specific to this event only.
		/// 		</description>
		/// 	</item>
		/// 	<item>
		/// 		<term>the thread properties</term>
		/// 		<description>
		/// 		The <see cref="P:log4net.ThreadContext.Properties" /> that are set on the current
		/// 		thread. These properties are shared by all events logged on this thread.
		/// 		</description>
		/// 	</item>
		/// 	<item>
		/// 		<term>the global properties</term>
		/// 		<description>
		/// 		The <see cref="P:log4net.GlobalContext.Properties" /> that are set globally. These 
		/// 		properties are shared by all the threads in the AppDomain.
		/// 		</description>
		/// 	</item>
		/// </list>
		/// </para>
		/// </remarks>
		// Token: 0x060003D6 RID: 982 RVA: 0x0000D580 File Offset: 0x0000B780
		public object LookupProperty(string key)
		{
			if (this.m_data.Properties != null)
			{
				return this.m_data.Properties[key];
			}
			if (this.m_compositeProperties == null)
			{
				this.CreateCompositeProperties();
			}
			return this.m_compositeProperties[key];
		}

		/// <summary>
		/// Get all the composite properties in this event
		/// </summary>
		/// <returns>the <see cref="T:log4net.Util.PropertiesDictionary" /> containing all the properties</returns>
		/// <remarks>
		/// <para>
		/// See <see cref="M:log4net.Core.LoggingEvent.LookupProperty(System.String)" /> for details of the composite properties 
		/// stored by the event.
		/// </para>
		/// <para>
		/// This method returns a single <see cref="T:log4net.Util.PropertiesDictionary" /> containing all the
		/// properties defined for this event.
		/// </para>
		/// </remarks>
		// Token: 0x060003D7 RID: 983 RVA: 0x0000D5BB File Offset: 0x0000B7BB
		public PropertiesDictionary GetProperties()
		{
			if (this.m_data.Properties != null)
			{
				return this.m_data.Properties;
			}
			if (this.m_compositeProperties == null)
			{
				this.CreateCompositeProperties();
			}
			return this.m_compositeProperties.Flatten();
		}

		/// <summary>
		/// The key into the Properties map for the host name value.
		/// </summary>
		// Token: 0x040001B5 RID: 437
		public const string HostNameProperty = "log4net:HostName";

		/// <summary>
		/// The key into the Properties map for the thread identity value.
		/// </summary>
		// Token: 0x040001B6 RID: 438
		public const string IdentityProperty = "log4net:Identity";

		/// <summary>
		/// The key into the Properties map for the user name value.
		/// </summary>
		// Token: 0x040001B7 RID: 439
		public const string UserNameProperty = "log4net:UserName";

		// Token: 0x040001B8 RID: 440
		private static readonly Type declaringType = typeof(LoggingEvent);

		/// <summary>
		/// The internal logging event data.
		/// </summary>
		// Token: 0x040001B9 RID: 441
		private LoggingEventData m_data;

		/// <summary>
		/// The internal logging event data.
		/// </summary>
		// Token: 0x040001BA RID: 442
		private CompositeProperties m_compositeProperties;

		/// <summary>
		/// The internal logging event data.
		/// </summary>
		// Token: 0x040001BB RID: 443
		private PropertiesDictionary m_eventProperties;

		/// <summary>
		/// The fully qualified Type of the calling 
		/// logger class in the stack frame (i.e. the declaring type of the method).
		/// </summary>
		// Token: 0x040001BC RID: 444
		private readonly Type m_callerStackBoundaryDeclaringType;

		/// <summary>
		/// The application supplied message of logging event.
		/// </summary>
		// Token: 0x040001BD RID: 445
		private readonly object m_message;

		/// <summary>
		/// The exception that was thrown.
		/// </summary>
		/// <remarks>
		/// This is not serialized. The string representation
		/// is serialized instead.
		/// </remarks>
		// Token: 0x040001BE RID: 446
		private readonly Exception m_thrownException;

		/// <summary>
		/// The repository that generated the logging event
		/// </summary>
		/// <remarks>
		/// This is not serialized.
		/// </remarks>
		// Token: 0x040001BF RID: 447
		private ILoggerRepository m_repository;

		/// <summary>
		/// The fix state for this event
		/// </summary>
		/// <remarks>
		/// These flags indicate which fields have been fixed.
		/// Not serialized.
		/// </remarks>
		// Token: 0x040001C0 RID: 448
		private FixFlags m_fixFlags;

		/// <summary>
		/// Indicated that the internal cache is updateable (ie not fixed)
		/// </summary>
		/// <remarks>
		/// This is a seperate flag to m_fixFlags as it allows incrementel fixing and simpler
		/// changes in the caching strategy.
		/// </remarks>
		// Token: 0x040001C1 RID: 449
		private bool m_cacheUpdatable = true;
	}
}
