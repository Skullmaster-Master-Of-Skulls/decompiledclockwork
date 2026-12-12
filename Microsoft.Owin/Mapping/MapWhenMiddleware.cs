using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Mapping
{
	/// <summary>
	/// Determines if the request should take a specific branch of the pipeline by passing the environment
	/// to a user defined callback.
	/// </summary>
	// Token: 0x02000017 RID: 23
	public class MapWhenMiddleware
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Mapping.MapWhenMiddleware" /> class
		/// </summary>
		/// <param name="next">The normal application pipeline</param>
		/// <param name="options"></param>
		// Token: 0x060000C4 RID: 196 RVA: 0x00003606 File Offset: 0x00001806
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

		/// <summary>
		/// Process an individual request.
		/// </summary>
		/// <param name="environment"></param>
		/// <returns></returns>
		// Token: 0x060000C5 RID: 197 RVA: 0x00003974 File Offset: 0x00001B74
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

		// Token: 0x0400001B RID: 27
		private readonly Func<IDictionary<string, object>, Task> _next;

		// Token: 0x0400001C RID: 28
		private readonly MapWhenOptions _options;
	}
}
