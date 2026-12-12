using System;

namespace Telerik.Web.UI.Barcode
{
	/// <summary>
	/// An enumeration of checksum types for MSI code type.
	/// </summary>    
	// Token: 0x020009C5 RID: 2501
	public enum CheckMSI
	{
		/// <summary>
		/// Modulo 10, the default.
		/// </summary>    
		// Token: 0x04001734 RID: 5940
		Modulo10,
		/// <summary>
		/// Modulo11.
		/// </summary>    
		// Token: 0x04001735 RID: 5941
		Modulo11,
		/// <summary>
		/// Two modulo 10 checksums.
		/// </summary>    
		// Token: 0x04001736 RID: 5942
		Modulo1010,
		/// <summary>
		/// Modulo 11 and modulo 10 checksums.
		/// </summary>    
		// Token: 0x04001737 RID: 5943
		Modulo1110
	}
}
