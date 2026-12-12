using System;
using System.Collections;

namespace System.Web.UI
{
	/// <summary>Exposes an array of <see cref="T:System.Web.UI.IValidator" /> references. This class cannot be inherited.</summary>
	// Token: 0x02000324 RID: 804
	public sealed class ValidatorCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ValidatorCollection" /> class.</summary>
		// Token: 0x060025A8 RID: 9640 RVA: 0x0007C4E3 File Offset: 0x0007A6E3
		public ValidatorCollection()
		{
			this.data = new ArrayList();
		}

		/// <summary>Gets the number of references in the collection.</summary>
		/// <returns>The number of validation controls in the page's <see cref="T:System.Web.UI.ValidatorCollection" />.</returns>
		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x060025A9 RID: 9641 RVA: 0x0007C4F6 File Offset: 0x0007A6F6
		public int Count
		{
			get
			{
				return this.data.Count;
			}
		}

		/// <summary>Gets the validation server control at the specified index location in the <see cref="T:System.Web.UI.ValidatorCollection" /> collection.</summary>
		/// <param name="index">The index of the validator to return. </param>
		/// <returns>The value of the specified validator.</returns>
		// Token: 0x17000A67 RID: 2663
		public IValidator this[int index]
		{
			get
			{
				return (IValidator)this.data[index];
			}
		}

		/// <summary>Adds the specified validation server control to the <see cref="T:System.Web.UI.ValidatorCollection" /> collection.</summary>
		/// <param name="validator">The validation server control to add. </param>
		// Token: 0x060025AB RID: 9643 RVA: 0x0007C516 File Offset: 0x0007A716
		public void Add(IValidator validator)
		{
			this.data.Add(validator);
		}

		/// <summary>Determines whether the specified validation server control is contained within the page's <see cref="T:System.Web.UI.ValidatorCollection" /> collection.</summary>
		/// <param name="validator">The validation server control to check for. </param>
		/// <returns>
		///     <see langword="true" /> if the validation server control is in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060025AC RID: 9644 RVA: 0x0007C525 File Offset: 0x0007A725
		public bool Contains(IValidator validator)
		{
			return this.data.Contains(validator);
		}

		/// <summary>Removes the specified validation server control from the page's <see cref="T:System.Web.UI.ValidatorCollection" /> collection.</summary>
		/// <param name="validator">The validation server control to remove from the collection. </param>
		// Token: 0x060025AD RID: 9645 RVA: 0x0007C533 File Offset: 0x0007A733
		public void Remove(IValidator validator)
		{
			this.data.Remove(validator);
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" /> instance for the <see cref="T:System.Web.UI.ValidatorCollection" /> collection.</summary>
		/// <returns>The <see cref="T:System.Collections.IEnumerator" /> for the collection.</returns>
		// Token: 0x060025AE RID: 9646 RVA: 0x0007C541 File Offset: 0x0007A741
		public IEnumerator GetEnumerator()
		{
			return this.data.GetEnumerator();
		}

		/// <summary>Copies the validator collection to the specified array, beginning at the specified location.</summary>
		/// <param name="array">The collection to which the validation server control is added. </param>
		/// <param name="index">The index where the validation server control is copied. </param>
		// Token: 0x060025AF RID: 9647 RVA: 0x0007C550 File Offset: 0x0007A750
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>Gets an object that can be used to synchronize the <see cref="T:System.Web.UI.ValidatorCollection" /> collection.</summary>
		/// <returns>The <see cref="T:System.Object" /> to synchronize the collection with.</returns>
		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x060025B0 RID: 9648 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.UI.ValidatorCollection" /> collection is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the collection is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x060025B1 RID: 9649 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.UI.ValidatorCollection" /> collection is synchronized.</summary>
		/// <returns>
		///     <see langword="true" /> if the collection is synchronized; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x060025B2 RID: 9650 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001D77 RID: 7543
		private ArrayList data;
	}
}
