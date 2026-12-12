using System;

namespace iTextSharp.text.pdf
{
	/// Interface for the OCSP Client.
	/// @since 2.1.6
	// Token: 0x020002D1 RID: 721
	public interface IOcspClient
	{
		/// Gets an encoded byte array.
		/// @return   a byte array
		// Token: 0x06001AEB RID: 6891
		byte[] GetEncoded();
	}
}
