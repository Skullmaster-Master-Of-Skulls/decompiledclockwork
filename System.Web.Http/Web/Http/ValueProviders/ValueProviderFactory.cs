using System;
using System.Web.Http.Controllers;

namespace System.Web.Http.ValueProviders
{
	/// <summary>Represents a factory for creating value-provider objects.</summary>
	// Token: 0x0200019D RID: 413
	public abstract class ValueProviderFactory
	{
		/// <summary>Returns a value-provider object for the specified controller context.</summary>
		/// <returns>A value-provider object.</returns>
		/// <param name="actionContext">An object that encapsulates information about the current HTTP request.</param>
		// Token: 0x06000A78 RID: 2680
		public abstract IValueProvider GetValueProvider(HttpActionContext actionContext);
	}
}
