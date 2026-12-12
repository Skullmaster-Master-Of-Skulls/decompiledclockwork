using System;
using System.Collections.Generic;

namespace Telerik.Web.UI.ExcelBiff
{
	/// <summary>
	/// MULBLANK: Multiple Blank Cells (BEh)
	/// The MULBLANK record stores up to the equivalent of 256 BLANK records; 
	/// the MULBLANK record is a file size optimization. The number of ixfe 
	/// fields can be determined from the ColLast field and is equal to 
	/// (colLast - colFirst + 1). The maximum length of the MULBLANK record is 
	/// (256 x 2 + 10) = 522 bytes, because Microsoft Excel has at most 256 
	/// columns. Note that storing 256 blank cells in the MULBLANK record takes 
	/// 522 bytes as compared with 2560 bytes for 256 BLANK records.
	/// </summary>
	// Token: 0x02000ABE RID: 2750
	internal sealed class MulBlank : BaseBiffRecord, IRecord
	{
		// Token: 0x06006836 RID: 26678 RVA: 0x00186340 File Offset: 0x00184540
		public MulBlank(ushort row, ushort colFirst, ushort colLast, List<BlankCell> blankCells)
			: base(190)
		{
			this.row = row;
			this.colFirst = colFirst;
			this.colLast = colLast;
			this.blankCells = blankCells;
			base.Length = (ushort)(6 + blankCells.Count * 2);
		}

		// Token: 0x06006837 RID: 26679 RVA: 0x0018637C File Offset: 0x0018457C
		public byte[] GetData()
		{
			int num;
			byte[] data = base.GetData(out num);
			byte[] array = BitConverter.GetBytes(this.row);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.colFirst);
			array.CopyTo(data, num);
			num += array.Length;
			for (int i = 0; i < this.blankCells.Count; i++)
			{
				array = BitConverter.GetBytes((ushort)this.blankCells[i].XFIndex);
				array.CopyTo(data, num);
				num += array.Length;
			}
			array = BitConverter.GetBytes(this.colLast);
			array.CopyTo(data, num);
			return data;
		}

		// Token: 0x04001B57 RID: 6999
		private const ushort type = 190;

		// Token: 0x04001B58 RID: 7000
		private const ushort fixedPartLength = 6;

		// Token: 0x04001B59 RID: 7001
		private List<BlankCell> blankCells;

		/// <summary>
		/// Column number (0-based) of the first column of the multiple RK 
		/// record
		/// </summary>
		// Token: 0x04001B5A RID: 7002
		private ushort colFirst;

		/// <summary>
		/// Last column containing the BLANKREC structure
		/// </summary>
		// Token: 0x04001B5B RID: 7003
		private ushort colLast;

		/// <summary>
		/// Row number (0-based)
		/// </summary>
		// Token: 0x04001B5C RID: 7004
		private ushort row;
	}
}
