using System;
using System.Collections;

namespace System.Web.UI
{
	/// <summary>Provides a collection of <see cref="T:System.Web.UI.DataBinding" /> objects for an ASP.NET server control. This class cannot be inherited.</summary>
	// Token: 0x0200026F RID: 623
	public sealed class DataBindingCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.DataBindingCollection" /> class.</summary>
		// Token: 0x06001DA5 RID: 7589 RVA: 0x00060396 File Offset: 0x0005E596
		public DataBindingCollection()
		{
			this.bindings = new Hashtable(StringComparer.OrdinalIgnoreCase);
		}

		/// <summary>Gets the number of <see cref="T:System.Web.UI.DataBinding" /> objects in the <see cref="T:System.Web.UI.DataBindingCollection" /> object.</summary>
		/// <returns>The number of <see cref="T:System.Web.UI.DataBinding" /> objects in the <see cref="T:System.Web.UI.DataBindingCollection" />.</returns>
		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06001DA6 RID: 7590 RVA: 0x000603AE File Offset: 0x0005E5AE
		public int Count
		{
			get
			{
				return this.bindings.Count;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.DataBindingCollection" /> collection is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the collection is read-only; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06001DA7 RID: 7591 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.DataBindingCollection" /> collection is synchronized (thread safe).</summary>
		/// <returns>Always <see langword="false" />.</returns>
		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06001DA8 RID: 7592 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets an array of the names of the <see cref="T:System.Web.UI.DataBinding" /> objects removed from the collection.</summary>
		/// <returns>The array of names of the <see cref="T:System.Web.UI.DataBinding" /> objects removed from the collection. </returns>
		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06001DA9 RID: 7593 RVA: 0x000603BC File Offset: 0x0005E5BC
		public string[] RemovedBindings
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

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06001DAA RID: 7594 RVA: 0x00060458 File Offset: 0x0005E658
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

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Web.UI.DataBindingCollection" /> collection.</summary>
		/// <returns>The <see cref="T:System.Object" /> to be used to synchronize access to the collection.</returns>
		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06001DAB RID: 7595 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.DataBinding" /> object with the specified property name.</summary>
		/// <param name="propertyName">The name of the property to be found. </param>
		/// <returns>The <see cref="T:System.Web.UI.DataBinding" /> with the specified property name. If no object with the specified name exists, this value is <see langword="null" />.</returns>
		// Token: 0x1700085A RID: 2138
		public DataBinding this[string propertyName]
		{
			get
			{
				object obj = this.bindings[propertyName];
				if (obj != null)
				{
					return (DataBinding)obj;
				}
				return null;
			}
		}

		/// <summary>Occurs when the collection of <see cref="T:System.Web.UI.DataBinding" /> objects is changed. </summary>
		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06001DAD RID: 7597 RVA: 0x0006049D File Offset: 0x0005E69D
		// (remove) Token: 0x06001DAE RID: 7598 RVA: 0x000604B6 File Offset: 0x0005E6B6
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

		/// <summary>Adds the specified <see cref="T:System.Web.UI.DataBinding" /> object to the <see cref="T:System.Web.UI.DataBindingCollection" /> collection.</summary>
		/// <param name="binding">The data-binding object to add to the collection. </param>
		// Token: 0x06001DAF RID: 7599 RVA: 0x000604CF File Offset: 0x0005E6CF
		public void Add(DataBinding binding)
		{
			this.bindings[binding.PropertyName] = binding;
			this.RemovedBindingsTable.Remove(binding.PropertyName);
			this.OnChanged();
		}

		/// <summary>Determines whether the data-binding collection contains a specific <see cref="T:System.Web.UI.DataBinding" /> object.</summary>
		/// <param name="propertyName">The name of the object to locate in the collection.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.DataBindingCollection" /> contains an element with the specified name; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001DB0 RID: 7600 RVA: 0x000604FA File Offset: 0x0005E6FA
		public bool Contains(string propertyName)
		{
			return this.bindings.Contains(propertyName);
		}

		/// <summary>Removes all <see cref="T:System.Web.UI.DataBinding" /> objects from the <see cref="T:System.Web.UI.DataBindingCollection" /> collection.</summary>
		// Token: 0x06001DB1 RID: 7601 RVA: 0x00060508 File Offset: 0x0005E708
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

		/// <summary>Copies the <see cref="T:System.Web.UI.DataBindingCollection" /> values to a one-dimensional <see cref="T:System.Array" />, beginning at the <see cref="T:System.Array" /> object's specified index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the values copied from <see cref="T:System.Web.UI.DataBindingCollection" />. </param>
		/// <param name="index">The index in the array, specified by the <paramref name="array" /> parameter, where copying begins. </param>
		// Token: 0x06001DB2 RID: 7602 RVA: 0x000605A0 File Offset: 0x0005E7A0
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>Returns an enumerator to iterate through the <see cref="T:System.Web.UI.DataBindingCollection" /> object.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that contains the collection's members.</returns>
		// Token: 0x06001DB3 RID: 7603 RVA: 0x000605D0 File Offset: 0x0005E7D0
		public IEnumerator GetEnumerator()
		{
			return this.bindings.Values.GetEnumerator();
		}

		// Token: 0x06001DB4 RID: 7604 RVA: 0x000605E2 File Offset: 0x0005E7E2
		private void OnChanged()
		{
			if (this.changedEvent != null)
			{
				this.changedEvent(this, EventArgs.Empty);
			}
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.DataBinding" /> object associated with the specified property name from the <see cref="T:System.Web.UI.DataBindingCollection" /> collection and adds it to the <see cref="P:System.Web.UI.DataBindingCollection.RemovedBindings" /> collection.</summary>
		/// <param name="propertyName">The property name associated with the <see cref="T:System.Web.UI.DataBinding" /> to be removed. </param>
		// Token: 0x06001DB5 RID: 7605 RVA: 0x000605FD File Offset: 0x0005E7FD
		public void Remove(string propertyName)
		{
			this.Remove(propertyName, true);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.DataBinding" /> object from the <see cref="T:System.Web.UI.DataBindingCollection" /> collection and adds it to the <see cref="P:System.Web.UI.DataBindingCollection.RemovedBindings" /> collection.</summary>
		/// <param name="binding">The <see cref="T:System.Web.UI.DataBinding" /> to be removed from the <see cref="T:System.Web.UI.DataBindingCollection" />. </param>
		// Token: 0x06001DB6 RID: 7606 RVA: 0x00060607 File Offset: 0x0005E807
		public void Remove(DataBinding binding)
		{
			this.Remove(binding.PropertyName, true);
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.DataBinding" /> object, associated with the specified property name, from the <see cref="T:System.Web.UI.DataBindingCollection" /> collection and controls whether to add the binding to the <see cref="P:System.Web.UI.DataBindingCollection.RemovedBindings" /> list.</summary>
		/// <param name="propertyName">The property associated with the <see cref="T:System.Web.UI.DataBinding" /> to be removed. </param>
		/// <param name="addToRemovedList">A Boolean value that indicates whether to add the property name to the <see cref="P:System.Web.UI.DataBindingCollection.RemovedBindings" /> list. <see langword="true" /> indicates that the <paramref name="propertyName" /> parameter will be added to the <see cref="P:System.Web.UI.DataBindingCollection.RemovedBindings" /> property, and <see langword="false" /> indicates that <paramref name="propertyName" /> will not be added to the <see cref="P:System.Web.UI.DataBindingCollection.RemovedBindings" /> property. </param>
		// Token: 0x06001DB7 RID: 7607 RVA: 0x00060616 File Offset: 0x0005E816
		public void Remove(string propertyName, bool addToRemovedList)
		{
			if (this.Contains(propertyName))
			{
				this.bindings.Remove(propertyName);
				if (addToRemovedList)
				{
					this.RemovedBindingsTable[propertyName] = string.Empty;
				}
				this.OnChanged();
			}
		}

		// Token: 0x04001961 RID: 6497
		private EventHandler changedEvent;

		// Token: 0x04001962 RID: 6498
		private Hashtable bindings;

		// Token: 0x04001963 RID: 6499
		private Hashtable removedBindings;
	}
}
