using System;

namespace Telerik.Pdf.Gdi.Font
{
	/// <summary>
	///     Class derived by all TrueType table classes.
	/// </summary>
	// Token: 0x02001617 RID: 5655
	internal abstract class FontTable
	{
		/// <summary>
		///     Class constructor
		/// </summary>
		/// <param name="tableName">The table name.</param>
		/// <param name="entry">Table directory entry.</param>
		// Token: 0x0600DC2E RID: 56366 RVA: 0x003020AF File Offset: 0x003002AF
		public FontTable(string tableName, DirectoryEntry entry)
		{
			this.directoryEntry = entry;
		}

		/// <summary>
		///     Gets or sets a directory entry for this table.
		/// </summary>
		// Token: 0x17004360 RID: 17248
		// (get) Token: 0x0600DC2F RID: 56367 RVA: 0x003020BE File Offset: 0x003002BE
		// (set) Token: 0x0600DC30 RID: 56368 RVA: 0x003020C6 File Offset: 0x003002C6
		public DirectoryEntry Entry
		{
			get
			{
				return this.directoryEntry;
			}
			set
			{
				this.directoryEntry = value;
			}
		}

		/// <summary>
		///     Reads the contents of a table from the current position in 
		///     the supplied stream.
		/// </summary>
		/// <param name="reader"></param>
		/// <exception cref="T:System.ArgumentException">
		///     If the supplied stream does not contain enough data.
		/// </exception>
		// Token: 0x0600DC31 RID: 56369
		protected internal abstract void Read(FontFileReader reader);

		/// <summary>
		///     Writes the contents of a table to the supplied writer.
		/// </summary>
		/// <remarks>
		///     This method should not be concerned with aligning the 
		///     table output on the 4-byte boundary.
		/// </remarks>
		/// <param name="writer"></param>
		// Token: 0x0600DC32 RID: 56370
		protected internal abstract void Write(FontFileWriter writer);

		/// <summary>
		///     Gets the unique name of this table as a 4-character string.
		/// </summary>
		/// <remarks>
		///     Note that some TrueType tables are only 3 characters long 
		///     (e.g. 'cvt').  In this case the returned string will be padded 
		///     with a extra space at the end of the string.
		/// </remarks>
		// Token: 0x17004361 RID: 17249
		// (get) Token: 0x0600DC33 RID: 56371 RVA: 0x003020CF File Offset: 0x003002CF
		public string Name
		{
			get
			{
				return this.directoryEntry.TableName;
			}
		}

		/// <summary>
		///     Gets the table name encoded as a 32-bit unsigned integer.
		/// </summary>
		// Token: 0x17004362 RID: 17250
		// (get) Token: 0x0600DC34 RID: 56372 RVA: 0x003020DC File Offset: 0x003002DC
		public int Tag
		{
			get
			{
				return this.directoryEntry.Tag;
			}
		}

		/// <summary>
		///     The dictionary entry for this table.
		/// </summary>
		// Token: 0x04003DB5 RID: 15797
		private DirectoryEntry directoryEntry;
	}
}
