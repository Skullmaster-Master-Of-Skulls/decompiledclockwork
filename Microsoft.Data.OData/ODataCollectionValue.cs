using System;
using System.Collections;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// OData representation of a Collection.
	/// </summary>
	// Token: 0x02000297 RID: 663
	public sealed class ODataCollectionValue : ODataValue
	{
		/// <summary>Gets or sets the type of the collection value.</summary>
		/// <returns>The type of the collection value.</returns>
		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001657 RID: 5719 RVA: 0x00051B55 File Offset: 0x0004FD55
		// (set) Token: 0x06001658 RID: 5720 RVA: 0x00051B5D File Offset: 0x0004FD5D
		public string TypeName { get; set; }

		/// <summary>Gets or sets the items in the bag value.</summary>
		/// <returns>The items in the bag value.</returns>
		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001659 RID: 5721 RVA: 0x00051B66 File Offset: 0x0004FD66
		// (set) Token: 0x0600165A RID: 5722 RVA: 0x00051B6E File Offset: 0x0004FD6E
		public IEnumerable Items { get; set; }
	}
}
