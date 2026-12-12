using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	/// <summary>Represents a collection of <see cref="T:System.ComponentModel.Design.DesignerActionItem" /> objects.</summary>
	// Token: 0x020001BF RID: 447
	public class DesignerActionItemCollection : CollectionBase
	{
		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element.</param>
		/// <returns>The <see cref="T:System.ComponentModel.Design.DesignerActionItem" /> at the specified index.</returns>
		// Token: 0x170003C9 RID: 969
		public DesignerActionItem this[int index]
		{
			get
			{
				return (DesignerActionItem)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds the supplied <see cref="T:System.ComponentModel.Design.DesignerActionItem" /> to the current collection.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.DesignerActionItem" /> to add.</param>
		/// <returns>The <see cref="T:System.ComponentModel.Design.DesignerActionItemCollection" /> index at which the value has been added.</returns>
		// Token: 0x0600102F RID: 4143 RVA: 0x0005B7CC File Offset: 0x000599CC
		public int Add(DesignerActionItem value)
		{
			return base.List.Add(value);
		}

		/// <summary>Determines whether the <see cref="T:System.ComponentModel.Design.DesignerActionItemCollection" /> contains a specific element.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.DesignerActionItem" /> to locate in the <see cref="T:System.ComponentModel.Design.DesignerActionItemCollection" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.ComponentModel.Design.DesignerActionItemCollection" /> contains the specified value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001030 RID: 4144 RVA: 0x00057A39 File Offset: 0x00055C39
		public bool Contains(DesignerActionItem value)
		{
			return base.List.Contains(value);
		}

		/// <summary>Copies the elements of the current collection into the supplied array, starting at the specified array index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.ComponentModel.Design.DesignerActionItem" /> array that is the destination of the elements copied from the current collection. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x06001031 RID: 4145 RVA: 0x00057A55 File Offset: 0x00055C55
		public void CopyTo(DesignerActionItem[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Determines the index of a specific item in the collection.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.DesignerActionItem" /> to locate in the collection.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> within the entire <see cref="T:System.ComponentModel.Design.DesignerActionItemCollection" />, if found; otherwise, -1.</returns>
		// Token: 0x06001032 RID: 4146 RVA: 0x00057A2B File Offset: 0x00055C2B
		public int IndexOf(DesignerActionItem value)
		{
			return base.List.IndexOf(value);
		}

		/// <summary>Inserts an element into the <see cref="T:System.ComponentModel.Design.DesignerActionItemCollection" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.DesignerActionItem" /> to insert.</param>
		// Token: 0x06001033 RID: 4147 RVA: 0x00057A1C File Offset: 0x00055C1C
		public void Insert(int index, DesignerActionItem value)
		{
			base.List.Insert(index, value);
		}

		/// <summary>Removes the first occurrence of a specific object from the <see cref="T:System.ComponentModel.Design.DesignerActionItemCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.DesignerActionItem" /> to remove from the <see cref="T:System.ComponentModel.Design.DesignerActionItemCollection" />.</param>
		// Token: 0x06001034 RID: 4148 RVA: 0x00057A47 File Offset: 0x00055C47
		public void Remove(DesignerActionItem value)
		{
			base.List.Remove(value);
		}
	}
}
