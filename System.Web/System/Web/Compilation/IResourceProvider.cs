using System;
using System.Globalization;
using System.Resources;

namespace System.Web.Compilation
{
	/// <summary>Defines the interface a class must implement to act as a resource provider.</summary>
	// Token: 0x02000845 RID: 2117
	public interface IResourceProvider
	{
		/// <summary>Returns a resource object for the key and culture.</summary>
		/// <param name="resourceKey">The key identifying a particular resource.</param>
		/// <param name="culture">The culture identifying a localized value for the resource.</param>
		/// <returns>An <see cref="T:System.Object" /> that contains the resource value for the <paramref name="resourceKey" /> and <paramref name="culture" />.</returns>
		// Token: 0x0600649F RID: 25759
		object GetObject(string resourceKey, CultureInfo culture);

		/// <summary>Gets an object to read resource values from a source.</summary>
		/// <returns>The <see cref="T:System.Resources.IResourceReader" /> associated with the current resource provider.</returns>
		// Token: 0x17001C57 RID: 7255
		// (get) Token: 0x060064A0 RID: 25760
		IResourceReader ResourceReader { get; }
	}
}
