using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of ContactEntity objects.
	/// </summary>
	// Token: 0x02000045 RID: 69
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class ContactEntityCollection : ComplexPropertyCollection<ContactEntity>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ContactEntityCollection" /> class.
		/// </summary>
		// Token: 0x06000328 RID: 808 RVA: 0x0000C5AB File Offset: 0x0000B5AB
		internal ContactEntityCollection()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ContactEntityCollection" /> class.
		/// </summary>
		/// <param name="collection">The collection of objects to include.</param>
		// Token: 0x06000329 RID: 809 RVA: 0x0000C5B3 File Offset: 0x0000B5B3
		internal ContactEntityCollection(IEnumerable<ContactEntity> collection)
		{
			if (collection != null)
			{
				collection.ForEach<ContactEntity>(new Action<ContactEntity>(base.InternalAdd));
			}
		}

		/// <summary>
		/// Creates the complex property.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>ContactEntity.</returns>
		// Token: 0x0600032A RID: 810 RVA: 0x0000C5D0 File Offset: 0x0000B5D0
		internal override ContactEntity CreateComplexProperty(string xmlElementName)
		{
			return new ContactEntity();
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>ContactEntity.</returns>
		// Token: 0x0600032B RID: 811 RVA: 0x0000C5D7 File Offset: 0x0000B5D7
		internal override ContactEntity CreateDefaultComplexProperty()
		{
			return new ContactEntity();
		}

		/// <summary>
		/// Gets the name of the collection item XML element.
		/// </summary>
		/// <param name="complexProperty">The complex property.</param>
		/// <returns>XML element name.</returns>
		// Token: 0x0600032C RID: 812 RVA: 0x0000C5DE File Offset: 0x0000B5DE
		internal override string GetCollectionItemXmlElementName(ContactEntity complexProperty)
		{
			return "Contact";
		}
	}
}
