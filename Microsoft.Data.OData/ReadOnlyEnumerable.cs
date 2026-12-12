using System;
using System.Collections;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Implementation of IEnumerable which is based on another IEnumerable
	/// but only exposes readonly access to that collection. This class doesn't implement
	/// any other public interfaces or public API unlike most other IEnumerable implementations
	/// which also implement other public interfaces.
	/// </summary>
	// Token: 0x02000245 RID: 581
	internal class ReadOnlyEnumerable : IEnumerable
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="sourceEnumerable">The enumerable to wrap.</param>
		// Token: 0x060012A8 RID: 4776 RVA: 0x000466D5 File Offset: 0x000448D5
		internal ReadOnlyEnumerable(IEnumerable sourceEnumerable)
		{
			this.sourceEnumerable = sourceEnumerable;
		}

		/// <summary>
		/// Returns the enumerator to iterate through the items.
		/// </summary>
		/// <returns>The enumerator object to use.</returns>
		// Token: 0x060012A9 RID: 4777 RVA: 0x000466E4 File Offset: 0x000448E4
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.sourceEnumerable.GetEnumerator();
		}

		/// <summary>
		/// The IEnumerable to wrap.
		/// </summary>
		// Token: 0x040006B2 RID: 1714
		private readonly IEnumerable sourceEnumerable;
	}
}
