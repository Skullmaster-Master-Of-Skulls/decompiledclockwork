using System;
using System.Collections;
using System.Security.Permissions;

namespace System.ServiceProcess
{
	/// <summary>Contains a strongly-typed collection of <see cref="T:System.ServiceProcess.ServiceControllerPermissionEntry" /> objects.</summary>
	// Token: 0x02000015 RID: 21
	[Serializable]
	public class ServiceControllerPermissionEntryCollection : CollectionBase
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x00004E58 File Offset: 0x00003058
		internal ServiceControllerPermissionEntryCollection(ServiceControllerPermission owner, ResourcePermissionBaseEntry[] entries)
		{
			this.owner = owner;
			for (int i = 0; i < entries.Length; i++)
			{
				base.InnerList.Add(new ServiceControllerPermissionEntry(entries[i]));
			}
		}

		/// <summary>Gets or sets the object at a specified index.</summary>
		/// <param name="index">The zero-based index into the collection.</param>
		/// <returns>The <see cref="T:System.ServiceProcess.ServiceControllerPermissionEntry" /> object that exists at the specified index.</returns>
		// Token: 0x17000022 RID: 34
		public ServiceControllerPermissionEntry this[int index]
		{
			get
			{
				return (ServiceControllerPermissionEntry)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds a specified <see cref="T:System.ServiceProcess.ServiceControllerPermissionEntry" /> to this collection.</summary>
		/// <param name="value">The <see cref="T:System.ServiceProcess.ServiceControllerPermissionEntry" /> object to add.</param>
		/// <returns>The zero-based index of the added <see cref="T:System.ServiceProcess.ServiceControllerPermissionEntry" /> object.</returns>
		// Token: 0x060000A4 RID: 164 RVA: 0x00004EB6 File Offset: 0x000030B6
		public int Add(ServiceControllerPermissionEntry value)
		{
			return base.List.Add(value);
		}

		/// <summary>Appends a set of specified permission entries to this collection.</summary>
		/// <param name="value">An array of type <see cref="T:System.ServiceProcess.ServiceControllerPermissionEntry" /> objects that contains the permission entries to add.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x060000A5 RID: 165 RVA: 0x00004EC4 File Offset: 0x000030C4
		public void AddRange(ServiceControllerPermissionEntry[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		/// <summary>Appends a set of specified permission entries to this collection.</summary>
		/// <param name="value">A <see cref="T:System.ServiceProcess.ServiceControllerPermissionEntryCollection" /> that contains the permission entries to add.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x060000A6 RID: 166 RVA: 0x00004EF8 File Offset: 0x000030F8
		public void AddRange(ServiceControllerPermissionEntryCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				this.Add(value[i]);
			}
		}

		/// <summary>Determines whether this collection contains a specified <see cref="T:System.ServiceProcess.ServiceControllerPermissionEntry" /> object.</summary>
		/// <param name="value">The <see cref="T:System.ServiceProcess.ServiceControllerPermissionEntry" /> object to find.</param>
		/// <returns>
		///   <see langword="true" /> if the specified <see cref="T:System.ServiceProcess.ServiceControllerPermissionEntry" /> object belongs to this collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000A7 RID: 167 RVA: 0x00004F34 File Offset: 0x00003134
		public bool Contains(ServiceControllerPermissionEntry value)
		{
			return base.List.Contains(value);
		}

		/// <summary>Copies the permission entries from this collection to an array, starting at a particular index of the array.</summary>
		/// <param name="array">An array of type <see cref="T:System.ServiceProcess.ServiceControllerPermissionEntry" /> that receives the copied permission entries.</param>
		/// <param name="index">The zero-based index at which to begin copying the permission entries.</param>
		// Token: 0x060000A8 RID: 168 RVA: 0x00004F42 File Offset: 0x00003142
		public void CopyTo(ServiceControllerPermissionEntry[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Determines the index of a specified permission entry in this collection.</summary>
		/// <param name="value">The permission entry to search for.</param>
		/// <returns>The zero-based index of the specified permission entry, or -1 if the permission entry was not found in the collection.</returns>
		// Token: 0x060000A9 RID: 169 RVA: 0x00004F51 File Offset: 0x00003151
		public int IndexOf(ServiceControllerPermissionEntry value)
		{
			return base.List.IndexOf(value);
		}

		/// <summary>Inserts a permission entry into this collection at a specified index.</summary>
		/// <param name="index">The zero-based index of the collection at which to insert the permission entry.</param>
		/// <param name="value">The permission entry to insert into this collection.</param>
		// Token: 0x060000AA RID: 170 RVA: 0x00004F5F File Offset: 0x0000315F
		public void Insert(int index, ServiceControllerPermissionEntry value)
		{
			base.List.Insert(index, value);
		}

		/// <summary>Removes a specified permission entry from this collection.</summary>
		/// <param name="value">The permission entry to remove.</param>
		// Token: 0x060000AB RID: 171 RVA: 0x00004F6E File Offset: 0x0000316E
		public void Remove(ServiceControllerPermissionEntry value)
		{
			base.List.Remove(value);
		}

		/// <summary>Performs additional custom processes after clearing the contents of the collection.</summary>
		// Token: 0x060000AC RID: 172 RVA: 0x00004F7C File Offset: 0x0000317C
		protected override void OnClear()
		{
			this.owner.Clear();
		}

		/// <summary>Performs additional custom processes before a new permission entry is inserted into the collection.</summary>
		/// <param name="index">The zero-based index at which to insert <paramref name="value" />.</param>
		/// <param name="value">The new value of the permission entry at <paramref name="index" />.</param>
		// Token: 0x060000AD RID: 173 RVA: 0x00004F89 File Offset: 0x00003189
		protected override void OnInsert(int index, object value)
		{
			this.owner.AddPermissionAccess((ServiceControllerPermissionEntry)value);
		}

		/// <summary>Performs additional custom processes when removing a new permission entry from the collection.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> can be found.</param>
		/// <param name="value">The permission entry to remove from <paramref name="index" />.</param>
		// Token: 0x060000AE RID: 174 RVA: 0x00004F9C File Offset: 0x0000319C
		protected override void OnRemove(int index, object value)
		{
			this.owner.RemovePermissionAccess((ServiceControllerPermissionEntry)value);
		}

		/// <summary>Performs additional custom processes before setting a value in the collection.</summary>
		/// <param name="index">The zero-based index at which <paramref name="oldValue" /> can be found.</param>
		/// <param name="oldValue">The value to replace with <paramref name="newValue" />.</param>
		/// <param name="newValue">The new value of the permission entry at <paramref name="index" />.</param>
		// Token: 0x060000AF RID: 175 RVA: 0x00004FAF File Offset: 0x000031AF
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.owner.RemovePermissionAccess((ServiceControllerPermissionEntry)oldValue);
			this.owner.AddPermissionAccess((ServiceControllerPermissionEntry)newValue);
		}

		// Token: 0x0400018C RID: 396
		private ServiceControllerPermission owner;
	}
}
