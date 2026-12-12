using System;

namespace Org.BouncyCastle.Crypto
{
	/// <remarks>Base interface for a public/private key block cipher.</remarks>
	// Token: 0x02000129 RID: 297
	public interface IAsymmetricBlockCipher
	{
		/// <summary>The name of the algorithm this cipher implements.</summary>
		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000AD4 RID: 2772
		string AlgorithmName { get; }

		/// <summary>Initialise the cipher.</summary>
		/// <param name="forEncryption">Initialise for encryption if true, for decryption if false.</param>
		/// <param name="parameters">The key or other data required by the cipher.</param>
		// Token: 0x06000AD5 RID: 2773
		void Init(bool forEncryption, ICipherParameters parameters);

		/// <returns>The maximum size, in bytes, an input block may be.</returns>
		// Token: 0x06000AD6 RID: 2774
		int GetInputBlockSize();

		/// <returns>The maximum size, in bytes, an output block will be.</returns>
		// Token: 0x06000AD7 RID: 2775
		int GetOutputBlockSize();

		/// <summary>Process a block.</summary>
		/// <param name="inBuf">The input buffer.</param>
		/// <param name="inOff">The offset into <paramref>inBuf</paramref> that the input block begins.</param>
		/// <param name="inLen">The length of the input block.</param>
		/// <exception cref="T:Org.BouncyCastle.Crypto.InvalidCipherTextException">Input decrypts improperly.</exception>
		/// <exception cref="T:Org.BouncyCastle.Crypto.DataLengthException">Input is too large for the cipher.</exception>
		// Token: 0x06000AD8 RID: 2776
		byte[] ProcessBlock(byte[] inBuf, int inOff, int inLen);
	}
}
