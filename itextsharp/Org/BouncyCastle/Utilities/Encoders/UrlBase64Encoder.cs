using System;

namespace Org.BouncyCastle.Utilities.Encoders
{
	/// Convert binary data to and from UrlBase64 encoding.  This is identical to
	/// Base64 encoding, except that the padding character is "." and the other 
	/// non-alphanumeric characters are "-" and "_" instead of "+" and "/".
	/// <p>
	/// The purpose of UrlBase64 encoding is to provide a compact encoding of binary
	/// data that is safe for use as an URL parameter. Base64 encoding does not
	/// produce encoded values that are safe for use in URLs, since "/" can be 
	/// interpreted as a path delimiter; "+" is the encoded form of a space; and
	/// "=" is used to separate a name from the corresponding value in an URL 
	/// parameter.
	/// </p>
	// Token: 0x02000102 RID: 258
	public class UrlBase64Encoder : Base64Encoder
	{
		// Token: 0x06000A34 RID: 2612 RVA: 0x000346AD File Offset: 0x000336AD
		public UrlBase64Encoder()
		{
			this.encodingTable[this.encodingTable.Length - 2] = 45;
			this.encodingTable[this.encodingTable.Length - 1] = 95;
			this.padding = 46;
			base.InitialiseDecodingTable();
		}
	}
}
