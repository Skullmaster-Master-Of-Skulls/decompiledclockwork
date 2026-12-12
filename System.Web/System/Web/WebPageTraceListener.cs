using System;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;

namespace System.Web
{
	/// <summary>Provides a listener that directs <see cref="T:System.Diagnostics.Trace" /> messages to ASP.NET Web page outputs. </summary>
	// Token: 0x0200010C RID: 268
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
	public class WebPageTraceListener : TraceListener
	{
		/// <summary>Writes a message to a Web page or to the ASP.NET trace viewer.</summary>
		/// <param name="message">The message to write.</param>
		// Token: 0x0600109E RID: 4254 RVA: 0x0002E1B8 File Offset: 0x0002C3B8
		public override void Write(string message)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(null, string.Empty, TraceEventType.Verbose, 0, message, null, null, null))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.Trace.WriteInternal(message, false);
			}
		}

		/// <summary>Writes a category name and a message to a Web page or to the ASP.NET trace viewer.</summary>
		/// <param name="message">The message to write.</param>
		/// <param name="category">A category name used to organize the output.</param>
		// Token: 0x0600109F RID: 4255 RVA: 0x0002E200 File Offset: 0x0002C400
		public override void Write(string message, string category)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(null, string.Empty, TraceEventType.Verbose, 0, message, null, null, null))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.Trace.WriteInternal(category, message, false);
			}
		}

		/// <summary>Writes a message to a Web page or to the ASP.NET trace viewer.</summary>
		/// <param name="message">The message to write.</param>
		// Token: 0x060010A0 RID: 4256 RVA: 0x0002E248 File Offset: 0x0002C448
		public override void WriteLine(string message)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(null, string.Empty, TraceEventType.Verbose, 0, message, null, null, null))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.Trace.WriteInternal(message, false);
			}
		}

		/// <summary>Writes a category name and a message to a Web page or to the ASP.NET trace viewer.</summary>
		/// <param name="message">The message to write.</param>
		/// <param name="category">A category name used to organize the output.</param>
		// Token: 0x060010A1 RID: 4257 RVA: 0x0002E290 File Offset: 0x0002C490
		public override void WriteLine(string message, string category)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(null, string.Empty, TraceEventType.Verbose, 0, message, null, null, null))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.Trace.WriteInternal(category, message, false);
			}
		}

		/// <summary>Writes an event message to a Web page or to the ASP.NET trace viewer using the specified system and event data.</summary>
		/// <param name="eventCache">A <see cref="T:System.Diagnostics.TraceEventCache" /> that contains the current process and  thread IDs and stack trace information.</param>
		/// <param name="source">A category name used to organize the output. </param>
		/// <param name="severity">One of the <see cref="T:System.Diagnostics.TraceEventType" /> values.</param>
		/// <param name="id">A numeric identifier for the event.</param>
		/// <param name="message">A message to write.</param>
		// Token: 0x060010A2 RID: 4258 RVA: 0x0002E2D8 File Offset: 0x0002C4D8
		public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType severity, int id, string message)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(eventCache, source, severity, id, message, null, null, null))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				return;
			}
			string text = string.Concat(new string[]
			{
				SR.GetString("WebPageTraceListener_Event"),
				" ",
				id.ToString(),
				": ",
				message
			});
			if (severity <= TraceEventType.Warning)
			{
				httpContext.Trace.WarnInternal(source, text, false);
				return;
			}
			httpContext.Trace.WriteInternal(source, text, false);
		}

		/// <summary>Writes a localized event message to a Web page or to the ASP.NET trace viewer using the specified system and event data.</summary>
		/// <param name="eventCache">A <see cref="T:System.Diagnostics.TraceEventCache" /> that contains the current process and thread IDs and stack trace information.</param>
		/// <param name="source">A category name used to organize the output. </param>
		/// <param name="severity">One of the <see cref="T:System.Diagnostics.TraceEventType" /> values.</param>
		/// <param name="id">A numeric identifier for the event.</param>
		/// <param name="format">A format string that contains zero or more format items, which correspond to objects in <paramref name="args" />.</param>
		/// <param name="args">An array of zero or more objects to format.</param>
		// Token: 0x060010A3 RID: 4259 RVA: 0x000275BE File Offset: 0x000257BE
		public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType severity, int id, string format, params object[] args)
		{
			this.TraceEvent(eventCache, source, severity, id, string.Format(CultureInfo.InvariantCulture, format, args));
		}
	}
}
