using System;
using System.Text;

namespace Telerik.Web.UI.ExcelBiff
{
	/// <summary>
	/// This record contains an ID that marks when a worksheet was last
	/// recalculated. It's an optimization Excel uses to determine if it
	/// needs to  recalculate the spreadsheet when it's opened. So far, only
	/// the two values              0xC1 0x01 0x00 0x00 0x80 0x38 0x01 0x00
	/// (do not recalculate) and    0xC1 0x01 0x00 0x00 0x60 0x69 0x01 0x00 
	/// have been seen. If the field isNeeded is set to false (default), then 
	/// this record is swallowed during the serialization process
	/// </summary>
	// Token: 0x02000AD5 RID: 2773
	internal sealed class RecalcID : BaseBiffRecord, IRecord
	{
		// Token: 0x0600689F RID: 26783 RVA: 0x00188212 File Offset: 0x00186412
		public RecalcID()
			: base(449)
		{
			base.Length = 8;
			this.rt = 449;
			this.reserved = 0;
			this.dwBuild = 80000U;
		}

		// Token: 0x060068A0 RID: 26784 RVA: 0x00188244 File Offset: 0x00186444
		public byte[] GetData()
		{
			int num;
			byte[] data = base.GetData(out num);
			byte[] array = BitConverter.GetBytes(this.rt);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.reserved);
			array.CopyTo(data, num);
			num += array.Length;
			array = BitConverter.GetBytes(this.dwBuild);
			array.CopyTo(data, num);
			return data;
		}

		// Token: 0x060068A1 RID: 26785 RVA: 0x001882A4 File Offset: 0x001864A4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[RECALCID]");
			stringBuilder.Append(base.ToString());
			stringBuilder.AppendFormat("rt=0x{0:x4};", this.rt);
			stringBuilder.AppendFormat("reserved=0x{0:x4};", this.reserved);
			stringBuilder.AppendFormat("reserved=0x{0:x8};", this.dwBuild);
			stringBuilder.Append("[/RECALCID]");
			return stringBuilder.ToString();
		}

		// Token: 0x04001BBD RID: 7101
		private const ushort type = 449;

		// Token: 0x04001BBE RID: 7102
		private const ushort length = 8;

		/// <summary>
		/// rt
		/// </summary>
		// Token: 0x04001BBF RID: 7103
		private ushort rt;

		/// <summary>
		/// reserved
		/// </summary>
		// Token: 0x04001BC0 RID: 7104
		private ushort reserved;

		/// <summary>
		/// dwBuild
		/// </summary>
		// Token: 0x04001BC1 RID: 7105
		private uint dwBuild;
	}
}
