using System;

namespace Spire.Doc.Documents
{
	/// <summary>
	/// [MS-DOC] - 2.6.1 Character Properties - sprmCIdctHint
	/// An 8-bit unsigned integer value that specifies 
	/// which of the language, font, size, bold, 
	/// and italic properties is to be used for handling the text, 
	/// in the case where this cannot be derived from the characters themselves. 
	/// The valid values and their meanings are specified as follows.
	/// These meanings correspond to the values of the ST_Hint type
	/// specified in [ECMA-376] Part 4, Section 2.18.47.
	/// </summary>
	// Token: 0x020004E5 RID: 1253
	internal enum IdctHint
	{
		/// <summary>
		///  - default
		///  Use sprmCRgLid0 (or sprmCRgLid0_80) for language. 
		///  Use sprmCRgFtc0 for font if the character is between 0x0020 and 0x007F, inclusive. 
		///  Otherwise, use sprmCRgFtc2. Use sprmCHps for size, sprmCFBold for bold, and sprmCFItalic for italic.
		/// </summary>
		// Token: 0x0400335A RID: 13146
		Default,
		/// <summary>
		///  - eastAsia
		///  Use sprmCRgLid1 (or sprmCRgLid1_80) for language, sprmCRgFtc1 for font, sprmCHps for size, 
		///  sprmCFBold for bold, and sprmCFItalic for italic.
		/// </summary>
		// Token: 0x0400335B RID: 13147
		EastAsia,
		/// <summary>
		///  - cs
		///  Use sprmCLidBi for language, sprmCFtcBi for font, sprmCHpsBi for size, sprmCFBoldBi for bold,
		///  and sprmCFItalicBi for italic.
		/// </summary>
		// Token: 0x0400335C RID: 13148
		ComplexScript,
		/// <summary>
		///  - No ST_Hint equivalent
		///  Provides no guidance on how to treat ambiguous text.
		/// </summary>
		// Token: 0x0400335D RID: 13149
		None = 255
	}
}
