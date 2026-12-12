using System;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	/// <summary>
	/// This appender forwards logging events to attached appenders.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The forwarding appender can be used to specify different thresholds
	/// and filters for the same appender at different locations within the hierarchy.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x0200002A RID: 42
	public class ForwardingAppender : AppenderSkeleton, IAppenderAttachable
	{
		/// <summary>
		/// Closes the appender and releases resources.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Releases any resources allocated within the appender such as file handles, 
		/// network connections, etc.
		/// </para>
		/// <para>
		/// It is a programming error to append to a closed appender.
		/// </para>
		/// </remarks>
		// Token: 0x06000193 RID: 403 RVA: 0x00005A18 File Offset: 0x00003C18
		protected override void OnClose()
		{
			lock (this)
			{
				if (this.m_appenderAttachedImpl != null)
				{
					this.m_appenderAttachedImpl.RemoveAllAppenders();
				}
			}
		}

		/// <summary>
		/// Forward the logging event to the attached appenders 
		/// </summary>
		/// <param name="loggingEvent">The event to log.</param>
		/// <remarks>
		/// <para>
		/// Delivers the logging event to all the attached appenders.
		/// </para>
		/// </remarks>
		// Token: 0x06000194 RID: 404 RVA: 0x00005A60 File Offset: 0x00003C60
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (this.m_appenderAttachedImpl != null)
			{
				this.m_appenderAttachedImpl.AppendLoopOnAppenders(loggingEvent);
			}
		}

		/// <summary>
		/// Forward the logging events to the attached appenders 
		/// </summary>
		/// <param name="loggingEvents">The array of events to log.</param>
		/// <remarks>
		/// <para>
		/// Delivers the logging events to all the attached appenders.
		/// </para>
		/// </remarks>
		// Token: 0x06000195 RID: 405 RVA: 0x00005A77 File Offset: 0x00003C77
		protected override void Append(LoggingEvent[] loggingEvents)
		{
			if (this.m_appenderAttachedImpl != null)
			{
				this.m_appenderAttachedImpl.AppendLoopOnAppenders(loggingEvents);
			}
		}

		/// <summary>
		/// Adds an <see cref="T:log4net.Appender.IAppender" /> to the list of appenders of this
		/// instance.
		/// </summary>
		/// <param name="newAppender">The <see cref="T:log4net.Appender.IAppender" /> to add to this appender.</param>
		/// <remarks>
		/// <para>
		/// If the specified <see cref="T:log4net.Appender.IAppender" /> is already in the list of
		/// appenders, then it won't be added again.
		/// </para>
		/// </remarks>
		// Token: 0x06000196 RID: 406 RVA: 0x00005A90 File Offset: 0x00003C90
		public virtual void AddAppender(IAppender newAppender)
		{
			if (newAppender == null)
			{
				throw new ArgumentNullException("newAppender");
			}
			lock (this)
			{
				if (this.m_appenderAttachedImpl == null)
				{
					this.m_appenderAttachedImpl = new AppenderAttachedImpl();
				}
				this.m_appenderAttachedImpl.AddAppender(newAppender);
			}
		}

		/// <summary>
		/// Gets the appenders contained in this appender as an 
		/// <see cref="T:System.Collections.ICollection" />.
		/// </summary>
		/// <remarks>
		/// If no appenders can be found, then an <see cref="T:log4net.Util.EmptyCollection" /> 
		/// is returned.
		/// </remarks>
		/// <returns>
		/// A collection of the appenders in this appender.
		/// </returns>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00005AF4 File Offset: 0x00003CF4
		public virtual AppenderCollection Appenders
		{
			get
			{
				AppenderCollection appenderCollection;
				lock (this)
				{
					if (this.m_appenderAttachedImpl == null)
					{
						appenderCollection = AppenderCollection.EmptyCollection;
					}
					else
					{
						appenderCollection = this.m_appenderAttachedImpl.Appenders;
					}
				}
				return appenderCollection;
			}
		}

		/// <summary>
		/// Looks for the appender with the specified name.
		/// </summary>
		/// <param name="name">The name of the appender to lookup.</param>
		/// <returns>
		/// The appender with the specified name, or <c>null</c>.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Get the named appender attached to this appender.
		/// </para>
		/// </remarks>
		// Token: 0x06000198 RID: 408 RVA: 0x00005B48 File Offset: 0x00003D48
		public virtual IAppender GetAppender(string name)
		{
			IAppender appender;
			lock (this)
			{
				if (this.m_appenderAttachedImpl == null || name == null)
				{
					appender = null;
				}
				else
				{
					appender = this.m_appenderAttachedImpl.GetAppender(name);
				}
			}
			return appender;
		}

		/// <summary>
		/// Removes all previously added appenders from this appender.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is useful when re-reading configuration information.
		/// </para>
		/// </remarks>
		// Token: 0x06000199 RID: 409 RVA: 0x00005B9C File Offset: 0x00003D9C
		public virtual void RemoveAllAppenders()
		{
			lock (this)
			{
				if (this.m_appenderAttachedImpl != null)
				{
					this.m_appenderAttachedImpl.RemoveAllAppenders();
					this.m_appenderAttachedImpl = null;
				}
			}
		}

		/// <summary>
		/// Removes the specified appender from the list of appenders.
		/// </summary>
		/// <param name="appender">The appender to remove.</param>
		/// <returns>The appender removed from the list</returns>
		/// <remarks>
		/// The appender removed is not closed.
		/// If you are discarding the appender you must call
		/// <see cref="M:log4net.Appender.IAppender.Close" /> on the appender removed.
		/// </remarks>
		// Token: 0x0600019A RID: 410 RVA: 0x00005BEC File Offset: 0x00003DEC
		public virtual IAppender RemoveAppender(IAppender appender)
		{
			lock (this)
			{
				if (appender != null && this.m_appenderAttachedImpl != null)
				{
					return this.m_appenderAttachedImpl.RemoveAppender(appender);
				}
			}
			return null;
		}

		/// <summary>
		/// Removes the appender with the specified name from the list of appenders.
		/// </summary>
		/// <param name="name">The name of the appender to remove.</param>
		/// <returns>The appender removed from the list</returns>
		/// <remarks>
		/// The appender removed is not closed.
		/// If you are discarding the appender you must call
		/// <see cref="M:log4net.Appender.IAppender.Close" /> on the appender removed.
		/// </remarks>
		// Token: 0x0600019B RID: 411 RVA: 0x00005C40 File Offset: 0x00003E40
		public virtual IAppender RemoveAppender(string name)
		{
			lock (this)
			{
				if (name != null && this.m_appenderAttachedImpl != null)
				{
					return this.m_appenderAttachedImpl.RemoveAppender(name);
				}
			}
			return null;
		}

		/// <summary>
		/// Implementation of the <see cref="T:log4net.Core.IAppenderAttachable" /> interface
		/// </summary>
		// Token: 0x04000097 RID: 151
		private AppenderAttachedImpl m_appenderAttachedImpl;
	}
}
