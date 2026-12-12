using System;
using System.Collections;

namespace System.Diagnostics
{
	/// <summary>Defines size and enumerators for a collection of <see cref="T:System.Diagnostics.EventLogEntry" /> instances.</summary>
	// Token: 0x020004CC RID: 1228
	public class EventLogEntryCollection : ICollection, IEnumerable
	{
		// Token: 0x06002E51 RID: 11857 RVA: 0x000D148B File Offset: 0x000CF68B
		internal EventLogEntryCollection(EventLogInternal log)
		{
			this.log = log;
		}

		/// <summary>Gets the number of entries in the event log (that is, the number of elements in the <see cref="T:System.Diagnostics.EventLogEntry" /> collection).</summary>
		/// <returns>The number of entries currently in the event log.</returns>
		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06002E52 RID: 11858 RVA: 0x000D149A File Offset: 0x000CF69A
		public int Count
		{
			get
			{
				return this.log.EntryCount;
			}
		}

		/// <summary>Gets an entry in the event log, based on an index that starts at 0 (zero).</summary>
		/// <param name="index">The zero-based index that is associated with the event log entry.</param>
		/// <returns>The event log entry at the location that is specified by the <paramref name="index" /> parameter.</returns>
		// Token: 0x17000B32 RID: 2866
		public virtual EventLogEntry this[int index]
		{
			get
			{
				return this.log.GetEntryAt(index);
			}
		}

		/// <summary>Copies the elements of the <see cref="T:System.Diagnostics.EventLogEntryCollection" /> to an array of <see cref="T:System.Diagnostics.EventLogEntry" /> instances, starting at a particular array index.</summary>
		/// <param name="entries">The one-dimensional array of <see cref="T:System.Diagnostics.EventLogEntry" /> instances that is the destination of the elements copied from the collection. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in the array at which copying begins.</param>
		// Token: 0x06002E54 RID: 11860 RVA: 0x000D14B5 File Offset: 0x000CF6B5
		public void CopyTo(EventLogEntry[] entries, int index)
		{
			((ICollection)this).CopyTo(entries, index);
		}

		/// <summary>Supports a simple iteration over the <see cref="T:System.Diagnostics.EventLogEntryCollection" /> object.</summary>
		/// <returns>An object that can be used to iterate over the collection.</returns>
		// Token: 0x06002E55 RID: 11861 RVA: 0x000D14BF File Offset: 0x000CF6BF
		public IEnumerator GetEnumerator()
		{
			return new EventLogEntryCollection.EntriesEnumerator(this);
		}

		// Token: 0x06002E56 RID: 11862 RVA: 0x000D14C7 File Offset: 0x000CF6C7
		internal EventLogEntry GetEntryAtNoThrow(int index)
		{
			return this.log.GetEntryAtNoThrow(index);
		}

		/// <summary>Gets a value that indicates whether access to the <see cref="T:System.Diagnostics.EventLogEntryCollection" /> is synchronized (thread-safe).</summary>
		/// <returns>
		///   <see langword="false" /> if access to the collection is not synchronized (thread-safe).</returns>
		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06002E57 RID: 11863 RVA: 0x000D14D5 File Offset: 0x000CF6D5
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Diagnostics.EventLogEntryCollection" /> object.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06002E58 RID: 11864 RVA: 0x000D14D8 File Offset: 0x000CF6D8
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Copies the elements of the collection to an <see cref="T:System.Array" />, starting at a particular <see cref="T:System.Array" /> index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements that are copied from the collection. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x06002E59 RID: 11865 RVA: 0x000D14DC File Offset: 0x000CF6DC
		void ICollection.CopyTo(Array array, int index)
		{
			EventLogEntry[] allEntries = this.log.GetAllEntries();
			Array.Copy(allEntries, 0, array, index, allEntries.Length);
		}

		// Token: 0x04002750 RID: 10064
		private EventLogInternal log;

		// Token: 0x0200087A RID: 2170
		private class EntriesEnumerator : IEnumerator
		{
			// Token: 0x06004545 RID: 17733 RVA: 0x00120BFF File Offset: 0x0011EDFF
			internal EntriesEnumerator(EventLogEntryCollection entries)
			{
				this.entries = entries;
			}

			// Token: 0x17000FAE RID: 4014
			// (get) Token: 0x06004546 RID: 17734 RVA: 0x00120C15 File Offset: 0x0011EE15
			public object Current
			{
				get
				{
					if (this.cachedEntry == null)
					{
						throw new InvalidOperationException(SR.GetString("NoCurrentEntry"));
					}
					return this.cachedEntry;
				}
			}

			// Token: 0x06004547 RID: 17735 RVA: 0x00120C35 File Offset: 0x0011EE35
			public bool MoveNext()
			{
				this.num++;
				this.cachedEntry = this.entries.GetEntryAtNoThrow(this.num);
				return this.cachedEntry != null;
			}

			// Token: 0x06004548 RID: 17736 RVA: 0x00120C65 File Offset: 0x0011EE65
			public void Reset()
			{
				this.num = -1;
			}

			// Token: 0x0400371C RID: 14108
			private EventLogEntryCollection entries;

			// Token: 0x0400371D RID: 14109
			private int num = -1;

			// Token: 0x0400371E RID: 14110
			private EventLogEntry cachedEntry;
		}
	}
}
