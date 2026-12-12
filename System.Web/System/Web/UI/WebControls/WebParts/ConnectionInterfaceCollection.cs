using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Represents a collection of interfaces for use in Web Parts connections.</summary>
	// Token: 0x02000530 RID: 1328
	public sealed class ConnectionInterfaceCollection : ReadOnlyCollectionBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionInterfaceCollection" /> class. </summary>
		// Token: 0x06004366 RID: 17254 RVA: 0x000DCB5E File Offset: 0x000DAD5E
		public ConnectionInterfaceCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionInterfaceCollection" /> class with the specified collection. </summary>
		/// <param name="connectionInterfaces">A collection of objects to convert into a <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionInterfaceCollection" />.</param>
		/// <exception cref="T:System.ArgumentException">An object in <paramref name="connectionInterfaces" /> cannot be added to a <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionInterfaceCollection" /> collection.</exception>
		// Token: 0x06004367 RID: 17255 RVA: 0x000DDE17 File Offset: 0x000DC017
		public ConnectionInterfaceCollection(ICollection connectionInterfaces)
		{
			this.Initialize(null, connectionInterfaces);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionInterfaceCollection" /> class by combining the two specified collections. </summary>
		/// <param name="existingConnectionInterfaces">A <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionInterfaceCollection" /> to combine with the <paramref name="connectionInterfaces" /> object.</param>
		/// <param name="connectionInterfaces">A collection to combine with the <paramref name="existingConnectionInterfaces" /> object.</param>
		/// <exception cref="T:System.ArgumentException">An object in <paramref name="connectionInterfaces" /> cannot be added to a <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionInterfaceCollection" /> collection.</exception>
		// Token: 0x06004368 RID: 17256 RVA: 0x000DDE27 File Offset: 0x000DC027
		public ConnectionInterfaceCollection(ConnectionInterfaceCollection existingConnectionInterfaces, ICollection connectionInterfaces)
		{
			this.Initialize(existingConnectionInterfaces, connectionInterfaces);
		}

		// Token: 0x06004369 RID: 17257 RVA: 0x000DDE38 File Offset: 0x000DC038
		private void Initialize(ConnectionInterfaceCollection existingConnectionInterfaces, ICollection connectionInterfaces)
		{
			if (existingConnectionInterfaces != null)
			{
				foreach (object obj in existingConnectionInterfaces)
				{
					Type type = (Type)obj;
					base.InnerList.Add(type);
				}
			}
			if (connectionInterfaces != null)
			{
				foreach (object obj2 in connectionInterfaces)
				{
					if (obj2 == null)
					{
						throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "connectionInterfaces");
					}
					if (!(obj2 is Type))
					{
						throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "Type" }), "connectionInterfaces");
					}
					base.InnerList.Add(obj2);
				}
			}
		}

		/// <summary>Determines whether the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionInterfaceCollection" /> object contains a specific value.</summary>
		/// <param name="value">The type to locate in the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionInterfaceCollection" />.</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="value" /> is found in the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionInterfaceCollection" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600436A RID: 17258 RVA: 0x00043A98 File Offset: 0x00041C98
		public bool Contains(Type value)
		{
			return base.InnerList.Contains(value);
		}

		/// <summary>Searches for the specified object and returns the zero-based index of the first occurrence within the entire <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionInterfaceCollection" /> collection. </summary>
		/// <param name="value">The type to locate in the collection.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> within the entire <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionInterfaceCollection" />, if found; otherwise, -1.</returns>
		// Token: 0x0600436B RID: 17259 RVA: 0x00043A8A File Offset: 0x00041C8A
		public int IndexOf(Type value)
		{
			return base.InnerList.IndexOf(value);
		}

		/// <summary>Gets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get.</param>
		/// <returns>The element at the specified index.</returns>
		// Token: 0x170013C1 RID: 5057
		public Type this[int index]
		{
			get
			{
				return (Type)base.InnerList[index];
			}
		}

		/// <summary>Copies the entire <see cref="T:System.Collections.ReadOnlyCollectionBase" /> object to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ReadOnlyCollectionBase" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x0600436D RID: 17261 RVA: 0x000DCC12 File Offset: 0x000DAE12
		public void CopyTo(Type[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		/// <summary>References a static, read-only instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionInterfaceCollection" /> class.</summary>
		// Token: 0x040025DA RID: 9690
		public static readonly ConnectionInterfaceCollection Empty = new ConnectionInterfaceCollection();
	}
}
