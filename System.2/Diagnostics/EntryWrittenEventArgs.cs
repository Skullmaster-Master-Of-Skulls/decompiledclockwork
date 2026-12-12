using System;

namespace System.Diagnostics
{
	/// <summary>Provides data for the <see cref="E:System.Diagnostics.EventLog.EntryWritten" /> event.</summary>
	// Token: 0x020004C6 RID: 1222
	public class EntryWrittenEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.EntryWrittenEventArgs" /> class.</summary>
		// Token: 0x06002D90 RID: 11664 RVA: 0x000CD27E File Offset: 0x000CB47E
		public EntryWrittenEventArgs()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.EntryWrittenEventArgs" /> class with the specified event log entry.</summary>
		/// <param name="entry">An <see cref="T:System.Diagnostics.EventLogEntry" /> that represents the entry that was written.</param>
		// Token: 0x06002D91 RID: 11665 RVA: 0x000CD286 File Offset: 0x000CB486
		public EntryWrittenEventArgs(EventLogEntry entry)
		{
			this.entry = entry;
		}

		/// <summary>Gets the event log entry that was written to the log.</summary>
		/// <returns>An <see cref="T:System.Diagnostics.EventLogEntry" /> that represents the entry that was written to the event log.</returns>
		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06002D92 RID: 11666 RVA: 0x000CD295 File Offset: 0x000CB495
		public EventLogEntry Entry
		{
			get
			{
				return this.entry;
			}
		}

		// Token: 0x04002717 RID: 10007
		private EventLogEntry entry;
	}
}
