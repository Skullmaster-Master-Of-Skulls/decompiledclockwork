using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents an ordered set of <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> objects.</summary>
	// Token: 0x020003F0 RID: 1008
	[Editor("System.Web.UI.Design.WebControls.EmbeddedMailObjectCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class EmbeddedMailObjectsCollection : CollectionBase
	{
		/// <summary>Returns a specific element of a <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" />, identified by its position.</summary>
		/// <param name="index">The zero-based index of the element to get.</param>
		/// <returns>Returns the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> at the location specified by the <paramref name="index" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index " />is less than zero.-or- 
		///         <paramref name="index " />is equal to or greater than the number of items in the collection. </exception>
		// Token: 0x17000E0E RID: 3598
		public EmbeddedMailObject this[int index]
		{
			get
			{
				return (EmbeddedMailObject)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds an <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> to the end of the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" /> collection.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> to add to the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" />. </param>
		/// <returns>Returns the index of the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> in the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The specified<paramref name=" value" /> is <see langword="null" />.</exception>
		// Token: 0x060030AB RID: 12459 RVA: 0x000170DB File Offset: 0x000152DB
		public int Add(EmbeddedMailObject value)
		{
			return base.List.Add(value);
		}

		/// <summary>Determines whether the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" /> contains a specific <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" />. </summary>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> to locate in the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" /> object.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" /> contains <paramref name="obj" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060030AC RID: 12460 RVA: 0x00017184 File Offset: 0x00015384
		public bool Contains(EmbeddedMailObject value)
		{
			return base.List.Contains(value);
		}

		/// <summary>Copies the collection objects to a one-dimensional <see cref="T:System.Array" /> instance beginning at the specified index in the array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> is the destination of the elements copied from the current <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" />. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array " />at which copying begins.  </param>
		/// <exception cref="T:System.ArgumentNullException">The specified<paramref name=" array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified <paramref name="index" /> is out of range of the collection.</exception>
		// Token: 0x060030AD RID: 12461 RVA: 0x00017192 File Offset: 0x00015392
		public void CopyTo(EmbeddedMailObject[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Determines the index of a specific <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> in the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" />.</summary>
		/// <param name="value">An <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> to locate in the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" />.</param>
		/// <returns>The index of the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> if it exists in the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" />; otherwise, -1.</returns>
		// Token: 0x060030AE RID: 12462 RVA: 0x000171A1 File Offset: 0x000153A1
		public int IndexOf(EmbeddedMailObject value)
		{
			return base.List.IndexOf(value);
		}

		/// <summary>Inserts an <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> into the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" /> object at the specified index position.</summary>
		/// <param name="index">An integer value that indicates the index position at which to insert the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> in the collection.</param>
		/// <param name="value">An <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> object to insert into the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified <paramref name="index" /> is out of range of the collection.</exception>
		/// <exception cref="T:System.ArgumentNullException">The specified <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x060030AF RID: 12463 RVA: 0x000171AF File Offset: 0x000153AF
		public void Insert(int index, EmbeddedMailObject value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x060030B0 RID: 12464 RVA: 0x0009E950 File Offset: 0x0009CB50
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			if (value == null)
			{
				throw new ArgumentNullException("value", SR.GetString("Collection_CantAddNull"));
			}
			if (!(value is EmbeddedMailObject))
			{
				throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "EmbeddedMailObject" }), "value");
			}
		}

		/// <summary>Removes the first occurrence of the specified <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> from the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> to remove from the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObjectsCollection" />.</param>
		// Token: 0x060030B1 RID: 12465 RVA: 0x000171BE File Offset: 0x000153BE
		public void Remove(EmbeddedMailObject value)
		{
			base.List.Remove(value);
		}
	}
}
