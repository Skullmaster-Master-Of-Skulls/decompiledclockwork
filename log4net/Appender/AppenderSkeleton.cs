using System;
using System.Collections;
using System.Globalization;
using System.IO;
using log4net.Core;
using log4net.Filter;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	/// <summary>
	/// Abstract base class implementation of <see cref="T:log4net.Appender.IAppender" />. 
	/// </summary>
	/// <remarks>
	/// <para>
	/// This class provides the code for common functionality, such 
	/// as support for threshold filtering and support for general filters.
	/// </para>
	/// <para>
	/// Appenders can also implement the <see cref="T:log4net.Core.IOptionHandler" /> interface. Therefore
	/// they would require that the <see cref="M:IOptionHandler.ActivateOptions()" /> method
	/// be called after the appenders properties have been configured.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000006 RID: 6
	public abstract class AppenderSkeleton : IBulkAppender, IAppender, IOptionHandler, IFlushable
	{
		/// <summary>
		/// Default constructor
		/// </summary>
		/// <remarks>
		/// <para>Empty default constructor</para>
		/// </remarks>
		// Token: 0x06000008 RID: 8 RVA: 0x000020D0 File Offset: 0x000002D0
		protected AppenderSkeleton()
		{
			this.m_errorHandler = new OnlyOnceErrorHandler(base.GetType().Name);
		}

		/// <summary>
		/// Finalizes this appender by calling the implementation's 
		/// <see cref="M:log4net.Appender.AppenderSkeleton.Close" /> method.
		/// </summary>
		/// <remarks>
		/// <para>
		/// If this appender has not been closed then the <c>Finalize</c> method
		/// will call <see cref="M:log4net.Appender.AppenderSkeleton.Close" />.
		/// </para>
		/// </remarks>
		// Token: 0x06000009 RID: 9 RVA: 0x000020F0 File Offset: 0x000002F0
		~AppenderSkeleton()
		{
			if (!this.m_closed)
			{
				LogLog.Debug(AppenderSkeleton.declaringType, "Finalizing appender named [" + this.m_name + "].");
				this.Close();
			}
		}

		/// <summary>
		/// Gets or sets the threshold <see cref="T:log4net.Core.Level" /> of this appender.
		/// </summary>
		/// <value>
		/// The threshold <see cref="T:log4net.Core.Level" /> of the appender. 
		/// </value>
		/// <remarks>
		/// <para>
		/// All log events with lower level than the threshold level are ignored 
		/// by the appender.
		/// </para>
		/// <para>
		/// In configuration files this option is specified by setting the
		/// value of the <see cref="P:log4net.Appender.AppenderSkeleton.Threshold" /> option to a level
		/// string, such as "DEBUG", "INFO" and so on.
		/// </para>
		/// </remarks>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002144 File Offset: 0x00000344
		// (set) Token: 0x0600000B RID: 11 RVA: 0x0000214C File Offset: 0x0000034C
		public Level Threshold
		{
			get
			{
				return this.m_threshold;
			}
			set
			{
				this.m_threshold = value;
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="T:log4net.Core.IErrorHandler" /> for this appender.
		/// </summary>
		/// <value>The <see cref="T:log4net.Core.IErrorHandler" /> of the appender</value>
		/// <remarks>
		/// <para>
		/// The <see cref="T:log4net.Appender.AppenderSkeleton" /> provides a default 
		/// implementation for the <see cref="P:log4net.Appender.AppenderSkeleton.ErrorHandler" /> property. 
		/// </para>
		/// </remarks>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002155 File Offset: 0x00000355
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002160 File Offset: 0x00000360
		public virtual IErrorHandler ErrorHandler
		{
			get
			{
				return this.m_errorHandler;
			}
			set
			{
				lock (this)
				{
					if (value == null)
					{
						LogLog.Warn(AppenderSkeleton.declaringType, "You have tried to set a null error-handler.");
					}
					else
					{
						this.m_errorHandler = value;
					}
				}
			}
		}

		/// <summary>
		/// The filter chain.
		/// </summary>
		/// <value>The head of the filter chain filter chain.</value>
		/// <remarks>
		/// <para>
		/// Returns the head Filter. The Filters are organized in a linked list
		/// and so all Filters on this Appender are available through the result.
		/// </para>
		/// </remarks>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000021B0 File Offset: 0x000003B0
		public virtual IFilter FilterHead
		{
			get
			{
				return this.m_headFilter;
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="T:log4net.Layout.ILayout" /> for this appender.
		/// </summary>
		/// <value>The layout of the appender.</value>
		/// <remarks>
		/// <para>
		/// See <see cref="P:log4net.Appender.AppenderSkeleton.RequiresLayout" /> for more information.
		/// </para>
		/// </remarks>
		/// <seealso cref="P:log4net.Appender.AppenderSkeleton.RequiresLayout" />
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000021B8 File Offset: 0x000003B8
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000021C0 File Offset: 0x000003C0
		public virtual ILayout Layout
		{
			get
			{
				return this.m_layout;
			}
			set
			{
				this.m_layout = value;
			}
		}

		/// <summary>
		/// Initialize the appender based on the options set
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is part of the <see cref="T:log4net.Core.IOptionHandler" /> delayed object
		/// activation scheme. The <see cref="M:log4net.Appender.AppenderSkeleton.ActivateOptions" /> method must 
		/// be called on this object after the configuration properties have
		/// been set. Until <see cref="M:log4net.Appender.AppenderSkeleton.ActivateOptions" /> is called this
		/// object is in an undefined state and must not be used. 
		/// </para>
		/// <para>
		/// If any of the configuration properties are modified then 
		/// <see cref="M:log4net.Appender.AppenderSkeleton.ActivateOptions" /> must be called again.
		/// </para>
		/// </remarks>
		// Token: 0x06000011 RID: 17 RVA: 0x000021C9 File Offset: 0x000003C9
		public virtual void ActivateOptions()
		{
		}

		/// <summary>
		/// Gets or sets the name of this appender.
		/// </summary>
		/// <value>The name of the appender.</value>
		/// <remarks>
		/// <para>
		/// The name uniquely identifies the appender.
		/// </para>
		/// </remarks>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000021CB File Offset: 0x000003CB
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000021D3 File Offset: 0x000003D3
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		/// <summary>
		/// Closes the appender and release resources.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Release any resources allocated within the appender such as file handles, 
		/// network connections, etc.
		/// </para>
		/// <para>
		/// It is a programming error to append to a closed appender.
		/// </para>
		/// <para>
		/// This method cannot be overridden by subclasses. This method 
		/// delegates the closing of the appender to the <see cref="M:log4net.Appender.AppenderSkeleton.OnClose" />
		/// method which must be overridden in the subclass.
		/// </para>
		/// </remarks>
		// Token: 0x06000014 RID: 20 RVA: 0x000021DC File Offset: 0x000003DC
		public void Close()
		{
			lock (this)
			{
				if (!this.m_closed)
				{
					this.OnClose();
					this.m_closed = true;
				}
			}
		}

		/// <summary>
		/// Performs threshold checks and invokes filters before 
		/// delegating actual logging to the subclasses specific 
		/// <see cref="M:Append(LoggingEvent)" /> method.
		/// </summary>
		/// <param name="loggingEvent">The event to log.</param>
		/// <remarks>
		/// <para>
		/// This method cannot be overridden by derived classes. A
		/// derived class should override the <see cref="M:Append(LoggingEvent)" /> method
		/// which is called by this method.
		/// </para>
		/// <para>
		/// The implementation of this method is as follows:
		/// </para>
		/// <para>
		/// <list type="bullet">
		/// 	<item>
		/// 		<description>
		/// 		Checks that the severity of the <paramref name="loggingEvent" />
		/// 		is greater than or equal to the <see cref="P:log4net.Appender.AppenderSkeleton.Threshold" /> of this
		/// 		appender.</description>
		/// 	</item>
		/// 	<item>
		/// 		<description>
		/// 		Checks that the <see cref="T:log4net.Filter.IFilter" /> chain accepts the 
		/// 		<paramref name="loggingEvent" />.
		/// 		</description>
		/// 	</item>
		/// 	<item>
		/// 		<description>
		/// 		Calls <see cref="M:PreAppendCheck()" /> and checks that 
		/// 		it returns <c>true</c>.</description>
		/// 	</item>
		/// </list>
		/// </para>
		/// <para>
		/// If all of the above steps succeed then the <paramref name="loggingEvent" />
		/// will be passed to the abstract <see cref="M:Append(LoggingEvent)" /> method.
		/// </para>
		/// </remarks>
		// Token: 0x06000015 RID: 21 RVA: 0x00002228 File Offset: 0x00000428
		public void DoAppend(LoggingEvent loggingEvent)
		{
			lock (this)
			{
				if (this.m_closed)
				{
					this.ErrorHandler.Error("Attempted to append to closed appender named [" + this.m_name + "].");
				}
				else if (!this.m_recursiveGuard)
				{
					try
					{
						this.m_recursiveGuard = true;
						if (this.FilterEvent(loggingEvent) && this.PreAppendCheck())
						{
							this.Append(loggingEvent);
						}
					}
					catch (Exception ex)
					{
						this.ErrorHandler.Error("Failed in DoAppend", ex);
					}
					finally
					{
						this.m_recursiveGuard = false;
					}
				}
			}
		}

		/// <summary>
		/// Performs threshold checks and invokes filters before 
		/// delegating actual logging to the subclasses specific 
		/// <see cref="M:Append(LoggingEvent[])" /> method.
		/// </summary>
		/// <param name="loggingEvents">The array of events to log.</param>
		/// <remarks>
		/// <para>
		/// This method cannot be overridden by derived classes. A
		/// derived class should override the <see cref="M:Append(LoggingEvent[])" /> method
		/// which is called by this method.
		/// </para>
		/// <para>
		/// The implementation of this method is as follows:
		/// </para>
		/// <para>
		/// <list type="bullet">
		/// 	<item>
		/// 		<description>
		/// 		Checks that the severity of the <paramref name="loggingEvents" />
		/// 		is greater than or equal to the <see cref="P:log4net.Appender.AppenderSkeleton.Threshold" /> of this
		/// 		appender.</description>
		/// 	</item>
		/// 	<item>
		/// 		<description>
		/// 		Checks that the <see cref="T:log4net.Filter.IFilter" /> chain accepts the 
		/// 		<paramref name="loggingEvents" />.
		/// 		</description>
		/// 	</item>
		/// 	<item>
		/// 		<description>
		/// 		Calls <see cref="M:PreAppendCheck()" /> and checks that 
		/// 		it returns <c>true</c>.</description>
		/// 	</item>
		/// </list>
		/// </para>
		/// <para>
		/// If all of the above steps succeed then the <paramref name="loggingEvents" />
		/// will be passed to the <see cref="M:Append(LoggingEvent[])" /> method.
		/// </para>
		/// </remarks>
		// Token: 0x06000016 RID: 22 RVA: 0x000022E8 File Offset: 0x000004E8
		public void DoAppend(LoggingEvent[] loggingEvents)
		{
			lock (this)
			{
				if (this.m_closed)
				{
					this.ErrorHandler.Error("Attempted to append to closed appender named [" + this.m_name + "].");
				}
				else if (!this.m_recursiveGuard)
				{
					try
					{
						this.m_recursiveGuard = true;
						ArrayList arrayList = new ArrayList(loggingEvents.Length);
						foreach (LoggingEvent loggingEvent in loggingEvents)
						{
							if (this.FilterEvent(loggingEvent))
							{
								arrayList.Add(loggingEvent);
							}
						}
						if (arrayList.Count > 0 && this.PreAppendCheck())
						{
							this.Append((LoggingEvent[])arrayList.ToArray(typeof(LoggingEvent)));
						}
					}
					catch (Exception ex)
					{
						this.ErrorHandler.Error("Failed in Bulk DoAppend", ex);
					}
					finally
					{
						this.m_recursiveGuard = false;
					}
				}
			}
		}

		/// <summary>
		/// Test if the logging event should we output by this appender
		/// </summary>
		/// <param name="loggingEvent">the event to test</param>
		/// <returns><c>true</c> if the event should be output, <c>false</c> if the event should be ignored</returns>
		/// <remarks>
		/// <para>
		/// This method checks the logging event against the threshold level set
		/// on this appender and also against the filters specified on this
		/// appender.
		/// </para>
		/// <para>
		/// The implementation of this method is as follows:
		/// </para>
		/// <para>
		/// <list type="bullet">
		/// 	<item>
		/// 		<description>
		/// 		Checks that the severity of the <paramref name="loggingEvent" />
		/// 		is greater than or equal to the <see cref="P:log4net.Appender.AppenderSkeleton.Threshold" /> of this
		/// 		appender.</description>
		/// 	</item>
		/// 	<item>
		/// 		<description>
		/// 		Checks that the <see cref="T:log4net.Filter.IFilter" /> chain accepts the 
		/// 		<paramref name="loggingEvent" />.
		/// 		</description>
		/// 	</item>
		/// </list>
		/// </para>
		/// </remarks>
		// Token: 0x06000017 RID: 23 RVA: 0x000023FC File Offset: 0x000005FC
		protected virtual bool FilterEvent(LoggingEvent loggingEvent)
		{
			if (!this.IsAsSevereAsThreshold(loggingEvent.Level))
			{
				return false;
			}
			IFilter filter = this.FilterHead;
			while (filter != null)
			{
				switch (filter.Decide(loggingEvent))
				{
				case FilterDecision.Deny:
					return false;
				case FilterDecision.Neutral:
					filter = filter.Next;
					break;
				case FilterDecision.Accept:
					filter = null;
					break;
				}
			}
			return true;
		}

		/// <summary>
		/// Adds a filter to the end of the filter chain.
		/// </summary>
		/// <param name="filter">the filter to add to this appender</param>
		/// <remarks>
		/// <para>
		/// The Filters are organized in a linked list.
		/// </para>
		/// <para>
		/// Setting this property causes the new filter to be pushed onto the 
		/// back of the filter chain.
		/// </para>
		/// </remarks>
		// Token: 0x06000018 RID: 24 RVA: 0x00002454 File Offset: 0x00000654
		public virtual void AddFilter(IFilter filter)
		{
			if (filter == null)
			{
				throw new ArgumentNullException("filter param must not be null");
			}
			if (this.m_headFilter == null)
			{
				this.m_tailFilter = filter;
				this.m_headFilter = filter;
				return;
			}
			this.m_tailFilter.Next = filter;
			this.m_tailFilter = filter;
		}

		/// <summary>
		/// Clears the filter list for this appender.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Clears the filter list for this appender.
		/// </para>
		/// </remarks>
		// Token: 0x06000019 RID: 25 RVA: 0x0000249C File Offset: 0x0000069C
		public virtual void ClearFilters()
		{
			this.m_headFilter = (this.m_tailFilter = null);
		}

		/// <summary>
		/// Checks if the message level is below this appender's threshold.
		/// </summary>
		/// <param name="level"><see cref="T:log4net.Core.Level" /> to test against.</param>
		/// <remarks>
		/// <para>
		/// If there is no threshold set, then the return value is always <c>true</c>.
		/// </para>
		/// </remarks>
		/// <returns>
		/// <c>true</c> if the <paramref name="level" /> meets the <see cref="P:log4net.Appender.AppenderSkeleton.Threshold" /> 
		/// requirements of this appender.
		/// </returns>
		// Token: 0x0600001A RID: 26 RVA: 0x000024B9 File Offset: 0x000006B9
		protected virtual bool IsAsSevereAsThreshold(Level level)
		{
			return this.m_threshold == null || level >= this.m_threshold;
		}

		/// <summary>
		/// Is called when the appender is closed. Derived classes should override 
		/// this method if resources need to be released.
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
		// Token: 0x0600001B RID: 27 RVA: 0x000024D7 File Offset: 0x000006D7
		protected virtual void OnClose()
		{
		}

		/// <summary>
		/// Subclasses of <see cref="T:log4net.Appender.AppenderSkeleton" /> should implement this method 
		/// to perform actual logging.
		/// </summary>
		/// <param name="loggingEvent">The event to append.</param>
		/// <remarks>
		/// <para>
		/// A subclass must implement this method to perform
		/// logging of the <paramref name="loggingEvent" />.
		/// </para>
		/// <para>This method will be called by <see cref="M:DoAppend(LoggingEvent)" />
		/// if all the conditions listed for that method are met.
		/// </para>
		/// <para>
		/// To restrict the logging of events in the appender
		/// override the <see cref="M:PreAppendCheck()" /> method.
		/// </para>
		/// </remarks>
		// Token: 0x0600001C RID: 28
		protected abstract void Append(LoggingEvent loggingEvent);

		/// <summary>
		/// Append a bulk array of logging events.
		/// </summary>
		/// <param name="loggingEvents">the array of logging events</param>
		/// <remarks>
		/// <para>
		/// This base class implementation calls the <see cref="M:Append(LoggingEvent)" />
		/// method for each element in the bulk array.
		/// </para>
		/// <para>
		/// A sub class that can better process a bulk array of events should
		/// override this method in addition to <see cref="M:Append(LoggingEvent)" />.
		/// </para>
		/// </remarks>
		// Token: 0x0600001D RID: 29 RVA: 0x000024DC File Offset: 0x000006DC
		protected virtual void Append(LoggingEvent[] loggingEvents)
		{
			foreach (LoggingEvent loggingEvent in loggingEvents)
			{
				this.Append(loggingEvent);
			}
		}

		/// <summary>
		/// Called before <see cref="M:Append(LoggingEvent)" /> as a precondition.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This method is called by <see cref="M:DoAppend(LoggingEvent)" />
		/// before the call to the abstract <see cref="M:Append(LoggingEvent)" /> method.
		/// </para>
		/// <para>
		/// This method can be overridden in a subclass to extend the checks 
		/// made before the event is passed to the <see cref="M:Append(LoggingEvent)" /> method.
		/// </para>
		/// <para>
		/// A subclass should ensure that they delegate this call to
		/// this base class if it is overridden.
		/// </para>
		/// </remarks>
		/// <returns><c>true</c> if the call to <see cref="M:Append(LoggingEvent)" /> should proceed.</returns>
		// Token: 0x0600001E RID: 30 RVA: 0x00002504 File Offset: 0x00000704
		protected virtual bool PreAppendCheck()
		{
			if (this.m_layout == null && this.RequiresLayout)
			{
				this.ErrorHandler.Error("AppenderSkeleton: No layout set for the appender named [" + this.m_name + "].");
				return false;
			}
			return true;
		}

		/// <summary>
		/// Renders the <see cref="T:log4net.Core.LoggingEvent" /> to a string.
		/// </summary>
		/// <param name="loggingEvent">The event to render.</param>
		/// <returns>The event rendered as a string.</returns>
		/// <remarks>
		/// <para>
		/// Helper method to render a <see cref="T:log4net.Core.LoggingEvent" /> to 
		/// a string. This appender must have a <see cref="P:log4net.Appender.AppenderSkeleton.Layout" />
		/// set to render the <paramref name="loggingEvent" /> to 
		/// a string.
		/// </para>
		/// <para>If there is exception data in the logging event and 
		/// the layout does not process the exception, this method 
		/// will append the exception text to the rendered string.
		/// </para>
		/// <para>
		/// Where possible use the alternative version of this method
		/// <see cref="M:RenderLoggingEvent(TextWriter,LoggingEvent)" />.
		/// That method streams the rendering onto an existing Writer
		/// which can give better performance if the caller already has
		/// a <see cref="T:System.IO.TextWriter" /> open and ready for writing.
		/// </para>
		/// </remarks>
		// Token: 0x0600001F RID: 31 RVA: 0x0000253C File Offset: 0x0000073C
		protected string RenderLoggingEvent(LoggingEvent loggingEvent)
		{
			if (this.m_renderWriter == null)
			{
				this.m_renderWriter = new ReusableStringWriter(CultureInfo.InvariantCulture);
			}
			string text;
			lock (this.m_renderWriter)
			{
				this.m_renderWriter.Reset(1024, 256);
				this.RenderLoggingEvent(this.m_renderWriter, loggingEvent);
				text = this.m_renderWriter.ToString();
			}
			return text;
		}

		/// <summary>
		/// Renders the <see cref="T:log4net.Core.LoggingEvent" /> to a string.
		/// </summary>
		/// <param name="loggingEvent">The event to render.</param>
		/// <param name="writer">The TextWriter to write the formatted event to</param>
		/// <remarks>
		/// <para>
		/// Helper method to render a <see cref="T:log4net.Core.LoggingEvent" /> to 
		/// a string. This appender must have a <see cref="P:log4net.Appender.AppenderSkeleton.Layout" />
		/// set to render the <paramref name="loggingEvent" /> to 
		/// a string.
		/// </para>
		/// <para>If there is exception data in the logging event and 
		/// the layout does not process the exception, this method 
		/// will append the exception text to the rendered string.
		/// </para>
		/// <para>
		/// Use this method in preference to <see cref="M:RenderLoggingEvent(LoggingEvent)" />
		/// where possible. If, however, the caller needs to render the event
		/// to a string then <see cref="M:RenderLoggingEvent(LoggingEvent)" /> does
		/// provide an efficient mechanism for doing so.
		/// </para>
		/// </remarks>
		// Token: 0x06000020 RID: 32 RVA: 0x000025C0 File Offset: 0x000007C0
		protected void RenderLoggingEvent(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (this.m_layout == null)
			{
				throw new InvalidOperationException("A layout must be set");
			}
			if (!this.m_layout.IgnoresException)
			{
				this.m_layout.Format(writer, loggingEvent);
				return;
			}
			string exceptionString = loggingEvent.GetExceptionString();
			if (exceptionString != null && exceptionString.Length > 0)
			{
				this.m_layout.Format(writer, loggingEvent);
				writer.WriteLine(exceptionString);
				return;
			}
			this.m_layout.Format(writer, loggingEvent);
		}

		/// <summary>
		/// Tests if this appender requires a <see cref="P:log4net.Appender.AppenderSkeleton.Layout" /> to be set.
		/// </summary>
		/// <remarks>
		/// <para>
		/// In the rather exceptional case, where the appender 
		/// implementation admits a layout but can also work without it, 
		/// then the appender should return <c>true</c>.
		/// </para>
		/// <para>
		/// This default implementation always returns <c>false</c>.
		/// </para>
		/// </remarks>
		/// <returns>
		/// <c>true</c> if the appender requires a layout object, otherwise <c>false</c>.
		/// </returns>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002630 File Offset: 0x00000830
		protected virtual bool RequiresLayout
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Flushes any buffered log data.
		/// </summary>
		/// <remarks>
		/// This implementation doesn't flush anything and always returns true
		/// </remarks>
		/// <returns><c>True</c> if all logging events were flushed successfully, else <c>false</c>.</returns>
		// Token: 0x06000022 RID: 34 RVA: 0x00002633 File Offset: 0x00000833
		public virtual bool Flush(int millisecondsTimeout)
		{
			return true;
		}

		/// <summary>
		/// Initial buffer size
		/// </summary>
		// Token: 0x04000001 RID: 1
		private const int c_renderBufferSize = 256;

		/// <summary>
		/// Maximum buffer size before it is recycled
		/// </summary>
		// Token: 0x04000002 RID: 2
		private const int c_renderBufferMaxCapacity = 1024;

		/// <summary>
		/// The layout of this appender.
		/// </summary>
		/// <remarks>
		/// See <see cref="P:log4net.Appender.AppenderSkeleton.Layout" /> for more information.
		/// </remarks>
		// Token: 0x04000003 RID: 3
		private ILayout m_layout;

		/// <summary>
		/// The name of this appender.
		/// </summary>
		/// <remarks>
		/// See <see cref="P:log4net.Appender.AppenderSkeleton.Name" /> for more information.
		/// </remarks>
		// Token: 0x04000004 RID: 4
		private string m_name;

		/// <summary>
		/// The level threshold of this appender.
		/// </summary>
		/// <remarks>
		/// <para>
		/// There is no level threshold filtering by default.
		/// </para>
		/// <para>
		/// See <see cref="P:log4net.Appender.AppenderSkeleton.Threshold" /> for more information.
		/// </para>
		/// </remarks>
		// Token: 0x04000005 RID: 5
		private Level m_threshold;

		/// <summary>
		/// It is assumed and enforced that errorHandler is never null.
		/// </summary>
		/// <remarks>
		/// <para>
		/// It is assumed and enforced that errorHandler is never null.
		/// </para>
		/// <para>
		/// See <see cref="P:log4net.Appender.AppenderSkeleton.ErrorHandler" /> for more information.
		/// </para>
		/// </remarks>
		// Token: 0x04000006 RID: 6
		private IErrorHandler m_errorHandler;

		/// <summary>
		/// The first filter in the filter chain.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Set to <c>null</c> initially.
		/// </para>
		/// <para>
		/// See <see cref="T:log4net.Filter.IFilter" /> for more information.
		/// </para>
		/// </remarks>
		// Token: 0x04000007 RID: 7
		private IFilter m_headFilter;

		/// <summary>
		/// The last filter in the filter chain.
		/// </summary>
		/// <remarks>
		/// See <see cref="T:log4net.Filter.IFilter" /> for more information.
		/// </remarks>
		// Token: 0x04000008 RID: 8
		private IFilter m_tailFilter;

		/// <summary>
		/// Flag indicating if this appender is closed.
		/// </summary>
		/// <remarks>
		/// See <see cref="M:log4net.Appender.AppenderSkeleton.Close" /> for more information.
		/// </remarks>
		// Token: 0x04000009 RID: 9
		private bool m_closed;

		/// <summary>
		/// The guard prevents an appender from repeatedly calling its own DoAppend method
		/// </summary>
		// Token: 0x0400000A RID: 10
		private bool m_recursiveGuard;

		/// <summary>
		/// StringWriter used to render events
		/// </summary>
		// Token: 0x0400000B RID: 11
		private ReusableStringWriter m_renderWriter;

		/// <summary>
		/// The fully qualified type of the AppenderSkeleton class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x0400000C RID: 12
		private static readonly Type declaringType = typeof(AppenderSkeleton);
	}
}
