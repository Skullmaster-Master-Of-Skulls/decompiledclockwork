using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Contains a collection of <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls used to provide catalogs of Web server controls that end users can add to a Web page. This class cannot be inherited.</summary>
	// Token: 0x0200052C RID: 1324
	public sealed class CatalogPartCollection : ReadOnlyCollectionBase
	{
		/// <summary>Initializes a new, empty instance of the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPartCollection" /> class.</summary>
		// Token: 0x0600431B RID: 17179 RVA: 0x000DCB5E File Offset: 0x000DAD5E
		public CatalogPartCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPartCollection" /> class by passing in an <see cref="T:System.Collections.ICollection" /> collection of <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls.</summary>
		/// <param name="catalogParts">An <see cref="T:System.Collections.ICollection" /> of <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls. </param>
		// Token: 0x0600431C RID: 17180 RVA: 0x000DCB66 File Offset: 0x000DAD66
		public CatalogPartCollection(ICollection catalogParts)
		{
			this.Initialize(null, catalogParts);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPartCollection" /> class by passing in an <see cref="T:System.Collections.ICollection" /> collection of the existing <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls in a zone, and an additional collection of controls.</summary>
		/// <param name="existingCatalogParts">An <see cref="T:System.Collections.ICollection" /> of existing <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls in a zone. </param>
		/// <param name="catalogParts">An <see cref="T:System.Collections.ICollection" /> of additional <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls. </param>
		// Token: 0x0600431D RID: 17181 RVA: 0x000DCB76 File Offset: 0x000DAD76
		public CatalogPartCollection(CatalogPartCollection existingCatalogParts, ICollection catalogParts)
		{
			this.Initialize(existingCatalogParts, catalogParts);
		}

		/// <summary>Gets or sets a member of the collection, based on its position in the collection.</summary>
		/// <param name="index">The index of a particular <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" />  in the collection. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> at the specified index in the collection.</returns>
		// Token: 0x170013AA RID: 5034
		public CatalogPart this[int index]
		{
			get
			{
				return (CatalogPart)base.InnerList[index];
			}
		}

		/// <summary>Returns a member of the collection based on a unique string identifier.</summary>
		/// <param name="id">The unique identifier for a particular <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" />  in a collection. </param>
		/// <returns>The first <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> in the collection whose ID equals the value of <paramref name="id" />.</returns>
		// Token: 0x170013AB RID: 5035
		public CatalogPart this[string id]
		{
			get
			{
				foreach (object obj in base.InnerList)
				{
					CatalogPart catalogPart = (CatalogPart)obj;
					if (string.Equals(catalogPart.ID, id, StringComparison.OrdinalIgnoreCase))
					{
						return catalogPart;
					}
				}
				return null;
			}
		}

		// Token: 0x06004320 RID: 17184 RVA: 0x000DCC04 File Offset: 0x000DAE04
		internal int Add(CatalogPart value)
		{
			return base.InnerList.Add(value);
		}

		/// <summary>Returns a value indicating whether a particular control exists in the collection.</summary>
		/// <param name="catalogPart">A <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" />  that is checked to determine whether it is in the collection. </param>
		/// <returns>A Boolean value that indicates whether a particular control is in the collection.</returns>
		// Token: 0x06004321 RID: 17185 RVA: 0x00043A98 File Offset: 0x00041C98
		public bool Contains(CatalogPart catalogPart)
		{
			return base.InnerList.Contains(catalogPart);
		}

		/// <summary>Copies the collection to an array of <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> objects.</summary>
		/// <param name="array">An array of <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" />  objects to contain the copied collection. </param>
		/// <param name="index">The starting point in the array at which to place the collection contents. </param>
		// Token: 0x06004322 RID: 17186 RVA: 0x000DCC12 File Offset: 0x000DAE12
		public void CopyTo(CatalogPart[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		/// <summary>Returns the position of a particular member of the collection.</summary>
		/// <param name="catalogPart">A <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" />  that is a member of the collection.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> that is a member of the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPartCollection" />.</returns>
		// Token: 0x06004323 RID: 17187 RVA: 0x00043A8A File Offset: 0x00041C8A
		public int IndexOf(CatalogPart catalogPart)
		{
			return base.InnerList.IndexOf(catalogPart);
		}

		// Token: 0x06004324 RID: 17188 RVA: 0x000DCC24 File Offset: 0x000DAE24
		private void Initialize(CatalogPartCollection existingCatalogParts, ICollection catalogParts)
		{
			if (existingCatalogParts != null)
			{
				foreach (object obj in existingCatalogParts)
				{
					CatalogPart catalogPart = (CatalogPart)obj;
					base.InnerList.Add(catalogPart);
				}
			}
			if (catalogParts != null)
			{
				foreach (object obj2 in catalogParts)
				{
					if (obj2 == null)
					{
						throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "catalogParts");
					}
					if (!(obj2 is CatalogPart))
					{
						throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "CatalogPart" }), "catalogParts");
					}
					base.InnerList.Add(obj2);
				}
			}
		}

		/// <summary>References a static, read-only, empty instance of the collection.</summary>
		// Token: 0x040025C0 RID: 9664
		public static readonly CatalogPartCollection Empty = new CatalogPartCollection();
	}
}
