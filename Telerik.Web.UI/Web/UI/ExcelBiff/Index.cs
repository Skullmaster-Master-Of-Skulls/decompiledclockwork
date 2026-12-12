using System;
using System.Text;

namespace Telerik.Web.UI.ExcelBiff
{
	/// <summary>
	/// INDEX: Index Record (20Bh)
	/// Microsoft Excel writes an INDEX record immediately after the BOF record 
	/// for each worksheet substream in a BIFF file. For more information about 
	/// the INDEX record, see "Finding Cell Records in BIFF Files" on page 440.
	/// </summary>
	// Token: 0x02000AB1 RID: 2737
	internal sealed class Index : BaseBiffRecord, IRecord
	{
		// Token: 0x0600680C RID: 26636 RVA: 0x001855B8 File Offset: 0x001837B8
		public Index(uint firstRow, uint lastRow, uint[] dbCellOffsets)
			: base(523)
		{
			base.Length = 16;
			this.reserved1 = 0U;
			this.rwMic = firstRow;
			this.rwMac = lastRow;
			this.reserved2 = 0U;
			this.dbcellsOffsets = dbCellOffsets;
			if (this.dbcellsOffsets != null)
			{
				base.Length += (ushort)(4 * this.dbcellsOffsets.Length);
			}
		}

		// Token: 0x0600680D RID: 26637 RVA: 0x0018561C File Offset: 0x0018381C
		public byte[] GetData()
		{
			int num;
			byte[] data = base.GetData(out num);
			byte[] array = BitConverter.GetBytes(this.reserved1);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.rwMic);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.rwMac);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.reserved2);
			array.CopyTo(data, num);
			num += array.Length;
			if (this.dbcellsOffsets != null)
			{
				foreach (uint num2 in this.dbcellsOffsets)
				{
					array = BitConverter.GetBytes(num2);
					array.CopyTo(data, num);
					num += array.Length;
				}
			}
			return data;
		}

		// Token: 0x0600680E RID: 26638 RVA: 0x001856D8 File Offset: 0x001838D8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[INDEX]");
			stringBuilder.Append(base.ToString());
			stringBuilder.AppendFormat("reserved1={0};", this.reserved1);
			stringBuilder.AppendFormat("rwMic={0};", this.rwMic);
			stringBuilder.AppendFormat("rwMac={0};", this.rwMac);
			stringBuilder.AppendFormat("reserved2={0};", this.reserved2);
			stringBuilder.AppendFormat("dbcellsOffsets.Length={0};", this.dbcellsOffsets.Length);
			stringBuilder.Append("[/INDEX]");
			return stringBuilder.ToString();
		}

		// Token: 0x04001B1E RID: 6942
		private const ushort type = 523;

		// Token: 0x04001B1F RID: 6943
		internal const ushort FixedPartLength = 16;

		/// <summary>
		/// Reserved; must be 0 (zero)
		/// </summary>
		// Token: 0x04001B20 RID: 6944
		private uint reserved1;

		/// <summary>
		/// First row that exists on the sheet
		/// </summary>
		// Token: 0x04001B21 RID: 6945
		private uint rwMic;

		/// <summary>
		/// Last row that exists on the sheet, plus 1
		/// </summary>
		// Token: 0x04001B22 RID: 6946
		private uint rwMac;

		/// <summary>
		/// Reserved; must be 0 (zero)
		/// </summary>
		// Token: 0x04001B23 RID: 6947
		private uint reserved2;

		/// <summary>
		/// Array of file offsets to the DBCELL records for each block of ROW 
		/// records. A block contains ROW records for up to 32 rows. For more 
		/// information, see "Finding Cell Records in BIFF Files" on page 440.
		/// </summary>
		// Token: 0x04001B24 RID: 6948
		private uint[] dbcellsOffsets;
	}
}
