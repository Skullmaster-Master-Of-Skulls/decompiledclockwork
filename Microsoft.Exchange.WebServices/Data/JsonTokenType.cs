using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// The various tokens this tokenizer recognizes
	/// </summary>
	// Token: 0x020000D9 RID: 217
	internal enum JsonTokenType
	{
		/// <summary>
		/// "chars" or ""
		/// </summary>
		// Token: 0x04000322 RID: 802
		String,
		/// <summary>
		/// digits with optional negative sign, fractional component, and/or exponent
		/// </summary>
		// Token: 0x04000323 RID: 803
		Number,
		/// <summary>
		/// true or false
		/// </summary>
		// Token: 0x04000324 RID: 804
		Boolean,
		/// <summary>
		/// null
		/// </summary>
		// Token: 0x04000325 RID: 805
		Null,
		/// <summary>
		/// {
		/// </summary>
		// Token: 0x04000326 RID: 806
		ObjectOpen,
		/// <summary>
		/// }
		/// </summary>
		// Token: 0x04000327 RID: 807
		ObjectClose,
		/// <summary>
		/// [
		/// </summary>
		// Token: 0x04000328 RID: 808
		ArrayOpen,
		/// <summary>
		/// ]
		/// </summary>
		// Token: 0x04000329 RID: 809
		ArrayClose,
		/// <summary>
		/// :
		/// </summary>
		// Token: 0x0400032A RID: 810
		Colon,
		/// <summary>
		/// ,
		/// </summary>
		// Token: 0x0400032B RID: 811
		Comma,
		/// <summary>
		/// EOF
		/// </summary>
		// Token: 0x0400032C RID: 812
		EndOfFile
	}
}
