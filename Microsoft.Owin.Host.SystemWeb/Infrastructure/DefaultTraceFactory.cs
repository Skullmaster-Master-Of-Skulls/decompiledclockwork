using System;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace Microsoft.Owin.Host.SystemWeb.Infrastructure
{
	// Token: 0x02000018 RID: 24
	internal class DefaultTraceFactory : ITraceFactory
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x000049CF File Offset: 0x00002BCF
		public ITrace Create(string name)
		{
			return new DefaultTrace(this.GetOrAddTraceSource(name));
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000049DD File Offset: 0x00002BDD
		private TraceSource GetOrAddTraceSource(string name)
		{
			return this._sources.GetOrAdd(name, new Func<string, TraceSource>(this.InitializeTraceSource));
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000049F8 File Offset: 0x00002BF8
		private TraceSource InitializeTraceSource(string key)
		{
			TraceSource traceSource = new TraceSource(key);
			if (key == "Microsoft.Owin.Host.SystemWeb")
			{
				if (DefaultTraceFactory.HasDefaultSwitch(traceSource))
				{
					traceSource.Switch = this._switch;
				}
			}
			else
			{
				if (DefaultTraceFactory.HasDefaultListeners(traceSource))
				{
					TraceSource orAddTraceSource = this.GetOrAddTraceSource("Microsoft.Owin.Host.SystemWeb");
					traceSource.Listeners.Clear();
					traceSource.Listeners.AddRange(orAddTraceSource.Listeners);
				}
				if (DefaultTraceFactory.HasDefaultSwitch(traceSource))
				{
					TraceSource orAddTraceSource2 = this.GetOrAddTraceSource("Microsoft.Owin.Host.SystemWeb");
					traceSource.Switch = orAddTraceSource2.Switch;
				}
			}
			return traceSource;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004A80 File Offset: 0x00002C80
		private static bool HasDefaultListeners(TraceSource traceSource)
		{
			return traceSource.Listeners.Count == 1 && traceSource.Listeners[0] is DefaultTraceListener;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004AA6 File Offset: 0x00002CA6
		private static bool HasDefaultSwitch(TraceSource traceSource)
		{
			return string.IsNullOrEmpty(traceSource.Switch.DisplayName) == string.IsNullOrEmpty(traceSource.Name) && traceSource.Switch.Level == SourceLevels.Off;
		}

		// Token: 0x0400004D RID: 77
		private const string RootTraceName = "Microsoft.Owin.Host.SystemWeb";

		// Token: 0x0400004E RID: 78
		private readonly SourceSwitch _switch = new SourceSwitch("Microsoft.Owin.Host.SystemWeb");

		// Token: 0x0400004F RID: 79
		private readonly ConcurrentDictionary<string, TraceSource> _sources = new ConcurrentDictionary<string, TraceSource>(StringComparer.OrdinalIgnoreCase);
	}
}
