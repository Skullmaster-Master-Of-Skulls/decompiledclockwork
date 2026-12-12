using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Mapping
{
	/// <summary>
	/// Used to create path based branches in your application pipeline.
	/// The owin.RequestPathBase is not included in the evaluation, only owin.RequestPath.
	/// Matching paths have the matching piece removed from owin.RequestPath and added to the owin.RequestPathBase.
	/// </summary>
	// Token: 0x02000014 RID: 20
	public class MapMiddleware
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Mapping.MapMiddleware" /> class
		/// </summary>
		/// <param name="next">The normal pipeline taken for a negative match</param>
		/// <param name="options"></param>
		// Token: 0x060000BB RID: 187 RVA: 0x00003205 File Offset: 0x00001405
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

		/// <summary>
		/// Process an individual request.
		/// </summary>
		/// <param name="environment"></param>
		/// <returns></returns>
		// Token: 0x060000BC RID: 188 RVA: 0x00003480 File Offset: 0x00001680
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

		// Token: 0x04000017 RID: 23
		private readonly Func<IDictionary<string, object>, Task> _next;

		// Token: 0x04000018 RID: 24
		private readonly MapOptions _options;
	}
}
