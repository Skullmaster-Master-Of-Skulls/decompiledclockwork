using System;

namespace Telerik.Web.UI.Barcode.PDF417ClassLibrary
{
	/// <summary>
	/// The Mode Property determines the type of data acceptable.
	/// </summary>
	// Token: 0x02000099 RID: 153
	public enum EncodingMode
	{
		/// <summary>
		/// Not set currently.
		/// </summary>
		// Token: 0x040000CC RID: 204
		Auto,
		/// <summary>
		/// Byte Mode.
		/// </summary>
		// Token: 0x040000CD RID: 205
		Byte,
		/// <summary>
		/// Allows Text.
		/// </summary>
		// Token: 0x040000CE RID: 206
		Text,
		/// <summary>
		/// Allows numbers.
		/// </summary>
		// Token: 0x040000CF RID: 207
		Numeric
	}
}
