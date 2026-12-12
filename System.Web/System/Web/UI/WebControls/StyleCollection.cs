using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.WebControls.Style" /> objects.</summary>
	// Token: 0x020004DD RID: 1245
	public class StyleCollection : StateManagedCollection
	{
		// Token: 0x06003E28 RID: 15912 RVA: 0x00095BEF File Offset: 0x00093DEF
		internal StyleCollection()
		{
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.Style" /> object at the specified index location in the <see cref="T:System.Web.UI.WebControls.StyleCollection" /> object.</summary>
		/// <param name="i">The zero-based index location of the <see cref="T:System.Web.UI.WebControls.Style" /> object in the <see cref="T:System.Web.UI.WebControls.StyleCollection" />. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> object at the specified index in the <see cref="T:System.Web.UI.WebControls.StyleCollection" />.</returns>
		// Token: 0x17001227 RID: 4647
		public Style this[int i]
		{
			get
			{
				return (Style)((IList)this)[i];
			}
			set
			{
				((IList)this)[i] = value;
			}
		}

		/// <summary>Appends a specified <see cref="T:System.Web.UI.WebControls.Style" /> object to the end of the <see cref="T:System.Web.UI.WebControls.StyleCollection" /> object.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.Style" /> object to add to the collection.</param>
		/// <returns>The index at which the style was added to the collection.</returns>
		// Token: 0x06003E2B RID: 15915 RVA: 0x000A9915 File Offset: 0x000A7B15
		public int Add(Style style)
		{
			return ((IList)this).Add(style);
		}

		/// <summary>Determines whether the specified style is contained within the collection.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.Style" /> to locate within the collection.</param>
		/// <returns>
		///     <see langword="true" /> if the style is in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003E2C RID: 15916 RVA: 0x00095A94 File Offset: 0x00093C94
		public bool Contains(Style style)
		{
			return ((IList)this).Contains(style);
		}

		/// <summary>Copies the elements of the <see cref="T:System.Web.UI.WebControls.StyleCollection" /> to a one-dimensional <see cref="T:System.Web.UI.WebControls.Style" /> array, starting at the specified index of the target array.</summary>
		/// <param name="styleArray">The <see cref="T:System.Array" /> that is the destination of the copied styles. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="styleArray" /> at which copying begins.</param>
		// Token: 0x06003E2D RID: 15917 RVA: 0x000B7855 File Offset: 0x000B5A55
		public void CopyTo(Style[] styleArray, int index)
		{
			base.CopyTo(styleArray, index);
		}

		/// <summary>Returns the index of the specified <see cref="T:System.Web.UI.WebControls.Style" /> object within the collection.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.Style" /> to locate within the collection.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="style" /> within the collection; otherwise, -1 if the style is not in the collection.</returns>
		// Token: 0x06003E2E RID: 15918 RVA: 0x00095B19 File Offset: 0x00093D19
		public int IndexOf(Style style)
		{
			return ((IList)this).IndexOf(style);
		}

		/// <summary>Inserts a specified <see cref="T:System.Web.UI.WebControls.Style" /> object into the <see cref="T:System.Web.UI.WebControls.StyleCollection" /> at the specified index location.</summary>
		/// <param name="index">The zero-based index location at which to insert the <see cref="T:System.Web.UI.WebControls.Style" /> object. </param>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.Style" /> object to insert into the collection. </param>
		// Token: 0x06003E2F RID: 15919 RVA: 0x00095B22 File Offset: 0x00093D22
		public void Insert(int index, Style style)
		{
			((IList)this).Insert(index, style);
		}

		/// <summary>Creates an instance of the <see cref="T:System.Web.UI.WebControls.Style" /> class, based on the single element collection returned by the <see cref="M:System.Web.UI.WebControls.StyleCollection.GetKnownTypes" /> method.</summary>
		/// <param name="index">The index, from the ordered list of types returned by <see cref="M:System.Web.UI.WebControls.StyleCollection.GetKnownTypes" />, of the type of the <see cref="T:System.Web.UI.IStateManager" /> object to create. Because the <see cref="M:System.Web.UI.WebControls.StyleCollection.GetKnownTypes" /> method of <see cref="T:System.Web.UI.WebControls.StyleCollection" /> returns a list with only one type, the input <paramref name="index" /> is ignored.</param>
		/// <returns>An instance of the <see cref="T:System.Web.UI.WebControls.Style" /> class.</returns>
		// Token: 0x06003E30 RID: 15920 RVA: 0x000C896C File Offset: 0x000C6B6C
		protected override object CreateKnownType(int index)
		{
			return new Style();
		}

		/// <summary>Gets an array of the <see cref="T:System.Web.UI.IStateManager" /> types that the <see cref="T:System.Web.UI.WebControls.StyleCollection" /> can contain.</summary>
		/// <returns>An array containing one <see cref="T:System.Type" /> object for the <see cref="T:System.Web.UI.WebControls.Style" /> class, which indicates that the <see cref="T:System.Web.UI.WebControls.StyleCollection" /> can contain <see cref="T:System.Web.UI.WebControls.Style" /> objects.</returns>
		// Token: 0x06003E31 RID: 15921 RVA: 0x000C8973 File Offset: 0x000C6B73
		protected override Type[] GetKnownTypes()
		{
			return StyleCollection.knownTypes;
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.Style" /> object from the <see cref="T:System.Web.UI.WebControls.StyleCollection" /> object.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.Style" /> object to remove from the collection. </param>
		// Token: 0x06003E32 RID: 15922 RVA: 0x00095BD9 File Offset: 0x00093DD9
		public void Remove(Style style)
		{
			((IList)this).Remove(style);
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.WebControls.Style" /> object at the specified index location from the <see cref="T:System.Web.UI.WebControls.StyleCollection" /> object.</summary>
		/// <param name="index">The zero-based index location of the <see cref="T:System.Web.UI.WebControls.Style" /> object to remove. </param>
		// Token: 0x06003E33 RID: 15923 RVA: 0x00095BD0 File Offset: 0x00093DD0
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		/// <summary>Instructs the input <see cref="T:System.Web.UI.WebControls.Style" /> object contained in the collection to record its entire state to view state, rather than recording only change information.</summary>
		/// <param name="o">The <see cref="T:System.Web.UI.WebControls.Style" /> object that should serialize itself completely.</param>
		// Token: 0x06003E34 RID: 15924 RVA: 0x000C897A File Offset: 0x000C6B7A
		protected override void SetDirtyObject(object o)
		{
			if (o is Style)
			{
				((Style)o).SetDirty();
			}
		}

		// Token: 0x04002402 RID: 9218
		private static readonly Type[] knownTypes = new Type[] { typeof(Style) };
	}
}
