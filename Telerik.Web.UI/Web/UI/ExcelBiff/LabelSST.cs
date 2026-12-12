using System;

namespace Telerik.Web.UI.ExcelBiff
{
	/// <summary>
	/// LABELSST: Cell Value, String Constant/SST (FDh)
	/// A LABELSST record describes a cell that contains a string constant from the shared string table, which is new to BIFF8. The rw field contains the 0-based row number. The col field contains the 0-based column number. The string itself is contained in an SST (shared string table) record, and the isst field is a 0-based index into the shared string table.
	/// </summary>
	// Token: 0x02000AB7 RID: 2743
	internal sealed class LabelSST : BaseBiffRecord, IRecord
	{
		// Token: 0x0600681B RID: 26651 RVA: 0x00185A97 File Offset: 0x00183C97
		public LabelSST(ushort row, ushort column, ushort xFIndex, uint sSTIndex)
			: base(253)
		{
			base.Length = 10;
			this.rw = row;
			this.col = column;
			this.ixfe = xFIndex;
			this.isst = sSTIndex;
		}

		// Token: 0x0600681C RID: 26652 RVA: 0x00185ACC File Offset: 0x00183CCC
		public byte[] GetData()
		{
			int num;
			byte[] data = base.GetData(out num);
			byte[] array = BitConverter.GetBytes(this.rw);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.col);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.ixfe);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.isst);
			array.CopyTo(data, num);
			return data;
		}

		// Token: 0x04001B38 RID: 6968
		public const ushort Type = 253;

		// Token: 0x04001B39 RID: 6969
		private const ushort length = 10;

		/// <summary>
		/// Row
		/// </summary>
		// Token: 0x04001B3A RID: 6970
		private ushort rw;

		/// <summary>
		/// Column
		/// </summary>
		// Token: 0x04001B3B RID: 6971
		private ushort col;

		/// <summary>
		/// Index into the SST record
		/// </summary>
		// Token: 0x04001B3C RID: 6972
		private uint isst;

		/// <summary>
		/// Index to the XF record
		/// </summary>
		// Token: 0x04001B3D RID: 6973
		private ushort ixfe;
	}
}
