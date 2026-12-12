using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Web.ModelBinding
{
	/// <summary>Represents the collection of value-provider objects for the application.</summary>
	// Token: 0x0200066D RID: 1645
	public class ValueProviderCollection : Collection<IValueProvider>, IValueProvider, IUnvalidatedValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ValueProviderCollection" /> class.</summary>
		// Token: 0x0600504F RID: 20559 RVA: 0x0011523A File Offset: 0x0011343A
		public ValueProviderCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ValueProviderCollection" /> class by using the specified collection of value providers.</summary>
		/// <param name="list">The collection of value providers.</param>
		// Token: 0x06005050 RID: 20560 RVA: 0x00115242 File Offset: 0x00113442
		public ValueProviderCollection(IList<IValueProvider> list)
			: base(list)
		{
		}

		/// <summary>Returns a value that indicates whether any value provider in the collection contains the specified prefix.</summary>
		/// <param name="prefix">The prefix.</param>
		/// <returns>
		///     <see langword="true" /> if any value provider in the collection contains the specified prefix; otherwise, <see langword="false" />.</returns>
		// Token: 0x06005051 RID: 20561 RVA: 0x0011524C File Offset: 0x0011344C
		public virtual bool ContainsPrefix(string prefix)
		{
			return this.Any<IValueProvider>((IValueProvider vp) => vp.ContainsPrefix(prefix));
		}

		/// <summary>Returns a value object using the specified key.</summary>
		/// <param name="key">The key of the value object to retrieve.</param>
		/// <returns>The value object.</returns>
		// Token: 0x06005052 RID: 20562 RVA: 0x00115278 File Offset: 0x00113478
		public virtual ValueProviderResult GetValue(string key)
		{
			return this.GetValue(key, false);
		}

		/// <summary>Returns a value object using the specified key and optionally specifies whether validation should be skipped.</summary>
		/// <param name="key">The key of the value object to retrieve.</param>
		/// <param name="skipValidation">
		///       <see langword="true" /> to skip validation; otherwise, <see langword="false" />. </param>
		/// <returns>The value object.</returns>
		// Token: 0x06005053 RID: 20563 RVA: 0x00115284 File Offset: 0x00113484
		public virtual ValueProviderResult GetValue(string key, bool skipValidation)
		{
			return (from provider in this
				let result = ValueProviderCollection.GetValueFromProvider(provider, key, skipValidation)
				where result != null
				select result).FirstOrDefault<ValueProviderResult>();
		}

		// Token: 0x06005054 RID: 20564 RVA: 0x00115304 File Offset: 0x00113504
		internal static ValueProviderResult GetValueFromProvider(IValueProvider provider, string key, bool skipValidation)
		{
			IUnvalidatedValueProvider unvalidatedValueProvider = provider as IUnvalidatedValueProvider;
			if (unvalidatedValueProvider == null)
			{
				return provider.GetValue(key);
			}
			return unvalidatedValueProvider.GetValue(key, skipValidation);
		}

		/// <summary>Inserts the specified value provider object into the collection at the specified index location.</summary>
		/// <param name="index">The zero-based index location at which to insert the value provider into the collection.</param>
		/// <param name="item">The value provider object to insert.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="item" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06005055 RID: 20565 RVA: 0x0011532B File Offset: 0x0011352B
		protected override void InsertItem(int index, IValueProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.InsertItem(index, item);
		}

		/// <summary>Replaces the value provider at the specified index location with a new value provider.</summary>
		/// <param name="index">The zero-based index of the element to replace.</param>
		/// <param name="item">The new value for the element at the specified index.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="item" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06005056 RID: 20566 RVA: 0x00115343 File Offset: 0x00113543
		protected override void SetItem(int index, IValueProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.SetItem(index, item);
		}
	}
}
