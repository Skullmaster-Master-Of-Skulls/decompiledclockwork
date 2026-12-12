using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.States;

namespace Hangfire.Client
{
	// Token: 0x02000110 RID: 272
	public class BackgroundJobFactory : IBackgroundJobFactory
	{
		// Token: 0x060006FF RID: 1791 RVA: 0x000174A4 File Offset: 0x000156A4
		public BackgroundJobFactory()
			: this(JobFilterProviders.Providers)
		{
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x000174B4 File Offset: 0x000156B4
		public BackgroundJobFactory([NotNull] IJobFilterProvider filterProvider)
			: this(filterProvider, new CoreBackgroundJobFactory(new StateMachine(filterProvider)))
		{
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x000174C8 File Offset: 0x000156C8
		internal BackgroundJobFactory([NotNull] IJobFilterProvider filterProvider, [NotNull] IBackgroundJobFactory innerFactory)
		{
			if (filterProvider == null)
			{
				throw new ArgumentNullException("filterProvider");
			}
			if (innerFactory == null)
			{
				throw new ArgumentNullException("innerFactory");
			}
			this._filterProvider = filterProvider;
			this._innerFactory = innerFactory;
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00017500 File Offset: 0x00015700
		public BackgroundJob Create(CreateContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			JobFilterInfo filters = this.GetFilters(context.Job);
			BackgroundJob backgroundJob;
			try
			{
				backgroundJob = this.CreateWithFilters(context, filters.ClientFilters).BackgroundJob;
			}
			catch (Exception ex)
			{
				ClientExceptionContext clientExceptionContext = new ClientExceptionContext(context, ex);
				BackgroundJobFactory.InvokeExceptionFilters(clientExceptionContext, filters.ClientExceptionFilters);
				if (!clientExceptionContext.ExceptionHandled)
				{
					throw;
				}
				backgroundJob = null;
			}
			return backgroundJob;
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0001757C File Offset: 0x0001577C
		private JobFilterInfo GetFilters(Job job)
		{
			return new JobFilterInfo(this._filterProvider.GetFilters(job));
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00017590 File Offset: 0x00015790
		private CreatedContext CreateWithFilters(CreateContext context, IEnumerable<IClientFilter> filters)
		{
			CreatingContext preContext = new CreatingContext(context);
			Func<CreatedContext> func = delegate
			{
				BackgroundJob backgroundJob = this._innerFactory.Create(context);
				return new CreatedContext(context, backgroundJob, false, null);
			};
			return filters.Reverse<IClientFilter>().Aggregate(func, (Func<CreatedContext> next, IClientFilter filter) => () => BackgroundJobFactory.InvokeClientFilter(filter, preContext, next))();
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x000175F0 File Offset: 0x000157F0
		private static CreatedContext InvokeClientFilter(IClientFilter filter, CreatingContext preContext, Func<CreatedContext> continuation)
		{
			filter.OnCreating(preContext);
			if (preContext.Canceled)
			{
				return new CreatedContext(preContext, null, true, null);
			}
			bool flag = false;
			CreatedContext createdContext;
			try
			{
				createdContext = continuation();
			}
			catch (Exception ex)
			{
				flag = true;
				createdContext = new CreatedContext(preContext, null, false, ex);
				filter.OnCreated(createdContext);
				if (!createdContext.ExceptionHandled)
				{
					throw;
				}
			}
			if (!flag)
			{
				filter.OnCreated(createdContext);
			}
			return createdContext;
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0001766C File Offset: 0x0001586C
		private static void InvokeExceptionFilters(ClientExceptionContext context, IEnumerable<IClientExceptionFilter> filters)
		{
			foreach (IClientExceptionFilter clientExceptionFilter in filters.Reverse<IClientExceptionFilter>())
			{
				clientExceptionFilter.OnClientException(context);
			}
		}

		// Token: 0x04000227 RID: 551
		private readonly IJobFilterProvider _filterProvider;

		// Token: 0x04000228 RID: 552
		private readonly IBackgroundJobFactory _innerFactory;
	}
}
