using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.WebControls.DataKey" /> objects. This class cannot be inherited.</summary>
	// Token: 0x020003C9 RID: 969
	public sealed class DataKeyArray : ICollection, IEnumerable, IStateManager
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataKeyArray" /> class.</summary>
		/// <param name="keys">An <see cref="T:System.Collections.ArrayList" /> of <see cref="T:System.Web.UI.WebControls.DataKey" /> objects with which to populate the collection.</param>
		// Token: 0x06002E9E RID: 11934 RVA: 0x000988B3 File Offset: 0x00096AB3
		public DataKeyArray(ArrayList keys)
		{
			this._keys = keys;
		}

		/// <summary>Gets the number of items in the collection.</summary>
		/// <returns>The number of items in the collection.</returns>
		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06002E9F RID: 11935 RVA: 0x000988C2 File Offset: 0x00096AC2
		public int Count
		{
			get
			{
				return this._keys.Count;
			}
		}

		/// <summary>Gets a value indicating whether the items in the collection can be modified.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06002EA0 RID: 11936 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.DataKeyArray" /> collection is synchronized (thread safe).</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06002EA1 RID: 11937 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the object used to synchronize access to the collection.</summary>
		/// <returns>An <see cref="T:System.Object" /> that can be used to synchronize access to the collection.</returns>
		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06002EA2 RID: 11938 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.DataKey" /> object from the collection at the specified index.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.UI.WebControls.DataKey" /> to retrieve from the collection.</param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.DataKey" /> at the specified index in the collection.</returns>
		// Token: 0x17000D57 RID: 3415
		public DataKey this[int index]
		{
			get
			{
				return this._keys[index] as DataKey;
			}
		}

		/// <summary>Copies all the items from this collection to the specified array of <see cref="T:System.Web.UI.WebControls.DataKey" /> objects, starting at the specified index in the array.</summary>
		/// <param name="array">A zero-based array of <see cref="T:System.Web.UI.WebControls.DataKey" /> objects that receives the copied items from the collection.</param>
		/// <param name="index">The first index in the specified array to receive the copied contents.</param>
		// Token: 0x06002EA4 RID: 11940 RVA: 0x00095A9D File Offset: 0x00093C9D
		public void CopyTo(DataKey[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		/// <summary>Copies all the items from this collection to the specified <see cref="T:System.Array" />, starting at the specified index in the <see cref="T:System.Array" />.</summary>
		/// <param name="array">A zero-based <see cref="T:System.Array" /> that receives the copied items from the collection.</param>
		/// <param name="index">The first index in the specified <see cref="T:System.Array" /> to receive the copied contents.</param>
		// Token: 0x06002EA5 RID: 11941 RVA: 0x000988E4 File Offset: 0x00096AE4
		void ICollection.CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>Returns an enumerator that contains all <see cref="T:System.Web.UI.WebControls.DataKey" /> objects in the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" />-implemented object that contains all <see cref="T:System.Web.UI.WebControls.DataKey" /> objects in the collection.</returns>
		// Token: 0x06002EA6 RID: 11942 RVA: 0x00098914 File Offset: 0x00096B14
		public IEnumerator GetEnumerator()
		{
			return this._keys.GetEnumerator();
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.DataKeyArray" /> object is tracking its view-state changes.</summary>
		/// <returns>
		///     <see langword="true" /> to indicate that the <see cref="T:System.Web.UI.WebControls.DataKeyArray" /> is tracking its view-state changes; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06002EA7 RID: 11943 RVA: 0x00098921 File Offset: 0x00096B21
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._isTracking;
			}
		}

		/// <summary>Loads the previously saved view state of the <see cref="T:System.Web.UI.WebControls.DataKeyArray" /> object.</summary>
		/// <param name="state">An <see cref="T:System.Object" /> that represents the state of the <see cref="T:System.Web.UI.WebControls.DataKeyArray" />.</param>
		// Token: 0x06002EA8 RID: 11944 RVA: 0x0009892C File Offset: 0x00096B2C
		void IStateManager.LoadViewState(object state)
		{
			if (state != null)
			{
				object[] array = (object[])state;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] != null)
					{
						((IStateManager)this._keys[i]).LoadViewState(array[i]);
					}
				}
			}
		}

		/// <summary>Saves the current view state of the <see cref="T:System.Web.UI.WebControls.DataKeyArray" /> object.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the saved state of the <see cref="T:System.Web.UI.WebControls.DataKeyArray" />.</returns>
		// Token: 0x06002EA9 RID: 11945 RVA: 0x00098970 File Offset: 0x00096B70
		object IStateManager.SaveViewState()
		{
			int count = this._keys.Count;
			object[] array = new object[count];
			bool flag = false;
			for (int i = 0; i < count; i++)
			{
				array[i] = ((IStateManager)this._keys[i]).SaveViewState();
				if (array[i] != null)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return null;
			}
			return array;
		}

		/// <summary>Marks the starting point at which to begin tracking and saving view-state changes to the <see cref="T:System.Web.UI.WebControls.DataKeyArray" /> object.</summary>
		// Token: 0x06002EAA RID: 11946 RVA: 0x000989C4 File Offset: 0x00096BC4
		void IStateManager.TrackViewState()
		{
			this._isTracking = true;
			int count = this._keys.Count;
			for (int i = 0; i < count; i++)
			{
				((IStateManager)this._keys[i]).TrackViewState();
			}
		}

		// Token: 0x04001FFC RID: 8188
		private ArrayList _keys;

		// Token: 0x04001FFD RID: 8189
		private bool _isTracking;
	}
}
