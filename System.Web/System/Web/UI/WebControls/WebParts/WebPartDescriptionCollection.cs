using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Consists of a collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> objects to be used with catalogs of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls. This class cannot be inherited.</summary>
	// Token: 0x02000591 RID: 1425
	public sealed class WebPartDescriptionCollection : ReadOnlyCollectionBase
	{
		/// <summary>Initializes an empty new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescriptionCollection" /> class. </summary>
		// Token: 0x060047F2 RID: 18418 RVA: 0x000DCB5E File Offset: 0x000DAD5E
		public WebPartDescriptionCollection()
		{
		}

		/// <summary>Initializes a new instance of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescriptionCollection" /> object by passing in an <see cref="T:System.Collections.ICollection" /> collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> objects.</summary>
		/// <param name="webPartDescriptions">A collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> objects that correspond to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a catalog. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPartDescriptions" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">A member of <paramref name="webPartDescriptions" /> is <see langword="null" />-or-A member of <paramref name="webPartDescriptions" /> is not an object of type <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" />-or-A member of <paramref name="webPartDescriptions" /> has a duplicate <see cref="P:System.Web.UI.WebControls.WebParts.WebPartDescription.ID" /> property</exception>
		// Token: 0x060047F3 RID: 18419 RVA: 0x000EC7C8 File Offset: 0x000EA9C8
		public WebPartDescriptionCollection(ICollection webPartDescriptions)
		{
			if (webPartDescriptions == null)
			{
				throw new ArgumentNullException("webPartDescriptions");
			}
			this._ids = new HybridDictionary(webPartDescriptions.Count, true);
			foreach (object obj in webPartDescriptions)
			{
				if (obj == null)
				{
					throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "webPartDescriptions");
				}
				WebPartDescription webPartDescription = obj as WebPartDescription;
				if (webPartDescription == null)
				{
					throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "WebPartDescription" }), "webPartDescriptions");
				}
				string id = webPartDescription.ID;
				if (this._ids.Contains(id))
				{
					throw new ArgumentException(SR.GetString("WebPart_Collection_DuplicateID", new object[] { "WebPartDescription", id }), "webPartDescriptions");
				}
				base.InnerList.Add(webPartDescription);
				this._ids.Add(id, webPartDescription);
			}
		}

		/// <summary>Returns a value indicating whether a particular control exists in the collection.</summary>
		/// <param name="value">A particular <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" />. </param>
		/// <returns>A Boolean value that indicates whether a particular <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> exists in a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescriptionCollection" />.</returns>
		// Token: 0x060047F4 RID: 18420 RVA: 0x00043A98 File Offset: 0x00041C98
		public bool Contains(WebPartDescription value)
		{
			return base.InnerList.Contains(value);
		}

		/// <summary>Returns the position of a particular member of the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> that is a member of the collection. </param>
		/// <returns>An integer that indicates the position of a particular object in the collection.</returns>
		// Token: 0x060047F5 RID: 18421 RVA: 0x00043A8A File Offset: 0x00041C8A
		public int IndexOf(WebPartDescription value)
		{
			return base.InnerList.IndexOf(value);
		}

		/// <summary>Gets a member of the collection based on its index within the collection.</summary>
		/// <param name="index">The index of a particular <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> in a collection.  </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> at the specified index in the collection.</returns>
		// Token: 0x17001545 RID: 5445
		public WebPartDescription this[int index]
		{
			get
			{
				return (WebPartDescription)base.InnerList[index];
			}
		}

		/// <summary>Gets a member of the collection based on a unique string identifier.</summary>
		/// <param name="id">The string that serves as a unique identifier for a particular <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> in a collection. </param>
		/// <returns>The first <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> in the collection whose ID equals the value of <paramref name="id" />.</returns>
		// Token: 0x17001546 RID: 5446
		public WebPartDescription this[string id]
		{
			get
			{
				if (this._ids == null)
				{
					return null;
				}
				return (WebPartDescription)this._ids[id];
			}
		}

		/// <summary>Copies the collection to an array of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> objects.</summary>
		/// <param name="array">An array of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> objects to contain the copied collection. </param>
		/// <param name="index">The starting point in the array at which to place the collection contents. </param>
		// Token: 0x060047F8 RID: 18424 RVA: 0x000DCC12 File Offset: 0x000DAE12
		public void CopyTo(WebPartDescription[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x04002718 RID: 10008
		private HybridDictionary _ids;
	}
}
