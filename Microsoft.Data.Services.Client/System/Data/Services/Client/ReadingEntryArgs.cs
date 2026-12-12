using System;
using Microsoft.Data.OData;

namespace System.Data.Services.Client
{
	/// <summary>
	/// The reading entry args
	/// </summary>
	// Token: 0x02000055 RID: 85
	public sealed class ReadingEntryArgs
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.ReadingEntryArgs" /> class.
		/// </summary>
		/// <param name="entry">The entry.</param>
		// Token: 0x060002BC RID: 700 RVA: 0x0000CF96 File Offset: 0x0000B196
		public ReadingEntryArgs(ODataEntry entry)
		{
			this.Entry = entry;
		}

		/// <summary>
		/// Gets the entry.
		/// </summary>
		/// <value>
		/// The entry.
		/// </value>
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000CFA5 File Offset: 0x0000B1A5
		// (set) Token: 0x060002BE RID: 702 RVA: 0x0000CFAD File Offset: 0x0000B1AD
		public ODataEntry Entry { get; private set; }
	}
}
