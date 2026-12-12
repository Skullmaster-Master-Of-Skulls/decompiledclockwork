using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of ContactPhoneEntity objects.
	/// </summary>
	// Token: 0x02000047 RID: 71
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class ContactPhoneEntityCollection : ComplexPropertyCollection<ContactPhoneEntity>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ContactPhoneEntityCollection" /> class.
		/// </summary>
		// Token: 0x06000335 RID: 821 RVA: 0x0000C691 File Offset: 0x0000B691
		internal ContactPhoneEntityCollection()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ContactPhoneEntityCollection" /> class.
		/// </summary>
		/// <param name="collection">The collection of objects to include.</param>
		// Token: 0x06000336 RID: 822 RVA: 0x0000C699 File Offset: 0x0000B699
		internal ContactPhoneEntityCollection(IEnumerable<ContactPhoneEntity> collection)
		{
			if (collection != null)
			{
				collection.ForEach<ContactPhoneEntity>(new Action<ContactPhoneEntity>(base.InternalAdd));
			}
		}

		/// <summary>
		/// Creates the complex property.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>ContactPhoneEntity.</returns>
		// Token: 0x06000337 RID: 823 RVA: 0x0000C6B6 File Offset: 0x0000B6B6
		internal override ContactPhoneEntity CreateComplexProperty(string xmlElementName)
		{
			return new ContactPhoneEntity();
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>ContactPhoneEntity.</returns>
		// Token: 0x06000338 RID: 824 RVA: 0x0000C6BD File Offset: 0x0000B6BD
		internal override ContactPhoneEntity CreateDefaultComplexProperty()
		{
			return new ContactPhoneEntity();
		}

		/// <summary>
		/// Gets the name of the collection item XML element.
		/// </summary>
		/// <param name="complexProperty">The complex property.</param>
		/// <returns>XML element name.</returns>
		// Token: 0x06000339 RID: 825 RVA: 0x0000C6C4 File Offset: 0x0000B6C4
		internal override string GetCollectionItemXmlElementName(ContactPhoneEntity complexProperty)
		{
			return "Phone";
		}
	}
}
