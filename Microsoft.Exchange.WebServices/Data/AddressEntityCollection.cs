using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of AddressEntity objects.
	/// </summary>
	// Token: 0x0200002F RID: 47
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class AddressEntityCollection : ComplexPropertyCollection<AddressEntity>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AddressEntityCollection" /> class.
		/// </summary>
		// Token: 0x0600022E RID: 558 RVA: 0x00009AEB File Offset: 0x00008AEB
		internal AddressEntityCollection()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AddressEntityCollection" /> class.
		/// </summary>
		/// <param name="collection">The collection of objects to include.</param>
		// Token: 0x0600022F RID: 559 RVA: 0x00009AF3 File Offset: 0x00008AF3
		internal AddressEntityCollection(IEnumerable<AddressEntity> collection)
		{
			if (collection != null)
			{
				collection.ForEach<AddressEntity>(new Action<AddressEntity>(base.InternalAdd));
			}
		}

		/// <summary>
		/// Creates the complex property.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>AddressEntity.</returns>
		// Token: 0x06000230 RID: 560 RVA: 0x00009B10 File Offset: 0x00008B10
		internal override AddressEntity CreateComplexProperty(string xmlElementName)
		{
			return new AddressEntity();
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>AddressEntity.</returns>
		// Token: 0x06000231 RID: 561 RVA: 0x00009B17 File Offset: 0x00008B17
		internal override AddressEntity CreateDefaultComplexProperty()
		{
			return new AddressEntity();
		}

		/// <summary>
		/// Gets the name of the collection item XML element.
		/// </summary>
		/// <param name="complexProperty">The complex property.</param>
		/// <returns>XML element name.</returns>
		// Token: 0x06000232 RID: 562 RVA: 0x00009B1E File Offset: 0x00008B1E
		internal override string GetCollectionItemXmlElementName(AddressEntity complexProperty)
		{
			return "Address";
		}
	}
}
