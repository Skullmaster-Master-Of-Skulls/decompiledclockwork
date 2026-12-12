using System;
using System.Collections;
using System.Design;
using System.Globalization;

namespace System.Web.UI.Design
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.Design.TemplateGroup" /> objects within a control designer. This class cannot be inherited.</summary>
	// Token: 0x02000072 RID: 114
	public sealed class TemplateGroupCollection : IList, ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.TemplateGroupCollection" /> class.</summary>
		// Token: 0x0600038F RID: 911 RVA: 0x0000362F File Offset: 0x0000182F
		public TemplateGroupCollection()
		{
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00011E20 File Offset: 0x00010020
		internal TemplateGroupCollection(TemplateGroup[] verbs)
		{
			for (int i = 0; i < verbs.Length; i++)
			{
				this.Add(verbs[i]);
			}
		}

		/// <summary>Gets the number of <see cref="T:System.Web.UI.Design.TemplateGroup" /> objects in the collection.</summary>
		/// <returns>The number of <see cref="T:System.Web.UI.Design.TemplateGroup" /> objects in the collection.</returns>
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00011E4B File Offset: 0x0001004B
		public int Count
		{
			get
			{
				return this.InternalList.Count;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00011E58 File Offset: 0x00010058
		private ArrayList InternalList
		{
			get
			{
				if (this._list == null)
				{
					this._list = new ArrayList();
				}
				return this._list;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Web.UI.Design.TemplateGroup" /> object at the specified index in the collection.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.UI.Design.TemplateGroup" /> to get or set in the collection.</param>
		/// <returns>The <see cref="T:System.Web.UI.Design.TemplateGroup" /> at <paramref name="index" /> in the collection.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="value" /> is less than zero.  
		/// -or-
		///  <paramref name="value" /> is greater than the <see cref="P:System.Web.UI.Design.TemplateGroupCollection.Count" /> property.</exception>
		// Token: 0x170000EA RID: 234
		public TemplateGroup this[int index]
		{
			get
			{
				return (TemplateGroup)this.InternalList[index];
			}
			set
			{
				this.InternalList[index] = value;
			}
		}

		/// <summary>Adds the specified <see cref="T:System.Web.UI.Design.TemplateGroup" /> object to the end of the collection.</summary>
		/// <param name="group">The <see cref="T:System.Web.UI.Design.TemplateGroup" /> to add to the collection.</param>
		/// <returns>The index at which the <see cref="T:System.Web.UI.Design.TemplateGroup" /> was added to the collection.</returns>
		// Token: 0x06000395 RID: 917 RVA: 0x00011E95 File Offset: 0x00010095
		public int Add(TemplateGroup group)
		{
			return this.InternalList.Add(group);
		}

		/// <summary>Adds the template groups in an existing <see cref="T:System.Web.UI.Design.TemplateGroupCollection" /> object to the current <see cref="T:System.Web.UI.Design.TemplateGroupCollection" /> object.</summary>
		/// <param name="groups">A <see cref="T:System.Web.UI.Design.TemplateGroupCollection" /> that contains the groups to add to the collection.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="groups" /> is <see langword="null" />.</exception>
		// Token: 0x06000396 RID: 918 RVA: 0x00011EA3 File Offset: 0x000100A3
		public void AddRange(TemplateGroupCollection groups)
		{
			this.InternalList.AddRange(groups);
		}

		/// <summary>Removes all groups from the collection.</summary>
		// Token: 0x06000397 RID: 919 RVA: 0x00011EB1 File Offset: 0x000100B1
		public void Clear()
		{
			this.InternalList.Clear();
		}

		/// <summary>Determines whether the specified group is contained within the collection.</summary>
		/// <param name="group">The <see cref="T:System.Web.UI.Design.TemplateGroup" /> to locate within the collection.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="group" /> is in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000398 RID: 920 RVA: 0x00011EBE File Offset: 0x000100BE
		public bool Contains(TemplateGroup group)
		{
			return this.InternalList.Contains(group);
		}

		/// <summary>Copies the groups in the collection to a compatible one-dimensional array, starting at the specified index of the target array.</summary>
		/// <param name="array">The <see cref="T:System.Array" /> that is the destination of the copied groups. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// <paramref name="index" /> is greater than or equal to the length of <paramref name="array" />.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Web.UI.Design.TemplateGroupCollection" /> is greater than the available space from <paramref name="index" /> to the end of <paramref name="array" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		// Token: 0x06000399 RID: 921 RVA: 0x00011ECC File Offset: 0x000100CC
		public void CopyTo(TemplateGroup[] array, int index)
		{
			this.InternalList.CopyTo(array, index);
		}

		/// <summary>Returns the index of the specified <see cref="T:System.Web.UI.Design.TemplateGroup" /> object within the collection.</summary>
		/// <param name="group">The <see cref="T:System.Web.UI.Design.TemplateGroup" /> to locate within the collection.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="group" /> within the collection; otherwise, -1, if <paramref name="group" /> is not in the collection.</returns>
		// Token: 0x0600039A RID: 922 RVA: 0x00011EDB File Offset: 0x000100DB
		public int IndexOf(TemplateGroup group)
		{
			return this.InternalList.IndexOf(group);
		}

		/// <summary>Inserts a <see cref="T:System.Web.UI.Design.TemplateGroup" /> object into the collection at the specified index.</summary>
		/// <param name="index">The zero-based index within the collection at which to insert <paramref name="group" />.</param>
		/// <param name="group">The <see cref="T:System.Web.UI.Design.TemplateGroup" /> to insert into the collection.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-
		///  <paramref name="index" /> is greater than the <see cref="P:System.Web.UI.Design.TemplateGroupCollection.Count" /> property.</exception>
		// Token: 0x0600039B RID: 923 RVA: 0x00011EE9 File Offset: 0x000100E9
		public void Insert(int index, TemplateGroup group)
		{
			this.InternalList.Insert(index, group);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.Design.TemplateGroup" /> object from the collection.</summary>
		/// <param name="group">The <see cref="T:System.Web.UI.Design.TemplateGroup" /> to remove from the collection.</param>
		// Token: 0x0600039C RID: 924 RVA: 0x00011EF8 File Offset: 0x000100F8
		public void Remove(TemplateGroup group)
		{
			this.InternalList.Remove(group);
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.Design.TemplateGroup" /> object at the specified index within the collection.</summary>
		/// <param name="index">The zero-based index within the collection of the <see cref="T:System.Web.UI.Design.TemplateGroup" /> to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-
		///  <paramref name="index" /> is greater than the <see cref="P:System.Web.UI.Design.TemplateGroupCollection.Count" /> property.</exception>
		// Token: 0x0600039D RID: 925 RVA: 0x00011F06 File Offset: 0x00010106
		public void RemoveAt(int index)
		{
			this.InternalList.RemoveAt(index);
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.ICollection.Count" />.</summary>
		/// <returns>The number of elements in the <see cref="T:System.Web.UI.Design.TemplateGroupCollection" />.</returns>
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00011F14 File Offset: 0x00010114
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.IsFixedSize" />.</summary>
		/// <returns>
		///   <see langword="false" />, if the <see cref="T:System.Web.UI.Design.TemplateGroupCollection" /> dynamically increases as new objects are added; otherwise, <see langword="true" />.</returns>
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00011F1C File Offset: 0x0001011C
		bool IList.IsFixedSize
		{
			get
			{
				return this.InternalList.IsFixedSize;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.IsReadOnly" />.</summary>
		/// <returns>
		///   <see langword="false" />, if the <see cref="T:System.Web.UI.Design.TemplateGroupCollection" /> can be added, modified, and removed; otherwise, <see langword="true" />.</returns>
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00011F29 File Offset: 0x00010129
		bool IList.IsReadOnly
		{
			get
			{
				return this.InternalList.IsReadOnly;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.ICollection.IsSynchronized" />.</summary>
		/// <returns>
		///   <see langword="false" />, if access to the <see cref="T:System.Web.UI.Design.TemplateGroupCollection" /> is not synchronized (thread safe); otherwise, <see langword="true" />.</returns>
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x00011F36 File Offset: 0x00010136
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.InternalList.IsSynchronized;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.ICollection.SyncRoot" />.</summary>
		/// <returns>An object to use to synchronize access to the <see cref="T:System.Web.UI.Design.TemplateGroupCollection" />.</returns>
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x00011F43 File Offset: 0x00010143
		object ICollection.SyncRoot
		{
			get
			{
				return this.InternalList.SyncRoot;
			}
		}

		/// <summary>For a description of this member, see the <see cref="T:System.Collections.IList" /> class.</summary>
		/// <param name="index">The zero-based index of the object to get in the collection.</param>
		/// <returns>The object at <paramref name="index" /> in the collection.</returns>
		// Token: 0x170000F0 RID: 240
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				if (!(value is TemplateGroup))
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[] { "TemplateGroup" }), "value");
				}
				this[index] = (TemplateGroup)value;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Add(System.Object)" />.</summary>
		/// <param name="o">The <see cref="T:System.Web.UI.Design.TemplateGroup" /> to add to the collection.</param>
		/// <returns>The index at which <paramref name="o" /> was added to the collection.</returns>
		// Token: 0x060003A5 RID: 933 RVA: 0x00011FAC File Offset: 0x000101AC
		int IList.Add(object o)
		{
			if (!(o is TemplateGroup))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[] { "TemplateGroup" }), "o");
			}
			return this.Add((TemplateGroup)o);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Clear" />.</summary>
		// Token: 0x060003A6 RID: 934 RVA: 0x00011FFA File Offset: 0x000101FA
		void IList.Clear()
		{
			this.Clear();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Contains(System.Object)" />.</summary>
		/// <param name="o">The <see cref="T:System.Web.UI.Design.TemplateGroup" /> to locate within the collection.</param>
		/// <returns>
		///   <see langword="true" />, if <paramref name="o" /> is in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060003A7 RID: 935 RVA: 0x00012004 File Offset: 0x00010204
		bool IList.Contains(object o)
		{
			if (!(o is TemplateGroup))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[] { "TemplateGroup" }), "o");
			}
			return this.Contains((TemplateGroup)o);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.ICollection.CopyTo(System.Array,System.Int32)" />.</summary>
		/// <param name="array">The <see cref="T:System.Array" /> that is the destination of the copied groups. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x060003A8 RID: 936 RVA: 0x00011ECC File Offset: 0x000100CC
		void ICollection.CopyTo(Array array, int index)
		{
			this.InternalList.CopyTo(array, index);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IEnumerable.GetEnumerator" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> to use to iterate through the collection.</returns>
		// Token: 0x060003A9 RID: 937 RVA: 0x00012052 File Offset: 0x00010252
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.InternalList.GetEnumerator();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.IndexOf(System.Object)" />.</summary>
		/// <param name="o">The <see cref="T:System.Web.UI.Design.TemplateGroup" /> to locate within the collection.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="o" /> within the collection; otherwise, -1, if <paramref name="o" /> is not in the collection.</returns>
		// Token: 0x060003AA RID: 938 RVA: 0x00012060 File Offset: 0x00010260
		int IList.IndexOf(object o)
		{
			if (!(o is TemplateGroup))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[] { "TemplateGroup" }), "o");
			}
			return this.IndexOf((TemplateGroup)o);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Insert(System.Int32,System.Object)" />.</summary>
		/// <param name="index">The zero-based index within the collection at which to insert <paramref name="o" />.</param>
		/// <param name="o">The object to insert into the collection.</param>
		// Token: 0x060003AB RID: 939 RVA: 0x000120B0 File Offset: 0x000102B0
		void IList.Insert(int index, object o)
		{
			if (!(o is TemplateGroup))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[] { "TemplateGroup" }), "o");
			}
			this.Insert(index, (TemplateGroup)o);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Remove(System.Object)" />.</summary>
		/// <param name="o">The object to remove from the collection.</param>
		// Token: 0x060003AC RID: 940 RVA: 0x00012100 File Offset: 0x00010300
		void IList.Remove(object o)
		{
			if (!(o is TemplateGroup))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[] { "TemplateGroup" }), "o");
			}
			this.Remove((TemplateGroup)o);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.RemoveAt(System.Int32)" />.</summary>
		/// <param name="index">The zero-based index within the collection of the object to remove.</param>
		// Token: 0x060003AD RID: 941 RVA: 0x0001214E File Offset: 0x0001034E
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x04000193 RID: 403
		private ArrayList _list;
	}
}
