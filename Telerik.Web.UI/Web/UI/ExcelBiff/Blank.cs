using System;

namespace Telerik.Web.UI.ExcelBiff
{
	/// <summary>
	/// BLANK: Cell Value, Blank Cell (201h)
	/// A BLANK record describes an empty cell. The rw field contains the 
	/// 0-based row number. The col field contains the 0-based column number.
	/// </summary>
	// Token: 0x02000A69 RID: 2665
	internal sealed class Blank : BaseBiffRecord, IRecord
	{
		// Token: 0x060066ED RID: 26349 RVA: 0x00181600 File Offset: 0x0017F800
		public Blank(ushort row, ushort column, ushort xFIndex)
			: base(513)
		{
			base.Length = 6;
			this.rw = row;
			this.col = column;
			this.ixfe = xFIndex;
		}

		// Token: 0x060066EE RID: 26350 RVA: 0x0018162C File Offset: 0x0017F82C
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
			return data;
		}

		// Token: 0x0400199F RID: 6559
		private const ushort type = 513;

		// Token: 0x040019A0 RID: 6560
		private const ushort length = 6;

		/// <summary>
		/// Row
		/// </summary>
		// Token: 0x040019A1 RID: 6561
		private ushort rw;

		/// <summary>
		/// Column
		/// </summary>
		// Token: 0x040019A2 RID: 6562
		private ushort col;

		/// <summary>
		/// Index to the XF record
		/// </summary>
		// Token: 0x040019A3 RID: 6563
		private ushort ixfe;
	}
}
