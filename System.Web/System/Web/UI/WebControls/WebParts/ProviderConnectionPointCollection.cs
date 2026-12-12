using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Contains a collection of all <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> objects associated with a particular <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or server control acting as a provider in a connection. This class cannot be inherited.</summary>
	// Token: 0x02000563 RID: 1379
	public sealed class ProviderConnectionPointCollection : ReadOnlyCollectionBase
	{
		/// <summary>Initializes an empty new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPointCollection" /> class. </summary>
		// Token: 0x06004603 RID: 17923 RVA: 0x000DCB5E File Offset: 0x000DAD5E
		public ProviderConnectionPointCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPointCollection" /> class using the specified collection of provider connection points.</summary>
		/// <param name="connectionPoints">An <see cref="T:System.Collections.ICollection" /> of <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> objects used to create the collection.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="connectionPoints" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The collection contains a null connection point.- or -The collection contains an object that is not of type <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" />.- or -There are duplicate IDs in the collection of connection points. </exception>
		// Token: 0x06004604 RID: 17924 RVA: 0x000E6D50 File Offset: 0x000E4F50
		public ProviderConnectionPointCollection(ICollection connectionPoints)
		{
			if (connectionPoints == null)
			{
				throw new ArgumentNullException("connectionPoints");
			}
			this._ids = new HybridDictionary(connectionPoints.Count, true);
			foreach (object obj in connectionPoints)
			{
				if (obj == null)
				{
					throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "connectionPoints");
				}
				ProviderConnectionPoint providerConnectionPoint = obj as ProviderConnectionPoint;
				if (providerConnectionPoint == null)
				{
					throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "ProviderConnectionPoint" }), "connectionPoints");
				}
				string id = providerConnectionPoint.ID;
				if (this._ids.Contains(id))
				{
					throw new ArgumentException(SR.GetString("WebPart_Collection_DuplicateID", new object[] { "ProviderConnectionPoint", id }), "connectionPoints");
				}
				base.InnerList.Add(providerConnectionPoint);
				this._ids.Add(id, providerConnectionPoint);
			}
		}

		/// <summary>Gets the default connection point from the collection of provider connection points associated with a particular control.</summary>
		/// <returns>The default <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> from a <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPointCollection" />.</returns>
		// Token: 0x1700149F RID: 5279
		// (get) Token: 0x06004605 RID: 17925 RVA: 0x000E6E64 File Offset: 0x000E5064
		public ProviderConnectionPoint Default
		{
			get
			{
				return this[ConnectionPoint.DefaultID];
			}
		}

		/// <summary>Gets a member of the collection based on its position in the collection.</summary>
		/// <param name="index">The index of a particular <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> in the collection.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> at the index specified. </returns>
		// Token: 0x170014A0 RID: 5280
		public ProviderConnectionPoint this[int index]
		{
			get
			{
				return (ProviderConnectionPoint)base.InnerList[index];
			}
		}

		/// <summary>Gets a member of the collection based on a unique string identifier. </summary>
		/// <param name="id">A <see cref="T:System.String" /> serving as the unique identifier for a particular <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> in the collection.</param>
		/// <returns>The first <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> whose ID equals the value of <paramref name="id" />.</returns>
		// Token: 0x170014A1 RID: 5281
		public ProviderConnectionPoint this[string id]
		{
			get
			{
				if (this._ids == null)
				{
					return null;
				}
				return (ProviderConnectionPoint)this._ids[id];
			}
		}

		/// <summary>Returns a value indicating whether a particular <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> object exists in the collection. </summary>
		/// <param name="connectionPoint">The <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> to search for.</param>
		/// <returns>
		///     <see langword="true" /> if the provider connection point is contained in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004608 RID: 17928 RVA: 0x00043A98 File Offset: 0x00041C98
		public bool Contains(ProviderConnectionPoint connectionPoint)
		{
			return base.InnerList.Contains(connectionPoint);
		}

		/// <summary>Returns the position of a particular <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> object within a collection.</summary>
		/// <param name="connectionPoint">The <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> to locate.</param>
		/// <returns>An integer that indicates the zero-based index position of the specified <paramref name="connectionPoint" /> within a <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPointCollection" />.</returns>
		// Token: 0x06004609 RID: 17929 RVA: 0x00043A8A File Offset: 0x00041C8A
		public int IndexOf(ProviderConnectionPoint connectionPoint)
		{
			return base.InnerList.IndexOf(connectionPoint);
		}

		/// <summary>Copies the collection to an array of <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> objects.</summary>
		/// <param name="array">An array of <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> objects that receives the copied items of the collection.</param>
		/// <param name="index">The starting point in the array at which to insert the collection contents.</param>
		// Token: 0x0600460A RID: 17930 RVA: 0x000DCC12 File Offset: 0x000DAE12
		public void CopyTo(ProviderConnectionPoint[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x0400268A RID: 9866
		private HybridDictionary _ids;
	}
}
