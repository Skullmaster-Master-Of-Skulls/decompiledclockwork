using System;
using System.Collections;

namespace System.Web.UI
{
	/// <summary>Provides a collection container that enables ASP.NET server controls to maintain a list of their child controls.</summary>
	// Token: 0x02000262 RID: 610
	public class ControlCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ControlCollection" /> class for the specified parent server control.</summary>
		/// <param name="owner">The ASP.NET server control that the control collection is created for. </param>
		/// <exception cref="T:System.ArgumentNullException">Occurs if the <paramref name="owner" /> parameter is <see langword="null" />. </exception>
		// Token: 0x06001D1F RID: 7455 RVA: 0x0005EA4F File Offset: 0x0005CC4F
		public ControlCollection(Control owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x0005EA7A File Offset: 0x0005CC7A
		internal ControlCollection(Control owner, int defaultCapacity, int growthFactor)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
			this._defaultCapacity = defaultCapacity;
			this._growthFactor = growthFactor;
		}

		/// <summary>Adds the specified <see cref="T:System.Web.UI.Control" /> object to the collection.</summary>
		/// <param name="child">The <see cref="T:System.Web.UI.Control" /> to add to the collection. </param>
		/// <exception cref="T:System.ArgumentNullException">Thrown if the <paramref name="child" /> parameter does not specify a control. </exception>
		/// <exception cref="T:System.Web.HttpException">Thrown if the <see cref="T:System.Web.UI.ControlCollection" /> is read-only. </exception>
		// Token: 0x06001D21 RID: 7457 RVA: 0x0005EAB4 File Offset: 0x0005CCB4
		public virtual void Add(Control child)
		{
			if (child == null)
			{
				throw new ArgumentNullException("child");
			}
			if (this._readOnlyErrorMsg != null)
			{
				throw new HttpException(SR.GetString(this._readOnlyErrorMsg));
			}
			if (this._controls == null)
			{
				this._controls = new Control[this._defaultCapacity];
			}
			else if (this._size >= this._controls.Length)
			{
				Control[] array = new Control[this._controls.Length * this._growthFactor];
				Array.Copy(this._controls, array, this._controls.Length);
				this._controls = array;
			}
			int size = this._size;
			this._controls[size] = child;
			this._size++;
			this._version++;
			this._owner.AddedControl(child, size);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.UI.Control" /> object to the collection at the specified index location.</summary>
		/// <param name="index">The location in the array at which to add the child control. </param>
		/// <param name="child">The <see cref="T:System.Web.UI.Control" /> to add to the collection. </param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="child" /> parameter does not specify a control. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="index" /> parameter is less than zero or greater than the <see cref="P:System.Web.UI.ControlCollection.Count" /> property. </exception>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.UI.ControlCollection" /> is read-only. </exception>
		// Token: 0x06001D22 RID: 7458 RVA: 0x0005EB7C File Offset: 0x0005CD7C
		public virtual void AddAt(int index, Control child)
		{
			if (index == -1)
			{
				this.Add(child);
				return;
			}
			if (child == null)
			{
				throw new ArgumentNullException("child");
			}
			if (index < 0 || index > this._size)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (this._readOnlyErrorMsg != null)
			{
				throw new HttpException(SR.GetString(this._readOnlyErrorMsg));
			}
			if (this._controls == null)
			{
				this._controls = new Control[this._defaultCapacity];
			}
			else if (this._size >= this._controls.Length)
			{
				Control[] array = new Control[this._controls.Length * this._growthFactor];
				Array.Copy(this._controls, array, index);
				array[index] = child;
				Array.Copy(this._controls, index, array, index + 1, this._size - index);
				this._controls = array;
			}
			else if (index < this._size)
			{
				Array.Copy(this._controls, index, this._controls, index + 1, this._size - index);
			}
			this._controls[index] = child;
			this._size++;
			this._version++;
			this._owner.AddedControl(child, index);
		}

		/// <summary>Removes all controls from the current server control's <see cref="T:System.Web.UI.ControlCollection" /> object.</summary>
		// Token: 0x06001D23 RID: 7459 RVA: 0x0005ECA0 File Offset: 0x0005CEA0
		public virtual void Clear()
		{
			if (this._controls != null)
			{
				for (int i = this._size - 1; i >= 0; i--)
				{
					this.RemoveAt(i);
				}
				if (this._owner is INamingContainer)
				{
					this._owner.ClearNamingContainer();
				}
			}
		}

		/// <summary>Determines whether the specified server control is in the parent server control's <see cref="T:System.Web.UI.ControlCollection" /> object.</summary>
		/// <param name="c">The server control to search for in the collection. </param>
		/// <returns>
		///     <see langword="true" /> if the specified server control exists in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001D24 RID: 7460 RVA: 0x0005ECE8 File Offset: 0x0005CEE8
		public virtual bool Contains(Control c)
		{
			if (this._controls == null || c == null)
			{
				return false;
			}
			for (int i = 0; i < this._size; i++)
			{
				if (c == this._controls[i])
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Gets the number of server controls in the <see cref="T:System.Web.UI.ControlCollection" /> object for the specified ASP.NET server control.</summary>
		/// <returns>The number of server controls in the <see cref="T:System.Web.UI.ControlCollection" />.</returns>
		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06001D25 RID: 7461 RVA: 0x0005ED21 File Offset: 0x0005CF21
		public virtual int Count
		{
			get
			{
				return this._size;
			}
		}

		/// <summary>Gets the ASP.NET server control to which the <see cref="T:System.Web.UI.ControlCollection" /> object belongs.</summary>
		/// <returns>The <see cref="T:System.Web.UI.Control" /> to which the <see cref="T:System.Web.UI.ControlCollection" /> belongs.</returns>
		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x0005ED29 File Offset: 0x0005CF29
		protected Control Owner
		{
			get
			{
				return this._owner;
			}
		}

		/// <summary>Retrieves the index of a specified <see cref="T:System.Web.UI.Control" /> object in the collection.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.Control" /> for which the index is returned. </param>
		/// <returns>The index of the specified server control. If the server control is not currently a member of the collection, it returns -1.</returns>
		// Token: 0x06001D27 RID: 7463 RVA: 0x0005ED31 File Offset: 0x0005CF31
		public virtual int IndexOf(Control value)
		{
			if (this._controls == null)
			{
				return -1;
			}
			return Array.IndexOf<Control>(this._controls, value, 0, this._size);
		}

		/// <summary>Retrieves an enumerator that can iterate through the <see cref="T:System.Web.UI.ControlCollection" /> object.</summary>
		/// <returns>The enumerator to iterate through the collection.</returns>
		// Token: 0x06001D28 RID: 7464 RVA: 0x0005ED50 File Offset: 0x0005CF50
		public virtual IEnumerator GetEnumerator()
		{
			return new ControlCollection.ControlCollectionEnumerator(this);
		}

		/// <summary>Copies the child controls stored in the <see cref="T:System.Web.UI.ControlCollection" /> object to an <see cref="T:System.Array" /> object, beginning at the specified index location in the <see cref="T:System.Array" />.</summary>
		/// <param name="array">The <see cref="T:System.Array" /> to copy the child controls to. </param>
		/// <param name="index">The zero-based relative index in <paramref name="array" /> where copying begins. </param>
		/// <exception cref="T:System.Web.HttpException">
		///         <paramref name="array" /> is not <see langword="null" /> and not one-dimensional. </exception>
		// Token: 0x06001D29 RID: 7465 RVA: 0x0005ED58 File Offset: 0x0005CF58
		public virtual void CopyTo(Array array, int index)
		{
			if (this._controls == null)
			{
				return;
			}
			if (array != null && array.Rank != 1)
			{
				throw new HttpException(SR.GetString("InvalidArgumentValue", new object[] { "array" }));
			}
			Array.Copy(this._controls, 0, array, index, this._size);
		}

		/// <summary>Gets an object that can be used to synchronize access to the collection of controls.</summary>
		/// <returns>The <see cref="T:System.Object" /> used to synchronize the collection.</returns>
		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06001D2A RID: 7466 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.ControlCollection" /> object is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is read-only; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06001D2B RID: 7467 RVA: 0x0005EDAC File Offset: 0x0005CFAC
		public bool IsReadOnly
		{
			get
			{
				return this._readOnlyErrorMsg != null;
			}
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x0005EDB8 File Offset: 0x0005CFB8
		internal string SetCollectionReadOnly(string errorMsg)
		{
			string readOnlyErrorMsg = this._readOnlyErrorMsg;
			this._readOnlyErrorMsg = errorMsg;
			return readOnlyErrorMsg;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.ControlCollection" /> object is synchronized.</summary>
		/// <returns>This property is always <see langword="false" />.</returns>
		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06001D2D RID: 7469 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a reference to the server control at the specified index location in the <see cref="T:System.Web.UI.ControlCollection" /> object.</summary>
		/// <param name="index">The location of the server control in the <see cref="T:System.Web.UI.ControlCollection" />. </param>
		/// <returns>The reference to the control.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="index" /> parameter is less than zero or greater than or equal to <see cref="P:System.Web.UI.ControlCollection.Count" />. </exception>
		// Token: 0x1700083D RID: 2109
		public virtual Control this[int index]
		{
			get
			{
				if (index < 0 || index >= this._size)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this._controls[index];
			}
		}

		/// <summary>Removes a child control, at the specified index location, from the <see cref="T:System.Web.UI.ControlCollection" /> object.</summary>
		/// <param name="index">The ordinal index of the server control to be removed from the collection. </param>
		/// <exception cref="T:System.Web.HttpException">Thrown if the <see cref="T:System.Web.UI.ControlCollection" /> is read-only. </exception>
		// Token: 0x06001D2F RID: 7471 RVA: 0x0005EDF8 File Offset: 0x0005CFF8
		public virtual void RemoveAt(int index)
		{
			if (this._readOnlyErrorMsg != null)
			{
				throw new HttpException(SR.GetString(this._readOnlyErrorMsg));
			}
			Control control = this[index];
			this._size--;
			if (index < this._size)
			{
				Array.Copy(this._controls, index + 1, this._controls, index, this._size - index);
			}
			this._controls[this._size] = null;
			this._version++;
			this._owner.RemovedControl(control);
		}

		/// <summary>Removes the specified server control from the parent server control's <see cref="T:System.Web.UI.ControlCollection" /> object.</summary>
		/// <param name="value">The server control to be removed. </param>
		// Token: 0x06001D30 RID: 7472 RVA: 0x0005EE84 File Offset: 0x0005D084
		public virtual void Remove(Control value)
		{
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				this.RemoveAt(num);
			}
		}

		// Token: 0x0400193B RID: 6459
		private Control _owner;

		// Token: 0x0400193C RID: 6460
		private Control[] _controls;

		// Token: 0x0400193D RID: 6461
		private int _size;

		// Token: 0x0400193E RID: 6462
		private int _version;

		// Token: 0x0400193F RID: 6463
		private string _readOnlyErrorMsg;

		// Token: 0x04001940 RID: 6464
		private int _defaultCapacity = 5;

		// Token: 0x04001941 RID: 6465
		private int _growthFactor = 4;

		// Token: 0x02000962 RID: 2402
		private class ControlCollectionEnumerator : IEnumerator
		{
			// Token: 0x060069E0 RID: 27104 RVA: 0x00178591 File Offset: 0x00176791
			internal ControlCollectionEnumerator(ControlCollection list)
			{
				this.list = list;
				this.index = -1;
				this.version = list._version;
			}

			// Token: 0x060069E1 RID: 27105 RVA: 0x001785B4 File Offset: 0x001767B4
			public bool MoveNext()
			{
				if (this.index >= this.list.Count - 1)
				{
					this.index = this.list.Count;
					return false;
				}
				if (this.version != this.list._version)
				{
					throw new InvalidOperationException(SR.GetString("ListEnumVersionMismatch"));
				}
				this.index++;
				this.currentElement = this.list[this.index];
				return true;
			}

			// Token: 0x17001D2F RID: 7471
			// (get) Token: 0x060069E2 RID: 27106 RVA: 0x00178632 File Offset: 0x00176832
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17001D30 RID: 7472
			// (get) Token: 0x060069E3 RID: 27107 RVA: 0x0017863C File Offset: 0x0017683C
			public Control Current
			{
				get
				{
					if (this.index == -1)
					{
						throw new InvalidOperationException(SR.GetString("ListEnumCurrentOutOfRange"));
					}
					if (this.index >= this.list.Count)
					{
						throw new InvalidOperationException(SR.GetString("ListEnumCurrentOutOfRange"));
					}
					return this.currentElement;
				}
			}

			// Token: 0x060069E4 RID: 27108 RVA: 0x0017868B File Offset: 0x0017688B
			public void Reset()
			{
				if (this.version != this.list._version)
				{
					throw new InvalidOperationException(SR.GetString("ListEnumVersionMismatch"));
				}
				this.currentElement = null;
				this.index = -1;
			}

			// Token: 0x04003834 RID: 14388
			private ControlCollection list;

			// Token: 0x04003835 RID: 14389
			private int index;

			// Token: 0x04003836 RID: 14390
			private int version;

			// Token: 0x04003837 RID: 14391
			private Control currentElement;
		}
	}
}
