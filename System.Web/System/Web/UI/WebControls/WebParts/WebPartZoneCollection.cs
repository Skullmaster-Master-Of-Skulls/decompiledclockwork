using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Contains a read-only collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZone" /> controls.</summary>
	// Token: 0x020005B9 RID: 1465
	public sealed class WebPartZoneCollection : ReadOnlyCollectionBase
	{
		/// <summary>Initializes an empty instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneCollection" /> class.</summary>
		// Token: 0x06004A57 RID: 19031 RVA: 0x000DCB5E File Offset: 0x000DAD5E
		public WebPartZoneCollection()
		{
		}

		/// <summary>Initializes an instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneCollection" /> class by passing in a collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZone" /> objects.</summary>
		/// <param name="webPartZones">An <see cref="T:System.Collections.ICollection" /> of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZone" /> objects. </param>
		/// <exception cref="T:System.ArgumentNullException">The collection of zones is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">One of the objects in the collection is <see langword="null" /> or is not of type <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZone" />.</exception>
		// Token: 0x06004A58 RID: 19032 RVA: 0x000F6FD8 File Offset: 0x000F51D8
		public WebPartZoneCollection(ICollection webPartZones)
		{
			if (webPartZones == null)
			{
				throw new ArgumentNullException("webPartZones");
			}
			foreach (object obj in webPartZones)
			{
				if (obj == null)
				{
					throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "webPartZones");
				}
				if (!(obj is WebPartZone))
				{
					throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "WebPartZone" }), "webPartZones");
				}
				base.InnerList.Add(obj);
			}
		}

		// Token: 0x06004A59 RID: 19033 RVA: 0x000DCC04 File Offset: 0x000DAE04
		internal int Add(WebPartZoneBase value)
		{
			return base.InnerList.Add(value);
		}

		/// <summary>Returns a value indicating whether a particular zone exists in the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZone" /> that is checked to determine whether it is in the collection. </param>
		/// <returns>A Boolean value that indicates whether a particular zone is in the collection.</returns>
		// Token: 0x06004A5A RID: 19034 RVA: 0x00043A98 File Offset: 0x00041C98
		public bool Contains(WebPartZoneBase value)
		{
			return base.InnerList.Contains(value);
		}

		/// <summary>Returns the position of a particular member of the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> that is a member of the collection. </param>
		/// <returns>An integer that indicates the position of a particular object in the collection.</returns>
		// Token: 0x06004A5B RID: 19035 RVA: 0x00043A8A File Offset: 0x00041C8A
		public int IndexOf(WebPartZoneBase value)
		{
			return base.InnerList.IndexOf(value);
		}

		/// <summary>Returns a specific member of the collection by passing in an integer.</summary>
		/// <param name="index">The index number for a particular <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZone" /> within a collection.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZone" /> at the specified index in the collection.</returns>
		// Token: 0x170015E5 RID: 5605
		public WebPartZoneBase this[int index]
		{
			get
			{
				return (WebPartZoneBase)base.InnerList[index];
			}
		}

		/// <summary>Returns a specific member of the collection by passing in a unique identifier.</summary>
		/// <param name="id">The unique identifier for a particular <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZone" /> within the collection. </param>
		/// <returns>The first <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZone" /> in the collection whose ID equals the value of <paramref name="id" />.</returns>
		// Token: 0x170015E6 RID: 5606
		public WebPartZoneBase this[string id]
		{
			get
			{
				WebPartZoneBase webPartZoneBase = null;
				foreach (object obj in base.InnerList)
				{
					WebPartZoneBase webPartZoneBase2 = (WebPartZoneBase)obj;
					if (string.Equals(webPartZoneBase2.ID, id, StringComparison.OrdinalIgnoreCase))
					{
						webPartZoneBase = webPartZoneBase2;
						break;
					}
				}
				return webPartZoneBase;
			}
		}

		/// <summary>Copies the collection to an array of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> objects.</summary>
		/// <param name="array">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> array to contain the copied collection. </param>
		/// <param name="index">The starting point in the array at which to place the collection contents. </param>
		// Token: 0x06004A5E RID: 19038 RVA: 0x000DCC12 File Offset: 0x000DAE12
		public void CopyTo(WebPartZoneBase[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}
	}
}
