using System;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace Microsoft.Owin.Logging
{
	/// <summary>
	/// Provides an ILoggerFactory based on System.Diagnostics.TraceSource.
	/// </summary>
	// Token: 0x02000052 RID: 82
	public class DiagnosticsLoggerFactory : ILoggerFactory
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Logging.DiagnosticsLoggerFactory" /> class. 
		/// </summary>
		/// <summary>
		/// Creates a factory named "Microsoft.Owin".
		/// </summary>
		// Token: 0x060002B3 RID: 691 RVA: 0x000087A5 File Offset: 0x000069A5
		public DiagnosticsLoggerFactory()
		{
			this._rootSourceSwitch = new SourceSwitch("Microsoft.Owin");
			this._rootTraceListener = null;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Logging.DiagnosticsLoggerFactory" /> class.
		/// </summary>
		/// <param name="rootSourceSwitch"></param>
		/// <param name="rootTraceListener"></param>
		// Token: 0x060002B4 RID: 692 RVA: 0x000087D4 File Offset: 0x000069D4
		public DiagnosticsLoggerFactory(SourceSwitch rootSourceSwitch, TraceListener rootTraceListener)
		{
			this._rootSourceSwitch = rootSourceSwitch ?? new SourceSwitch("Microsoft.Owin");
			this._rootTraceListener = rootTraceListener;
		}

		/// <summary>
		/// Creates a new DiagnosticsLogger for the given component name.
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		// Token: 0x060002B5 RID: 693 RVA: 0x00008808 File Offset: 0x00006A08
		public ILogger Create(string name)
		{
			return new DiagnosticsLogger(this.GetOrAddTraceSource(name));
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00008816 File Offset: 0x00006A16
		private TraceSource GetOrAddTraceSource(string name)
		{
			return this._sources.GetOrAdd(name, new Func<string, TraceSource>(this.InitializeTraceSource));
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00008830 File Offset: 0x00006A30
		private TraceSource InitializeTraceSource(string traceSourceName)
		{
			TraceSource traceSource = new TraceSource(traceSourceName);
			if (traceSourceName == "Microsoft.Owin")
			{
				if (DiagnosticsLoggerFactory.HasDefaultSwitch(traceSource))
				{
					traceSource.Switch = this._rootSourceSwitch;
				}
				if (this._rootTraceListener != null)
				{
					traceSource.Listeners.Add(this._rootTraceListener);
				}
			}
			else
			{
				string text = DiagnosticsLoggerFactory.ParentSourceName(traceSourceName);
				if (DiagnosticsLoggerFactory.HasDefaultListeners(traceSource))
				{
					TraceSource orAddTraceSource = this.GetOrAddTraceSource(text);
					traceSource.Listeners.Clear();
					traceSource.Listeners.AddRange(orAddTraceSource.Listeners);
				}
				if (DiagnosticsLoggerFactory.HasDefaultSwitch(traceSource))
				{
					TraceSource orAddTraceSource2 = this.GetOrAddTraceSource(text);
					traceSource.Switch = orAddTraceSource2.Switch;
				}
			}
			return traceSource;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x000088D4 File Offset: 0x00006AD4
		private static string ParentSourceName(string traceSourceName)
		{
			int num = traceSourceName.LastIndexOf('.');
			if (num != -1)
			{
				return traceSourceName.Substring(0, num);
			}
			return "Microsoft.Owin";
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x000088FC File Offset: 0x00006AFC
		private static bool HasDefaultListeners(TraceSource traceSource)
		{
			return traceSource.Listeners.Count == 1 && traceSource.Listeners[0] is DefaultTraceListener;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00008922 File Offset: 0x00006B22
		private static bool HasDefaultSwitch(TraceSource traceSource)
		{
			return string.IsNullOrEmpty(traceSource.Switch.DisplayName) == string.IsNullOrEmpty(traceSource.Name) && traceSource.Switch.Level == SourceLevels.Off;
		}

		// Token: 0x040000D1 RID: 209
		private const string RootTraceName = "Microsoft.Owin";

		// Token: 0x040000D2 RID: 210
		private readonly SourceSwitch _rootSourceSwitch;

		// Token: 0x040000D3 RID: 211
		private readonly TraceListener _rootTraceListener;

		// Token: 0x040000D4 RID: 212
		private readonly ConcurrentDictionary<string, TraceSource> _sources = new ConcurrentDictionary<string, TraceSource>(StringComparer.OrdinalIgnoreCase);
	}
}
