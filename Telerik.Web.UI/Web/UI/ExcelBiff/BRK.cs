using System;

namespace Telerik.Web.UI.ExcelBiff
{
	/// <summary>
	/// Page break structure.
	/// Each element of the rgbrk structure contains three 2-byte integers: 
	/// the first specifies the row of the break, the second specifies the 
	/// starting column, and the third specifies the ending column for the 
	/// break. All row and column numbers are 1-based, and the breaks occur 
	/// after the row or column. This array is sorted by row, and then by 
	/// starting/ending column. No two page breaks may overlap.
	/// </summary>
	// Token: 0x02000A73 RID: 2675
	internal struct BRK : IComparable<BRK>
	{
		// Token: 0x06006706 RID: 26374 RVA: 0x00181BF9 File Offset: 0x0017FDF9
		public BRK(ushort row, ushort startCol, ushort endCol)
		{
			this.row = row;
			this.startCol = startCol;
			this.endCol = endCol;
		}

		// Token: 0x170021E6 RID: 8678
		// (get) Token: 0x06006707 RID: 26375 RVA: 0x00181C10 File Offset: 0x0017FE10
		public int Row
		{
			get
			{
				return (int)this.row;
			}
		}

		// Token: 0x170021E7 RID: 8679
		// (get) Token: 0x06006708 RID: 26376 RVA: 0x00181C18 File Offset: 0x0017FE18
		public int StartCol
		{
			get
			{
				return (int)this.startCol;
			}
		}

		// Token: 0x170021E8 RID: 8680
		// (get) Token: 0x06006709 RID: 26377 RVA: 0x00181C20 File Offset: 0x0017FE20
		public int EndCol
		{
			get
			{
				return (int)this.endCol;
			}
		}

		// Token: 0x170021E9 RID: 8681
		// (get) Token: 0x0600670A RID: 26378 RVA: 0x00181C28 File Offset: 0x0017FE28
		public byte[] Data
		{
			get
			{
				int num = 0;
				byte[] array = new byte[6];
				byte[] array2 = BitConverter.GetBytes(this.row);
				array2.CopyTo(array, num);
				num += array2.Length;
				array2 = BitConverter.GetBytes(this.startCol);
				array2.CopyTo(array, num);
				num += array2.Length;
				array2 = BitConverter.GetBytes(this.endCol);
				array2.CopyTo(array, num);
				return array;
			}
		}

		// Token: 0x0600670B RID: 26379 RVA: 0x00181C88 File Offset: 0x0017FE88
		public int CompareTo(BRK other)
		{
			if (this.Row != other.Row)
			{
				return this.Row - other.Row;
			}
			if (this.StartCol != other.StartCol)
			{
				return this.StartCol - other.StartCol;
			}
			return this.EndCol - other.EndCol;
		}

		// Token: 0x040019DE RID: 6622
		private ushort row;

		// Token: 0x040019DF RID: 6623
		private ushort startCol;

		// Token: 0x040019E0 RID: 6624
		private ushort endCol;
	}
}
