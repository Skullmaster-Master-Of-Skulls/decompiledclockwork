using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides a collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> objects.</summary>
	// Token: 0x020005AF RID: 1455
	public sealed class WebPartTransformerCollection : CollectionBase
	{
		/// <summary>Gets a value indicating whether the collection is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the collection and its items cannot be changed; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700159E RID: 5534
		// (get) Token: 0x0600499D RID: 18845 RVA: 0x000F49E9 File Offset: 0x000F2BE9
		public bool IsReadOnly
		{
			get
			{
				return this._readOnly;
			}
		}

		/// <summary>Returns a member of the collection based on its position in the collection.</summary>
		/// <param name="index">The index of a particular <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> in a collection. </param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> located at <paramref name="index" />.</returns>
		// Token: 0x1700159F RID: 5535
		public WebPartTransformer this[int index]
		{
			get
			{
				return (WebPartTransformer)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds an object to the end of the collection.</summary>
		/// <param name="transformer">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> to be added to the end of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformerCollection" />. </param>
		/// <returns>The index at which <paramref name="transformer" /> has been added.</returns>
		// Token: 0x060049A0 RID: 18848 RVA: 0x000170DB File Offset: 0x000152DB
		public int Add(WebPartTransformer transformer)
		{
			return base.List.Add(transformer);
		}

		// Token: 0x060049A1 RID: 18849 RVA: 0x000F4A04 File Offset: 0x000F2C04
		private void CheckReadOnly()
		{
			if (this._readOnly)
			{
				throw new InvalidOperationException(SR.GetString("WebPartTransformerCollection_ReadOnly"));
			}
		}

		/// <summary>Returns a value indicating whether a particular transformer exists in the collection.</summary>
		/// <param name="transformer">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> that is checked to determine whether it is in the collection. </param>
		/// <returns>A Boolean value that indicates whether a particular transformer is in the collection.</returns>
		// Token: 0x060049A2 RID: 18850 RVA: 0x00017184 File Offset: 0x00015384
		public bool Contains(WebPartTransformer transformer)
		{
			return base.List.Contains(transformer);
		}

		/// <summary>Copies the collection to an array of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> objects.</summary>
		/// <param name="array">An array of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> objects to contain the copied collection. </param>
		/// <param name="index">The starting point in the array at which to place the collection contents. </param>
		// Token: 0x060049A3 RID: 18851 RVA: 0x00017192 File Offset: 0x00015392
		public void CopyTo(WebPartTransformer[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Returns the position of a particular member in the collection.</summary>
		/// <param name="transformer">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> that is a member of the collection.</param>
		/// <returns>An integer that indicates the position of a particular object in the collection.</returns>
		// Token: 0x060049A4 RID: 18852 RVA: 0x000171A1 File Offset: 0x000153A1
		public int IndexOf(WebPartTransformer transformer)
		{
			return base.List.IndexOf(transformer);
		}

		/// <summary>Inserts a transformer into the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformerCollection" /> collection at the specified index.</summary>
		/// <param name="index">The zero-based index at which a value should be inserted. </param>
		/// <param name="transformer">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> to insert. </param>
		// Token: 0x060049A5 RID: 18853 RVA: 0x000171AF File Offset: 0x000153AF
		public void Insert(int index, WebPartTransformer transformer)
		{
			base.List.Insert(index, transformer);
		}

		// Token: 0x060049A6 RID: 18854 RVA: 0x000F4A1E File Offset: 0x000F2C1E
		protected override void OnClear()
		{
			this.CheckReadOnly();
			base.OnClear();
		}

		// Token: 0x060049A7 RID: 18855 RVA: 0x000F4A2C File Offset: 0x000F2C2C
		protected override void OnInsert(int index, object value)
		{
			this.CheckReadOnly();
			if (base.List.Count > 0)
			{
				throw new InvalidOperationException(SR.GetString("WebPartTransformerCollection_NotEmpty"));
			}
			base.OnInsert(index, value);
		}

		// Token: 0x060049A8 RID: 18856 RVA: 0x000F4A5A File Offset: 0x000F2C5A
		protected override void OnRemove(int index, object value)
		{
			this.CheckReadOnly();
			base.OnRemove(index, value);
		}

		// Token: 0x060049A9 RID: 18857 RVA: 0x000F4A6A File Offset: 0x000F2C6A
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.CheckReadOnly();
			base.OnSet(index, oldValue, newValue);
		}

		// Token: 0x060049AA RID: 18858 RVA: 0x000F4A7C File Offset: 0x000F2C7C
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			if (value == null)
			{
				throw new ArgumentNullException("value", SR.GetString("Collection_CantAddNull"));
			}
			if (!(value is WebPartTransformer))
			{
				throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "WebPartTransformer" }), "value");
			}
		}

		/// <summary>Removes the first occurrence of a specific transformer.</summary>
		/// <param name="transformer">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> to remove from the collection. </param>
		// Token: 0x060049AB RID: 18859 RVA: 0x000171BE File Offset: 0x000153BE
		public void Remove(WebPartTransformer transformer)
		{
			base.List.Remove(transformer);
		}

		// Token: 0x060049AC RID: 18860 RVA: 0x000F4AD3 File Offset: 0x000F2CD3
		internal void SetReadOnly()
		{
			this._readOnly = true;
		}

		// Token: 0x040027B0 RID: 10160
		private bool _readOnly;
	}
}
