using System;
using System.Text;

namespace Telerik.Web.UI.ExcelBiff
{
	/// <summary>
	/// WINDOW1: Window Information (3Dh)
	/// The WINDOW1 record contains workbook-level window attributes. The xWn 
	/// and yWn fields contain the location of the window in units of 1/20th of 
	/// a point, relative to the upper-left corner of the Microsoft Excel 
	/// window client area. The dxWn and dyWn fields contain the window size, 
	/// also in units of 1/20th of a point.
	/// </summary>
	// Token: 0x02000AED RID: 2797
	internal sealed class Window1 : BaseBiffRecord, IRecord
	{
		// Token: 0x060068F6 RID: 26870 RVA: 0x00189C5C File Offset: 0x00187E5C
		public Window1()
			: base(61)
		{
			base.Length = 18;
			this.xWn = 240;
			this.yWn = 75;
			this.dxWn = 17115;
			this.dyWn = 12780;
			this.grbit = 56;
			this.itabCur = 0;
			this.itabFirst = 0;
			this.ctabSel = 1;
			this.wTabRatio = 600;
		}

		// Token: 0x060068F7 RID: 26871 RVA: 0x00189CCC File Offset: 0x00187ECC
		public byte[] GetData()
		{
			int num;
			byte[] data = base.GetData(out num);
			byte[] array = BitConverter.GetBytes(this.xWn);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.yWn);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.dxWn);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.dyWn);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.grbit);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.itabCur);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.itabFirst);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.ctabSel);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.wTabRatio);
			array.CopyTo(data, num);
			return data;
		}

		// Token: 0x060068F8 RID: 26872 RVA: 0x00189DC8 File Offset: 0x00187FC8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[WINDOW1]");
			stringBuilder.Append(base.ToString());
			stringBuilder.AppendFormat("xWn={0};", this.xWn);
			stringBuilder.AppendFormat("yWn={0};", this.yWn);
			stringBuilder.AppendFormat("dxWn={0};", this.dxWn);
			stringBuilder.AppendFormat("dyWn={0};", this.dyWn);
			stringBuilder.AppendFormat("grbit=0x{0:x4};", this.grbit);
			stringBuilder.AppendFormat("itabCur={0};", this.itabCur);
			stringBuilder.AppendFormat("itabFirst={0};", this.itabFirst);
			stringBuilder.AppendFormat("ctabSel={0};", this.ctabSel);
			stringBuilder.AppendFormat("wTabRatio={0};", this.wTabRatio);
			stringBuilder.Append("[/WINDOW1]");
			return stringBuilder.ToString();
		}

		// Token: 0x04001C2C RID: 7212
		private const ushort type = 61;

		// Token: 0x04001C2D RID: 7213
		private const ushort length = 18;

		/// <summary>
		/// Horizontal position of the window.
		/// </summary>
		// Token: 0x04001C2E RID: 7214
		private ushort xWn;

		/// <summary>
		/// Vertical position of the window.
		/// </summary>
		// Token: 0x04001C2F RID: 7215
		private ushort yWn;

		/// <summary>
		/// Width of the window.
		/// </summary>
		// Token: 0x04001C30 RID: 7216
		private ushort dxWn;

		/// <summary>
		/// Height of the window.
		/// </summary>
		// Token: 0x04001C31 RID: 7217
		private ushort dyWn;

		/// <summary>
		/// Option flags:
		///     Bit 0: = 1 if the window is hidden
		///     Bit 1: = 1 if the window is currently displayed as an icon
		///     Bit 2: Reserved
		///     Bit 3: = 1 if the horizontal scroll bar is displayed
		///     Bit 4: = 1 if the vertical scroll bar is displayed
		///     Bit 5: = 1 if the workbook tabs are displayed
		///     Bit 6: Reserved
		///     Bit 7: Reserved
		/// </summary>
		// Token: 0x04001C32 RID: 7218
		private ushort grbit;

		/// <summary>
		/// Index of the selected workbook tab (0-based).
		/// </summary>
		// Token: 0x04001C33 RID: 7219
		private ushort itabCur;

		/// <summary>
		/// Index of the first displayed workbook tab (0-based).
		/// </summary>
		// Token: 0x04001C34 RID: 7220
		private ushort itabFirst;

		/// <summary>
		/// Number of workbook tabs that are selected.
		/// </summary>
		// Token: 0x04001C35 RID: 7221
		private ushort ctabSel;

		/// <summary>
		/// Ratio of the width of the workbook tabs to the width of the 
		/// horizontal scroll bar; to obtain the ratio, convert to decimal and 
		/// then divide by 1000.
		/// </summary>
		// Token: 0x04001C36 RID: 7222
		private ushort wTabRatio;
	}
}
