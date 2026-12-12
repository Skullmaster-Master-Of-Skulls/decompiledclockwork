using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Mapping
{
	// Token: 0x0200014D RID: 333
	internal class MapWhenMiddleware
	{
		// Token: 0x06000910 RID: 2320 RVA: 0x0001DAB8 File Offset: 0x0001BCB8
		public MapWhenMiddleware(Func<IDictionary<string, object>, Task> next, MapWhenOptions options)
		{
			if (next == null)
			{
				throw new ArgumentNullException("next");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this._next = next;
			this._options = options;
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x0001DAF0 File Offset: 0x0001BCF0
		public async Task Invoke(IDictionary<string, object> environment)
		{
			IOwinContext context = new OwinContext(environment);
			if (this._options.Predicate != null)
			{
				if (this._options.Predicate(context))
				{
					await this._options.Branch(environment);
				}
				else
				{
					await this._next(environment);
				}
			}
			else if (await this._options.PredicateAsync(context))
			{
				await this._options.Branch(environment);
			}
			else
			{
				await this._next(environment);
			}
		}

		// Token: 0x040002D0 RID: 720
		private readonly Func<IDictionary<string, object>, Task> _next;

		// Token: 0x040002D1 RID: 721
		private readonly MapWhenOptions _options;
	}
}
