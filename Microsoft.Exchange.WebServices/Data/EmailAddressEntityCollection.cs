using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of EmailAddressEntity objects.
	/// </summary>
	// Token: 0x02000056 RID: 86
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class EmailAddressEntityCollection : ComplexPropertyCollection<EmailAddressEntity>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.EmailAddressEntityCollection" /> class.
		/// </summary>
		// Token: 0x060003CF RID: 975 RVA: 0x0000DFC1 File Offset: 0x0000CFC1
		internal EmailAddressEntityCollection()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.EmailAddressEntityCollection" /> class.
		/// </summary>
		/// <param name="collection">The collection of objects to include.</param>
		// Token: 0x060003D0 RID: 976 RVA: 0x0000DFC9 File Offset: 0x0000CFC9
		internal EmailAddressEntityCollection(IEnumerable<EmailAddressEntity> collection)
		{
			if (collection != null)
			{
				collection.ForEach<EmailAddressEntity>(new Action<EmailAddressEntity>(base.InternalAdd));
			}
		}

		/// <summary>
		/// Creates the complex property.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>EmailAddressEntity.</returns>
		// Token: 0x060003D1 RID: 977 RVA: 0x0000DFE6 File Offset: 0x0000CFE6
		internal override EmailAddressEntity CreateComplexProperty(string xmlElementName)
		{
			return new EmailAddressEntity();
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>EmailAddressEntity.</returns>
		// Token: 0x060003D2 RID: 978 RVA: 0x0000DFED File Offset: 0x0000CFED
		internal override EmailAddressEntity CreateDefaultComplexProperty()
		{
			return new EmailAddressEntity();
		}

		/// <summary>
		/// Gets the name of the collection item XML element.
		/// </summary>
		/// <param name="complexProperty">The complex property.</param>
		/// <returns>XML element name.</returns>
		// Token: 0x060003D3 RID: 979 RVA: 0x0000DFF4 File Offset: 0x0000CFF4
		internal override string GetCollectionItemXmlElementName(EmailAddressEntity complexProperty)
		{
			return "EmailAddress";
		}
	}
}
