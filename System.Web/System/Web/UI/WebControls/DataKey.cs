using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the primary key field or fields of a record in a data-bound control.</summary>
	// Token: 0x020003C8 RID: 968
	public class DataKey : IStateManager, IEquatable<DataKey>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataKey" /> class using the specified dictionary of key field values.</summary>
		/// <param name="keyTable">An <see cref="T:System.Collections.Specialized.IOrderedDictionary" />  that contains the key field values.</param>
		// Token: 0x06002E8F RID: 11919 RVA: 0x000985A9 File Offset: 0x000967A9
		public DataKey(IOrderedDictionary keyTable)
		{
			this._keyTable = keyTable;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataKey" /> class using the specified dictionary of key field values and array of field names.</summary>
		/// <param name="keyTable">The key field values.</param>
		/// <param name="keyNames">An array of strings that contain the names of the key fields.</param>
		// Token: 0x06002E90 RID: 11920 RVA: 0x000985B8 File Offset: 0x000967B8
		public DataKey(IOrderedDictionary keyTable, string[] keyNames)
			: this(keyTable)
		{
			this._keyNames = keyNames;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.DataKey" /> object is tracking its view-state changes.</summary>
		/// <returns>
		///     <see langword="true" /> to indicate that the <see cref="T:System.Web.UI.WebControls.DataKey" /> is tracking its view-state changes; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06002E91 RID: 11921 RVA: 0x000985C8 File Offset: 0x000967C8
		protected virtual bool IsTrackingViewState
		{
			get
			{
				return this._isTracking;
			}
		}

		/// <summary>Gets the value of the key field at the specified index from a <see cref="T:System.Web.UI.WebControls.DataKey" /> object.</summary>
		/// <param name="index">The zero-based index at which to retrieve the key field value.</param>
		/// <returns>The value of the key field at the specified index.</returns>
		// Token: 0x17000D4E RID: 3406
		public virtual object this[int index]
		{
			get
			{
				if (this._keyTable != null)
				{
					return this._keyTable[index];
				}
				return null;
			}
		}

		/// <summary>Gets the value of the key field with the specified field name from a <see cref="T:System.Web.UI.WebControls.DataKey" /> object.</summary>
		/// <param name="name">The name of the key field for which to retrieve the key field value.</param>
		/// <returns>The value of the key field with the specified field name.</returns>
		// Token: 0x17000D4F RID: 3407
		public virtual object this[string name]
		{
			get
			{
				if (this._keyTable != null)
				{
					return this._keyTable[name];
				}
				return null;
			}
		}

		/// <summary>Gets the value of the key field at index 0 in the <see cref="T:System.Web.UI.WebControls.DataKey" /> object.</summary>
		/// <returns>The value of the key field at index 0 in the <see cref="T:System.Web.UI.WebControls.DataKey" />.</returns>
		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06002E94 RID: 11924 RVA: 0x00098600 File Offset: 0x00096800
		public virtual object Value
		{
			get
			{
				if (this._keyTable != null && this._keyTable.Count > 0)
				{
					return this._keyTable[0];
				}
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> object that contains every key field in the <see cref="T:System.Web.UI.WebControls.DataKey" /> object.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains every key field in the <see cref="T:System.Web.UI.WebControls.DataKey" />.</returns>
		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x06002E95 RID: 11925 RVA: 0x00098628 File Offset: 0x00096828
		public virtual IOrderedDictionary Values
		{
			get
			{
				if (this._keyTable == null)
				{
					return null;
				}
				if (this._keyTable is OrderedDictionary)
				{
					return ((OrderedDictionary)this._keyTable).AsReadOnly();
				}
				if (this._keyTable is ICloneable)
				{
					return (IOrderedDictionary)((ICloneable)this._keyTable).Clone();
				}
				OrderedDictionary orderedDictionary = new OrderedDictionary();
				foreach (object obj in this._keyTable)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					orderedDictionary.Add(dictionaryEntry.Key, dictionaryEntry.Value);
				}
				return orderedDictionary.AsReadOnly();
			}
		}

		/// <summary>Loads the previously saved view state of the <see cref="T:System.Web.UI.WebControls.DataKey" /> object.</summary>
		/// <param name="state">An object that represents the state of the <see cref="T:System.Web.UI.WebControls.DataKey" />.</param>
		/// <exception cref="T:System.Web.HttpException">
		///         <paramref name="state" /> is not <see langword="null" /> and cannot be resolved to a valid <see cref="P:System.Web.UI.Control.ViewState" />.</exception>
		// Token: 0x06002E96 RID: 11926 RVA: 0x000986E8 File Offset: 0x000968E8
		protected virtual void LoadViewState(object state)
		{
			if (state != null)
			{
				if (this._keyNames != null)
				{
					object[] array = (object[])state;
					if (array[0] != null)
					{
						for (int i = 0; i < array.Length; i++)
						{
							if (i >= this._keyNames.Length)
							{
								return;
							}
							this._keyTable.Add(this._keyNames[i], array[i]);
						}
					}
				}
				else if (state != null)
				{
					ArrayList arrayList = state as ArrayList;
					if (arrayList == null)
					{
						throw new HttpException(SR.GetString("ViewState_InvalidViewState"));
					}
					OrderedDictionaryStateHelper.LoadViewState(this._keyTable, arrayList);
				}
			}
		}

		/// <summary>Saves the current view state of the <see cref="T:System.Web.UI.WebControls.DataKey" /> object.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the saved state of the <see cref="T:System.Web.UI.WebControls.DataKey" /> object.</returns>
		// Token: 0x06002E97 RID: 11927 RVA: 0x00098768 File Offset: 0x00096968
		protected virtual object SaveViewState()
		{
			int count = this._keyTable.Count;
			if (count > 0)
			{
				object obj;
				if (this._keyNames != null)
				{
					obj = new object[count];
					for (int i = 0; i < count; i++)
					{
						((object[])obj)[i] = this._keyTable[i];
					}
				}
				else
				{
					obj = OrderedDictionaryStateHelper.SaveViewState(this._keyTable);
				}
				return obj;
			}
			return null;
		}

		/// <summary>Marks the starting point at which to begin tracking and saving view-state changes to the <see cref="T:System.Web.UI.WebControls.DataKey" /> object.</summary>
		// Token: 0x06002E98 RID: 11928 RVA: 0x000987C5 File Offset: 0x000969C5
		protected virtual void TrackViewState()
		{
			this._isTracking = true;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.DataKey" /> object is tracking its view-state changes.</summary>
		/// <returns>
		///     <see langword="true" /> to indicate that the <see cref="T:System.Web.UI.WebControls.DataKey" /> is tracking its view-state changes; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x06002E99 RID: 11929 RVA: 0x000987CE File Offset: 0x000969CE
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		/// <summary>Loads the previously saved view state of the <see cref="T:System.Web.UI.WebControls.DataKey" /> object.</summary>
		/// <param name="state">An <see cref="T:System.Object" /> that represents the state of the <see cref="T:System.Web.UI.WebControls.DataKey" />.</param>
		// Token: 0x06002E9A RID: 11930 RVA: 0x000987D6 File Offset: 0x000969D6
		void IStateManager.LoadViewState(object state)
		{
			this.LoadViewState(state);
		}

		/// <summary>Saves the current view state of the <see cref="T:System.Web.UI.WebControls.DataKey" /> object.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the saved state of the <see cref="T:System.Web.UI.WebControls.DataKey" /> object.</returns>
		// Token: 0x06002E9B RID: 11931 RVA: 0x000987DF File Offset: 0x000969DF
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		/// <summary>Marks the starting point at which to begin tracking and saving view-state changes to the <see cref="T:System.Web.UI.WebControls.DataKey" /> object.</summary>
		// Token: 0x06002E9C RID: 11932 RVA: 0x000987E7 File Offset: 0x000969E7
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		/// <summary>Determines whether the specified <see cref="T:System.Web.UI.WebControls.DataKey" /> array is equal to the current data key.</summary>
		/// <param name="other">The <see cref="T:System.Web.UI.WebControls.DataKey" /> object to compare to the current <see cref="T:System.Web.UI.WebControls.DataKey" />. object.</param>
		// Token: 0x06002E9D RID: 11933 RVA: 0x000987F0 File Offset: 0x000969F0
		public bool Equals(DataKey other)
		{
			if (other == null)
			{
				return false;
			}
			string[] array = this._keyNames;
			string[] array2 = other._keyNames;
			if (array == null && this._keyTable != null)
			{
				array = new string[this._keyTable.Count];
				this._keyTable.Keys.CopyTo(array, 0);
			}
			if (array2 == null && this._keyTable != null)
			{
				array2 = new string[other._keyTable.Count];
				other._keyTable.Keys.CopyTo(array2, 0);
			}
			bool flag = DataBoundControlHelper.CompareStringArrays(array, array2);
			if (flag)
			{
				if (array != null && array2 != null)
				{
					foreach (string text in array)
					{
						if (!object.Equals(this[text], other[text]))
						{
							return false;
						}
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x04001FF9 RID: 8185
		private IOrderedDictionary _keyTable;

		// Token: 0x04001FFA RID: 8186
		private bool _isTracking;

		// Token: 0x04001FFB RID: 8187
		private string[] _keyNames;
	}
}
