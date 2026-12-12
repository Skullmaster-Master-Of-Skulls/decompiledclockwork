using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Collections.ObjectModel
{
	/// <summary>Represents a read-only <see cref="T:System.Collections.ObjectModel.ObservableCollection`1" />.</summary>
	/// <typeparam name="T">The type of elements in the collection.</typeparam>
	// Token: 0x020003BA RID: 954
	[TypeForwardedFrom("WindowsBase, Version=3.0.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	[global::__DynamicallyInvokable]
	[Serializable]
	public class ReadOnlyObservableCollection<T> : ReadOnlyCollection<T>, INotifyCollectionChanged, INotifyPropertyChanged
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.ObjectModel.ReadOnlyObservableCollection`1" /> class that serves as a wrapper around the specified <see cref="T:System.Collections.ObjectModel.ObservableCollection`1" />.</summary>
		/// <param name="list">The <see cref="T:System.Collections.ObjectModel.ObservableCollection`1" /> with which to create this instance of the <see cref="T:System.Collections.ObjectModel.ReadOnlyObservableCollection`1" /> class.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="list" /> is <see langword="null" />.</exception>
		// Token: 0x060023F2 RID: 9202 RVA: 0x000A8D1C File Offset: 0x000A6F1C
		[global::__DynamicallyInvokable]
		public ReadOnlyObservableCollection(ObservableCollection<T> list)
			: base(list)
		{
			((INotifyCollectionChanged)base.Items).CollectionChanged += this.HandleCollectionChanged;
			((INotifyPropertyChanged)base.Items).PropertyChanged += this.HandlePropertyChanged;
		}

		/// <summary>Occurs when the collection changes.</summary>
		// Token: 0x1400002E RID: 46
		// (add) Token: 0x060023F3 RID: 9203 RVA: 0x000A8D68 File Offset: 0x000A6F68
		// (remove) Token: 0x060023F4 RID: 9204 RVA: 0x000A8D71 File Offset: 0x000A6F71
		[global::__DynamicallyInvokable]
		event NotifyCollectionChangedEventHandler INotifyCollectionChanged.CollectionChanged
		{
			[global::__DynamicallyInvokable]
			add
			{
				this.CollectionChanged += value;
			}
			[global::__DynamicallyInvokable]
			remove
			{
				this.CollectionChanged -= value;
			}
		}

		/// <summary>Occurs when an item is added or removed.</summary>
		// Token: 0x1400002F RID: 47
		// (add) Token: 0x060023F5 RID: 9205 RVA: 0x000A8D7C File Offset: 0x000A6F7C
		// (remove) Token: 0x060023F6 RID: 9206 RVA: 0x000A8DB4 File Offset: 0x000A6FB4
		[global::__DynamicallyInvokable]
		[method: global::__DynamicallyInvokable]
		[field: NonSerialized]
		protected virtual event NotifyCollectionChangedEventHandler CollectionChanged;

		/// <summary>Raises the <see cref="E:System.Collections.ObjectModel.ReadOnlyObservableCollection`1.CollectionChanged" /> event using the provided arguments.</summary>
		/// <param name="args">Arguments of the event being raised.</param>
		// Token: 0x060023F7 RID: 9207 RVA: 0x000A8DE9 File Offset: 0x000A6FE9
		[global::__DynamicallyInvokable]
		protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs args)
		{
			if (this.CollectionChanged != null)
			{
				this.CollectionChanged(this, args);
			}
		}

		/// <summary>Occurs when a property value changes.</summary>
		// Token: 0x14000030 RID: 48
		// (add) Token: 0x060023F8 RID: 9208 RVA: 0x000A8E00 File Offset: 0x000A7000
		// (remove) Token: 0x060023F9 RID: 9209 RVA: 0x000A8E09 File Offset: 0x000A7009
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

		/// <summary>Occurs when a property value changes.</summary>
		// Token: 0x14000031 RID: 49
		// (add) Token: 0x060023FA RID: 9210 RVA: 0x000A8E14 File Offset: 0x000A7014
		// (remove) Token: 0x060023FB RID: 9211 RVA: 0x000A8E4C File Offset: 0x000A704C
		[global::__DynamicallyInvokable]
		[method: global::__DynamicallyInvokable]
		[field: NonSerialized]
		protected virtual event PropertyChangedEventHandler PropertyChanged;

		/// <summary>Raises the <see cref="E:System.Collections.ObjectModel.ReadOnlyObservableCollection`1.PropertyChanged" /> event using the provided arguments.</summary>
		/// <param name="args">Arguments of the event being raised.</param>
		// Token: 0x060023FC RID: 9212 RVA: 0x000A8E81 File Offset: 0x000A7081
		[global::__DynamicallyInvokable]
		protected virtual void OnPropertyChanged(PropertyChangedEventArgs args)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, args);
			}
		}

		// Token: 0x060023FD RID: 9213 RVA: 0x000A8E98 File Offset: 0x000A7098
		private void HandleCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			this.OnCollectionChanged(e);
		}

		// Token: 0x060023FE RID: 9214 RVA: 0x000A8EA1 File Offset: 0x000A70A1
		private void HandlePropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.OnPropertyChanged(e);
		}
	}
}
