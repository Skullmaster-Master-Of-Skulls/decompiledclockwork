using System;
using System.Collections;
using System.Web.UI;
using Telerik.Web.UI.Calendar.View;

namespace Telerik.Web.UI.Calendar.Collections
{
	/// <summary>
	/// CalendarView collection. See <a href="http://docs.telerik.com/devtools/aspnet-ajax/controls/calendar/functionality/multi-view-mode">Multi-View Mode</a> for general information aboout this mode.
	/// You can also find code example in the and <a href="http://docs.telerik.com/devtools/aspnet-ajax/controls/calendar/functionality/title-settings#title-customization">Title Settings</a> topic.
	/// </summary>
	// Token: 0x02000FE6 RID: 4070
	public class CalendarViewCollection : CollectionBase, IStateManager
	{
		// Token: 0x06009E62 RID: 40546 RVA: 0x00234B76 File Offset: 0x00232D76
		public CalendarViewCollection()
		{
		}

		// Token: 0x06009E63 RID: 40547 RVA: 0x00234B80 File Offset: 0x00232D80
		public CalendarViewCollection(ArrayList dateList)
		{
			for (int i = 0; i < dateList.Count; i++)
			{
				base.List.Add(dateList[i]);
			}
		}

		/// <summary>
		/// Adds a CalendarView object to the collection of CalendarDays.
		/// </summary>
		/// <param name="inputItem">The CalendarView object to add to the collection.</param>
		// Token: 0x06009E64 RID: 40548 RVA: 0x00234BB7 File Offset: 0x00232DB7
		public virtual int Add(CalendarView inputItem)
		{
			return base.List.Add(inputItem);
		}

		/// <summary>
		/// Returns a zero based index of a CalendarView object depending on the passed index.
		/// </summary>
		/// <param name="inputItem">The zero-based index, CalendarView object or the date represented by  the searched CalendarView object.</param>
		/// <returns>A zero based index of the CalendarView object in the collection, or -1 if the CalendarView object is not found.</returns>
		// Token: 0x06009E65 RID: 40549 RVA: 0x00234BC8 File Offset: 0x00232DC8
		public virtual int IndexOf(object inputItem)
		{
			if (inputItem is CalendarView)
			{
				return base.List.IndexOf(inputItem);
			}
			if (inputItem is string)
			{
				return -1;
			}
			if (inputItem is int)
			{
				return (int)inputItem;
			}
			throw new ArgumentException("You may use only a CalendarView object, date string or an integer as index in this " + base.GetType().ToString() + " type collection.");
		}

		/// <summary>
		/// Adds a CalendarView object in the collection at the specified index.
		/// </summary>
		/// <param name="insertIndex">The index after which the CalendarView object is inserted.</param>
		/// <param name="inputItem">The CalendarView object to insert.</param>
		// Token: 0x06009E66 RID: 40550 RVA: 0x00234C22 File Offset: 0x00232E22
		public virtual void Insert(int insertIndex, CalendarView inputItem)
		{
			base.List.Insert(insertIndex, inputItem);
		}

		/// <summary>
		/// Deletes a CalendarView object from the collection.
		/// </summary>
		/// <param name="inputItem">The CalendarView object to remove.</param>
		// Token: 0x06009E67 RID: 40551 RVA: 0x00234C31 File Offset: 0x00232E31
		public virtual void Remove(CalendarView inputItem)
		{
			base.List.Remove(inputItem);
		}

		/// <summary>
		/// Deletes the CalendarView object from the collection at the specified index.
		/// </summary>
		/// <param name="index">The index in collection at which the CalendarView object will be deleted.</param>
		// Token: 0x06009E68 RID: 40552 RVA: 0x00234C3F File Offset: 0x00232E3F
		public new void RemoveAt(int index)
		{
			base.List.RemoveAt(index);
		}

		/// <summary>
		/// Removes all CalendarView objects in the collection of CalendarDays.
		/// </summary>
		// Token: 0x06009E69 RID: 40553 RVA: 0x00234C4D File Offset: 0x00232E4D
		public new void Clear()
		{
			base.List.Clear();
		}

		/// <summary>
		/// Checks whether a specific CalendarView object is in the collection of CalendarDays.
		/// </summary>
		/// <param name="inputItem">The CalendarView object to search.</param>
		/// <returns>True if the CalendarView is found, false otherwise.</returns>
		// Token: 0x06009E6A RID: 40554 RVA: 0x00234C5A File Offset: 0x00232E5A
		public virtual bool Contains(CalendarView inputItem)
		{
			return base.List.Contains(inputItem);
		}

		/// <summary>
		/// Copies all <see cref="T:Telerik.Web.UI.Calendar.View.CalendarView" /> elements of the <see cref="T:Telerik.Web.UI.Calendar.Collections.CalendarViewCollection" /> Array to the specified 
		/// one-dimensional <see cref="T:Telerik.Web.UI.Calendar.Collections.CalendarViewCollection" /> starting at the specified destination index. The 
		/// index is specified as a 32-bit integer.
		/// </summary>
		/// <param name="inputArray">The one-dimensional <see cref="T:Telerik.Web.UI.Calendar.Collections.CalendarViewCollection" /> that is the destination 
		/// of the elements copied from the current <see cref="T:Telerik.Web.UI.Calendar.Collections.CalendarViewCollection" />.</param>
		/// <param name="startCopyIndex">A 32-bit integer that represents the index in array at which copying begins.</param>
		// Token: 0x06009E6B RID: 40555 RVA: 0x00234C68 File Offset: 0x00232E68
		public virtual void CopyTo(CalendarView[] inputArray, int startCopyIndex)
		{
			base.List.CopyTo(inputArray, startCopyIndex);
		}

		/// <summary>
		/// Copies all <see cref="T:Telerik.Web.UI.Calendar.View.CalendarView" /> elements of the <see cref="T:Telerik.Web.UI.Calendar.View.CalendarView" /> Array to the specified 
		/// one-dimensional <see cref="T:Telerik.Web.UI.Calendar.Collections.CalendarViewCollection" />.
		/// </summary>
		/// <param name="inputArray">The one-dimensional <see cref="T:Telerik.Web.UI.Calendar.Collections.CalendarViewCollection" /> that is the destination 
		/// of the elements copied from the current <see cref="T:Telerik.Web.UI.Calendar.Collections.CalendarViewCollection" />.</param>
		// Token: 0x06009E6C RID: 40556 RVA: 0x00234C77 File Offset: 0x00232E77
		public virtual void CopyTo(CalendarView[] inputArray)
		{
			base.List.CopyTo(inputArray, 0);
		}

		/// <summary>
		/// Clones the inner <see cref="T:System.Collections.ArrayList" /> collection.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06009E6D RID: 40557 RVA: 0x00234C86 File Offset: 0x00232E86
		public virtual ArrayList CloneInner()
		{
			return (ArrayList)base.InnerList.Clone();
		}

		/// <summary>
		/// Clones the <see cref="T:Telerik.Web.UI.Calendar.Collections.CalendarViewCollection" /> instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06009E6E RID: 40558 RVA: 0x00234C98 File Offset: 0x00232E98
		public virtual CalendarViewCollection Clone()
		{
			CalendarViewCollection calendarViewCollection = new CalendarViewCollection();
			Array.Copy((Array)base.List, (Array)calendarViewCollection.List, base.Count);
			return calendarViewCollection;
		}

		/// <summary>
		/// Reverses the order of the elements in the entire collection.
		/// </summary>
		/// <exception cref="T:System.NotSupportedException" />
		/// <remarks>Please refer to <see cref="M:System.Collections.ArrayList.Reverse" /> for details.</remarks>
		// Token: 0x06009E6F RID: 40559 RVA: 0x00234CCD File Offset: 0x00232ECD
		public virtual void Reverse()
		{
			base.InnerList.Reverse();
		}

		/// <summary>
		/// Copies the elements of CalendarViewCollection to a new
		/// <see cref="T:System.Array" /> of <see cref="T:Telerik.Web.UI.Calendar.View.CalendarView" /> elements.
		/// </summary>
		/// <returns>A one-dimensional <see cref="T:System.Array" /> of <see cref="T:Telerik.Web.UI.Calendar.View.CalendarView" />
		/// elements containing copies of the elements of the <see cref="T:Telerik.Web.UI.Calendar.Collections.CalendarViewCollection" />.</returns>
		/// <remarks>Please refer to <see cref="M:System.Collections.ArrayList.ToArray" /> for details.</remarks>
		// Token: 0x06009E70 RID: 40560 RVA: 0x00234CDC File Offset: 0x00232EDC
		public virtual CalendarView[] ToArray()
		{
			CalendarView[] array = new CalendarView[0];
			return (CalendarView[])base.InnerList.ToArray(array.GetType());
		}

		/// <summary>
		/// Removes a range of elements from the <see cref="T:Telerik.Web.UI.Calendar.Collections.CalendarViewCollection" />.
		/// </summary>
		/// <param name="startIndex">The zero-based starting index of the range of elements to remove.</param>
		/// <param name="itemCount">The number of elements to remove.</param>
		// Token: 0x06009E71 RID: 40561 RVA: 0x00234D08 File Offset: 0x00232F08
		public virtual void RemoveRange(int startIndex, int itemCount)
		{
			if (startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("index", startIndex, "Argument cannot be negative.");
			}
			if (itemCount < 0)
			{
				throw new ArgumentOutOfRangeException("count", itemCount, "Argument cannot be negative.");
			}
			if (startIndex + itemCount > base.List.Count)
			{
				throw new ArgumentException("Arguments denote invalid range of elements.");
			}
			if (itemCount == 0)
			{
				return;
			}
			for (int i = startIndex; i < itemCount; i++)
			{
				base.List.RemoveAt(startIndex);
			}
		}

		/// <summary>
		/// Adds the elements of the specified collection to the end of the <see cref="T:Telerik.Web.UI.Calendar.Collections.DateTimeCollection" />.
		/// </summary>
		/// <param name="inputItems">The collection whose <see cref="T:Telerik.Web.UI.RadDate" /> elements should be added 
		/// to the end of the <see cref="T:Telerik.Web.UI.Calendar.Collections.DateTimeCollection" />.</param>
		// Token: 0x06009E72 RID: 40562 RVA: 0x00234D80 File Offset: 0x00232F80
		public virtual void AddRange(CalendarView[] inputItems)
		{
			if (inputItems == null)
			{
				throw new ArgumentNullException();
			}
			if (inputItems.Length == 0)
			{
				return;
			}
			for (int i = 0; i < inputItems.Length; i++)
			{
				base.List.Add(inputItems[i]);
			}
		}

		/// <overloads>
		/// Sorts the elements in the <see cref="T:Telerik.Web.UI.Calendar.Collections.CalendarViewCollection" /> or a portion of it.
		/// </overloads>
		/// <summary>
		/// Sorts the elements in the entire <see cref="T:Telerik.Web.UI.Calendar.Collections.CalendarViewCollection" />
		/// using the <see cref="T:System.IComparable" /> implementation of each element.
		/// </summary>
		/// <exception cref="T:System.NotSupportedException" />
		/// <remarks>Please refer to <see cref="M:System.Collections.ArrayList.Sort" /> for details.</remarks>
		// Token: 0x06009E73 RID: 40563 RVA: 0x00234DB9 File Offset: 0x00232FB9
		public virtual void Sort()
		{
			base.InnerList.Sort();
		}

		/// <summary>
		/// Sorts the elements in the entire <see cref="T:Telerik.Web.UI.Calendar.Collections.CalendarViewCollection" />
		/// using the specified <see cref="T:System.Collections.IComparer" /> interface.
		/// </summary>
		/// <param name="itemComparer">
		/// <para>The <see cref="T:System.Collections.IComparer" /> implementation to use when comparing elements.</para>
		/// <para>-or-</para>
		/// <para>A null reference to use the <see cref="T:System.IComparable" /> implementation 
		/// of each element.</para></param>
		/// <exception cref="T:System.NotSupportedException" />
		/// <remarks>Please refer to <see cref="M:System.Collections.ArrayList.Sort(System.Collections.IComparer)" /> for details.</remarks>
		// Token: 0x06009E74 RID: 40564 RVA: 0x00234DC6 File Offset: 0x00232FC6
		public virtual void Sort(IComparer itemComparer)
		{
			base.InnerList.Sort(itemComparer);
		}

		/// <summary>
		/// Sorts the elements in the specified range 
		/// using the specified <see cref="T:System.Collections.IComparer" /> interface.
		/// </summary>
		/// <param name="startIndex">The zero-based starting index of the range
		/// of elements to sort.</param>
		/// <param name="itemCount">The number of elements to sort.</param>
		/// <param name="itemComparer">
		/// <para>The <see cref="T:System.Collections.IComparer" /> implementation to use when comparing elements.</para>
		/// <para>-or-</para>
		/// <para>A null reference to use the <see cref="T:System.IComparable" /> implementation 
		/// of each element.</para></param>
		/// <exception cref="T:System.ArgumentException">
		/// <paramref name="startIndex" /> and <paramref name="itemCount" /> do not denote a
		/// valid range of elements in the <see cref="T:Telerik.Web.UI.Calendar.Collections.CalendarViewCollection" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// <para><paramref name="startIndex" /> is less than zero.</para>
		/// <para>-or-</para>
		/// <para><paramref name="itemCount" /> is less than zero.</para>
		/// </exception>
		/// <exception cref="T:System.NotSupportedException" />
		/// <remarks>Please refer to <see cref="M:System.Collections.ArrayList.Sort(System.Collections.IComparer)" /> for details.</remarks>
		// Token: 0x06009E75 RID: 40565 RVA: 0x00234DD4 File Offset: 0x00232FD4
		public virtual void Sort(int startIndex, int itemCount, IComparer itemComparer)
		{
			if (startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("index", startIndex, "Argument cannot be negative.");
			}
			if (itemCount < 0)
			{
				throw new ArgumentOutOfRangeException("count", itemCount, "Argument cannot be negative.");
			}
			if (startIndex + itemCount > base.Count)
			{
				throw new ArgumentException("Arguments denote invalid range of elements.");
			}
			if (itemCount <= 1)
			{
				return;
			}
			base.InnerList.Sort(startIndex, itemCount, itemComparer);
		}

		/// <summary>
		/// Returns a CalendarView object depending on the passed index.
		/// Only integer and string indexes are valid.
		/// </summary>
		// Token: 0x1700320C RID: 12812
		public virtual CalendarView this[object obj]
		{
			get
			{
				return (CalendarView)base.List[this.IndexOf(obj)];
			}
			set
			{
				base.List[this.IndexOf(obj)] = value;
			}
		}

		/// <summary>
		/// Gets or sets the parent(owner) calendar.
		/// </summary>
		/// <value>The parent(owner) calendar.</value>
		// Token: 0x1700320D RID: 12813
		// (get) Token: 0x06009E78 RID: 40568 RVA: 0x00234E6C File Offset: 0x0023306C
		// (set) Token: 0x06009E79 RID: 40569 RVA: 0x00234E74 File Offset: 0x00233074
		public RadCalendar ParentCalendar
		{
			get
			{
				return this._ParentCalendar;
			}
			set
			{
				this._ParentCalendar = value;
			}
		}

		// Token: 0x06009E7A RID: 40570 RVA: 0x00234E80 File Offset: 0x00233080
		private object SaveViewState()
		{
			int count = base.List.Count;
			object[] array = new object[count];
			for (int i = 0; i < count; i++)
			{
				object obj = base.List[i];
				array[i] = ((IStateManager)obj).SaveViewState();
			}
			return array;
		}

		// Token: 0x06009E7B RID: 40571 RVA: 0x00234EC8 File Offset: 0x002330C8
		void IStateManager.LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				this.LoadViewState(savedState);
			}
		}

		// Token: 0x06009E7C RID: 40572 RVA: 0x00234ED4 File Offset: 0x002330D4
		private void LoadViewState(object savedState)
		{
			object[] array = (object[])savedState;
			this.Clear();
			for (int i = 0; i < array.Length; i++)
			{
				Type type = Type.GetType("CalendarView");
				object obj = Activator.CreateInstance(type);
				IStateManager stateManager = obj as IStateManager;
				stateManager.TrackViewState();
				stateManager.LoadViewState(array[i]);
				((IList)this).Add(obj);
			}
		}

		// Token: 0x06009E7D RID: 40573 RVA: 0x00234F2F File Offset: 0x0023312F
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x06009E7E RID: 40574 RVA: 0x00234F38 File Offset: 0x00233138
		void IStateManager.TrackViewState()
		{
			this._IsTrackingViewState = true;
			foreach (object obj in base.List)
			{
				IStateManager stateManager = (IStateManager)obj;
				stateManager.TrackViewState();
			}
		}

		// Token: 0x1700320E RID: 12814
		// (get) Token: 0x06009E7F RID: 40575 RVA: 0x00234F98 File Offset: 0x00233198
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._IsTrackingViewState;
			}
		}

		// Token: 0x04002C77 RID: 11383
		private RadCalendar _ParentCalendar;

		// Token: 0x04002C78 RID: 11384
		private bool _IsTrackingViewState;
	}
}
