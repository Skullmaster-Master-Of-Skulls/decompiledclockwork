using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of PhoneEntity objects.
	/// </summary>
	// Token: 0x02000081 RID: 129
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class PhoneEntityCollection : ComplexPropertyCollection<PhoneEntity>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.PhoneEntityCollection" /> class.
		/// </summary>
		// Token: 0x060005DB RID: 1499 RVA: 0x00014241 File Offset: 0x00013241
		internal PhoneEntityCollection()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.PhoneEntityCollection" /> class.
		/// </summary>
		/// <param name="collection">The collection of objects to include.</param>
		// Token: 0x060005DC RID: 1500 RVA: 0x00014249 File Offset: 0x00013249
		internal PhoneEntityCollection(IEnumerable<PhoneEntity> collection)
		{
			if (collection != null)
			{
				collection.ForEach<PhoneEntity>(new Action<PhoneEntity>(base.InternalAdd));
			}
		}

		/// <summary>
		/// Creates the complex property.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>PhoneEntity.</returns>
		// Token: 0x060005DD RID: 1501 RVA: 0x00014266 File Offset: 0x00013266
		internal override PhoneEntity CreateComplexProperty(string xmlElementName)
		{
			return new PhoneEntity();
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>PhoneEntity.</returns>
		// Token: 0x060005DE RID: 1502 RVA: 0x0001426D File Offset: 0x0001326D
		internal override PhoneEntity CreateDefaultComplexProperty()
		{
			return new PhoneEntity();
		}

		/// <summary>
		/// Gets the name of the collection item XML element.
		/// </summary>
		/// <param name="complexProperty">The complex property.</param>
		/// <returns>XML element name.</returns>
		// Token: 0x060005DF RID: 1503 RVA: 0x00014274 File Offset: 0x00013274
		internal override string GetCollectionItemXmlElementName(PhoneEntity complexProperty)
		{
			return "Phone";
		}
	}
}
