using System;

namespace Org.BouncyCastle.Crypto.Engines
{
	/// this does your basic RSA algorithm.
	// Token: 0x0200024D RID: 589
	public class RsaEngine : IAsymmetricBlockCipher
	{
		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x0600168A RID: 5770 RVA: 0x00082F66 File Offset: 0x00081F66
		public string AlgorithmName
		{
			get
			{
				return "RSA";
			}
		}

		/// initialise the RSA engine.
		///
		/// @param forEncryption true if we are encrypting, false otherwise.
		/// @param param the necessary RSA key parameters.
		// Token: 0x0600168B RID: 5771 RVA: 0x00082F6D File Offset: 0x00081F6D
		public void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (this.core == null)
			{
				this.core = new RsaCoreEngine();
			}
			this.core.Init(forEncryption, parameters);
		}

		/// Return the maximum size for an input block to this engine.
		/// For RSA this is always one byte less than the key size on
		/// encryption, and the same length as the key size on decryption.
		///
		/// @return maximum size for an input block.
		// Token: 0x0600168C RID: 5772 RVA: 0x00082F8F File Offset: 0x00081F8F
		public int GetInputBlockSize()
		{
			return this.core.GetInputBlockSize();
		}

		/// Return the maximum size for an output block to this engine.
		/// For RSA this is always one byte less than the key size on
		/// decryption, and the same length as the key size on encryption.
		///
		/// @return maximum size for an output block.
		// Token: 0x0600168D RID: 5773 RVA: 0x00082F9C File Offset: 0x00081F9C
		public int GetOutputBlockSize()
		{
			return this.core.GetOutputBlockSize();
		}

		/// Process a single block using the basic RSA algorithm.
		///
		/// @param inBuf the input array.
		/// @param inOff the offset into the input buffer where the data starts.
		/// @param inLen the length of the data to be processed.
		/// @return the result of the RSA process.
		/// @exception DataLengthException the input block is too large.
		// Token: 0x0600168E RID: 5774 RVA: 0x00082FA9 File Offset: 0x00081FA9
		public byte[] ProcessBlock(byte[] inBuf, int inOff, int inLen)
		{
			if (this.core == null)
			{
				throw new InvalidOperationException("RSA engine not initialised");
			}
			return this.core.ConvertOutput(this.core.ProcessBlock(this.core.ConvertInput(inBuf, inOff, inLen)));
		}

		// Token: 0x04000F6C RID: 3948
		private RsaCoreEngine core;
	}
}
