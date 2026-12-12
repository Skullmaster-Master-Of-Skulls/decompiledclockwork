using System;

namespace Org.BouncyCastle.Crypto
{
	/// interface that a message digest conforms to.
	// Token: 0x02000022 RID: 34
	public interface IDigest
	{
		/// return the algorithm name
		///
		/// @return the algorithm name
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000D5 RID: 213
		string AlgorithmName { get; }

		/// return the size, in bytes, of the digest produced by this message digest.
		///
		/// @return the size, in bytes, of the digest produced by this message digest.
		// Token: 0x060000D6 RID: 214
		int GetDigestSize();

		/// return the size, in bytes, of the internal buffer used by this digest.
		///
		/// @return the size, in bytes, of the internal buffer used by this digest.
		// Token: 0x060000D7 RID: 215
		int GetByteLength();

		/// update the message digest with a single byte.
		///
		/// @param inByte the input byte to be entered.
		// Token: 0x060000D8 RID: 216
		void Update(byte input);

		/// update the message digest with a block of bytes.
		///
		/// @param input the byte array containing the data.
		/// @param inOff the offset into the byte array where the data starts.
		/// @param len the length of the data.
		// Token: 0x060000D9 RID: 217
		void BlockUpdate(byte[] input, int inOff, int length);

		/// Close the digest, producing the final digest value. The doFinal
		/// call leaves the digest reset.
		///
		/// @param output the array the digest is to be copied into.
		/// @param outOff the offset into the out array the digest is to start at.
		// Token: 0x060000DA RID: 218
		int DoFinal(byte[] output, int outOff);

		/// reset the digest back to it's initial state.
		// Token: 0x060000DB RID: 219
		void Reset();
	}
}
