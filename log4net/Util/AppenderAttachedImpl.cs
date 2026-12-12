using System;
using log4net.Appender;
using log4net.Core;

namespace log4net.Util
{
	/// <summary>
	/// A straightforward implementation of the <see cref="T:log4net.Core.IAppenderAttachable" /> interface.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This is the default implementation of the <see cref="T:log4net.Core.IAppenderAttachable" />
	/// interface. Implementors of the <see cref="T:log4net.Core.IAppenderAttachable" /> interface
	/// should aggregate an instance of this type.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000EF RID: 239
	public class AppenderAttachedImpl : IAppenderAttachable
	{
		/// <summary>
		/// Append on on all attached appenders.
		/// </summary>
		/// <param name="loggingEvent">The event being logged.</param>
		/// <returns>The number of appenders called.</returns>
		/// <remarks>
		/// <para>
		/// Calls the <see cref="M:log4net.Appender.IAppender.DoAppend(log4net.Core.LoggingEvent)" /> method on all 
		/// attached appenders.
		/// </para>
		/// </remarks>
		// Token: 0x060006B4 RID: 1716 RVA: 0x000155B0 File Offset: 0x000137B0
		public int AppendLoopOnAppenders(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			if (this.m_appenderList == null)
			{
				return 0;
			}
			if (this.m_appenderArray == null)
			{
				this.m_appenderArray = this.m_appenderList.ToArray();
			}
			foreach (IAppender appender in this.m_appenderArray)
			{
				try
				{
					appender.DoAppend(loggingEvent);
				}
				catch (Exception ex)
				{
					LogLog.Error(AppenderAttachedImpl.declaringType, "Failed to append to appender [" + appender.Name + "]", ex);
				}
			}
			return this.m_appenderList.Count;
		}

		/// <summary>
		/// Append on on all attached appenders.
		/// </summary>
		/// <param name="loggingEvents">The array of events being logged.</param>
		/// <returns>The number of appenders called.</returns>
		/// <remarks>
		/// <para>
		/// Calls the <see cref="M:log4net.Appender.IAppender.DoAppend(log4net.Core.LoggingEvent)" /> method on all 
		/// attached appenders.
		/// </para>
		/// </remarks>
		// Token: 0x060006B5 RID: 1717 RVA: 0x00015650 File Offset: 0x00013850
		public int AppendLoopOnAppenders(LoggingEvent[] loggingEvents)
		{
			if (loggingEvents == null)
			{
				throw new ArgumentNullException("loggingEvents");
			}
			if (loggingEvents.Length == 0)
			{
				throw new ArgumentException("loggingEvents array must not be empty", "loggingEvents");
			}
			if (loggingEvents.Length == 1)
			{
				return this.AppendLoopOnAppenders(loggingEvents[0]);
			}
			if (this.m_appenderList == null)
			{
				return 0;
			}
			if (this.m_appenderArray == null)
			{
				this.m_appenderArray = this.m_appenderList.ToArray();
			}
			foreach (IAppender appender in this.m_appenderArray)
			{
				try
				{
					AppenderAttachedImpl.CallAppend(appender, loggingEvents);
				}
				catch (Exception ex)
				{
					LogLog.Error(AppenderAttachedImpl.declaringType, "Failed to append to appender [" + appender.Name + "]", ex);
				}
			}
			return this.m_appenderList.Count;
		}

		/// <summary>
		/// Calls the DoAppende method on the <see cref="T:log4net.Appender.IAppender" /> with 
		/// the <see cref="T:log4net.Core.LoggingEvent" /> objects supplied.
		/// </summary>
		/// <param name="appender">The appender</param>
		/// <param name="loggingEvents">The events</param>
		/// <remarks>
		/// <para>
		/// If the <paramref name="appender" /> supports the <see cref="T:log4net.Appender.IBulkAppender" />
		/// interface then the <paramref name="loggingEvents" /> will be passed 
		/// through using that interface. Otherwise the <see cref="T:log4net.Core.LoggingEvent" />
		/// objects in the array will be passed one at a time.
		/// </para>
		/// </remarks>
		// Token: 0x060006B6 RID: 1718 RVA: 0x00015714 File Offset: 0x00013914
		private static void CallAppend(IAppender appender, LoggingEvent[] loggingEvents)
		{
			IBulkAppender bulkAppender = appender as IBulkAppender;
			if (bulkAppender != null)
			{
				bulkAppender.DoAppend(loggingEvents);
				return;
			}
			foreach (LoggingEvent loggingEvent in loggingEvents)
			{
				appender.DoAppend(loggingEvent);
			}
		}

		/// <summary>
		/// Attaches an appender.
		/// </summary>
		/// <param name="newAppender">The appender to add.</param>
		/// <remarks>
		/// <para>
		/// If the appender is already in the list it won't be added again.
		/// </para>
		/// </remarks>
		// Token: 0x060006B7 RID: 1719 RVA: 0x00015750 File Offset: 0x00013950
		public void AddAppender(IAppender newAppender)
		{
			if (newAppender == null)
			{
				throw new ArgumentNullException("newAppender");
			}
			this.m_appenderArray = null;
			if (this.m_appenderList == null)
			{
				this.m_appenderList = new AppenderCollection(1);
			}
			if (!this.m_appenderList.Contains(newAppender))
			{
				this.m_appenderList.Add(newAppender);
			}
		}

		/// <summary>
		/// Gets all attached appenders.
		/// </summary>
		/// <returns>
		/// A collection of attached appenders, or <c>null</c> if there
		/// are no attached appenders.
		/// </returns>
		/// <remarks>
		/// <para>
		/// The read only collection of all currently attached appenders.
		/// </para>
		/// </remarks>
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x000157A1 File Offset: 0x000139A1
		public AppenderCollection Appenders
		{
			get
			{
				if (this.m_appenderList == null)
				{
					return AppenderCollection.EmptyCollection;
				}
				return AppenderCollection.ReadOnly(this.m_appenderList);
			}
		}

		/// <summary>
		/// Gets an attached appender with the specified name.
		/// </summary>
		/// <param name="name">The name of the appender to get.</param>
		/// <returns>
		/// The appender with the name specified, or <c>null</c> if no appender with the
		/// specified name is found.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Lookup an attached appender by name.
		/// </para>
		/// </remarks>
		// Token: 0x060006B9 RID: 1721 RVA: 0x000157BC File Offset: 0x000139BC
		public IAppender GetAppender(string name)
		{
			if (this.m_appenderList != null && name != null)
			{
				foreach (IAppender appender in this.m_appenderList)
				{
					if (name == appender.Name)
					{
						return appender;
					}
				}
			}
			return null;
		}

		/// <summary>
		/// Removes all attached appenders.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Removes and closes all attached appenders
		/// </para>
		/// </remarks>
		// Token: 0x060006BA RID: 1722 RVA: 0x0001582C File Offset: 0x00013A2C
		public void RemoveAllAppenders()
		{
			if (this.m_appenderList != null)
			{
				foreach (IAppender appender in this.m_appenderList)
				{
					try
					{
						appender.Close();
					}
					catch (Exception ex)
					{
						LogLog.Error(AppenderAttachedImpl.declaringType, "Failed to Close appender [" + appender.Name + "]", ex);
					}
				}
				this.m_appenderList = null;
				this.m_appenderArray = null;
			}
		}

		/// <summary>
		/// Removes the specified appender from the list of attached appenders.
		/// </summary>
		/// <param name="appender">The appender to remove.</param>
		/// <returns>The appender removed from the list</returns>
		/// <remarks>
		/// <para>
		/// The appender removed is not closed.
		/// If you are discarding the appender you must call
		/// <see cref="M:log4net.Appender.IAppender.Close" /> on the appender removed.
		/// </para>
		/// </remarks>
		// Token: 0x060006BB RID: 1723 RVA: 0x000158C8 File Offset: 0x00013AC8
		public IAppender RemoveAppender(IAppender appender)
		{
			if (appender != null && this.m_appenderList != null)
			{
				this.m_appenderList.Remove(appender);
				if (this.m_appenderList.Count == 0)
				{
					this.m_appenderList = null;
				}
				this.m_appenderArray = null;
			}
			return appender;
		}

		/// <summary>
		/// Removes the appender with the specified name from the list of appenders.
		/// </summary>
		/// <param name="name">The name of the appender to remove.</param>
		/// <returns>The appender removed from the list</returns>
		/// <remarks>
		/// <para>
		/// The appender removed is not closed.
		/// If you are discarding the appender you must call
		/// <see cref="M:log4net.Appender.IAppender.Close" /> on the appender removed.
		/// </para>
		/// </remarks>
		// Token: 0x060006BC RID: 1724 RVA: 0x000158FD File Offset: 0x00013AFD
		public IAppender RemoveAppender(string name)
		{
			return this.RemoveAppender(this.GetAppender(name));
		}

		/// <summary>
		/// List of appenders
		/// </summary>
		// Token: 0x0400029A RID: 666
		private AppenderCollection m_appenderList;

		/// <summary>
		/// Array of appenders, used to cache the m_appenderList
		/// </summary>
		// Token: 0x0400029B RID: 667
		private IAppender[] m_appenderArray;

		/// <summary>
		/// The fully qualified type of the AppenderAttachedImpl class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x0400029C RID: 668
		private static readonly Type declaringType = typeof(AppenderAttachedImpl);
	}
}
