using System;
using System.Globalization;

namespace Renci.SshNet.Security.Cryptography.Ciphers.Modes
{
	/// <summary>
	/// Implements CTR cipher mode
	/// </summary>
	// Token: 0x02000093 RID: 147
	public class CtrCipherMode : CipherMode
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Security.Cryptography.Ciphers.Modes.CtrCipherMode" /> class.
		/// </summary>
		/// <param name="iv">The iv.</param>
		// Token: 0x06000771 RID: 1905 RVA: 0x0001D135 File Offset: 0x0001B335
		public CtrCipherMode(byte[] iv)
			: base(iv)
		{
			this._ivOutput = new byte[iv.Length];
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
		// Token: 0x06000772 RID: 1906 RVA: 0x0001D14C File Offset: 0x0001B34C
		public override int EncryptBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
		{
			if (inputBuffer.Length - inputOffset < this._blockSize)
			{
				throw new ArgumentException("Invalid input buffer");
			}
			if (outputBuffer.Length - outputOffset < this._blockSize)
			{
				throw new ArgumentException("Invalid output buffer");
			}
			if (inputCount != this._blockSize)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "inputCount must be {0}.", new object[] { this._blockSize }));
			}
			this.Cipher.EncryptBlock(this.IV, 0, this.IV.Length, this._ivOutput, 0);
			for (int i = 0; i < this._blockSize; i++)
			{
				outputBuffer[outputOffset + i] = this._ivOutput[i] ^ inputBuffer[inputOffset + i];
			}
			int num = this.IV.Length;
			while (--num >= 0)
			{
				byte[] iv = this.IV;
				int num2 = num;
				byte b = iv[num2] + 1;
				iv[num2] = b;
				if (b != 0)
				{
					break;
				}
			}
			return this._blockSize;
		}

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
		// Token: 0x06000773 RID: 1907 RVA: 0x0001D234 File Offset: 0x0001B434
		public override int DecryptBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
		{
			if (inputBuffer.Length - inputOffset < this._blockSize)
			{
				throw new ArgumentException("Invalid input buffer");
			}
			if (outputBuffer.Length - outputOffset < this._blockSize)
			{
				throw new ArgumentException("Invalid output buffer");
			}
			if (inputCount != this._blockSize)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "inputCount must be {0}.", new object[] { this._blockSize }));
			}
			this.Cipher.EncryptBlock(this.IV, 0, this.IV.Length, this._ivOutput, 0);
			for (int i = 0; i < this._blockSize; i++)
			{
				outputBuffer[outputOffset + i] = this._ivOutput[i] ^ inputBuffer[inputOffset + i];
			}
			int num = this.IV.Length;
			while (--num >= 0)
			{
				byte[] iv = this.IV;
				int num2 = num;
				byte b = iv[num2] + 1;
				iv[num2] = b;
				if (b != 0)
				{
					break;
				}
			}
			return this._blockSize;
		}

		// Token: 0x040002ED RID: 749
		private readonly byte[] _ivOutput;
	}
}
