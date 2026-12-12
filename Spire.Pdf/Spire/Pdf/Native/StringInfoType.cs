using System;

namespace Spire.Pdf.Native
{
	// Token: 0x0200013E RID: 318
	internal enum StringInfoType : uint
	{
		/// <summary>
		/// Retrieves character type info
		/// </summary>
		// Token: 0x0400096F RID: 2415
		CT_TYPE1 = 1U,
		/// <summary>
		/// Retrieves bi-directional layout info
		/// </summary>
		// Token: 0x04000970 RID: 2416
		CT_TYPE2,
		/// <summary>
		/// Retrieves text processing info
		/// </summary>
		// Token: 0x04000971 RID: 2417
		CT_TYPE3 = 4U
	}
}
