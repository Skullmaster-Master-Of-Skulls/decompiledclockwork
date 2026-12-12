using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Contains a collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls used to track and manage related groups of controls. This class cannot be inherited.</summary>
	// Token: 0x02000582 RID: 1410
	public sealed class WebPartCollection : ReadOnlyCollectionBase
	{
		/// <summary>Initializes an empty new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartCollection" /> class.</summary>
		// Token: 0x06004773 RID: 18291 RVA: 0x000DCB5E File Offset: 0x000DAD5E
		public WebPartCollection()
		{
		}

		/// <summary>Initializes a new instance of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartCollection" /> object by passing in an <see cref="T:System.Collections.ICollection" /> collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</summary>
		/// <param name="webParts">An <see cref="T:System.Collections.ICollection" /> of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webParts" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">An object in the <paramref name="webParts" /> collection is <see langword="null" />.- or -An object in the <paramref name="webParts" /> collection is not a of type <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" />.</exception>
		// Token: 0x06004774 RID: 18292 RVA: 0x000EB8B4 File Offset: 0x000E9AB4
		public WebPartCollection(ICollection webParts)
		{
			if (webParts == null)
			{
				throw new ArgumentNullException("webParts");
			}
			foreach (object obj in webParts)
			{
				if (obj == null)
				{
					throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "webParts");
				}
				if (!(obj is WebPart))
				{
					throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "WebPart" }), "webParts");
				}
				base.InnerList.Add(obj);
			}
		}

		// Token: 0x06004775 RID: 18293 RVA: 0x000DCC04 File Offset: 0x000DAE04
		internal int Add(WebPart value)
		{
			return base.InnerList.Add(value);
		}

		/// <summary>Returns a value indicating whether a particular control exists in the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> that is checked to determine whether it is in the collection.</param>
		/// <returns>A Boolean value that indicates whether a particular control is in the collection.</returns>
		// Token: 0x06004776 RID: 18294 RVA: 0x00043A98 File Offset: 0x00041C98
		public bool Contains(WebPart value)
		{
			return base.InnerList.Contains(value);
		}

		/// <summary>Returns the position of a particular member of the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> that is a member of the collection. </param>
		/// <returns>An integer that indicates the position of a particular object in the collection.</returns>
		// Token: 0x06004777 RID: 18295 RVA: 0x00043A8A File Offset: 0x00041C8A
		public int IndexOf(WebPart value)
		{
			return base.InnerList.IndexOf(value);
		}

		/// <summary>Returns a member of the collection based on its position in the collection.</summary>
		/// <param name="index">The index of a particular <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control in a collection. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> at the specified index in the collection.</returns>
		// Token: 0x17001510 RID: 5392
		public WebPart this[int index]
		{
			get
			{
				return (WebPart)base.InnerList[index];
			}
		}

		/// <summary>Returns a member of the collection based on a unique string identifier.</summary>
		/// <param name="id">The unique identifier for a particular <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" />  control in a collection.</param>
		/// <returns>The first <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> in the collection whose ID equals the value of <paramref name="id" />.</returns>
		// Token: 0x17001511 RID: 5393
		public WebPart this[string id]
		{
			get
			{
				foreach (object obj in base.InnerList)
				{
					WebPart webPart = (WebPart)obj;
					if (string.Equals(webPart.ID, id, StringComparison.OrdinalIgnoreCase))
					{
						return webPart;
					}
					GenericWebPart genericWebPart = webPart as GenericWebPart;
					if (genericWebPart != null)
					{
						Control childControl = genericWebPart.ChildControl;
						if (childControl != null && string.Equals(childControl.ID, id, StringComparison.OrdinalIgnoreCase))
						{
							return genericWebPart;
						}
					}
					ProxyWebPart proxyWebPart = webPart as ProxyWebPart;
					if (proxyWebPart != null && (string.Equals(proxyWebPart.OriginalID, id, StringComparison.OrdinalIgnoreCase) || string.Equals(proxyWebPart.GenericWebPartID, id, StringComparison.OrdinalIgnoreCase)))
					{
						return proxyWebPart;
					}
				}
				return null;
			}
		}

		/// <summary>Copies the collection to an array of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> objects.</summary>
		/// <param name="array">An array of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" />  objects to contain the copied collection. </param>
		/// <param name="index">The starting point in the array at which to place the collection contents. </param>
		// Token: 0x0600477A RID: 18298 RVA: 0x000DCC12 File Offset: 0x000DAE12
		public void CopyTo(WebPart[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}
	}
}
