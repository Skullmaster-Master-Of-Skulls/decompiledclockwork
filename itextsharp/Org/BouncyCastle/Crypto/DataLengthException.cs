using System;

namespace Org.BouncyCastle.Crypto
{
	/// this exception is thrown if a buffer that is meant to have output
	/// copied into it turns out to be too short, or if we've been given
	/// insufficient input. In general this exception will Get thrown rather
	/// than an ArrayOutOfBounds exception.
	// Token: 0x020002FC RID: 764
	public class DataLengthException : CryptoException
	{
		/// base constructor.
		// Token: 0x06001C13 RID: 7187 RVA: 0x000A8648 File Offset: 0x000A7648
		public DataLengthException()
		{
		}

		/// create a DataLengthException with the given message.
		///
		/// @param message the message to be carried with the exception.
		// Token: 0x06001C14 RID: 7188 RVA: 0x000A8650 File Offset: 0x000A7650
		public DataLengthException(string message)
			: base(message)
		{
		}

		// Token: 0x06001C15 RID: 7189 RVA: 0x000A8659 File Offset: 0x000A7659
		public DataLengthException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
