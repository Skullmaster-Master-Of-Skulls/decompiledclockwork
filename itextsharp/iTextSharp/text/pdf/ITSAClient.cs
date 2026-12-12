using System;

namespace iTextSharp.text.pdf
{
	// Token: 0x02000167 RID: 359
	public interface ITSAClient
	{
		/// Get the time stamp token size estimate.
		/// Implementation must return value large enough to accomodate the entire token
		/// returned by getTimeStampToken() _prior_ to actual getTimeStampToken() call.
		/// @return   an estimate of the token size
		// Token: 0x06000DAD RID: 3501
		int GetTokenSizeEstimate();

		/// Get RFC 3161 timeStampToken.
		/// Method may return null indicating that timestamp should be skipped.
		/// @param caller PdfPKCS7 - calling PdfPKCS7 instance (in case caller needs it)
		/// @param imprint byte[] - data imprint to be time-stamped
		/// @return byte[] - encoded, TSA signed data of the timeStampToken
		/// @throws Exception - TSA request failed
		// Token: 0x06000DAE RID: 3502
		byte[] GetTimeStampToken(PdfPKCS7 caller, byte[] imprint);
	}
}
