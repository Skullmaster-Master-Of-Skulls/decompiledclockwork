using System;
using System.Runtime.Remoting;
using System.Security;
using log4net.Appender;
using log4net.Core;
using log4net.Repository;
using log4net.Util;

namespace log4net.Plugin
{
	/// <summary>
	/// Plugin that listens for events from the <see cref="T:log4net.Appender.RemotingAppender" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// This plugin publishes an instance of <see cref="T:log4net.Appender.RemotingAppender.IRemoteLoggingSink" /> 
	/// on a specified <see cref="P:log4net.Plugin.RemoteLoggingServerPlugin.SinkUri" />. This listens for logging events delivered from
	/// a remote <see cref="T:log4net.Appender.RemotingAppender" />.
	/// </para>
	/// <para>
	/// When an event is received it is relogged within the attached repository
	/// as if it had been raised locally.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000C1 RID: 193
	public class RemoteLoggingServerPlugin : PluginSkeleton
	{
		/// <summary>
		/// Default constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Plugin.RemoteLoggingServerPlugin" /> class.
		/// </para>
		/// <para>
		/// The <see cref="P:log4net.Plugin.RemoteLoggingServerPlugin.SinkUri" /> property must be set.
		/// </para>
		/// </remarks>
		// Token: 0x06000598 RID: 1432 RVA: 0x00011750 File Offset: 0x0000F950
		public RemoteLoggingServerPlugin()
			: base("RemoteLoggingServerPlugin:Unset URI")
		{
		}

		/// <summary>
		/// Construct with sink Uri.
		/// </summary>
		/// <param name="sinkUri">The name to publish the sink under in the remoting infrastructure. 
		/// See <see cref="P:log4net.Plugin.RemoteLoggingServerPlugin.SinkUri" /> for more details.</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Plugin.RemoteLoggingServerPlugin" /> class
		/// with specified name.
		/// </para>
		/// </remarks>
		// Token: 0x06000599 RID: 1433 RVA: 0x0001175D File Offset: 0x0000F95D
		public RemoteLoggingServerPlugin(string sinkUri)
			: base("RemoteLoggingServerPlugin:" + sinkUri)
		{
			this.m_sinkUri = sinkUri;
		}

		/// <summary>
		/// Gets or sets the URI of this sink.
		/// </summary>
		/// <value>
		/// The URI of this sink.
		/// </value>
		/// <remarks>
		/// <para>
		/// This is the name under which the object is marshaled.
		/// <see cref="M:RemotingServices.Marshal(MarshalByRefObject,String,Type)" />
		/// </para>
		/// </remarks>
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x00011777 File Offset: 0x0000F977
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x0001177F File Offset: 0x0000F97F
		public virtual string SinkUri
		{
			get
			{
				return this.m_sinkUri;
			}
			set
			{
				this.m_sinkUri = value;
			}
		}

		/// <summary>
		/// Attaches this plugin to a <see cref="T:log4net.Repository.ILoggerRepository" />.
		/// </summary>
		/// <param name="repository">The <see cref="T:log4net.Repository.ILoggerRepository" /> that this plugin should be attached to.</param>
		/// <remarks>
		/// <para>
		/// A plugin may only be attached to a single repository.
		/// </para>
		/// <para>
		/// This method is called when the plugin is attached to the repository.
		/// </para>
		/// </remarks>
		// Token: 0x0600059C RID: 1436 RVA: 0x00011788 File Offset: 0x0000F988
		[SecuritySafeCritical]
		public override void Attach(ILoggerRepository repository)
		{
			base.Attach(repository);
			this.m_sink = new RemoteLoggingServerPlugin.RemoteLoggingSinkImpl(repository);
			try
			{
				RemotingServices.Marshal(this.m_sink, this.m_sinkUri, typeof(RemotingAppender.IRemoteLoggingSink));
			}
			catch (Exception ex)
			{
				LogLog.Error(RemoteLoggingServerPlugin.declaringType, "Failed to Marshal remoting sink", ex);
			}
		}

		/// <summary>
		/// Is called when the plugin is to shutdown.
		/// </summary>
		/// <remarks>
		/// <para>
		/// When the plugin is shutdown the remote logging
		/// sink is disconnected.
		/// </para>
		/// </remarks>
		// Token: 0x0600059D RID: 1437 RVA: 0x000117EC File Offset: 0x0000F9EC
		[SecuritySafeCritical]
		public override void Shutdown()
		{
			RemotingServices.Disconnect(this.m_sink);
			this.m_sink = null;
			base.Shutdown();
		}

		// Token: 0x04000247 RID: 583
		private RemoteLoggingServerPlugin.RemoteLoggingSinkImpl m_sink;

		// Token: 0x04000248 RID: 584
		private string m_sinkUri;

		/// <summary>
		/// The fully qualified type of the RemoteLoggingServerPlugin class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x04000249 RID: 585
		private static readonly Type declaringType = typeof(RemoteLoggingServerPlugin);

		/// <summary>
		/// Delivers <see cref="T:log4net.Core.LoggingEvent" /> objects to a remote sink.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Internal class used to listen for logging events
		/// and deliver them to the local repository.
		/// </para>
		/// </remarks>
		// Token: 0x020000C2 RID: 194
		private class RemoteLoggingSinkImpl : MarshalByRefObject, RemotingAppender.IRemoteLoggingSink
		{
			/// <summary>
			/// Constructor
			/// </summary>
			/// <param name="repository">The repository to log to.</param>
			/// <remarks>
			/// <para>
			/// Initializes a new instance of the <see cref="T:log4net.Plugin.RemoteLoggingServerPlugin.RemoteLoggingSinkImpl" /> for the
			/// specified <see cref="T:log4net.Repository.ILoggerRepository" />.
			/// </para>
			/// </remarks>
			// Token: 0x0600059F RID: 1439 RVA: 0x00011818 File Offset: 0x0000FA18
			public RemoteLoggingSinkImpl(ILoggerRepository repository)
			{
				this.m_repository = repository;
			}

			/// <summary>
			/// Logs the events to the repository.
			/// </summary>
			/// <param name="events">The events to log.</param>
			/// <remarks>
			/// <para>
			/// The events passed are logged to the <see cref="T:log4net.Repository.ILoggerRepository" />
			/// </para>
			/// </remarks>
			// Token: 0x060005A0 RID: 1440 RVA: 0x00011828 File Offset: 0x0000FA28
			public void LogEvents(LoggingEvent[] events)
			{
				if (events != null)
				{
					foreach (LoggingEvent loggingEvent in events)
					{
						if (loggingEvent != null)
						{
							this.m_repository.Log(loggingEvent);
						}
					}
				}
			}

			/// <summary>
			/// Obtains a lifetime service object to control the lifetime 
			/// policy for this instance.
			/// </summary>
			/// <returns><c>null</c> to indicate that this instance should live forever.</returns>
			/// <remarks>
			/// <para>
			/// Obtains a lifetime service object to control the lifetime 
			/// policy for this instance. This object should live forever
			/// therefore this implementation returns <c>null</c>.
			/// </para>
			/// </remarks>
			// Token: 0x060005A1 RID: 1441 RVA: 0x0001185B File Offset: 0x0000FA5B
			[SecurityCritical]
			public override object InitializeLifetimeService()
			{
				return null;
			}

			/// <summary>
			/// The underlying <see cref="T:log4net.Repository.ILoggerRepository" /> that events should
			/// be logged to.
			/// </summary>
			// Token: 0x0400024A RID: 586
			private readonly ILoggerRepository m_repository;
		}
	}
}
