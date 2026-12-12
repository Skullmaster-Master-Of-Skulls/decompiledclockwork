using System;

namespace Renci.SshNet.Security.Cryptography.Ciphers
{
	/// <summary>
	/// Base class for cipher mode implementations
	/// </summary>
	// Token: 0x02000088 RID: 136
	public abstract class CipherMode
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Security.Cryptography.Ciphers.CipherMode" /> class.
		/// </summary>
		/// <param name="iv">The iv.</param>
		// Token: 0x06000721 RID: 1825 RVA: 0x0001861F File Offset: 0x0001681F
		protected CipherMode(byte[] iv)
		{
			this.IV = iv;
		}

		/// <summary>
		/// Initializes the specified cipher mode.
		/// </summary>
		/// <param name="cipher">The cipher.</param>
		// Token: 0x06000722 RID: 1826 RVA: 0x0001862E File Offset: 0x0001682E
		internal void Init(BlockCipher cipher)
		{
			this.Cipher = cipher;
			this._blockSize = (int)cipher.BlockSize;
			this.IV = this.IV.Take(this._blockSize);
		}

		/// <summary>
		/// Encrypts the specified region of the input byte array and copies the encrypted data to the specified region of the output byte array.
		/// </summary>
		/// <param name="inputBuffer">The input data to encrypt.</param>
		/// <param name="inputOffset">The offset into the input byte array from which to begin using data.</param>
		/// <param name="inputCount">The number of bytes in the input byte array to use as data.</param>
		/// <param name="outputBuffer">The output to which to write encrypted data.</param>
		/// <param name="outputOffset">The offset into the output byte array from which to begin writing data.</param>
		/// <returns>
		/// The number of bytes encrypted.
		/// </returns>
		// Token: 0x06000723 RID: 1827
		public abstract int EncryptBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset);

		/// <summary>
		/// Decrypts the specified region of the input byte array and copies the decrypted data to the specified region of the output byte array.
		/// </summary>
		/// <param name="inputBuffer">The input data to decrypt.</param>
		/// <param name="inputOffset">The offset into the input byte array from which to begin using data.</param>
		/// <param name="inputCount">The number of bytes in the input byte array to use as data.</param>
		/// <param name="outputBuffer">The output to which to write decrypted data.</param>
		/// <param name="outputOffset">The offset into the output byte array from which to begin writing data.</param>
		/// <returns>
		/// The number of bytes decrypted.
		/// </returns>
		// Token: 0x06000724 RID: 1828
		public abstract int DecryptBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset);

		/// <summary>
		/// Gets the cipher.
		/// </summary>
		// Token: 0x040002A1 RID: 673
		protected BlockCipher Cipher;

		/// <summary>
		/// Gets the IV vector.
		/// </summary>
		// Token: 0x040002A2 RID: 674
		protected byte[] IV;

		/// <summary>
		/// Holds block size of the cipher.
		/// </summary>
		// Token: 0x040002A3 RID: 675
		protected int _blockSize;
	}
}
