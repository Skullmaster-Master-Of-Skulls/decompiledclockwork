using System;
using System.Collections;
using System.IO;

namespace Telerik.Pdf.Gdi.Font
{
	/// <summary>
	///     A specialised stream writer for creating OpenType fonts.
	/// </summary>
	// Token: 0x0200160F RID: 5647
	internal class FontFileWriter : IDisposable
	{
		/// <summary>
		///     Creates a new instance of the <see cref="T:Telerik.Pdf.Gdi.Font.FontFileWriter" /> class
		///     using <i>stream</i> as the underlying stream object.
		/// </summary>
		/// <param name="stream"></param>
		/// <exception cref="T:System.ArgumentException">
		///     If <i>stream</i> is not writable.
		/// </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///     If <i>streamm</i> is a null reference.
		/// </exception>
		// Token: 0x0600DC04 RID: 56324 RVA: 0x003015D4 File Offset: 0x002FF7D4
		public FontFileWriter(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream", "Supplied stream cannot be a null reference");
			}
			if (!stream.CanWrite)
			{
				throw new ArgumentException("The supplied stream is not writable", "stream");
			}
			this.stream = new FontFileStream(stream);
			this.tables = new Hashtable();
		}

		/// <summary>
		///     Gets the underlying <see cref="T:Telerik.Pdf.Gdi.Font.FontFileStream" />.
		/// </summary>
		// Token: 0x1700435A RID: 17242
		// (get) Token: 0x0600DC05 RID: 56325 RVA: 0x00301629 File Offset: 0x002FF829
		public FontFileStream Stream
		{
			get
			{
				return this.stream;
			}
		}

		/// <summary>
		///     Queues the supplied <see cref="T:Telerik.Pdf.Gdi.Font.FontTable" /> for writing 
		///     to the underlying stream.
		/// </summary>
		/// <remarks>
		///     The method will not immediately write the supplied font 
		///     table to the underlying stream.  Instead it queues the 
		///     font table since the offset table must be written out 
		///     before any tables.
		/// </remarks>
		/// <param name="table"></param>
		// Token: 0x0600DC06 RID: 56326 RVA: 0x00301634 File Offset: 0x002FF834
		public void Write(FontTable table)
		{
			if (this.tables.Contains(table.Name))
			{
				throw new ArgumentException("Already written table '" + table.Name + "'");
			}
			this.tables.Add(table.Name, table);
		}

		/// <summary>
		///     Writes the header and font tables to the underlying stream.
		/// </summary>
		// Token: 0x0600DC07 RID: 56327 RVA: 0x00301681 File Offset: 0x002FF881
		public void Close()
		{
			this.WriteOffsetTable();
			this.SkipTableDirectory();
			this.WriteTables();
			this.WriteTableDirectory();
			this.WriteChecksumAdjustment();
		}

		/// <summary>
		///     Updates the checkSumAdjustment field in the head table.
		/// </summary>
		// Token: 0x0600DC08 RID: 56328 RVA: 0x003016A4 File Offset: 0x002FF8A4
		private void WriteChecksumAdjustment()
		{
			HeaderTable headerTable = (HeaderTable)this.tables["head"];
			this.stream.Position = (long)(headerTable.Entry.Offset + 8);
			this.stream.WriteULong((long)this.CalculateCheckSumAdjustment());
		}

		/// <summary>
		///     Writes out each table to the font stream.
		/// </summary>
		// Token: 0x0600DC09 RID: 56329 RVA: 0x003016F4 File Offset: 0x002FF8F4
		private void WriteTables()
		{
			foreach (object obj in this.tables.Values)
			{
				FontTable fontTable = (FontTable)obj;
				this.WriteFontTable(fontTable);
			}
		}

		// Token: 0x0600DC0A RID: 56330 RVA: 0x00301754 File Offset: 0x002FF954
		private void WriteFontTable(FontTable table)
		{
			long num = this.stream.SetRestorePoint();
			table.Write(this);
			int num2 = this.stream.Pad();
			long num3 = this.stream.Restore();
			table.Entry.Length = (int)(num3 - num - (long)num2);
			table.Entry.Offset = (int)num;
			table.Entry.CheckSum = this.CalculateCheckSum((long)table.Entry.Length);
		}

		/// <summary>
		///     Writes the offset table that appears at the beginning of 
		///     every TrueType/OpenType font.
		/// </summary>
		// Token: 0x0600DC0B RID: 56331 RVA: 0x003017C8 File Offset: 0x002FF9C8
		private void WriteOffsetTable()
		{
			this.stream.WriteFixed(65536);
			int count = this.tables.Count;
			this.stream.WriteUShort(count);
			int num = this.MaxPow2(count);
			int num2 = num * 16;
			this.stream.WriteUShort(num2);
			int num3 = (int)Math.Log((double)num, 2.0);
			this.stream.WriteUShort(num3);
			int num4 = count * 16 - num2;
			this.stream.WriteUShort(num4);
		}

		// Token: 0x0600DC0C RID: 56332 RVA: 0x0030184C File Offset: 0x002FFA4C
		private void WriteTableDirectory()
		{
			this.stream.SetRestorePoint();
			this.stream.Position = 0L;
			this.stream.Skip(12L);
			foreach (object obj in this.tables.Values)
			{
				FontTable fontTable = (FontTable)obj;
				this.stream.WriteULong((long)fontTable.Tag);
				this.stream.WriteULong(fontTable.Entry.CheckSum);
				this.stream.WriteULong((long)fontTable.Entry.Offset);
				this.stream.WriteULong((long)fontTable.Entry.Length);
			}
			this.stream.Restore();
		}

		/// <summary>
		///     Does not actually write the table directory - simply "allocates"
		///     space for it in the stream.
		/// </summary>
		// Token: 0x0600DC0D RID: 56333 RVA: 0x0030192C File Offset: 0x002FFB2C
		private void SkipTableDirectory()
		{
			this.stream.Skip((long)(this.tables.Count * 16));
		}

		/// <summary>
		///     Returns the maximum power of 2 &lt;= max
		/// </summary>
		/// <param name="max"></param>
		/// <returns></returns>
		// Token: 0x0600DC0E RID: 56334 RVA: 0x00301948 File Offset: 0x002FFB48
		private int MaxPow2(int max)
		{
			int num = 0;
			while (Math.Pow(2.0, (double)num) < (double)max)
			{
				num++;
			}
			if (num != 0)
			{
				return num - 1;
			}
			return 0;
		}

		/// <summary>
		///     Calculates the checksum of the entire font.
		/// </summary>
		/// <remarks>
		///     The underlying <see cref="T:Telerik.Pdf.Gdi.Font.FontFileStream" /> must be aligned on
		///     a 4-byte boundary.
		/// </remarks>
		/// <returns></returns>
		// Token: 0x0600DC0F RID: 56335 RVA: 0x0030197C File Offset: 0x002FFB7C
		private int CalculateCheckSumAdjustment()
		{
			long num = this.stream.SetRestorePoint();
			this.stream.Position = 0L;
			int num2 = (int)((ulong)(-1313820742) - (ulong)this.CalculateCheckSum(num));
			this.stream.Restore();
			return num2;
		}

		/// <summary>
		///     Calculates the checksum of a <see cref="T:Telerik.Pdf.Gdi.Font.FontTable" />.
		/// </summary>
		/// <remarks>
		///     The supplied <i>stream</i> must be positioned at the beginning of 
		///     the table.
		/// </remarks>
		/// <param name="length"></param>
		/// <returns></returns>
		// Token: 0x0600DC10 RID: 56336 RVA: 0x003019C0 File Offset: 0x002FFBC0
		private long CalculateCheckSum(long length)
		{
			long num = length + length % 4L;
			long num2 = 0L;
			for (long num3 = 0L; num3 < num; num3 += 4L)
			{
				num2 += (long)this.stream.ReadULong();
				if (num2 > (long)((ulong)(-1)))
				{
					num2 -= (long)((ulong)(-1));
				}
			}
			return num2;
		}

		// Token: 0x0600DC11 RID: 56337 RVA: 0x003019FF File Offset: 0x002FFBFF
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600DC12 RID: 56338 RVA: 0x00301A0E File Offset: 0x002FFC0E
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.stream != null)
			{
				this.stream.Dispose();
			}
		}

		/// <summary>
		///     Size of the offset table in bytes.
		/// </summary>
		// Token: 0x04003D73 RID: 15731
		private const int OffsetTableSize = 12;

		/// <summary>
		///     The underlying stream.
		/// </summary>
		// Token: 0x04003D74 RID: 15732
		private FontFileStream stream;

		/// <summary>
		///     List of font tables to write.
		/// </summary>
		// Token: 0x04003D75 RID: 15733
		private IDictionary tables;
	}
}
