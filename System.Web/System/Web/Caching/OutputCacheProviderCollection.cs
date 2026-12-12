using System;
using System.Configuration.Provider;

namespace System.Web.Caching
{
	/// <summary>Represents the collection of output-cache providers that are configured for a Web site.</summary>
	// Token: 0x0200088A RID: 2186
	public sealed class OutputCacheProviderCollection : ProviderCollection
	{
		/// <summary>Returns a reference to the named output-cache provider in the collection.</summary>
		/// <param name="name">The name of a provider in the collection.</param>
		/// <returns>A provider from the collection. </returns>
		// Token: 0x17001CC7 RID: 7367
		public OutputCacheProvider this[string name]
		{
			get
			{
				return (OutputCacheProvider)base[name];
			}
		}

		/// <summary>Inserts a provider into the collection of output-cache providers.</summary>
		/// <param name="provider">An output cache provider.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="provider" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="provider" /> is not of type <see cref="T:System.Web.Caching.OutputCacheProvider" />.</exception>
		// Token: 0x060066D4 RID: 26324 RVA: 0x0016A388 File Offset: 0x00168588
		public override void Add(ProviderBase provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (!(provider is OutputCacheProvider))
			{
				throw new ArgumentException(SR.GetString("Provider_must_implement_type", new object[] { typeof(OutputCacheProvider).Name }), "provider");
			}
			base.Add(provider);
		}

		/// <summary>Copies the output-cache providers to a compatible one-dimensional array at the specified index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the collection The array must have zero-based indexing.</param>
		/// <param name="index">The point in the array where the copying starts.</param>
		// Token: 0x060066D5 RID: 26325 RVA: 0x0016A3E0 File Offset: 0x001685E0
		public void CopyTo(OutputCacheProvider[] array, int index)
		{
			base.CopyTo(array, index);
		}
	}
}
