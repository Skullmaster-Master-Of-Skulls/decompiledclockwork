using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> objects in a <see cref="T:System.Web.UI.WebControls.Menu" /> control.</summary>
	// Token: 0x020004DF RID: 1247
	public class SubMenuStyleCollection : StateManagedCollection
	{
		// Token: 0x06003E4C RID: 15948 RVA: 0x00095BEF File Offset: 0x00093DEF
		internal SubMenuStyleCollection()
		{
		}

		/// <summary>Called before the <see cref="M:System.Web.UI.WebControls.SubMenuStyleCollection.Add(System.Web.UI.WebControls.SubMenuStyle)" /> and <see cref="M:System.Web.UI.WebControls.SubMenuStyleCollection.Insert(System.Int32,System.Web.UI.WebControls.SubMenuStyle)" /> methods.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The object to insert into the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection.</param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="value" /> is not of type <see cref="T:System.Web.UI.WebControls.SubMenuStyle" />.</exception>
		// Token: 0x06003E4D RID: 15949 RVA: 0x000C8E9C File Offset: 0x000C709C
		protected override void OnInsert(int index, object value)
		{
			base.OnInsert(index, value);
			if (value is SubMenuStyle)
			{
				SubMenuStyle subMenuStyle = (SubMenuStyle)value;
				subMenuStyle.Font.Underline = subMenuStyle.Font.Underline;
				return;
			}
			throw new ArgumentException(SR.GetString("SubMenuStyleCollection_InvalidArgument"), "value");
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object at the specified index in the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection object.</summary>
		/// <param name="i">The location of the <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object in the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection.</param>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index parameter is less than zero or greater than or equal to the <see cref="P:System.Web.UI.StateManagedCollection.Count" /> property value.</exception>
		// Token: 0x1700122A RID: 4650
		public SubMenuStyle this[int i]
		{
			get
			{
				return (SubMenuStyle)((IList)this)[i];
			}
			set
			{
				((IList)this)[i] = value;
			}
		}

		/// <summary>Adds a submenu style to the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> instance to add to the collection.</param>
		/// <returns>The position in the collection at which the <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> instance was inserted.</returns>
		// Token: 0x06003E50 RID: 15952 RVA: 0x000A9915 File Offset: 0x000A7B15
		public int Add(SubMenuStyle style)
		{
			return ((IList)this).Add(style);
		}

		/// <summary>Determines whether a <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection contains a specific <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> instance.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> instance to locate in the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> instance is found in the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection; otherwise, <see langword="false" />. If <see langword="null" /> is passed as the <paramref name="style" /> parameter, <see langword="false" /> is returned.</returns>
		// Token: 0x06003E51 RID: 15953 RVA: 0x00095A94 File Offset: 0x00093C94
		public bool Contains(SubMenuStyle style)
		{
			return ((IList)this).Contains(style);
		}

		/// <summary>Copies the contents of a <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection to an array, starting at a specified array index.</summary>
		/// <param name="styleArray">The one-dimensional array that is the destination of the <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> objects copied from the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection. The <paramref name="array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///         <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="array" /> is multidimensional- or -
		///         <paramref name="index" /> is greater than or equal to the length of <paramref name="array" />.- or -The number of <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> objects in the source <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection is greater than the available space from the <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		// Token: 0x06003E52 RID: 15954 RVA: 0x000B7855 File Offset: 0x000B5A55
		public void CopyTo(SubMenuStyle[] styleArray, int index)
		{
			base.CopyTo(styleArray, index);
		}

		/// <summary>Determines the location of a specified <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object in the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object to locate in the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection.</param>
		/// <returns>The index of the specified <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object if it is found in the list; otherwise, -1.</returns>
		// Token: 0x06003E53 RID: 15955 RVA: 0x00095B19 File Offset: 0x00093D19
		public int IndexOf(SubMenuStyle style)
		{
			return ((IList)this).IndexOf(style);
		}

		/// <summary>Inserts a <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object into the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection at the specified index.</summary>
		/// <param name="index">The zero-based index at which the <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object should be inserted.</param>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object to insert into the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified <paramref name="index" /> is outside the range of the collection.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection is read-only.</exception>
		/// <exception cref="T:System.ArgumentNullException">The specified <paramref name="style" /> is <see langword="null" />.</exception>
		// Token: 0x06003E54 RID: 15956 RVA: 0x00095B22 File Offset: 0x00093D22
		public void Insert(int index, SubMenuStyle style)
		{
			((IList)this).Insert(index, style);
		}

		/// <summary>Creates an <see cref="T:System.Object" /> of the data type that corresponds to the specified index.</summary>
		/// <param name="index">The index of the data type to create. This parameter is not used in this implementation of the method; therefore, you should always pass in <see langword="null" />.</param>
		/// <returns>Always returns an empty <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object.</returns>
		// Token: 0x06003E55 RID: 15957 RVA: 0x000C8EF9 File Offset: 0x000C70F9
		protected override object CreateKnownType(int index)
		{
			return new SubMenuStyle();
		}

		/// <summary>Creates an array of <see cref="T:System.Type" /> objects that contains the supported data types of the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> class.</summary>
		/// <returns>An array of <see cref="T:System.Type" /> objects that contains the data types supported by the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> class.</returns>
		// Token: 0x06003E56 RID: 15958 RVA: 0x000C8F00 File Offset: 0x000C7100
		protected override Type[] GetKnownTypes()
		{
			return SubMenuStyleCollection.knownTypes;
		}

		/// <summary>Removes the first occurrence of the specified <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object from the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object to remove from the collection.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection is read-only.</exception>
		// Token: 0x06003E57 RID: 15959 RVA: 0x00095BD9 File Offset: 0x00093DD9
		public void Remove(SubMenuStyle style)
		{
			((IList)this).Remove(style);
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object at the specified location.</summary>
		/// <param name="index">The zero-based index location of the <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object to remove from the collection.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection is read-only.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.- or -
		///         <paramref name="index" /> is equal to or greater than <see cref="P:System.Web.UI.StateManagedCollection.Count" />.</exception>
		// Token: 0x06003E58 RID: 15960 RVA: 0x00095BD0 File Offset: 0x00093DD0
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		/// <summary>Instructs a <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object contained by the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection to record its entire state to view state.</summary>
		/// <param name="o">The object that should serialize itself completely.</param>
		// Token: 0x06003E59 RID: 15961 RVA: 0x000C8F07 File Offset: 0x000C7107
		protected override void SetDirtyObject(object o)
		{
			if (o is SubMenuStyle)
			{
				((SubMenuStyle)o).SetDirty();
			}
		}

		// Token: 0x04002405 RID: 9221
		private static readonly Type[] knownTypes = new Type[] { typeof(SubMenuStyle) };
	}
}
