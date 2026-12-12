using System;

namespace Renci.SshNet.Security.Cryptography
{
	/// <summary>
	/// Base class for symmetric cipher implementations.
	/// </summary>
	// Token: 0x02000083 RID: 131
	public abstract class SymmetricCipher : Cipher
	{
		/// <summary>
		/// Gets the key.
		/// </summary>
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x00015905 File Offset: 0x00013B05
		// (set) Token: 0x060006F4 RID: 1780 RVA: 0x0001590D File Offset: 0x00013B0D
		private protected byte[] Key { protected get; private set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Security.Cryptography.SymmetricCipher" /> class.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="key" /> is <c>null</c>.</exception>
		// Token: 0x060006F5 RID: 1781 RVA: 0x00015916 File Offset: 0x00013B16
		protected SymmetricCipher(byte[] key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.Key = key;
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
		// Token: 0x060006F6 RID: 1782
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
		// Token: 0x060006F7 RID: 1783
		public abstract int DecryptBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset);
	}
}
