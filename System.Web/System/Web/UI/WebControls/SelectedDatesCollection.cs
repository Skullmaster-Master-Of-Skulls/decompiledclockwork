using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Encapsulates a collection of <see cref="T:System.DateTime" /> objects that represent the selected dates in a <see cref="T:System.Web.UI.WebControls.Calendar" /> control. This class cannot be inherited.</summary>
	// Token: 0x020004BF RID: 1215
	public sealed class SelectedDatesCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" /> class with the specified date list.</summary>
		/// <param name="dateList">An <see cref="T:System.Collections.ArrayList" /> that represents a collection of dates. </param>
		// Token: 0x06003C8E RID: 15502 RVA: 0x000C4287 File Offset: 0x000C2487
		public SelectedDatesCollection(ArrayList dateList)
		{
			this.dateList = dateList;
		}

		/// <summary>Gets the number of <see cref="T:System.DateTime" /> objects in the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" /> collection.</summary>
		/// <returns>The number of <see cref="T:System.DateTime" /> objects in the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" />.</returns>
		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x06003C8F RID: 15503 RVA: 0x000C4296 File Offset: 0x000C2496
		public int Count
		{
			get
			{
				return this.dateList.Count;
			}
		}

		/// <summary>Gets a <see cref="T:System.DateTime" /> object at the specified index in the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" /> collection.</summary>
		/// <param name="index">An ordinal index value that specifies which <see cref="T:System.DateTime" /> to return. </param>
		/// <returns>A <see cref="T:System.DateTime" /> that represents an element in the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" />.</returns>
		// Token: 0x170011B1 RID: 4529
		public DateTime this[int index]
		{
			get
			{
				return (DateTime)this.dateList[index];
			}
		}

		/// <summary>Appends the specified <see cref="T:System.DateTime" /> object to the end of the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" /> collection.</summary>
		/// <param name="date">The <see cref="T:System.DateTime" /> to add to the collection. </param>
		// Token: 0x06003C91 RID: 15505 RVA: 0x000C42B8 File Offset: 0x000C24B8
		public void Add(DateTime date)
		{
			int num;
			if (!this.FindIndex(date.Date, out num))
			{
				this.dateList.Insert(num, date.Date);
			}
		}

		/// <summary>Removes all <see cref="T:System.DateTime" /> objects from the collection.</summary>
		// Token: 0x06003C92 RID: 15506 RVA: 0x000C42EE File Offset: 0x000C24EE
		public void Clear()
		{
			this.dateList.Clear();
		}

		/// <summary>Returns a value indicating whether the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" /> collection contains the specified <see cref="T:System.DateTime" /> object.</summary>
		/// <param name="date">The <see cref="T:System.DateTime" /> to search for in the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" />. </param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" /> contains the specified <see cref="T:System.DateTime" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003C93 RID: 15507 RVA: 0x000C42FC File Offset: 0x000C24FC
		public bool Contains(DateTime date)
		{
			int num;
			return this.FindIndex(date.Date, out num);
		}

		// Token: 0x06003C94 RID: 15508 RVA: 0x000C4318 File Offset: 0x000C2518
		private bool FindIndex(DateTime date, out int index)
		{
			int count = this.Count;
			int i = 0;
			int num = count;
			while (i < num)
			{
				index = (i + num) / 2;
				if (date == this[index])
				{
					return true;
				}
				if (date < this[index])
				{
					num = index;
				}
				else
				{
					i = index + 1;
				}
			}
			index = i;
			return false;
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" />-implemented object that contains all <see cref="T:System.DateTime" /> objects within the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" /> collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" />-implemented object that contains all <see cref="T:System.DateTime" /> objects within the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" />.</returns>
		// Token: 0x06003C95 RID: 15509 RVA: 0x000C436D File Offset: 0x000C256D
		public IEnumerator GetEnumerator()
		{
			return this.dateList.GetEnumerator();
		}

		/// <summary>Copies the items from the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" /> collection to the specified <see cref="T:System.Array" />, starting with the specified index.</summary>
		/// <param name="array">A zero-based <see cref="T:System.Array" /> that receives the copied items from the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" />. </param>
		/// <param name="index">The first index in the specified <see cref="T:System.Array" /> to receive the items. </param>
		// Token: 0x06003C96 RID: 15510 RVA: 0x000C437C File Offset: 0x000C257C
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>Gets the object that can be used to synchronize access to the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" /> collection.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x06003C97 RID: 15511 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" /> collection is read-only.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x06003C98 RID: 15512 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether access to the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" /> collection is synchronized (thread safe).</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x06003C99 RID: 15513 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Removes the specified <see cref="T:System.DateTime" /> object from the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" /> collection.</summary>
		/// <param name="date">The <see cref="T:System.DateTime" /> to remove from the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" />. </param>
		// Token: 0x06003C9A RID: 15514 RVA: 0x000C43AC File Offset: 0x000C25AC
		public void Remove(DateTime date)
		{
			int num;
			if (this.FindIndex(date.Date, out num))
			{
				this.dateList.RemoveAt(num);
			}
		}

		/// <summary>Adds the specified range of dates to the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" /> collection.</summary>
		/// <param name="fromDate">A <see cref="T:System.DateTime" /> that specifies the initial date to add to the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" />. </param>
		/// <param name="toDate">A <see cref="T:System.DateTime" /> that specifies the end date to add to the <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" />. </param>
		// Token: 0x06003C9B RID: 15515 RVA: 0x000C43D8 File Offset: 0x000C25D8
		public void SelectRange(DateTime fromDate, DateTime toDate)
		{
			this.dateList.Clear();
			if (fromDate <= toDate)
			{
				this.dateList.Add(fromDate);
				DateTime dateTime = fromDate;
				while (dateTime < toDate)
				{
					dateTime = dateTime.AddDays(1.0);
					this.dateList.Add(dateTime);
				}
			}
		}

		// Token: 0x0400238A RID: 9098
		private ArrayList dateList;
	}
}
