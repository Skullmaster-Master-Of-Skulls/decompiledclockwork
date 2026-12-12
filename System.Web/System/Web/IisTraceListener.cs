using System;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.Hosting;

namespace System.Web
{
	/// <summary>Provides a listener that routes all tracing and debugging output to the IIS 7.0 infrastructure.</summary>
	// Token: 0x020000D2 RID: 210
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
	public sealed class IisTraceListener : TraceListener
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.IisTraceListener" /> class.</summary>
		// Token: 0x06000DE7 RID: 3559 RVA: 0x00027310 File Offset: 0x00025510
		public IisTraceListener()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && !HttpRuntime.UseIntegratedPipeline && !(httpContext.WorkerRequest is ISAPIWorkerRequestInProcForIIS7))
			{
				throw new PlatformNotSupportedException(SR.GetString("Requires_Iis_7"));
			}
		}

		/// <summary>Writes the specified message to the output of the <see cref="T:System.Web.IisTraceListener" /> class.</summary>
		/// <param name="message">The message to write.</param>
		// Token: 0x06000DE8 RID: 3560 RVA: 0x00027350 File Offset: 0x00025550
		public override void Write(string message)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(null, string.Empty, TraceEventType.Verbose, 0, message, null, null, null))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.WorkerRequest.RaiseTraceEvent(IntegratedTraceType.TraceWrite, message);
			}
		}

		/// <summary>Writes the specified message and the specified category name to the output of the <see cref="T:System.Web.IisTraceListener" /> class.</summary>
		/// <param name="message">The message to write.</param>
		/// <param name="category">Ignored. The <see cref="T:System.Web.IisTraceListener" /> implementation of the <see cref="T:System.Diagnostics.TraceListener" /> class disregards the <paramref name="category" /> parameter.</param>
		// Token: 0x06000DE9 RID: 3561 RVA: 0x00027398 File Offset: 0x00025598
		public override void Write(string message, string category)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(null, string.Empty, TraceEventType.Verbose, 0, message, null, null, null))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.WorkerRequest.RaiseTraceEvent(IntegratedTraceType.TraceWrite, message);
			}
		}

		/// <summary>Writes the specified message to the output of the <see cref="T:System.Web.IisTraceListener" /> class.</summary>
		/// <param name="message">The message to write.</param>
		// Token: 0x06000DEA RID: 3562 RVA: 0x000273E0 File Offset: 0x000255E0
		public override void WriteLine(string message)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(null, string.Empty, TraceEventType.Verbose, 0, message, null, null, null))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.WorkerRequest.RaiseTraceEvent(IntegratedTraceType.TraceWrite, message);
			}
		}

		/// <summary>Writes the specified message and category name to the output of the <see cref="T:System.Web.IisTraceListener" /> class.</summary>
		/// <param name="message">The message to write.</param>
		/// <param name="category">Ignored. The <see cref="T:System.Web.Iis7TraceListener" /> implementation of <see cref="T:System.Diagnostics.TraceListener" /> class disregards the <paramref name="category" /> parameter.</param>
		// Token: 0x06000DEB RID: 3563 RVA: 0x00027428 File Offset: 0x00025628
		public override void WriteLine(string message, string category)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(null, string.Empty, TraceEventType.Verbose, 0, message, null, null, null))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.WorkerRequest.RaiseTraceEvent(IntegratedTraceType.TraceWrite, message);
			}
		}

		/// <summary>Writes trace information, a data object, and event information to the output of the <see cref="T:System.Web.IisTraceListener" /> class.</summary>
		/// <param name="eventCache">A <see cref="T:System.Diagnostics.TraceEventCache" /> object that contains the current process ID, thread ID, and stack trace information.</param>
		/// <param name="source">A name that identifies the output. This is typically the name of the application that generated the trace event.</param>
		/// <param name="eventType">A <see cref="T:System.Diagnostics.TraceEventType" /> value that specifies the type of event that caused the trace.</param>
		/// <param name="id">A numeric identifier for the event.</param>
		/// <param name="data">The trace data to write.</param>
		// Token: 0x06000DEC RID: 3564 RVA: 0x00027470 File Offset: 0x00025670
		public override void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, object data)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(eventCache, source, eventType, id, null, null, data, null))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				string text = string.Empty;
				if (data != null)
				{
					text = data.ToString();
				}
				httpContext.WorkerRequest.RaiseTraceEvent(this.Convert(eventType), this.AppendTraceOptions(eventCache, text));
			}
		}

		/// <summary>Writes trace information, an array of data objects, and event information to the output of the <see cref="T:System.Web.IisTraceListener" /> class.</summary>
		/// <param name="eventCache">A <see cref="T:System.Diagnostics.TraceEventCache" /> object that contains the current process ID, thread ID, and stack trace information.</param>
		/// <param name="source">A name that identifies the output. This is typically the name of the application that generated the trace event.</param>
		/// <param name="eventType">A <see cref="T:System.Diagnostics.TraceEventType" /> value that specifies the type of event that caused the trace.</param>
		/// <param name="id">A numeric identifier for the event.</param>
		/// <param name="data">An array of objects to write as data.</param>
		// Token: 0x06000DED RID: 3565 RVA: 0x000274D4 File Offset: 0x000256D4
		public override void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, params object[] data)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				return;
			}
			if (base.Filter != null && !base.Filter.ShouldTrace(eventCache, source, eventType, id, null, null, null, data))
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (data != null)
			{
				for (int i = 0; i < data.Length; i++)
				{
					if (i != 0)
					{
						stringBuilder.Append(", ");
					}
					if (data[i] != null)
					{
						stringBuilder.Append(data[i].ToString());
					}
				}
			}
			if (httpContext != null)
			{
				httpContext.WorkerRequest.RaiseTraceEvent(this.Convert(eventType), this.AppendTraceOptions(eventCache, stringBuilder.ToString()));
			}
		}

		/// <summary>Writes trace and event information to the output of the <see cref="T:System.Web.IisTraceListener" /> class.</summary>
		/// <param name="eventCache">A <see cref="T:System.Diagnostics.TraceEventCache" /> object that contains the current process ID, thread ID, and stack trace information.</param>
		/// <param name="source">A name that identifies the output. This is typically the name of the application that generated the trace event.</param>
		/// <param name="severity">A <see cref="T:System.Diagnostics.TraceEventType" /> value that specifies the type of event that caused the trace.</param>
		/// <param name="id">A numeric identifier for the event.</param>
		/// <param name="message">A message to write.</param>
		// Token: 0x06000DEE RID: 3566 RVA: 0x0002756C File Offset: 0x0002576C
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
			httpContext.WorkerRequest.RaiseTraceEvent(this.Convert(severity), this.AppendTraceOptions(eventCache, message));
		}

		/// <summary>Writes trace information, a formatted array of objects, and event information to the output of the <see cref="T:System.Web.IisTraceListener" /> class.</summary>
		/// <param name="eventCache">A <see cref="T:System.Diagnostics.TraceEventCache" /> object that contains the current process ID, thread ID, and stack trace information.</param>
		/// <param name="source">A name that identifies the output. This is typically the name of the application that generated the trace event.</param>
		/// <param name="severity">A <see cref="T:System.Diagnostics.TraceEventType" /> value that specifies the type of event that caused the trace.</param>
		/// <param name="id">A numeric identifier for the event.</param>
		/// <param name="format">A format string that contains zero or more format items that correspond to objects in the <paramref name="args" /> array.</param>
		/// <param name="args">An object array that contains zero or more objects to format.</param>
		// Token: 0x06000DEF RID: 3567 RVA: 0x000275BE File Offset: 0x000257BE
		public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType severity, int id, string format, params object[] args)
		{
			this.TraceEvent(eventCache, source, severity, id, string.Format(CultureInfo.InvariantCulture, format, args));
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x000275DC File Offset: 0x000257DC
		private string AppendTraceOptions(TraceEventCache eventCache, string message)
		{
			if (eventCache == null || base.TraceOutputOptions == TraceOptions.None)
			{
				return message;
			}
			StringBuilder stringBuilder = new StringBuilder(message, 1024);
			if (this.IsEnabled(TraceOptions.ProcessId))
			{
				stringBuilder.Append("\r\nProcessId=");
				stringBuilder.Append(eventCache.ProcessId);
			}
			if (this.IsEnabled(TraceOptions.LogicalOperationStack))
			{
				stringBuilder.Append("\r\nLogicalOperationStack=");
				bool flag = true;
				foreach (object obj in eventCache.LogicalOperationStack)
				{
					if (!flag)
					{
						stringBuilder.Append(", ");
					}
					else
					{
						flag = false;
					}
					stringBuilder.Append(obj);
				}
			}
			if (this.IsEnabled(TraceOptions.ThreadId))
			{
				stringBuilder.Append("\r\nThreadId=");
				stringBuilder.Append(eventCache.ThreadId);
			}
			if (this.IsEnabled(TraceOptions.DateTime))
			{
				stringBuilder.Append("\r\nDateTime=");
				stringBuilder.Append(eventCache.DateTime.ToString("o", CultureInfo.InvariantCulture));
			}
			if (this.IsEnabled(TraceOptions.Timestamp))
			{
				stringBuilder.Append("\r\nTimestamp=");
				stringBuilder.Append(eventCache.Timestamp);
			}
			if (this.IsEnabled(TraceOptions.Callstack))
			{
				stringBuilder.Append("\r\nCallstack=");
				stringBuilder.Append(eventCache.Callstack);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0002773C File Offset: 0x0002593C
		private bool IsEnabled(TraceOptions opts)
		{
			return (opts & base.TraceOutputOptions) > TraceOptions.None;
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x0002774C File Offset: 0x0002594C
		private IntegratedTraceType Convert(TraceEventType tet)
		{
			if (tet <= TraceEventType.Start)
			{
				if (tet <= TraceEventType.Information)
				{
					switch (tet)
					{
					case TraceEventType.Critical:
						return IntegratedTraceType.DiagCritical;
					case TraceEventType.Error:
						return IntegratedTraceType.DiagError;
					case (TraceEventType)3:
						break;
					case TraceEventType.Warning:
						return IntegratedTraceType.DiagWarning;
					default:
						if (tet == TraceEventType.Information)
						{
							return IntegratedTraceType.DiagInfo;
						}
						break;
					}
				}
				else
				{
					if (tet == TraceEventType.Verbose)
					{
						return IntegratedTraceType.DiagVerbose;
					}
					if (tet == TraceEventType.Start)
					{
						return IntegratedTraceType.DiagStart;
					}
				}
			}
			else if (tet <= TraceEventType.Suspend)
			{
				if (tet == TraceEventType.Stop)
				{
					return IntegratedTraceType.DiagStop;
				}
				if (tet == TraceEventType.Suspend)
				{
					return IntegratedTraceType.DiagSuspend;
				}
			}
			else
			{
				if (tet == TraceEventType.Resume)
				{
					return IntegratedTraceType.DiagResume;
				}
				if (tet == TraceEventType.Transfer)
				{
					return IntegratedTraceType.DiagTransfer;
				}
			}
			return IntegratedTraceType.DiagVerbose;
		}
	}
}
