using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides a collection of <see cref="T:System.Web.UI.WebControls.WebParts.SharedPersonalizationStateInfo" /> and <see cref="T:System.Web.UI.WebControls.WebParts.UserPersonalizationStateInfo" /> objects.</summary>
	// Token: 0x0200055F RID: 1375
	[Serializable]
	public sealed class PersonalizationStateInfoCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" /> class. </summary>
		// Token: 0x060045D2 RID: 17874 RVA: 0x000E605B File Offset: 0x000E425B
		public PersonalizationStateInfoCollection()
		{
			this._indices = new Dictionary<PersonalizationStateInfoCollection.Key, int>(PersonalizationStateInfoCollection.KeyComparer.Default);
			this._values = new ArrayList();
		}

		/// <summary>Gets the number of items in a collection.</summary>
		/// <returns>The number of items in a collection.</returns>
		// Token: 0x17001491 RID: 5265
		// (get) Token: 0x060045D3 RID: 17875 RVA: 0x000E607E File Offset: 0x000E427E
		public int Count
		{
			get
			{
				return this._values.Count;
			}
		}

		/// <summary>Gets an element from the collection based on the specified parameters. </summary>
		/// <param name="path">The relative application path of the personalization state object to be retrieved.</param>
		/// <param name="username">The user name of the <see cref="T:System.Web.UI.WebControls.WebParts.UserPersonalizationStateInfo" /> object to be retrieved.</param>
		/// <returns>An element from the collection based on the specified parameters.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />.</exception>
		// Token: 0x17001492 RID: 5266
		public PersonalizationStateInfo this[string path, string username]
		{
			get
			{
				if (path == null)
				{
					throw new ArgumentNullException("path");
				}
				PersonalizationStateInfoCollection.Key key = new PersonalizationStateInfoCollection.Key(path, username);
				int num;
				if (!this._indices.TryGetValue(key, out num))
				{
					return null;
				}
				return (PersonalizationStateInfo)this._values[num];
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfo" /> instance located at the specified ordinal index in the collection. </summary>
		/// <param name="index">The ordinal index of the object to be retrieved.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfo" /> instance located at the specified ordinal index in the collection.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.- or - 
		///         <paramref name="index" /> is greater than <see cref="P:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection.Count" />.</exception>
		// Token: 0x17001493 RID: 5267
		public PersonalizationStateInfo this[int index]
		{
			get
			{
				return (PersonalizationStateInfo)this._values[index];
			}
		}

		/// <summary>Adds a <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfo" />-derived instance to the end of the collection.</summary>
		/// <param name="data">The <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfo" />-derived instance to be added.</param>
		/// <exception cref="T:System.NotSupportedException">The collection was marked as read-only.</exception>
		/// <exception cref="T:System.ArgumentException">An attempt was made to add an object to the collection when an instance of the same shared or per-user state already exists in the collection.</exception>
		/// <exception cref="T:System.ArgumentNullException">The data parameter is null.</exception>
		// Token: 0x060045D6 RID: 17878 RVA: 0x000E60E8 File Offset: 0x000E42E8
		public void Add(PersonalizationStateInfo data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			UserPersonalizationStateInfo userPersonalizationStateInfo = data as UserPersonalizationStateInfo;
			PersonalizationStateInfoCollection.Key key;
			if (userPersonalizationStateInfo != null)
			{
				key = new PersonalizationStateInfoCollection.Key(userPersonalizationStateInfo.Path, userPersonalizationStateInfo.Username);
			}
			else
			{
				key = new PersonalizationStateInfoCollection.Key(data.Path, null);
			}
			if (!this._indices.ContainsKey(key))
			{
				int num = this._values.Add(data);
				try
				{
					this._indices.Add(key, num);
				}
				catch
				{
					this._values.RemoveAt(num);
					throw;
				}
				return;
			}
			if (userPersonalizationStateInfo != null)
			{
				throw new ArgumentException(SR.GetString("PersonalizationStateInfoCollection_CouldNotAddUserStateInfo", new object[] { key.Path, key.Username }));
			}
			throw new ArgumentException(SR.GetString("PersonalizationStateInfoCollection_CouldNotAddSharedStateInfo", new object[] { key.Path }));
		}

		/// <summary>Clears the collection of all items. </summary>
		/// <exception cref="T:System.NotSupportedException">The collection was marked as read-only.</exception>
		// Token: 0x060045D7 RID: 17879 RVA: 0x000E61C4 File Offset: 0x000E43C4
		public void Clear()
		{
			this._values.Clear();
			this._indices.Clear();
		}

		/// <summary>Copies the elements of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" /> collection into a <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfo" /> array, starting at the specified position.</summary>
		/// <param name="array">The array the elements in the collection are copied into.</param>
		/// <param name="index">The location at which to start the copy operation.</param>
		// Token: 0x060045D8 RID: 17880 RVA: 0x000E61DC File Offset: 0x000E43DC
		public void CopyTo(PersonalizationStateInfo[] array, int index)
		{
			this._values.CopyTo(array, index);
		}

		/// <summary>Returns a standard enumerator capable of iterating over the collection. This method cannot be inherited.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x060045D9 RID: 17881 RVA: 0x000E61EB File Offset: 0x000E43EB
		public IEnumerator GetEnumerator()
		{
			return this._values.GetEnumerator();
		}

		/// <summary>Gets a value indicating whether access to the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" /> collection is synchronized (thread safe).</summary>
		/// <returns>
		///     <see langword="true" /> if access to the collection is synchronized; otherwise, <see langword="false" />. The value is always <see langword="false" /> for <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" /> objects created by the Web Parts control set.</returns>
		// Token: 0x17001494 RID: 5268
		// (get) Token: 0x060045DA RID: 17882 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Removes a <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfo" />-derived object from the collection.</summary>
		/// <param name="path">The relative application path of the personalization state object to be removed.</param>
		/// <param name="username">The user name of the <see cref="T:System.Web.UI.WebControls.WebParts.UserPersonalizationStateInfo" />-derived object to be removed.</param>
		/// <exception cref="T:System.NotSupportedException">The collection was marked as read-only.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is null.- or -both parameters are null.</exception>
		// Token: 0x060045DB RID: 17883 RVA: 0x000E61F8 File Offset: 0x000E43F8
		public void Remove(string path, string username)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			PersonalizationStateInfoCollection.Key key = new PersonalizationStateInfoCollection.Key(path, username);
			int num;
			if (!this._indices.TryGetValue(key, out num))
			{
				return;
			}
			this._indices.Remove(key);
			try
			{
				this._values.RemoveAt(num);
			}
			catch
			{
				this._indices.Add(key, num);
				throw;
			}
			ArrayList arrayList = new ArrayList();
			foreach (KeyValuePair<PersonalizationStateInfoCollection.Key, int> keyValuePair in this._indices)
			{
				if (keyValuePair.Value > num)
				{
					arrayList.Add(keyValuePair.Key);
				}
			}
			foreach (object obj in arrayList)
			{
				PersonalizationStateInfoCollection.Key key2 = (PersonalizationStateInfoCollection.Key)obj;
				this._indices[key2] = this._indices[key2] - 1;
			}
		}

		/// <summary>Marks the collection as read-only.</summary>
		// Token: 0x060045DC RID: 17884 RVA: 0x000E6324 File Offset: 0x000E4524
		public void SetReadOnly()
		{
			if (this._readOnly)
			{
				return;
			}
			this._readOnly = true;
			this._values = ArrayList.ReadOnly(this._values);
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" /> instance.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" />. The Web Parts control set returns a reference to the current collection object.</returns>
		// Token: 0x17001495 RID: 5269
		// (get) Token: 0x060045DD RID: 17885 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Implements the base <see cref="M:System.Collections.ICollection.CopyTo(System.Array,System.Int32)" /> method. </summary>
		/// <param name="array">The array into which a collection of <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfo" />  objects will be copied.</param>
		/// <param name="index">The point in <paramref name="array" /> at which to start copying the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfo" />  objects. </param>
		// Token: 0x060045DE RID: 17886 RVA: 0x000E61DC File Offset: 0x000E43DC
		void ICollection.CopyTo(Array array, int index)
		{
			this._values.CopyTo(array, index);
		}

		// Token: 0x0400267E RID: 9854
		private Dictionary<PersonalizationStateInfoCollection.Key, int> _indices;

		// Token: 0x0400267F RID: 9855
		private bool _readOnly;

		// Token: 0x04002680 RID: 9856
		private ArrayList _values;

		// Token: 0x020009EC RID: 2540
		[Serializable]
		private sealed class Key
		{
			// Token: 0x06006D0C RID: 27916 RVA: 0x00186344 File Offset: 0x00184544
			internal Key(string path, string username)
			{
				this.Path = path;
				this.Username = username;
			}

			// Token: 0x04003A18 RID: 14872
			public string Path;

			// Token: 0x04003A19 RID: 14873
			public string Username;
		}

		// Token: 0x020009ED RID: 2541
		[Serializable]
		private sealed class KeyComparer : IEqualityComparer<PersonalizationStateInfoCollection.Key>
		{
			// Token: 0x06006D0D RID: 27917 RVA: 0x0018635A File Offset: 0x0018455A
			bool IEqualityComparer<PersonalizationStateInfoCollection.Key>.Equals(PersonalizationStateInfoCollection.Key x, PersonalizationStateInfoCollection.Key y)
			{
				return this.Compare(x, y) == 0;
			}

			// Token: 0x06006D0E RID: 27918 RVA: 0x00186368 File Offset: 0x00184568
			int IEqualityComparer<PersonalizationStateInfoCollection.Key>.GetHashCode(PersonalizationStateInfoCollection.Key key)
			{
				if (key == null)
				{
					return 0;
				}
				int hashCode = key.Path.ToLowerInvariant().GetHashCode();
				int num = 0;
				if (key.Username != null)
				{
					num = key.Username.ToLowerInvariant().GetHashCode();
				}
				return HashCodeCombiner.CombineHashCodes(hashCode, num);
			}

			// Token: 0x06006D0F RID: 27919 RVA: 0x001863B0 File Offset: 0x001845B0
			private int Compare(PersonalizationStateInfoCollection.Key x, PersonalizationStateInfoCollection.Key y)
			{
				if (x == null && y == null)
				{
					return 0;
				}
				if (x == null)
				{
					return -1;
				}
				if (y == null)
				{
					return 1;
				}
				int num = string.Compare(x.Path, y.Path, StringComparison.OrdinalIgnoreCase);
				if (num != 0)
				{
					return num;
				}
				return string.Compare(x.Username, y.Username, StringComparison.OrdinalIgnoreCase);
			}

			// Token: 0x04003A1A RID: 14874
			internal static readonly IEqualityComparer<PersonalizationStateInfoCollection.Key> Default = new PersonalizationStateInfoCollection.KeyComparer();
		}
	}
}
