using System;

namespace System.Web.Mvc
{
	/// <summary>Represents a factory for creating route-data value provider objects.</summary>
	// Token: 0x02000118 RID: 280
	public sealed class RouteDataValueProviderFactory : ValueProviderFactory
	{
		/// <summary>Returns a value-provider object for the specified controller context.</summary>
		/// <returns>A value-provider object.</returns>
		/// <param name="controllerContext">An object that encapsulates information about the current HTTP request.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="controllerContext" /> parameter is null.</exception>
		// Token: 0x0600075F RID: 1887 RVA: 0x00013D37 File Offset: 0x00011F37
		public override IValueProvider GetValueProvider(ControllerContext controllerContext)
		{
			if (controllerContext == null)
			{
				throw new ArgumentNullException("controllerContext");
			}
			return new RouteDataValueProvider(controllerContext);
		}
	}
}
