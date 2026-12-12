using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Implementation of IEnumerable&gt;T&lt; which is based on a List&gt;T&lt;
	/// but only exposes readonly access to that collection. This class doesn't implement
	/// any other public interfaces or public API unlike most other IEnumerable implementations
	/// which also implement other public interfaces.
	/// </summary>
	/// <typeparam name="T">The type of a single item in the enumeration.</typeparam>
	// Token: 0x02000246 RID: 582
	internal sealed class ReadOnlyEnumerable<T> : ReadOnlyEnumerable, IEnumerable<T>, IEnumerable
	{
		/// <summary>
		/// Constructor which initializes the enumerable with an empty list storage.
		/// </summary>
		// Token: 0x060012AA RID: 4778 RVA: 0x000466F1 File Offset: 0x000448F1
		internal ReadOnlyEnumerable()
			: this(new List<T>())
		{
		}

		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="sourceList">The list of values to wrap.</param>
		// Token: 0x060012AB RID: 4779 RVA: 0x000466FE File Offset: 0x000448FE
		internal ReadOnlyEnumerable(IList<T> sourceList)
			: base(sourceList)
		{
			this.sourceList = sourceList;
		}

		/// <summary>
		/// Returns the enumerator to iterate through the items.
		/// </summary>
		/// <returns>The enumerator object to use.</returns>
		// Token: 0x060012AC RID: 4780 RVA: 0x0004670E File Offset: 0x0004490E
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return this.sourceList.GetEnumerator();
		}

		/// <summary>
		/// Gets the empty instance of ReadOnlyEnumerableOfT.
		/// </summary>
		/// <returns>Returns the empty instance of ReadOnlyEnumerableOfT.</returns>
		// Token: 0x060012AD RID: 4781 RVA: 0x0004671B File Offset: 0x0004491B
		internal static ReadOnlyEnumerable<T> Empty()
		{
			return ReadOnlyEnumerable<T>.EmptyInstance.Value;
		}

		/// <summary>
		/// This internal method adds <paramref name="itemToAdd" /> to the wrapped source list. From the public's perspective, this enumerable is still readonly.
		/// </summary>
		/// <param name="itemToAdd">Item to add to the source list.</param>
		// Token: 0x060012AE RID: 4782 RVA: 0x00046727 File Offset: 0x00044927
		internal void AddToSourceList(T itemToAdd)
		{
			this.sourceList.Add(itemToAdd);
		}

		/// <summary>
		/// The IEnumerable to wrap.
		/// </summary>
		// Token: 0x040006B3 RID: 1715
		private readonly IList<T> sourceList;

		/// <summary>
		/// The empty instance of ReadOnlyEnumerableOfT.
		/// </summary>
		// Token: 0x040006B4 RID: 1716
		private static readonly SimpleLazy<ReadOnlyEnumerable<T>> EmptyInstance = new SimpleLazy<ReadOnlyEnumerable<T>>(() => new ReadOnlyEnumerable<T>(new ReadOnlyCollection<T>(new List<T>(0))), true);
	}
}
