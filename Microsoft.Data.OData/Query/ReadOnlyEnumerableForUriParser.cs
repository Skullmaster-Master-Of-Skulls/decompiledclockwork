using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Implementation of IEnumerable which is based on another IEnumerable
	/// but only exposes readonly access to that collection. This class doesn't implement
	/// any other public interfaces or public API unlike most other IEnumerable implementations
	/// which also implement other public interfaces.
	/// </summary>
	/// <typeparam name="T">The type of the items in the read-only enumerable.</typeparam>
	// Token: 0x02000087 RID: 135
	internal sealed class ReadOnlyEnumerableForUriParser<T> : IEnumerable<T>, IEnumerable
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="sourceEnumerable">The enumerable to wrap.</param>
		// Token: 0x06000336 RID: 822 RVA: 0x0000B547 File Offset: 0x00009747
		internal ReadOnlyEnumerableForUriParser(IEnumerable<T> sourceEnumerable)
		{
			this.sourceEnumerable = sourceEnumerable;
		}

		/// <summary>
		/// Returns the enumerator to iterate through the items.
		/// </summary>
		/// <returns>The enumerator object to use.</returns>
		// Token: 0x06000337 RID: 823 RVA: 0x0000B556 File Offset: 0x00009756
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return this.sourceEnumerable.GetEnumerator();
		}

		/// <summary>
		/// Returns the (non-generic) enumerator to iterate through the items.
		/// </summary>
		/// <returns>The enumerator object to use.</returns>
		// Token: 0x06000338 RID: 824 RVA: 0x0000B563 File Offset: 0x00009763
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.sourceEnumerable.GetEnumerator();
		}

		/// <summary>
		/// The IEnumerable to wrap.
		/// </summary>
		// Token: 0x040000F6 RID: 246
		private IEnumerable<T> sourceEnumerable;
	}
}
