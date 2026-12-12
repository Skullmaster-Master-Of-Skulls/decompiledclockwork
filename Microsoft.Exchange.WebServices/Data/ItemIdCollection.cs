using System;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of item Ids.
	/// </summary>
	// Token: 0x0200006E RID: 110
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class ItemIdCollection : ComplexPropertyCollection<ItemId>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ItemIdCollection" /> class.
		/// </summary>
		// Token: 0x06000510 RID: 1296 RVA: 0x0001211C File Offset: 0x0001111C
		internal ItemIdCollection()
		{
		}

		/// <summary>
		/// Creates the complex property.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>ItemId.</returns>
		// Token: 0x06000511 RID: 1297 RVA: 0x00012124 File Offset: 0x00011124
		internal override ItemId CreateComplexProperty(string xmlElementName)
		{
			return new ItemId();
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>ItemId.</returns>
		// Token: 0x06000512 RID: 1298 RVA: 0x0001212B File Offset: 0x0001112B
		internal override ItemId CreateDefaultComplexProperty()
		{
			return new ItemId();
		}

		/// <summary>
		/// Gets the name of the collection item XML element.
		/// </summary>
		/// <param name="complexProperty">The complex property.</param>
		/// <returns>XML element name.</returns>
		// Token: 0x06000513 RID: 1299 RVA: 0x00012132 File Offset: 0x00011132
		internal override string GetCollectionItemXmlElementName(ItemId complexProperty)
		{
			return complexProperty.GetXmlElementName();
		}
	}
}
