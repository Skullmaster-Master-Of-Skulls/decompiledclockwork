using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Telerik.Web.UI.ExcelBiff
{
	/// <summary>
	/// ROW: Describes a Row (208h)
	/// A ROW record describes a single row on a Microsoft Excel sheet. ROW 
	/// records and their associated cell records occur in blocks of up to 
	/// 32 rows. Each block ends with a DBCELL record. For more information 
	/// about row blocks and about optimizing your code when searching for cell 
	/// records, see "Finding Cell Records in BIFF Files" on page 440.
	/// </summary>
	// Token: 0x02000ADC RID: 2780
	internal sealed class RowRecord : BaseBiffRecord, IRecord
	{
		// Token: 0x060068B6 RID: 26806 RVA: 0x0018855C File Offset: 0x0018675C
		public RowRecord(ushort rowNumber, ushort firstCol, ushort lastCol, ushort outlineLevel, bool collapseOutline, bool outlineRowHeight, bool autoSize)
			: base(520)
		{
			base.Length = 16;
			this.rw = rowNumber;
			this.colMic = firstCol;
			this.colMax = lastCol;
			this.miyRw = 255;
			this.irwMac = 0;
			this.reserved = 0;
			if (autoSize)
			{
				this.grbit = 256;
			}
			else
			{
				this.grbit = 320;
			}
			this.ixfe = 15;
			this.SetOutline(outlineLevel, collapseOutline, outlineRowHeight);
		}

		// Token: 0x060068B7 RID: 26807 RVA: 0x001885DC File Offset: 0x001867DC
		public byte[] GetData()
		{
			int num;
			byte[] data = base.GetData(out num);
			byte[] array = BitConverter.GetBytes(this.rw);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.colMic);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.colMax);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.miyRw);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.irwMac);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.reserved);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.grbit);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.ixfe);
			array.CopyTo(data, num);
			return data;
		}

		/// <summary>
		/// Sets the row height in points
		/// </summary>
		// Token: 0x17002256 RID: 8790
		// (set) Token: 0x060068B8 RID: 26808 RVA: 0x001886BD File Offset: 0x001868BD
		[SuppressMessage("Microsoft.Usage", "CA2233:OperationsShouldNotOverflow")]
		public ushort RowHeight
		{
			set
			{
				this.miyRw = value * 20;
			}
		}

		// Token: 0x060068B9 RID: 26809 RVA: 0x001886CA File Offset: 0x001868CA
		private void SetOutline(ushort outlineLevel, bool collapseOutline, bool outlineRowHeight)
		{
			if (outlineLevel <= 7)
			{
				this.grbit |= outlineLevel;
				if (collapseOutline)
				{
					this.grbit |= 16;
				}
				if (outlineRowHeight)
				{
					this.grbit |= 32;
				}
			}
		}

		// Token: 0x060068BA RID: 26810 RVA: 0x00188708 File Offset: 0x00186908
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[ROW]");
			stringBuilder.Append(base.ToString());
			stringBuilder.AppendFormat("rw={0};", this.rw);
			stringBuilder.AppendFormat("colMic={0};", this.colMic);
			stringBuilder.AppendFormat("colMax={0};", this.colMax);
			stringBuilder.AppendFormat("miyRw={0};", this.miyRw);
			stringBuilder.AppendFormat("irwMac={0};", this.irwMac);
			stringBuilder.AppendFormat("reserved={0};", this.reserved);
			stringBuilder.AppendFormat("grbit=0x{0:x4};", this.grbit);
			stringBuilder.AppendFormat("ixfe=0x{0:x4};", this.ixfe);
			stringBuilder.Append("[/ROW]");
			return stringBuilder.ToString();
		}

		// Token: 0x04001BD5 RID: 7125
		private const ushort type = 520;

		// Token: 0x04001BD6 RID: 7126
		private const ushort length = 16;

		// Token: 0x04001BD7 RID: 7127
		private const ushort fCollapsed = 16;

		// Token: 0x04001BD8 RID: 7128
		private const ushort fZeroHeight = 32;

		/// <summary>
		/// Row number.
		/// </summary>
		// Token: 0x04001BD9 RID: 7129
		private ushort rw;

		/// <summary>
		/// First defined column in the row.
		/// </summary>
		// Token: 0x04001BDA RID: 7130
		private ushort colMic;

		/// <summary>
		/// Last defined column in the row, plus 1.
		/// </summary>
		// Token: 0x04001BDB RID: 7131
		private ushort colMax;

		/// <summary>
		/// The miyRw field contains the row height, in units of 1/20th of a 
		/// point.
		/// </summary>
		// Token: 0x04001BDC RID: 7132
		private ushort miyRw;

		/// <summary>
		/// Used by Microsoft Excel to optimize loading the file; if you are 
		/// creating a BIFF file, set irwMac to 0.
		/// </summary>
		// Token: 0x04001BDD RID: 7133
		private ushort irwMac;

		/// <summary>
		/// Reserved
		/// </summary>
		// Token: 0x04001BDE RID: 7134
		private ushort reserved;

		/// <summary>
		/// Option flags.
		/// </summary>
		// Token: 0x04001BDF RID: 7135
		private ushort grbit;

		/// <summary>
		/// If fGhostDirty = 1 (see grbit field), this is the index to the XF 
		/// record for the row. Otherwise, this field is undefined.
		/// </summary>
		// Token: 0x04001BE0 RID: 7136
		private ushort ixfe;
	}
}
