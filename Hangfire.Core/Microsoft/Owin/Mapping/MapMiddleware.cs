using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Mapping
{
	// Token: 0x0200014A RID: 330
	internal class MapMiddleware
	{
		// Token: 0x06000907 RID: 2311 RVA: 0x0001D8CC File Offset: 0x0001BACC
		public MapMiddleware(Func<IDictionary<string, object>, Task> next, MapOptions options)
		{
			if (next == null)
			{
				throw new ArgumentNullException("next");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			PathString pathMatch = options.PathMatch;
			this._next = next;
			this._options = options;
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0001D90C File Offset: 0x0001BB0C
		public async Task Invoke(IDictionary<string, object> environment)
		{
			IOwinContext context = new OwinContext(environment);
			PathString path = context.Request.Path;
			PathString remainingPath;
			if (path.StartsWithSegments(this._options.PathMatch, out remainingPath))
			{
				PathString pathBase = context.Request.PathBase;
				context.Request.PathBase = pathBase + this._options.PathMatch;
				context.Request.Path = remainingPath;
				await this._options.Branch(environment);
				context.Request.PathBase = pathBase;
				context.Request.Path = path;
			}
			else
			{
				await this._next(environment);
			}
		}

		// Token: 0x040002CC RID: 716
		private readonly Func<IDictionary<string, object>, Task> _next;

		// Token: 0x040002CD RID: 717
		private readonly MapOptions _options;
	}
}
