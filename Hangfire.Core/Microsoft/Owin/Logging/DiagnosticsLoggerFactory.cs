using System;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace Microsoft.Owin.Logging
{
	// Token: 0x0200017C RID: 380
	internal class DiagnosticsLoggerFactory : ILoggerFactory
	{
		// Token: 0x06000AF4 RID: 2804 RVA: 0x00022378 File Offset: 0x00020578
		public DiagnosticsLoggerFactory()
		{
			this._rootSourceSwitch = new SourceSwitch("Microsoft.Owin");
			this._rootTraceListener = null;
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x000223A8 File Offset: 0x000205A8
		public DiagnosticsLoggerFactory(SourceSwitch rootSourceSwitch, TraceListener rootTraceListener)
		{
			this._rootSourceSwitch = rootSourceSwitch ?? new SourceSwitch("Microsoft.Owin");
			this._rootTraceListener = rootTraceListener;
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x000223E0 File Offset: 0x000205E0
		public ILogger Create(string name)
		{
			return new DiagnosticsLogger(this.GetOrAddTraceSource(name));
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x000223F0 File Offset: 0x000205F0
		private TraceSource GetOrAddTraceSource(string name)
		{
			return this._sources.GetOrAdd(name, new Func<string, TraceSource>(this.InitializeTraceSource));
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x0002240C File Offset: 0x0002060C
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

		// Token: 0x06000AF9 RID: 2809 RVA: 0x000224C4 File Offset: 0x000206C4
		private static string ParentSourceName(string traceSourceName)
		{
			int num = traceSourceName.LastIndexOf('.');
			if (num != -1)
			{
				return traceSourceName.Substring(0, num);
			}
			return "Microsoft.Owin";
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x000224F4 File Offset: 0x000206F4
		private static bool HasDefaultListeners(TraceSource traceSource)
		{
			return traceSource.Listeners.Count == 1 && traceSource.Listeners[0] is DefaultTraceListener;
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00022520 File Offset: 0x00020720
		private static bool HasDefaultSwitch(TraceSource traceSource)
		{
			return string.IsNullOrEmpty(traceSource.Switch.DisplayName) == string.IsNullOrEmpty(traceSource.Name) && traceSource.Switch.Level == SourceLevels.Off;
		}

		// Token: 0x0400033A RID: 826
		private const string RootTraceName = "Microsoft.Owin";

		// Token: 0x0400033B RID: 827
		private readonly SourceSwitch _rootSourceSwitch;

		// Token: 0x0400033C RID: 828
		private readonly TraceListener _rootTraceListener;

		// Token: 0x0400033D RID: 829
		private readonly ConcurrentDictionary<string, TraceSource> _sources = new ConcurrentDictionary<string, TraceSource>(StringComparer.OrdinalIgnoreCase);
	}
}
