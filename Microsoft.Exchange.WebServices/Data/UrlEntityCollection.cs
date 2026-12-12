using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of UrlEntity objects.
	/// </summary>
	// Token: 0x020000A4 RID: 164
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class UrlEntityCollection : ComplexPropertyCollection<UrlEntity>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.UrlEntityCollection" /> class.
		/// </summary>
		// Token: 0x06000766 RID: 1894 RVA: 0x000191A9 File Offset: 0x000181A9
		internal UrlEntityCollection()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.UrlEntityCollection" /> class.
		/// </summary>
		/// <param name="collection">The collection of objects to include.</param>
		// Token: 0x06000767 RID: 1895 RVA: 0x000191B1 File Offset: 0x000181B1
		internal UrlEntityCollection(IEnumerable<UrlEntity> collection)
		{
			if (collection != null)
			{
				collection.ForEach<UrlEntity>(new Action<UrlEntity>(base.InternalAdd));
			}
		}

		/// <summary>
		/// Creates the complex property.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>UrlEntity.</returns>
		// Token: 0x06000768 RID: 1896 RVA: 0x000191CE File Offset: 0x000181CE
		internal override UrlEntity CreateComplexProperty(string xmlElementName)
		{
			return new UrlEntity();
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>UrlEntity.</returns>
		// Token: 0x06000769 RID: 1897 RVA: 0x000191D5 File Offset: 0x000181D5
		internal override UrlEntity CreateDefaultComplexProperty()
		{
			return new UrlEntity();
		}

		/// <summary>
		/// Gets the name of the collection item XML element.
		/// </summary>
		/// <param name="complexProperty">The complex property.</param>
		/// <returns>XML element name.</returns>
		// Token: 0x0600076A RID: 1898 RVA: 0x000191DC File Offset: 0x000181DC
		internal override string GetCollectionItemXmlElementName(UrlEntity complexProperty)
		{
			return "Url";
		}
	}
}
