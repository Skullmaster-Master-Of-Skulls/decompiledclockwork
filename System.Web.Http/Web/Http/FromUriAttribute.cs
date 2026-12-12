using System;
using System.Collections.Generic;
using System.Web.Http.ModelBinding;
using System.Web.Http.ValueProviders;

namespace System.Web.Http
{
	/// <summary>An attribute that specifies that an action parameter comes from the URI of the incoming <see cref="T:System.Net.Http.HttpRequestMessage" />.</summary>
	// Token: 0x02000198 RID: 408
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Parameter, Inherited = true, AllowMultiple = false)]
	public sealed class FromUriAttribute : ModelBinderAttribute
	{
		/// <summary>Gets the value provider factories for the model binder.</summary>
		/// <returns>A collection of <see cref="T:System.Web.Http.ValueProviders.ValueProviderFactory" /> objects.</returns>
		/// <param name="configuration">The configuration.</param>
		// Token: 0x06000A6A RID: 2666 RVA: 0x000230F8 File Offset: 0x000212F8
		public override IEnumerable<ValueProviderFactory> GetValueProviderFactories(HttpConfiguration configuration)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			foreach (ValueProviderFactory f in base.GetValueProviderFactories(configuration))
			{
				if (f is IUriValueProviderFactory)
				{
					yield return f;
				}
			}
			yield break;
		}
	}
}
