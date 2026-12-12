using System;

namespace Telerik.Web.UI.ExcelBiff
{
	/// <summary>
	/// DIMENSIONS: Cell Table Size (200h)
	/// The DIMENSIONS record contains the minimum and maximum bounds of the 
	/// sheet. It provides a concise indication of the sheet size.
	/// Note that both the rwMac and colMac fields are greater by 1 than the 
	/// actual last row and column. For example, a worksheet that exists 
	/// between cells B3 and D6 would have the following dimensions in the 
	/// dimensions record (note rows and columns are 0-based in BIFF files in 
	/// which row 1 and column A are both coded as 0):
	/// </summary>
	// Token: 0x02000A82 RID: 2690
	internal sealed class Dimensions : BaseBiffRecord, IRecord
	{
		// Token: 0x0600676F RID: 26479 RVA: 0x00182B1C File Offset: 0x00180D1C
		public Dimensions(uint firstRow, uint lastRow, ushort firstColumn, ushort lastColumn)
			: base(512)
		{
			base.Length = 14;
			this.rwMic = firstRow;
			this.rwMac = lastRow;
			this.colMic = firstColumn;
			this.colMac = lastColumn;
			this.reserved = 0;
		}

		// Token: 0x06006770 RID: 26480 RVA: 0x00182B58 File Offset: 0x00180D58
		public byte[] GetData()
		{
			int num = 0;
			byte[] data = base.GetData(out num);
			byte[] array = BitConverter.GetBytes(this.rwMic);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.rwMac);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.colMic);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.colMac);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.reserved);
			array.CopyTo(data, num);
			return data;
		}

		// Token: 0x04001A28 RID: 6696
		private const ushort type = 512;

		// Token: 0x04001A29 RID: 6697
		private const ushort length = 14;

		/// <summary>
		/// First defined row on the sheet
		/// </summary>
		// Token: 0x04001A2A RID: 6698
		private uint rwMic;

		/// <summary>
		/// Last defined row on the sheet, plus 1
		/// </summary>
		// Token: 0x04001A2B RID: 6699
		private uint rwMac;

		/// <summary>
		/// Last defined column on the sheet, plus 1
		/// </summary>
		// Token: 0x04001A2C RID: 6700
		private ushort colMac;

		/// <summary>
		/// First defined column on the sheet
		/// </summary>
		// Token: 0x04001A2D RID: 6701
		private ushort colMic;

		/// <summary>
		/// Reserved; must be 0 (zero)
		/// </summary>
		// Token: 0x04001A2E RID: 6702
		private ushort reserved;
	}
}
