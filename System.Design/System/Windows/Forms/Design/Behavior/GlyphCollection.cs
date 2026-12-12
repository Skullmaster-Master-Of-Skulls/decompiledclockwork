using System;
using System.Collections;

namespace System.Windows.Forms.Design.Behavior
{
	/// <summary>Stores <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> objects in a strongly typed collection.</summary>
	// Token: 0x02000380 RID: 896
	public class GlyphCollection : CollectionBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" /> class.</summary>
		// Token: 0x060024F1 RID: 9457 RVA: 0x00057954 File Offset: 0x00055B54
		public GlyphCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" /> class based on another <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" />.</summary>
		/// <param name="value">A <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" /> to populate the collection.</param>
		// Token: 0x060024F2 RID: 9458 RVA: 0x000E601C File Offset: 0x000E421C
		public GlyphCollection(GlyphCollection value)
		{
			this.AddRange(value);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" /> class with the given <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> array.</summary>
		/// <param name="value">An array of type <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> to populate the collection.</param>
		// Token: 0x060024F3 RID: 9459 RVA: 0x000E602B File Offset: 0x000E422B
		public GlyphCollection(Glyph[] value)
		{
			this.AddRange(value);
		}

		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element.</param>
		/// <returns>The <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> element at the specified index.</returns>
		// Token: 0x170007CB RID: 1995
		public Glyph this[int index]
		{
			get
			{
				return (Glyph)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds a <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> with the specified value to the <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" />.</summary>
		/// <param name="value">A <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> to add to the end of the collection.</param>
		/// <returns>The index at which the new element was inserted.</returns>
		// Token: 0x060024F6 RID: 9462 RVA: 0x0005799D File Offset: 0x00055B9D
		public int Add(Glyph value)
		{
			return base.List.Add(value);
		}

		/// <summary>Copies the elements of an array to the end of the <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" />.</summary>
		/// <param name="value">An array of type <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> to copy to the end of the collection.</param>
		// Token: 0x060024F7 RID: 9463 RVA: 0x000E6050 File Offset: 0x000E4250
		public void AddRange(Glyph[] value)
		{
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		/// <summary>Adds the contents of another <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" /> to the end of the collection.</summary>
		/// <param name="value">A <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" /> to add to the end of the collection.</param>
		// Token: 0x060024F8 RID: 9464 RVA: 0x000E6078 File Offset: 0x000E4278
		public void AddRange(GlyphCollection value)
		{
			for (int i = 0; i < value.Count; i++)
			{
				this.Add(value[i]);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" /> contains the specified <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</summary>
		/// <param name="value">The <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> to locate.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> is contained in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060024F9 RID: 9465 RVA: 0x00057A39 File Offset: 0x00055C39
		public bool Contains(Glyph value)
		{
			return base.List.Contains(value);
		}

		/// <summary>Copies the <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" /> values to a one-dimensional <see cref="T:System.Array" /> at the specified index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the values copied from <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" />.</param>
		/// <param name="index">The index in <paramref name="array" /> where copying begins.</param>
		// Token: 0x060024FA RID: 9466 RVA: 0x00057A55 File Offset: 0x00055C55
		public void CopyTo(Glyph[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Returns the index of a <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> in the <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> to locate.</param>
		/// <returns>The index of the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> of <paramref name="value" /> in the <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" />, if found; otherwise, -1.</returns>
		// Token: 0x060024FB RID: 9467 RVA: 0x00057A2B File Offset: 0x00055C2B
		public int IndexOf(Glyph value)
		{
			return base.List.IndexOf(value);
		}

		/// <summary>Inserts a <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> into the <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" /> at the specified index.</summary>
		/// <param name="index">The zero-based index where <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> to insert.</param>
		// Token: 0x060024FC RID: 9468 RVA: 0x00057A1C File Offset: 0x00055C1C
		public void Insert(int index, Glyph value)
		{
			base.List.Insert(index, value);
		}

		/// <summary>Removes a specific <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> from the <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> to remove from the <see cref="T:System.Windows.Forms.Design.Behavior.GlyphCollection" />.</param>
		// Token: 0x060024FD RID: 9469 RVA: 0x00057A47 File Offset: 0x00055C47
		public void Remove(Glyph value)
		{
			base.List.Remove(value);
		}
	}
}
