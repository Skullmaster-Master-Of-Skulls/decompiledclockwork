using System;

namespace iTextSharp.text.pdf
{
	/// Classes implementing this interface can create custom encodings or
	/// replace existing ones. It is used in the context of <code>PdfEncoding</code>.
	/// @author Paulo Soares (psoares@consiste.pt)
	// Token: 0x0200049F RID: 1183
	public interface IExtraEncoding
	{
		/// Converts an Unicode string to a byte array according to some encoding.
		/// @param text the Unicode string
		/// @param encoding the requested encoding. It's mainly of use if the same class
		/// supports more than one encoding.
		/// @return the conversion or <CODE>null</CODE> if no conversion is supported
		// Token: 0x0600281E RID: 10270
		byte[] CharToByte(string text, string encoding);

		/// Converts an Unicode char to a byte array according to some encoding.
		/// @param char1 the Unicode char
		/// @param encoding the requested encoding. It's mainly of use if the same class
		/// supports more than one encoding.
		/// @return the conversion or <CODE>null</CODE> if no conversion is supported
		// Token: 0x0600281F RID: 10271
		byte[] CharToByte(char char1, string encoding);

		/// Converts a byte array to an Unicode string according to some encoding.
		/// @param b the input byte array
		/// @param encoding the requested encoding. It's mainly of use if the same class
		/// supports more than one encoding.
		/// @return the conversion or <CODE>null</CODE> if no conversion is supported
		// Token: 0x06002820 RID: 10272
		string ByteToChar(byte[] b, string encoding);
	}
}
