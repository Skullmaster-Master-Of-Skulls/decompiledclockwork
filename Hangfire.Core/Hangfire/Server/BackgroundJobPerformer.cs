using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Annotations;
using Hangfire.Common;

namespace Hangfire.Server
{
	// Token: 0x0200008F RID: 143
	public class BackgroundJobPerformer : IBackgroundJobPerformer
	{
		// Token: 0x0600043A RID: 1082 RVA: 0x0000AEE4 File Offset: 0x000090E4
		public BackgroundJobPerformer()
			: this(JobFilterProviders.Providers)
		{
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0000AEF4 File Offset: 0x000090F4
		public BackgroundJobPerformer([NotNull] IJobFilterProvider filterProvider)
			: this(filterProvider, JobActivator.Current)
		{
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0000AF04 File Offset: 0x00009104
		public BackgroundJobPerformer([NotNull] IJobFilterProvider filterProvider, [NotNull] JobActivator activator)
			: this(filterProvider, new CoreBackgroundJobPerformer(activator))
		{
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0000AF14 File Offset: 0x00009114
		internal BackgroundJobPerformer([NotNull] IJobFilterProvider filterProvider, [NotNull] IBackgroundJobPerformer innerPerformer)
		{
			if (filterProvider == null)
			{
				throw new ArgumentNullException("filterProvider");
			}
			if (innerPerformer == null)
			{
				throw new ArgumentNullException("innerPerformer");
			}
			this._filterProvider = filterProvider;
			this._innerPerformer = innerPerformer;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0000AF4C File Offset: 0x0000914C
		public object Perform(PerformContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			JobFilterInfo filters = this.GetFilters(context.BackgroundJob.Job);
			try
			{
				return this.PerformJobWithFilters(context, filters.ServerFilters);
			}
			catch (JobAbortedException)
			{
				throw;
			}
			catch (Exception ex)
			{
				if (ex is OperationCanceledException && context.CancellationToken.ShutdownToken.IsCancellationRequested)
				{
					throw;
				}
				ServerExceptionContext serverExceptionContext = new ServerExceptionContext(context, ex);
				BackgroundJobPerformer.InvokeServerExceptionFilters(serverExceptionContext, filters.ServerExceptionFilters);
				if (!serverExceptionContext.ExceptionHandled)
				{
					throw;
				}
			}
			return null;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0000AFFC File Offset: 0x000091FC
		private JobFilterInfo GetFilters(Job job)
		{
			return new JobFilterInfo(this._filterProvider.GetFilters(job));
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0000B010 File Offset: 0x00009210
		private object PerformJobWithFilters(PerformContext context, IEnumerable<IServerFilter> filters)
		{
			object result = null;
			PerformingContext preContext = new PerformingContext(context);
			Func<PerformedContext> func = delegate
			{
				result = this._innerPerformer.Perform(context);
				return new PerformedContext(context, result, false, null);
			};
			filters.Reverse<IServerFilter>().Aggregate(func, (Func<PerformedContext> next, IServerFilter filter) => () => BackgroundJobPerformer.InvokePerformFilter(filter, preContext, next))();
			return result;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0000B080 File Offset: 0x00009280
		private static PerformedContext InvokePerformFilter(IServerFilter filter, PerformingContext preContext, Func<PerformedContext> continuation)
		{
			try
			{
				filter.OnPerforming(preContext);
			}
			catch (Exception ex)
			{
				CoreBackgroundJobPerformer.HandleJobPerformanceException(ex, preContext.CancellationToken.ShutdownToken);
				throw;
			}
			if (preContext.Canceled)
			{
				return new PerformedContext(preContext, null, true, null);
			}
			bool flag = false;
			PerformedContext performedContext;
			try
			{
				performedContext = continuation();
			}
			catch (Exception ex2)
			{
				flag = true;
				performedContext = new PerformedContext(preContext, null, false, ex2);
				try
				{
					filter.OnPerformed(performedContext);
				}
				catch (Exception ex3)
				{
					CoreBackgroundJobPerformer.HandleJobPerformanceException(ex3, performedContext.CancellationToken.ShutdownToken);
					throw;
				}
				if (!performedContext.ExceptionHandled)
				{
					throw;
				}
			}
			if (!flag)
			{
				try
				{
					filter.OnPerformed(performedContext);
				}
				catch (Exception ex4)
				{
					CoreBackgroundJobPerformer.HandleJobPerformanceException(ex4, performedContext.CancellationToken.ShutdownToken);
					throw;
				}
			}
			return performedContext;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0000B164 File Offset: 0x00009364
		private static void InvokeServerExceptionFilters(ServerExceptionContext context, IEnumerable<IServerExceptionFilter> filters)
		{
			foreach (IServerExceptionFilter serverExceptionFilter in filters.Reverse<IServerExceptionFilter>())
			{
				serverExceptionFilter.OnServerException(context);
			}
		}

		// Token: 0x04000156 RID: 342
		private readonly IJobFilterProvider _filterProvider;

		// Token: 0x04000157 RID: 343
		private readonly IBackgroundJobPerformer _innerPerformer;
	}
}
