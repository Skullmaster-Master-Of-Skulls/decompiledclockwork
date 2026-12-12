using System;

namespace Org.BouncyCastle.Crypto
{
	/// <remarks>Base interface for a symmetric key block cipher.</remarks>
	// Token: 0x0200012B RID: 299
	public interface IBlockCipher
	{
		/// <summary>The name of the algorithm this cipher implements.</summary>
		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000AE3 RID: 2787
		string AlgorithmName { get; }

		/// <summary>Initialise the cipher.</summary>
		/// <param name="forEncryption">Initialise for encryption if true, for decryption if false.</param>
		/// <param name="parameters">The key or other data required by the cipher.</param>
		// Token: 0x06000AE4 RID: 2788
		void Init(bool forEncryption, ICipherParameters parameters);

		/// <returns>The block size for this cipher, in bytes.</returns>
		// Token: 0x06000AE5 RID: 2789
		int GetBlockSize();

		/// <summary>Indicates whether this cipher can handle partial blocks.</summary>
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000AE6 RID: 2790
		bool IsPartialBlockOkay { get; }

		/// <summary>Process a block.</summary>
		/// <param name="inBuf">The input buffer.</param>
		/// <param name="inOff">The offset into <paramref>inBuf</paramref> that the input block begins.</param>
		/// <param name="outBuf">The output buffer.</param>
		/// <param name="outOff">The offset into <paramref>outBuf</paramref> to write the output block.</param>
		/// <exception cref="T:Org.BouncyCastle.Crypto.DataLengthException">If input block is wrong size, or outBuf too small.</exception>
		/// <returns>The number of bytes processed and produced.</returns>
		// Token: 0x06000AE7 RID: 2791
		int ProcessBlock(byte[] inBuf, int inOff, byte[] outBuf, int outOff);

		/// <summary>
		/// Reset the cipher to the same state as it was after the last init (if there was one).
		/// </summary>
		// Token: 0x06000AE8 RID: 2792
		void Reset();
	}
}
