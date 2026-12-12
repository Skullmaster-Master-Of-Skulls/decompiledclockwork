using System;

namespace Telerik.Web.UI.ExcelBiff
{
	/// <summary>
	/// COLINFO: Column Formatting Information (7Dh)
	/// The COLINFO record describes the column formatting for a range of 
	/// columns.
	/// </summary>
	// Token: 0x02000A79 RID: 2681
	internal sealed class ColInfo : BaseBiffRecord, IRecord
	{
		// Token: 0x06006750 RID: 26448 RVA: 0x0018238C File Offset: 0x0018058C
		public ColInfo(ushort firstCol, ushort lastCol, double colWidth, ushort outlineLevel, bool collapseOutline, bool hideOutline)
			: base(125)
		{
			base.Length = 12;
			this.colFirst = firstCol;
			this.colLast = lastCol;
			if (colWidth < 1.0)
			{
				this.coldx = (ushort)(colWidth * 12.0 * 36.5);
			}
			else
			{
				this.coldx = (ushort)((colWidth + 0.7128571423) * 256.0);
			}
			this.ixfe = 15;
			this.grbit = 0;
			this.reserved = 0;
			this.SetOutline(outlineLevel, collapseOutline, hideOutline);
		}

		// Token: 0x06006751 RID: 26449 RVA: 0x00182420 File Offset: 0x00180620
		public byte[] GetData()
		{
			int num;
			byte[] data = base.GetData(out num);
			byte[] array = BitConverter.GetBytes(this.colFirst);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.colLast);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.coldx);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.ixfe);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.grbit);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.reserved);
			array.CopyTo(data, num);
			return data;
		}

		// Token: 0x06006752 RID: 26450 RVA: 0x001824CD File Offset: 0x001806CD
		private void SetOutline(ushort outlineLevel, bool collapseOutline, bool hideOutline)
		{
			if (outlineLevel <= 7)
			{
				this.grbit = (ushort)((int)this.grbit | ((int)outlineLevel << 8));
				if (collapseOutline)
				{
					this.grbit |= 4096;
				}
				if (hideOutline)
				{
					this.grbit |= 1;
				}
			}
		}

		// Token: 0x04001A05 RID: 6661
		private const ushort type = 125;

		// Token: 0x04001A06 RID: 6662
		private const ushort length = 12;

		// Token: 0x04001A07 RID: 6663
		private const ushort fCollapse = 1;

		// Token: 0x04001A08 RID: 6664
		private const double margins = 0.7128571423;

		/// <summary>
		/// First formatted column (0-based)
		/// </summary>
		// Token: 0x04001A09 RID: 6665
		private ushort colFirst;

		/// <summary>
		/// Last formatted column (0-based)
		/// </summary>
		// Token: 0x04001A0A RID: 6666
		private ushort colLast;

		/// <summary>
		/// Column width, in 1/256s of a character width
		/// </summary>
		// Token: 0x04001A0B RID: 6667
		private ushort coldx;

		/// <summary>
		/// Index to XF record that contains the default format for the column
		/// (for more information about the XF records, see "XF" on page 426)
		/// </summary>
		// Token: 0x04001A0C RID: 6668
		private ushort ixfe;

		/// <summary>
		/// Options
		/// </summary>
		// Token: 0x04001A0D RID: 6669
		private ushort grbit;

		/// <summary>
		/// Reserved; must be 0 (zero)
		/// </summary>
		// Token: 0x04001A0E RID: 6670
		private ushort reserved;
	}
}
