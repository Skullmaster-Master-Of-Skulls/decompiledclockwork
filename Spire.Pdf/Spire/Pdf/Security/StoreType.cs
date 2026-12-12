using System;

namespace Spire.Pdf.Security
{
	/// <summary>
	/// Specifies the naming a system store.
	/// </summary>
	// Token: 0x02000D3D RID: 3389
	public enum StoreType
	{
		/// <summary>
		/// A certificate store that holds certificates with associated private keys.
		/// </summary>
		// Token: 0x04004D64 RID: 19812
		MY,
		/// <summary>
		/// Root certificates.
		/// </summary>
		// Token: 0x04004D65 RID: 19813
		ROOT,
		/// <summary>
		/// Certification authority certificates.
		/// </summary>
		// Token: 0x04004D66 RID: 19814
		CA,
		/// <summary>
		/// Software Publisher Certificate.
		/// </summary>
		// Token: 0x04004D67 RID: 19815
		SPC
	}
}
