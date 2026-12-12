using System;
using System.Collections.Generic;
using System.IO;

namespace Telerik.Web.UI.ExcelBiff
{
	/// <summary>
	/// DBCELL: Stream Offsets (D7h)
	/// The DBCELL record stores stream offsets for the BIFF file. There is one 
	/// DBCELL record for each block of ROW records and associated cell records.
	/// Each block can contain data for up to 32 rows. For more information 
	/// about the DBCELL record, see "Finding Cell Records in BIFF Files" on 
	/// page 440.
	/// </summary>
	// Token: 0x02000A7E RID: 2686
	internal sealed class DBCell : BaseBiffRecord, IRecord
	{
		// Token: 0x06006762 RID: 26466 RVA: 0x00182714 File Offset: 0x00180914
		public DBCell(uint dbRtrw, List<ushort> preallocatedEmptyOffset)
			: base(215)
		{
			base.Length = 4;
			this.dbRtrw = dbRtrw;
			this.rgdb = preallocatedEmptyOffset;
			if (this.rgdb != null)
			{
				int num = this.rgdb.Count;
				if (num > 4110)
				{
					num = 4110;
				}
				base.Length = (ushort)((int)base.Length + 2 * num);
			}
		}

		// Token: 0x06006763 RID: 26467 RVA: 0x00182774 File Offset: 0x00180974
		public byte[] GetData()
		{
			int num;
			byte[] data = base.GetData(out num);
			byte[] array = BitConverter.GetBytes(this.dbRtrw);
			array.CopyTo(data, num);
			num += array.Length;
			if (this.rgdb != null)
			{
				int num2 = 4110;
				foreach (ushort num3 in this.rgdb)
				{
					if (num2 == 0)
					{
						break;
					}
					array = BitConverter.GetBytes(num3);
					array.CopyTo(data, num);
					num += array.Length;
					num2--;
				}
				if (this.rgdb.Count > 4110)
				{
					this.rgdb.RemoveRange(0, 4110);
					return data;
				}
				this.rgdb = null;
			}
			return data;
		}

		// Token: 0x06006764 RID: 26468 RVA: 0x00182840 File Offset: 0x00180A40
		private void WriteContinueRecord(Stream stream, int rgdbItems)
		{
			stream.Write(new Continue
			{
				Length = (ushort)(2 * rgdbItems)
			}.GetBaseData(), 0, 4);
			for (int i = 0; i < rgdbItems; i++)
			{
				byte[] bytes = BitConverter.GetBytes(this.rgdb[i]);
				stream.Write(bytes, 0, bytes.Length);
			}
			this.rgdb.RemoveRange(0, rgdbItems);
		}

		// Token: 0x06006765 RID: 26469 RVA: 0x001828A4 File Offset: 0x00180AA4
		public void WriteToStream(Stream stream)
		{
			byte[] data = this.GetData();
			stream.Write(data, 0, data.Length);
			if (this.rgdb != null)
			{
				int num = this.rgdb.Count / 4110;
				for (int i = 0; i < num; i++)
				{
					this.WriteContinueRecord(stream, 4110);
				}
				if (this.rgdb.Count > 0)
				{
					this.WriteContinueRecord(stream, this.rgdb.Count);
				}
			}
		}

		// Token: 0x04001A19 RID: 6681
		private const ushort type = 215;

		// Token: 0x04001A1A RID: 6682
		private const ushort length = 4;

		// Token: 0x04001A1B RID: 6683
		private const ushort maxRgdbItems = 4110;

		/// <summary>
		/// Offset from the start of the DBCELL record to the start of the 
		/// first ROW record in the block; this is an offset to an earlier 
		/// position in the stream.
		/// </summary>
		// Token: 0x04001A1C RID: 6684
		private uint dbRtrw;

		/// <summary>
		/// Array of stream offsets (2 bytes each). For more information, see 
		/// "Finding Cell Records in BIFF Files" on page 440.
		/// </summary>
		// Token: 0x04001A1D RID: 6685
		private List<ushort> rgdb;
	}
}
