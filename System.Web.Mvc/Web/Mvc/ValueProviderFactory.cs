using System;

namespace System.Web.Mvc
{
	/// <summary>Represents a factory for creating value-provider objects.</summary>
	// Token: 0x0200003B RID: 59
	public abstract class ValueProviderFactory
	{
		/// <summary>Returns a value-provider object for the specified controller context.</summary>
		/// <returns>A value-provider object.</returns>
		/// <param name="controllerContext">An object that encapsulates information about the current HTTP request.</param>
		// Token: 0x06000121 RID: 289
		public abstract IValueProvider GetValueProvider(ControllerContext controllerContext);
	}
}
