using System;
using System.Collections.Generic;
using System.Linq;

namespace Telerik.Web.Data
{
	// Token: 0x02001B86 RID: 7046
	internal static class CollectionExtensions
	{
		/// <summary>
		/// Adds the elements from the specified collection - <paramref name="items" /> to the end of the target <paramref name="collection" />.
		/// </summary>
		/// <param name="collection">The collection that will be extended.</param>
		/// <param name="items">The items that will be added.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="items" /> is null</exception>
		// Token: 0x06011130 RID: 69936 RVA: 0x003C3D13 File Offset: 0x003C1F13
		public static void AddRange<T>(this ICollection<T> collection, IEnumerable<T> items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			items.ToList<T>().ForEach(new Action<T>(collection.Add));
		}
	}
}
