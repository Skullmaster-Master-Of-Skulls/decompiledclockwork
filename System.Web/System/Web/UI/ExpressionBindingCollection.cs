using System;
using System.Collections;

namespace System.Web.UI
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.ExpressionBinding" /> objects. This class cannot be inherited.</summary>
	// Token: 0x02000287 RID: 647
	public sealed class ExpressionBindingCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ExpressionBindingCollection" /> class.</summary>
		// Token: 0x06001E7C RID: 7804 RVA: 0x00061B56 File Offset: 0x0005FD56
		public ExpressionBindingCollection()
		{
			this.bindings = new Hashtable(StringComparer.OrdinalIgnoreCase);
		}

		/// <summary>Gets the number of <see cref="T:System.Web.UI.ExpressionBinding" /> objects in the <see cref="T:System.Web.UI.ExpressionBindingCollection" /> collection.</summary>
		/// <returns>The number of <see cref="T:System.Web.UI.ExpressionBinding" /> objects in the <see cref="T:System.Web.UI.ExpressionBindingCollection" />.</returns>
		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06001E7D RID: 7805 RVA: 0x00061B6E File Offset: 0x0005FD6E
		public int Count
		{
			get
			{
				return this.bindings.Count;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.ExpressionBinding" /> objects in the collection can be modified.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases. </returns>
		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06001E7E RID: 7806 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether access to the collection is synchronized (thread safe).</summary>
		/// <returns>
		///     <see langword="false" /> in all cases. </returns>
		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06001E7F RID: 7807 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a collection of strings representing the names of bindings that have been removed.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the names of bindings that have been removed.</returns>
		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06001E80 RID: 7808 RVA: 0x00061B7C File Offset: 0x0005FD7C
		public ICollection RemovedBindings
		{
			get
			{
				if (this.removedBindings != null)
				{
					ICollection keys = this.removedBindings.Keys;
					int count = keys.Count;
					string[] array = new string[count];
					int num = 0;
					foreach (object obj in keys)
					{
						string text = (string)obj;
						array[num++] = text;
					}
					this.removedBindings.Clear();
					return array;
				}
				return new string[0];
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06001E81 RID: 7809 RVA: 0x00061C18 File Offset: 0x0005FE18
		private Hashtable RemovedBindingsTable
		{
			get
			{
				if (this.removedBindings == null)
				{
					this.removedBindings = new Hashtable(StringComparer.OrdinalIgnoreCase);
				}
				return this.removedBindings;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the collection.</summary>
		/// <returns>An <see cref="T:System.Object" /> that can be used to synchronize access to the <see cref="T:System.Web.UI.ExpressionBindingCollection" />.</returns>
		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06001E82 RID: 7810 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets an <see cref="T:System.Web.UI.ExpressionBinding" /> object from the collection with the specified <see cref="P:System.Web.UI.ExpressionBinding.PropertyName" /> value.</summary>
		/// <param name="propertyName">The <see cref="P:System.Web.UI.ExpressionBinding.PropertyName" /> of the <see cref="T:System.Web.UI.ExpressionBinding" /> to retrieve.</param>
		/// <returns>An <see cref="T:System.Web.UI.ExpressionBinding" /> in the <see cref="T:System.Web.UI.ExpressionBindingCollection" /> with the specified <see cref="P:System.Web.UI.ExpressionBinding.PropertyName" />.</returns>
		// Token: 0x17000891 RID: 2193
		public ExpressionBinding this[string propertyName]
		{
			get
			{
				object obj = this.bindings[propertyName];
				if (obj != null)
				{
					return (ExpressionBinding)obj;
				}
				return null;
			}
		}

		/// <summary>Occurs when the collection of <see cref="T:System.Web.UI.ExpressionBinding" /> objects is changed.</summary>
		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06001E84 RID: 7812 RVA: 0x00061C5D File Offset: 0x0005FE5D
		// (remove) Token: 0x06001E85 RID: 7813 RVA: 0x00061C76 File Offset: 0x0005FE76
		public event EventHandler Changed
		{
			add
			{
				this.changedEvent = (EventHandler)Delegate.Combine(this.changedEvent, value);
			}
			remove
			{
				this.changedEvent = (EventHandler)Delegate.Remove(this.changedEvent, value);
			}
		}

		/// <summary>Appends the specified <see cref="T:System.Web.UI.ExpressionBinding" /> object to the end of the collection.</summary>
		/// <param name="binding">The <see cref="T:System.Web.UI.ExpressionBinding" /> to append to the <see cref="T:System.Web.UI.ExpressionBindingCollection" />.</param>
		// Token: 0x06001E86 RID: 7814 RVA: 0x00061C8F File Offset: 0x0005FE8F
		public void Add(ExpressionBinding binding)
		{
			this.bindings[binding.PropertyName] = binding;
			this.RemovedBindingsTable.Remove(binding.PropertyName);
			this.OnChanged();
		}

		/// <summary>Determines whether the <see cref="T:System.Web.UI.ExpressionBindingCollection" /> collection contains a specific <see cref="T:System.Web.UI.ExpressionBinding" /> object.</summary>
		/// <param name="propName">The <see cref="P:System.Web.UI.ExpressionBinding.PropertyName" /> of the <see cref="T:System.Web.UI.ExpressionBinding" /> to locate in the collection.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.ExpressionBinding" /> is found in the <see cref="T:System.Web.UI.ExpressionBindingCollection" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001E87 RID: 7815 RVA: 0x00061CBA File Offset: 0x0005FEBA
		public bool Contains(string propName)
		{
			return this.bindings.Contains(propName);
		}

		/// <summary>Removes all the <see cref="T:System.Web.UI.ExpressionBinding" /> objects from the collection.</summary>
		// Token: 0x06001E88 RID: 7816 RVA: 0x00061CC8 File Offset: 0x0005FEC8
		public void Clear()
		{
			ICollection keys = this.bindings.Keys;
			if (keys.Count != 0 && this.removedBindings == null)
			{
				Hashtable removedBindingsTable = this.RemovedBindingsTable;
			}
			foreach (object obj in keys)
			{
				string text = (string)obj;
				this.removedBindings[text] = string.Empty;
			}
			this.bindings.Clear();
			this.OnChanged();
		}

		/// <summary>Copies all the <see cref="T:System.Web.UI.ExpressionBinding" /> objects from the <see cref="T:System.Web.UI.ExpressionBindingCollection" /> collection to a one-dimensional array, starting at the specified index in the target array.</summary>
		/// <param name="array">The zero-based array that receives the <see cref="T:System.Web.UI.ExpressionBinding" /> objects copied from the collection.</param>
		/// <param name="index">The position in the target array at which the array starts receiving the copied items.</param>
		// Token: 0x06001E89 RID: 7817 RVA: 0x00061D60 File Offset: 0x0005FF60
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>Copies all the <see cref="T:System.Web.UI.ExpressionBinding" /> objects from the <see cref="T:System.Web.UI.ExpressionBindingCollection" /> collection to a one-dimensional array of <see cref="T:System.Web.UI.ExpressionBinding" /> objects, starting at the specified index in the target array.</summary>
		/// <param name="array">The zero-based array of <see cref="T:System.Web.UI.ExpressionBinding" /> objects that receives the <see cref="T:System.Web.UI.ExpressionBinding" /> objects copied from the collection.</param>
		/// <param name="index">The position in the target array at which the array starts receiving the copied items.</param>
		// Token: 0x06001E8A RID: 7818 RVA: 0x00061D90 File Offset: 0x0005FF90
		public void CopyTo(ExpressionBinding[] array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" />-implemented object that can be used to iterate through the <see cref="T:System.Web.UI.ExpressionBinding" /> objects in the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" />-implemented object that contains all the <see cref="T:System.Web.UI.ExpressionBinding" /> objects in the <see cref="T:System.Web.UI.ExpressionBindingCollection" />.</returns>
		// Token: 0x06001E8B RID: 7819 RVA: 0x00061DC0 File Offset: 0x0005FFC0
		public IEnumerator GetEnumerator()
		{
			return this.bindings.Values.GetEnumerator();
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x00061DD2 File Offset: 0x0005FFD2
		private void OnChanged()
		{
			if (this.changedEvent != null)
			{
				this.changedEvent(this, EventArgs.Empty);
			}
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.ExpressionBinding" /> object from the collection.</summary>
		/// <param name="propertyName">The <see cref="P:System.Web.UI.ExpressionBinding.PropertyName" /> of the <see cref="T:System.Web.UI.ExpressionBinding" /> to remove from the collection.</param>
		// Token: 0x06001E8D RID: 7821 RVA: 0x00061DED File Offset: 0x0005FFED
		public void Remove(string propertyName)
		{
			this.Remove(propertyName, true);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.ExpressionBinding" /> object from the collection.</summary>
		/// <param name="binding">The <see cref="T:System.Web.UI.ExpressionBinding" /> to remove from the collection.</param>
		// Token: 0x06001E8E RID: 7822 RVA: 0x00061DF7 File Offset: 0x0005FFF7
		public void Remove(ExpressionBinding binding)
		{
			this.Remove(binding.PropertyName, true);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.ExpressionBinding" /> object from the collection.</summary>
		/// <param name="propertyName">The <see cref="P:System.Web.UI.ExpressionBinding.PropertyName" /> of the <see cref="T:System.Web.UI.ExpressionBinding" /> to remove from the collection.</param>
		/// <param name="addToRemovedList">
		///       <see langword="true" /> to add the <see cref="T:System.Web.UI.ExpressionBinding" /> to the <see cref="P:System.Web.UI.ExpressionBindingCollection.RemovedBindings" /> collection; otherwise, <see langword="false" />.</param>
		// Token: 0x06001E8F RID: 7823 RVA: 0x00061E06 File Offset: 0x00060006
		public void Remove(string propertyName, bool addToRemovedList)
		{
			if (this.Contains(propertyName))
			{
				if (addToRemovedList && this.bindings.Contains(propertyName))
				{
					this.RemovedBindingsTable[propertyName] = string.Empty;
				}
				this.bindings.Remove(propertyName);
				this.OnChanged();
			}
		}

		// Token: 0x04001999 RID: 6553
		private EventHandler changedEvent;

		// Token: 0x0400199A RID: 6554
		private Hashtable bindings;

		// Token: 0x0400199B RID: 6555
		private Hashtable removedBindings;
	}
}
