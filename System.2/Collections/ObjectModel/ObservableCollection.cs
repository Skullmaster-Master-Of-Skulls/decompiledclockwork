using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Collections.ObjectModel
{
	/// <summary>Represents a dynamic data collection that provides notifications when items get added, removed, or when the whole list is refreshed.</summary>
	/// <typeparam name="T">The type of elements in the collection.</typeparam>
	// Token: 0x020003B9 RID: 953
	[TypeForwardedFrom("WindowsBase, Version=3.0.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	[global::__DynamicallyInvokable]
	[Serializable]
	public class ObservableCollection<T> : Collection<T>, INotifyCollectionChanged, INotifyPropertyChanged
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.ObjectModel.ObservableCollection`1" /> class.</summary>
		// Token: 0x060023D9 RID: 9177 RVA: 0x000A893C File Offset: 0x000A6B3C
		[global::__DynamicallyInvokable]
		public ObservableCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.ObjectModel.ObservableCollection`1" /> class that contains elements copied from the specified list.</summary>
		/// <param name="list">The list from which the elements are copied.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="list" /> parameter cannot be <see langword="null" />.</exception>
		// Token: 0x060023DA RID: 9178 RVA: 0x000A894F File Offset: 0x000A6B4F
		public ObservableCollection(List<T> list)
			: base((list != null) ? new List<T>(list.Count) : list)
		{
			this.CopyFrom(list);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.ObjectModel.ObservableCollection`1" /> class that contains elements copied from the specified collection.</summary>
		/// <param name="collection">The collection from which the elements are copied.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="collection" /> parameter cannot be <see langword="null" />.</exception>
		// Token: 0x060023DB RID: 9179 RVA: 0x000A897A File Offset: 0x000A6B7A
		[global::__DynamicallyInvokable]
		public ObservableCollection(IEnumerable<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this.CopyFrom(collection);
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x000A89A4 File Offset: 0x000A6BA4
		private void CopyFrom(IEnumerable<T> collection)
		{
			IList<T> items = base.Items;
			if (collection != null && items != null)
			{
				foreach (T t in collection)
				{
					items.Add(t);
				}
			}
		}

		/// <summary>Moves the item at the specified index to a new location in the collection.</summary>
		/// <param name="oldIndex">The zero-based index specifying the location of the item to be moved.</param>
		/// <param name="newIndex">The zero-based index specifying the new location of the item.</param>
		// Token: 0x060023DD RID: 9181 RVA: 0x000A89F8 File Offset: 0x000A6BF8
		[global::__DynamicallyInvokable]
		public void Move(int oldIndex, int newIndex)
		{
			this.MoveItem(oldIndex, newIndex);
		}

		/// <summary>Occurs when a property value changes.</summary>
		// Token: 0x1400002B RID: 43
		// (add) Token: 0x060023DE RID: 9182 RVA: 0x000A8A02 File Offset: 0x000A6C02
		// (remove) Token: 0x060023DF RID: 9183 RVA: 0x000A8A0B File Offset: 0x000A6C0B
		[global::__DynamicallyInvokable]
		event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
		{
			[global::__DynamicallyInvokable]
			add
			{
				this.PropertyChanged += value;
			}
			[global::__DynamicallyInvokable]
			remove
			{
				this.PropertyChanged -= value;
			}
		}

		/// <summary>Occurs when an item is added, removed, changed, moved, or the entire list is refreshed.</summary>
		// Token: 0x1400002C RID: 44
		// (add) Token: 0x060023E0 RID: 9184 RVA: 0x000A8A14 File Offset: 0x000A6C14
		// (remove) Token: 0x060023E1 RID: 9185 RVA: 0x000A8A4C File Offset: 0x000A6C4C
		[global::__DynamicallyInvokable]
		[method: global::__DynamicallyInvokable]
		[field: NonSerialized]
		public virtual event NotifyCollectionChangedEventHandler CollectionChanged;

		/// <summary>Removes all items from the collection.</summary>
		// Token: 0x060023E2 RID: 9186 RVA: 0x000A8A81 File Offset: 0x000A6C81
		[global::__DynamicallyInvokable]
		protected override void ClearItems()
		{
			this.CheckReentrancy();
			base.ClearItems();
			this.OnPropertyChanged("Count");
			this.OnPropertyChanged("Item[]");
			this.OnCollectionReset();
		}

		/// <summary>Removes the item at the specified index of the collection.</summary>
		/// <param name="index">The zero-based index of the element to remove.</param>
		// Token: 0x060023E3 RID: 9187 RVA: 0x000A8AAC File Offset: 0x000A6CAC
		[global::__DynamicallyInvokable]
		protected override void RemoveItem(int index)
		{
			this.CheckReentrancy();
			T t = base[index];
			base.RemoveItem(index);
			this.OnPropertyChanged("Count");
			this.OnPropertyChanged("Item[]");
			this.OnCollectionChanged(NotifyCollectionChangedAction.Remove, t, index);
		}

		/// <summary>Inserts an item into the collection at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="item" /> should be inserted.</param>
		/// <param name="item">The object to insert.</param>
		// Token: 0x060023E4 RID: 9188 RVA: 0x000A8AF2 File Offset: 0x000A6CF2
		[global::__DynamicallyInvokable]
		protected override void InsertItem(int index, T item)
		{
			this.CheckReentrancy();
			base.InsertItem(index, item);
			this.OnPropertyChanged("Count");
			this.OnPropertyChanged("Item[]");
			this.OnCollectionChanged(NotifyCollectionChangedAction.Add, item, index);
		}

		/// <summary>Replaces the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to replace.</param>
		/// <param name="item">The new value for the element at the specified index.</param>
		// Token: 0x060023E5 RID: 9189 RVA: 0x000A8B28 File Offset: 0x000A6D28
		[global::__DynamicallyInvokable]
		protected override void SetItem(int index, T item)
		{
			this.CheckReentrancy();
			T t = base[index];
			base.SetItem(index, item);
			this.OnPropertyChanged("Item[]");
			this.OnCollectionChanged(NotifyCollectionChangedAction.Replace, t, item, index);
		}

		/// <summary>Moves the item at the specified index to a new location in the collection.</summary>
		/// <param name="oldIndex">The zero-based index specifying the location of the item to be moved.</param>
		/// <param name="newIndex">The zero-based index specifying the new location of the item.</param>
		// Token: 0x060023E6 RID: 9190 RVA: 0x000A8B6C File Offset: 0x000A6D6C
		[global::__DynamicallyInvokable]
		protected virtual void MoveItem(int oldIndex, int newIndex)
		{
			this.CheckReentrancy();
			T t = base[oldIndex];
			base.RemoveItem(oldIndex);
			base.InsertItem(newIndex, t);
			this.OnPropertyChanged("Item[]");
			this.OnCollectionChanged(NotifyCollectionChangedAction.Move, t, newIndex, oldIndex);
		}

		/// <summary>Raises the <see cref="E:System.Collections.ObjectModel.ObservableCollection`1.PropertyChanged" /> event with the provided arguments.</summary>
		/// <param name="e">Arguments of the event being raised.</param>
		// Token: 0x060023E7 RID: 9191 RVA: 0x000A8BB0 File Offset: 0x000A6DB0
		[global::__DynamicallyInvokable]
		protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, e);
			}
		}

		/// <summary>Occurs when a property value changes.</summary>
		// Token: 0x1400002D RID: 45
		// (add) Token: 0x060023E8 RID: 9192 RVA: 0x000A8BC8 File Offset: 0x000A6DC8
		// (remove) Token: 0x060023E9 RID: 9193 RVA: 0x000A8C00 File Offset: 0x000A6E00
		[global::__DynamicallyInvokable]
		[method: global::__DynamicallyInvokable]
		[field: NonSerialized]
		protected virtual event PropertyChangedEventHandler PropertyChanged;

		/// <summary>Raises the <see cref="E:System.Collections.ObjectModel.ObservableCollection`1.CollectionChanged" /> event with the provided arguments.</summary>
		/// <param name="e">Arguments of the event being raised.</param>
		// Token: 0x060023EA RID: 9194 RVA: 0x000A8C38 File Offset: 0x000A6E38
		[global::__DynamicallyInvokable]
		protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
		{
			if (this.CollectionChanged != null)
			{
				using (this.BlockReentrancy())
				{
					this.CollectionChanged(this, e);
				}
			}
		}

		/// <summary>Disallows reentrant attempts to change this collection.</summary>
		/// <returns>An <see cref="T:System.IDisposable" /> object that can be used to dispose of the object.</returns>
		// Token: 0x060023EB RID: 9195 RVA: 0x000A8C80 File Offset: 0x000A6E80
		[global::__DynamicallyInvokable]
		protected IDisposable BlockReentrancy()
		{
			this._monitor.Enter();
			return this._monitor;
		}

		/// <summary>Checks for reentrant attempts to change this collection.</summary>
		/// <exception cref="T:System.InvalidOperationException">If there was a call to <see cref="M:System.Collections.ObjectModel.ObservableCollection`1.BlockReentrancy" /> of which the <see cref="T:System.IDisposable" /> return value has not yet been disposed of. Typically, this means when there are additional attempts to change this collection during a <see cref="E:System.Collections.ObjectModel.ObservableCollection`1.CollectionChanged" /> event. However, it depends on when derived classes choose to call <see cref="M:System.Collections.ObjectModel.ObservableCollection`1.BlockReentrancy" />.</exception>
		// Token: 0x060023EC RID: 9196 RVA: 0x000A8C93 File Offset: 0x000A6E93
		[global::__DynamicallyInvokable]
		protected void CheckReentrancy()
		{
			if (this._monitor.Busy && this.CollectionChanged != null && this.CollectionChanged.GetInvocationList().Length > 1)
			{
				throw new InvalidOperationException(SR.GetString("ObservableCollectionReentrancyNotAllowed"));
			}
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x000A8CCA File Offset: 0x000A6ECA
		private void OnPropertyChanged(string propertyName)
		{
			this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x000A8CD8 File Offset: 0x000A6ED8
		private void OnCollectionChanged(NotifyCollectionChangedAction action, object item, int index)
		{
			this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(action, item, index));
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x000A8CE8 File Offset: 0x000A6EE8
		private void OnCollectionChanged(NotifyCollectionChangedAction action, object item, int index, int oldIndex)
		{
			this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(action, item, index, oldIndex));
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x000A8CFA File Offset: 0x000A6EFA
		private void OnCollectionChanged(NotifyCollectionChangedAction action, object oldItem, object newItem, int index)
		{
			this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(action, newItem, oldItem, index));
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x000A8D0C File Offset: 0x000A6F0C
		private void OnCollectionReset()
		{
			this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
		}

		// Token: 0x04001FDE RID: 8158
		private const string CountString = "Count";

		// Token: 0x04001FDF RID: 8159
		private const string IndexerName = "Item[]";

		// Token: 0x04001FE0 RID: 8160
		private ObservableCollection<T>.SimpleMonitor _monitor = new ObservableCollection<T>.SimpleMonitor();

		// Token: 0x020007EF RID: 2031
		[TypeForwardedFrom("WindowsBase, Version=3.0.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
		[Serializable]
		private class SimpleMonitor : IDisposable
		{
			// Token: 0x060043F7 RID: 17399 RVA: 0x0011D694 File Offset: 0x0011B894
			public void Enter()
			{
				this._busyCount++;
			}

			// Token: 0x060043F8 RID: 17400 RVA: 0x0011D6A4 File Offset: 0x0011B8A4
			public void Dispose()
			{
				this._busyCount--;
			}

			// Token: 0x17000F6A RID: 3946
			// (get) Token: 0x060043F9 RID: 17401 RVA: 0x0011D6B4 File Offset: 0x0011B8B4
			public bool Busy
			{
				get
				{
					return this._busyCount > 0;
				}
			}

			// Token: 0x040034ED RID: 13549
			private int _busyCount;
		}
	}
}
