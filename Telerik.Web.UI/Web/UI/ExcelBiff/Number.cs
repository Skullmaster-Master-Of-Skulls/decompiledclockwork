using System;

namespace Telerik.Web.UI.ExcelBiff
{
	/// <summary>
	/// NUMBER: Cell Value, Floating-Point Number (203h)
	/// A NUMBER record describes a cell containing a constant floating-point 
	/// number. The rw field contains the 0-based row number. The col field 
	/// contains the 0-based column number. The number is contained in the num 
	/// field in 8-byte IEEE floating-point format.
	/// </summary>
	// Token: 0x02000AC2 RID: 2754
	internal sealed class Number : BaseBiffRecord, IRecord
	{
		// Token: 0x06006842 RID: 26690 RVA: 0x0018698D File Offset: 0x00184B8D
		public Number(ushort row, ushort column, ushort xFIndex, double dValue)
			: base(515)
		{
			base.Length = 14;
			this.rw = row;
			this.col = column;
			this.ixfe = xFIndex;
			this.num = dValue;
		}

		// Token: 0x06006843 RID: 26691 RVA: 0x001869C0 File Offset: 0x00184BC0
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
			array = BitConverter.GetBytes(this.num);
			array.CopyTo(data, num);
			return data;
		}

		// Token: 0x04001B76 RID: 7030
		public const ushort Type = 515;

		// Token: 0x04001B77 RID: 7031
		private const ushort length = 14;

		/// <summary>
		/// Row
		/// </summary>
		// Token: 0x04001B78 RID: 7032
		private ushort rw;

		/// <summary>
		/// Column
		/// </summary>
		// Token: 0x04001B79 RID: 7033
		private ushort col;

		/// <summary>
		/// Index to the XF record
		/// </summary>
		// Token: 0x04001B7A RID: 7034
		private ushort ixfe;

		/// <summary>
		/// Floating-point number value
		/// </summary>
		// Token: 0x04001B7B RID: 7035
		private double num;
	}
}
