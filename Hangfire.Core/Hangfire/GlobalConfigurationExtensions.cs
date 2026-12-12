using System;
using System.ComponentModel;
using Hangfire.Annotations;
using Hangfire.Dashboard;
using Hangfire.Dashboard.Pages;
using Hangfire.Logging;
using Hangfire.Logging.LogProviders;

namespace Hangfire
{
	// Token: 0x02000023 RID: 35
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class GlobalConfigurationExtensions
	{
		// Token: 0x06000112 RID: 274 RVA: 0x00004FA8 File Offset: 0x000031A8
		public static IGlobalConfiguration<TStorage> UseStorage<TStorage>([NotNull] this IGlobalConfiguration configuration, [NotNull] TStorage storage) where TStorage : JobStorage
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			return configuration.Use(storage, delegate(TStorage x)
			{
				JobStorage.Current = x;
			});
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000500C File Offset: 0x0000320C
		public static IGlobalConfiguration<TActivator> UseActivator<TActivator>([NotNull] this IGlobalConfiguration configuration, [NotNull] TActivator activator) where TActivator : JobActivator
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			if (activator == null)
			{
				throw new ArgumentNullException("activator");
			}
			return configuration.Use(activator, delegate(TActivator x)
			{
				JobActivator.Current = x;
			});
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00005070 File Offset: 0x00003270
		public static IGlobalConfiguration<JobActivator> UseDefaultActivator([NotNull] this IGlobalConfiguration configuration)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			return configuration.UseActivator(new JobActivator());
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00005090 File Offset: 0x00003290
		public static IGlobalConfiguration<TLogProvider> UseLogProvider<TLogProvider>([NotNull] this IGlobalConfiguration configuration, [NotNull] TLogProvider provider) where TLogProvider : ILogProvider
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			return configuration.Use(provider, delegate(TLogProvider x)
			{
				LogProvider.SetCurrentLogProvider(x);
			});
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000050F4 File Offset: 0x000032F4
		public static IGlobalConfiguration<NLogLogProvider> UseNLogLogProvider([NotNull] this IGlobalConfiguration configuration)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			return configuration.UseLogProvider(new NLogLogProvider());
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00005114 File Offset: 0x00003314
		public static IGlobalConfiguration<ColouredConsoleLogProvider> UseColouredConsoleLogProvider([NotNull] this IGlobalConfiguration configuration)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			return configuration.UseLogProvider(new ColouredConsoleLogProvider());
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00005134 File Offset: 0x00003334
		public static IGlobalConfiguration<Log4NetLogProvider> UseLog4NetLogProvider([NotNull] this IGlobalConfiguration configuration)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			return configuration.UseLogProvider(new Log4NetLogProvider());
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00005154 File Offset: 0x00003354
		public static IGlobalConfiguration<ElmahLogProvider> UseElmahLogProvider([NotNull] this IGlobalConfiguration configuration)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			return configuration.UseLogProvider(new ElmahLogProvider());
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00005174 File Offset: 0x00003374
		public static IGlobalConfiguration<ElmahLogProvider> UseElmahLogProvider([NotNull] this IGlobalConfiguration configuration, LogLevel minLevel)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			return configuration.UseLogProvider(new ElmahLogProvider(minLevel));
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00005194 File Offset: 0x00003394
		public static IGlobalConfiguration<EntLibLogProvider> UseEntLibLogProvider([NotNull] this IGlobalConfiguration configuration)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			return configuration.UseLogProvider(new EntLibLogProvider());
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000051B4 File Offset: 0x000033B4
		public static IGlobalConfiguration<SerilogLogProvider> UseSerilogLogProvider([NotNull] this IGlobalConfiguration configuration)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			return configuration.UseLogProvider(new SerilogLogProvider());
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000051D4 File Offset: 0x000033D4
		public static IGlobalConfiguration<LoupeLogProvider> UseLoupeLogProvider([NotNull] this IGlobalConfiguration configuration)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			return configuration.UseLogProvider(new LoupeLogProvider());
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000051F4 File Offset: 0x000033F4
		public static IGlobalConfiguration<TFilter> UseFilter<TFilter>([NotNull] this IGlobalConfiguration configuration, [NotNull] TFilter filter)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			if (filter == null)
			{
				throw new ArgumentNullException("filter");
			}
			return configuration.Use(filter, delegate(TFilter x)
			{
				GlobalJobFilters.Filters.Add(x);
			});
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00005258 File Offset: 0x00003458
		public static IGlobalConfiguration UseDashboardMetric([NotNull] this IGlobalConfiguration configuration, [NotNull] DashboardMetric metric)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			if (metric == null)
			{
				throw new ArgumentNullException("metric");
			}
			DashboardMetrics.AddMetric(metric);
			HomePage.Metrics.Add(metric);
			return configuration;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00005290 File Offset: 0x00003490
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IGlobalConfiguration<T> Use<T>([NotNull] this IGlobalConfiguration configuration, T entry, [NotNull] Action<T> entryAction)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			entryAction(entry);
			return new GlobalConfigurationExtensions.ConfigurationEntry<T>(entry);
		}

		// Token: 0x0200018B RID: 395
		private class ConfigurationEntry<T> : IGlobalConfiguration<T>, IGlobalConfiguration
		{
			// Token: 0x06000B44 RID: 2884 RVA: 0x000230D8 File Offset: 0x000212D8
			public ConfigurationEntry(T entry)
			{
				this.Entry = entry;
			}

			// Token: 0x17000339 RID: 825
			// (get) Token: 0x06000B45 RID: 2885 RVA: 0x000230E8 File Offset: 0x000212E8
			public T Entry { get; }
		}
	}
}
