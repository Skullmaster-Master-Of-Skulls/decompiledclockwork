using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// The counting option for the resource expression
	/// </summary>
	// Token: 0x020000C0 RID: 192
	internal enum CountOption
	{
		/// <summary>No counting</summary>
		// Token: 0x040003F2 RID: 1010
		None,
		/// <summary>Translates to the $count segment.</summary>
		// Token: 0x040003F3 RID: 1011
		ValueOnly,
		/// <summary>Translates to the $inlinecount=allpages query option</summary>
		// Token: 0x040003F4 RID: 1012
		InlineAll
	}
}
