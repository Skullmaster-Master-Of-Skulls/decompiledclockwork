using System;

namespace Telerik.Web.UI.ExcelBiff
{
	// Token: 0x02000AB2 RID: 2738
	internal struct INSTINF
	{
		/// <summary>
		/// The stream position where the strings begin (stream pointer into 
		/// the SST record)
		/// </summary>
		// Token: 0x04001B25 RID: 6949
		public uint ib;

		/// <summary>
		/// Offset into the SST record that points to where the bucket begins
		/// </summary>
		// Token: 0x04001B26 RID: 6950
		public ushort cb;

		/// <summary>
		/// Reserved; must be 0 (zero)
		/// </summary>
		// Token: 0x04001B27 RID: 6951
		public ushort reserved;
	}
}
