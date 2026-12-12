using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Web.Http.ValueProviders.Providers
{
	/// <summary>Represents a value provider whose values come from a list of value providers that implements the <see cref="T:System.Collections.IEnumerable" /> interface.</summary>
	// Token: 0x0200019C RID: 412
	public class CompositeValueProvider : Collection<IValueProvider>, IEnumerableValueProvider, IValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ValueProviders.Providers.CompositeValueProvider" /> class.</summary>
		// Token: 0x06000A70 RID: 2672 RVA: 0x0002312D File Offset: 0x0002132D
		public CompositeValueProvider()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ValueProviders.Providers.CompositeValueProvider" /> class.</summary>
		/// <param name="list">The list of value providers.</param>
		// Token: 0x06000A71 RID: 2673 RVA: 0x00023135 File Offset: 0x00021335
		public CompositeValueProvider(IList<IValueProvider> list)
			: base(list)
		{
		}

		/// <summary>Determines whether the collection contains the specified <paramref name="prefix" />.</summary>
		/// <returns>true if the collection contains the specified <paramref name="prefix" />; otherwise, false.</returns>
		/// <param name="prefix">The prefix to search for.</param>
		// Token: 0x06000A72 RID: 2674 RVA: 0x00023140 File Offset: 0x00021340
		public virtual bool ContainsPrefix(string prefix)
		{
			foreach (IValueProvider valueProvider in this)
			{
				if (valueProvider.ContainsPrefix(prefix))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Retrieves a value object using the specified <paramref name="key" />.</summary>
		/// <returns>The value object for the specified <paramref name="key" />.</returns>
		/// <param name="key">The key of the value object to retrieve.</param>
		// Token: 0x06000A73 RID: 2675 RVA: 0x00023194 File Offset: 0x00021394
		public virtual ValueProviderResult GetValue(string key)
		{
			int count = base.Items.Count;
			for (int i = 0; i < count; i++)
			{
				IValueProvider valueProvider = base.Items[i];
				ValueProviderResult value = valueProvider.GetValue(key);
				if (value != null)
				{
					return value;
				}
			}
			return null;
		}

		/// <summary>Retrieves the keys from the specified <paramref name="prefix" />.</summary>
		/// <returns>The keys from the specified <paramref name="prefix" />.</returns>
		/// <param name="prefix">The prefix from which keys are retrieved.</param>
		// Token: 0x06000A74 RID: 2676 RVA: 0x000231D4 File Offset: 0x000213D4
		public virtual IDictionary<string, string> GetKeysFromPrefix(string prefix)
		{
			foreach (IValueProvider valueProvider in this)
			{
				IDictionary<string, string> keysFromPrefixFromProvider = CompositeValueProvider.GetKeysFromPrefixFromProvider(valueProvider, prefix);
				if (keysFromPrefixFromProvider != null && keysFromPrefixFromProvider.Count > 0)
				{
					return keysFromPrefixFromProvider;
				}
			}
			return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x0002323C File Offset: 0x0002143C
		internal static IDictionary<string, string> GetKeysFromPrefixFromProvider(IValueProvider provider, string prefix)
		{
			IEnumerableValueProvider enumerableValueProvider = provider as IEnumerableValueProvider;
			if (enumerableValueProvider == null)
			{
				return null;
			}
			return enumerableValueProvider.GetKeysFromPrefix(prefix);
		}

		/// <summary>Inserts an element into the collection at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="item" /> should be inserted.</param>
		/// <param name="item">The object to insert.</param>
		// Token: 0x06000A76 RID: 2678 RVA: 0x0002325C File Offset: 0x0002145C
		protected override void InsertItem(int index, IValueProvider item)
		{
			if (item == null)
			{
				throw Error.ArgumentNull("item");
			}
			base.InsertItem(index, item);
		}

		/// <summary>Replaces the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to replace.</param>
		/// <param name="item">The new value for the element at the specified index.</param>
		// Token: 0x06000A77 RID: 2679 RVA: 0x00023274 File Offset: 0x00021474
		protected override void SetItem(int index, IValueProvider item)
		{
			if (item == null)
			{
				throw Error.ArgumentNull("item");
			}
			base.SetItem(index, item);
		}
	}
}
