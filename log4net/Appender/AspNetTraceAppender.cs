using System;
using System.Web;
using log4net.Core;
using log4net.Layout;

namespace log4net.Appender
{
	/// <summary>
	/// <para>
	/// Appends log events to the ASP.NET <see cref="T:System.Web.TraceContext" /> system.
	/// </para>
	/// </summary>
	/// <remarks>
	/// <para>
	/// Diagnostic information and tracing messages that you specify are appended to the output 
	/// of the page that is sent to the requesting browser. Optionally, you can view this information
	/// from a separate trace viewer (Trace.axd) that displays trace information for every page in a 
	/// given application.
	/// </para>
	/// <para>
	/// Trace statements are processed and displayed only when tracing is enabled. You can control 
	/// whether tracing is displayed to a page, to the trace viewer, or both.
	/// </para>
	/// <para>
	/// The logging event is passed to the <see cref="M:TraceContext.Write(string)" /> or 
	/// <see cref="M:TraceContext.Warn(string)" /> method depending on the level of the logging event.
	/// The event's logger name is the default value for the category parameter of the Write/Warn method. 
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	/// <author>Ron Grabowski</author>
	// Token: 0x02000014 RID: 20
	public class AspNetTraceAppender : AppenderSkeleton
	{
		/// <summary>
		/// Write the logging event to the ASP.NET trace
		/// </summary>
		/// <param name="loggingEvent">the event to log</param>
		/// <remarks>
		/// <para>
		/// Write the logging event to the ASP.NET trace
		/// <c>HttpContext.Current.Trace</c> 
		/// (<see cref="T:System.Web.TraceContext" />).
		/// </para>
		/// </remarks>
		// Token: 0x060000CE RID: 206 RVA: 0x00003D8C File Offset: 0x00001F8C
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (HttpContext.Current != null && HttpContext.Current.Trace.IsEnabled)
			{
				if (loggingEvent.Level >= Level.Warn)
				{
					HttpContext.Current.Trace.Warn(this.m_category.Format(loggingEvent), base.RenderLoggingEvent(loggingEvent));
					return;
				}
				HttpContext.Current.Trace.Write(this.m_category.Format(loggingEvent), base.RenderLoggingEvent(loggingEvent));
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
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00003E08 File Offset: 0x00002008
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// The category parameter sent to the Trace method.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Defaults to %logger which will use the logger name of the current 
		/// <see cref="T:log4net.Core.LoggingEvent" /> as the category parameter.
		/// </para>
		/// <para>
		/// </para> 
		/// </remarks>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00003E0B File Offset: 0x0000200B
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00003E13 File Offset: 0x00002013
		public PatternLayout Category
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
		/// Defaults to %logger
		/// </summary>
		// Token: 0x0400004F RID: 79
		private PatternLayout m_category = new PatternLayout("%logger");
	}
}
