using System;

namespace Telerik.Web.UI.ExcelBiff
{
	/// <summary>
	/// This record contains the addresses of merged cell ranges in the current 
	/// sheet. If the record size exceeds the limit, it is not continued with a 
	/// CONTINUE record, but another self-contained MERGEDCELLS record is 
	/// started. 
	/// The limit of 8224 bytes per record results in a maximum number of 1027 
	/// merged ranges.
	/// Example: A sheet contains 1040 merged cell ranges. The first MERGEDCELLS 
	/// record contains a list of 1027 range addresses (the leading number of 
	/// ranges is 1027 too). Following a second MERGEDCELLS record with the 
	/// remaining 13 merged ranges.
	/// </summary>
	// Token: 0x02000ABA RID: 2746
	internal sealed class MergeCells : BaseBiffRecord, IRecord
	{
		// Token: 0x06006829 RID: 26665 RVA: 0x00185C87 File Offset: 0x00183E87
		public MergeCells(Ref[] refs)
			: base(229)
		{
			this.cmcs = (ushort)refs.Length;
			this.rgRef = refs;
			base.Length = 2 + this.cmcs * 8;
		}

		// Token: 0x0600682A RID: 26666 RVA: 0x00185CB8 File Offset: 0x00183EB8
		public byte[] GetData()
		{
			int num;
			byte[] data = base.GetData(out num);
			byte[] array = BitConverter.GetBytes(this.cmcs);
			array.CopyTo(data, num);
			num += array.Length;
			foreach (Ref @ref in this.rgRef)
			{
				array = BitConverter.GetBytes(@ref.rwFirst);
				array.CopyTo(data, num);
				num += array.Length;
				array = BitConverter.GetBytes(@ref.rwLast);
				array.CopyTo(data, num);
				num += array.Length;
				array = BitConverter.GetBytes(@ref.colFirst);
				array.CopyTo(data, num);
				num += array.Length;
				array = BitConverter.GetBytes(@ref.colLast);
				array.CopyTo(data, num);
				num += array.Length;
			}
			return data;
		}

		// Token: 0x04001B48 RID: 6984
		private const ushort type = 229;

		// Token: 0x04001B49 RID: 6985
		private const ushort fixedPartLength = 2;

		// Token: 0x04001B4A RID: 6986
		public const ushort MaxRecordCount = 1027;

		/// <summary>
		/// Number of merged ranges
		/// </summary>
		// Token: 0x04001B4B RID: 6987
		private ushort cmcs;

		/// <summary>
		/// Cell range address list with merged ranges
		/// </summary>
		// Token: 0x04001B4C RID: 6988
		private Ref[] rgRef;
	}
}
