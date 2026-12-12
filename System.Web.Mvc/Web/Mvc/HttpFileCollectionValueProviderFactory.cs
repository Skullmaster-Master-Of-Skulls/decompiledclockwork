using System;

namespace System.Web.Mvc
{
	/// <summary>Represents a class that is responsible for creating a new instance of an HTTP file collection value provider object.</summary>
	// Token: 0x02000111 RID: 273
	public sealed class HttpFileCollectionValueProviderFactory : ValueProviderFactory
	{
		/// <summary>Returns a value provider object for the specified controller context.</summary>
		/// <returns>An HTTP file collection value provider.</returns>
		/// <param name="controllerContext">An object that encapsulates information about the HTTP request.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="controllerContext" /> parameter is null.</exception>
		// Token: 0x06000750 RID: 1872 RVA: 0x00013B99 File Offset: 0x00011D99
		public override IValueProvider GetValueProvider(ControllerContext controllerContext)
		{
			if (controllerContext == null)
			{
				throw new ArgumentNullException("controllerContext");
			}
			return new HttpFileCollectionValueProvider(controllerContext);
		}
	}
}
