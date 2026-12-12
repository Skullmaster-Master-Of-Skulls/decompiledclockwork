using System;
using System.Collections;

namespace System.Web.Profile
{
	/// <summary>A collection of <see cref="T:System.Web.Profile.ProfileInfo" /> objects.</summary>
	// Token: 0x02000162 RID: 354
	[Serializable]
	public sealed class ProfileInfoCollection : IEnumerable, ICollection
	{
		/// <summary>Creates a new, empty <see cref="T:System.Web.Profile.ProfileInfoCollection" />.</summary>
		// Token: 0x060013F4 RID: 5108 RVA: 0x0003A673 File Offset: 0x00038873
		public ProfileInfoCollection()
		{
			this._Hashtable = new Hashtable(10, StringComparer.CurrentCultureIgnoreCase);
			this._ArrayList = new ArrayList();
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Profile.ProfileInfo" /> object to the collection.</summary>
		/// <param name="profileInfo">A <see cref="T:System.Web.Profile.ProfileInfo" /> object to add to the collection.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		/// <exception cref="T:System.ArgumentException">A <see cref="T:System.Web.Profile.ProfileInfo" /> object with the same <see cref="P:System.Web.Profile.ProfileInfo.UserName" /> value as <paramref name="profileInfo" /> already exists in the collection.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="profileInfo" /> is <see langword="null" />.-or-The <see cref="P:System.Web.Profile.ProfileInfo.UserName" /> property of <paramref name="profileInfo" /> is <see langword="null" />.</exception>
		// Token: 0x060013F5 RID: 5109 RVA: 0x0003A698 File Offset: 0x00038898
		public void Add(ProfileInfo profileInfo)
		{
			if (this._ReadOnly)
			{
				throw new NotSupportedException();
			}
			if (profileInfo == null || profileInfo.UserName == null)
			{
				throw new ArgumentNullException("profileInfo");
			}
			this._Hashtable.Add(profileInfo.UserName, this._CurPos);
			this._ArrayList.Add(profileInfo);
			this._CurPos++;
		}

		/// <summary>Removes the <see cref="T:System.Web.Profile.ProfileInfo" /> object with the specified user name from the collection.</summary>
		/// <param name="name">The <see cref="P:System.Web.Profile.ProfileInfo.UserName" /> of the <see cref="T:System.Web.Profile.ProfileInfo" /> object to remove from the collection.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x060013F6 RID: 5110 RVA: 0x0003A700 File Offset: 0x00038900
		public void Remove(string name)
		{
			if (this._ReadOnly)
			{
				throw new NotSupportedException();
			}
			object obj = this._Hashtable[name];
			if (obj == null)
			{
				return;
			}
			this._Hashtable.Remove(name);
			this._ArrayList[(int)obj] = null;
			this._NumBlanks++;
		}

		/// <summary>Gets the <see cref="T:System.Web.Profile.ProfileInfo" /> object in the collection, referenced by the specified <see cref="P:System.Web.Profile.ProfileInfo.UserName" />.</summary>
		/// <param name="name">The <see cref="P:System.Web.Profile.ProfileInfo.UserName" /> of the <see cref="T:System.Web.Profile.ProfileInfo" /> object to retrieve from the collection.</param>
		/// <returns>A <see cref="T:System.Web.Profile.ProfileInfo" /> object for the specified user name. If name is not found in the collection, <see langword="null" /> is returned.</returns>
		// Token: 0x17000609 RID: 1545
		public ProfileInfo this[string name]
		{
			get
			{
				object obj = this._Hashtable[name];
				if (obj == null)
				{
					return null;
				}
				return this._ArrayList[(int)obj] as ProfileInfo;
			}
		}

		/// <summary>Gets an enumerator that can iterate through the <see cref="T:System.Web.Profile.ProfileInfoCollection" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the entire <see cref="T:System.Web.Profile.ProfileInfoCollection" />.</returns>
		// Token: 0x060013F8 RID: 5112 RVA: 0x0003A78D File Offset: 0x0003898D
		public IEnumerator GetEnumerator()
		{
			this.DoCompact();
			return this._ArrayList.GetEnumerator();
		}

		/// <summary>Makes the contents of the <see cref="T:System.Web.Profile.ProfileInfoCollection" /> read-only.</summary>
		// Token: 0x060013F9 RID: 5113 RVA: 0x0003A7A0 File Offset: 0x000389A0
		public void SetReadOnly()
		{
			if (this._ReadOnly)
			{
				return;
			}
			this._ReadOnly = true;
		}

		/// <summary>Removes all <see cref="T:System.Web.Profile.ProfileInfo" /> objects from the collection.</summary>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x060013FA RID: 5114 RVA: 0x0003A7B2 File Offset: 0x000389B2
		public void Clear()
		{
			if (this._ReadOnly)
			{
				throw new NotSupportedException();
			}
			this._Hashtable.Clear();
			this._ArrayList.Clear();
			this._CurPos = 0;
			this._NumBlanks = 0;
		}

		/// <summary>Gets the number of <see cref="T:System.Web.Profile.ProfileInfo" /> objects in the collection.</summary>
		/// <returns>The number of <see cref="T:System.Web.Profile.ProfileInfo" /> objects in the collection.</returns>
		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x060013FB RID: 5115 RVA: 0x0003A7E6 File Offset: 0x000389E6
		public int Count
		{
			get
			{
				return this._Hashtable.Count;
			}
		}

		/// <summary>Gets a value indicating whether the profile info collection is thread safe.</summary>
		/// <returns>Always <see langword="false" />, because thread-safe profile info collections are not supported.</returns>
		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x060013FC RID: 5116 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the synchronization root.</summary>
		/// <returns>Always <see langword="this" /> (<see langword="Me" /> in Visual Basic), because synchronization of <see cref="T:System.Web.Profile.ProfileInfoCollection" /> objects is not supported.</returns>
		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x060013FD RID: 5117 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Copies the <see cref="T:System.Web.Profile.ProfileInfoCollection" /> to a one-dimensional array.</summary>
		/// <param name="array">A one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from the <see cref="T:System.Web.Profile.ProfileInfoCollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in array at which copying begins.</param>
		// Token: 0x060013FE RID: 5118 RVA: 0x0003A7F3 File Offset: 0x000389F3
		public void CopyTo(Array array, int index)
		{
			this.DoCompact();
			this._ArrayList.CopyTo(array, index);
		}

		/// <summary>Copies the <see cref="T:System.Web.Profile.ProfileInfoCollection" /> to a one-dimensional array of type <see cref="T:System.Web.Profile.ProfileInfo" />.</summary>
		/// <param name="array">A one-dimensional array of type <see cref="T:System.Web.Profile.ProfileInfo" /> that is the destination of the elements copied from the <see cref="T:System.Web.Profile.ProfileInfoCollection" />. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in the <paramref name="array" /> at which copying begins.</param>
		// Token: 0x060013FF RID: 5119 RVA: 0x0003A7F3 File Offset: 0x000389F3
		public void CopyTo(ProfileInfo[] array, int index)
		{
			this.DoCompact();
			this._ArrayList.CopyTo(array, index);
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x0003A808 File Offset: 0x00038A08
		private void DoCompact()
		{
			if (this._NumBlanks < 1)
			{
				return;
			}
			ArrayList arrayList = new ArrayList(this._CurPos - this._NumBlanks);
			int num = -1;
			for (int i = 0; i < this._CurPos; i++)
			{
				if (this._ArrayList[i] != null)
				{
					arrayList.Add(this._ArrayList[i]);
				}
				else if (num == -1)
				{
					num = i;
				}
			}
			this._NumBlanks = 0;
			this._ArrayList = arrayList;
			this._CurPos = this._ArrayList.Count;
			for (int j = num; j < this._CurPos; j++)
			{
				ProfileInfo profileInfo = this._ArrayList[j] as ProfileInfo;
				this._Hashtable[profileInfo.UserName] = j;
			}
		}

		// Token: 0x0400150E RID: 5390
		private Hashtable _Hashtable;

		// Token: 0x0400150F RID: 5391
		private ArrayList _ArrayList;

		// Token: 0x04001510 RID: 5392
		private bool _ReadOnly;

		// Token: 0x04001511 RID: 5393
		private int _CurPos;

		// Token: 0x04001512 RID: 5394
		private int _NumBlanks;
	}
}
