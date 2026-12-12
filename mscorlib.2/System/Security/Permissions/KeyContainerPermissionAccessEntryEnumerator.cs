using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	/// <summary>Represents the enumerator for <see cref="T:System.Security.Permissions.KeyContainerPermissionAccessEntry" /> objects in a <see cref="T:System.Security.Permissions.KeyContainerPermissionAccessEntryCollection" />.</summary>
	// Token: 0x020002EA RID: 746
	[ComVisible(true)]
	[Serializable]
	public sealed class KeyContainerPermissionAccessEntryEnumerator : IEnumerator
	{
		// Token: 0x060026B2 RID: 9906 RVA: 0x0008C37E File Offset: 0x0008A57E
		private KeyContainerPermissionAccessEntryEnumerator()
		{
		}

		// Token: 0x060026B3 RID: 9907 RVA: 0x0008C386 File Offset: 0x0008A586
		internal KeyContainerPermissionAccessEntryEnumerator(KeyContainerPermissionAccessEntryCollection entries)
		{
			this.m_entries = entries;
			this.m_current = -1;
		}

		/// <summary>Gets the current entry in the collection.</summary>
		/// <returns>The current <see cref="T:System.Security.Permissions.KeyContainerPermissionAccessEntry" /> object in the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Security.Permissions.KeyContainerPermissionAccessEntryEnumerator.Current" /> property is accessed before first calling the <see cref="M:System.Security.Permissions.KeyContainerPermissionAccessEntryEnumerator.MoveNext" /> method. The cursor is located before the first object in the collection.  
		///  -or-  
		///  The <see cref="P:System.Security.Permissions.KeyContainerPermissionAccessEntryEnumerator.Current" /> property is accessed after a call to the <see cref="M:System.Security.Permissions.KeyContainerPermissionAccessEntryEnumerator.MoveNext" /> method returns <see langword="false" />, which indicates that the cursor is located after the last object in the collection.</exception>
		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x060026B4 RID: 9908 RVA: 0x0008C39C File Offset: 0x0008A59C
		public KeyContainerPermissionAccessEntry Current
		{
			get
			{
				return this.m_entries[this.m_current];
			}
		}

		/// <summary>Gets the current object in the collection.</summary>
		/// <returns>The current object in the collection.</returns>
		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x060026B5 RID: 9909 RVA: 0x0008C3AF File Offset: 0x0008A5AF
		object IEnumerator.Current
		{
			get
			{
				return this.m_entries[this.m_current];
			}
		}

		/// <summary>Moves to the next element in the collection.</summary>
		/// <returns>
		///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
		// Token: 0x060026B6 RID: 9910 RVA: 0x0008C3C2 File Offset: 0x0008A5C2
		public bool MoveNext()
		{
			if (this.m_current == this.m_entries.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		/// <summary>Resets the enumerator to the beginning of the collection.</summary>
		// Token: 0x060026B7 RID: 9911 RVA: 0x0008C3EA File Offset: 0x0008A5EA
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x04000EB6 RID: 3766
		private KeyContainerPermissionAccessEntryCollection m_entries;

		// Token: 0x04000EB7 RID: 3767
		private int m_current;
	}
}
