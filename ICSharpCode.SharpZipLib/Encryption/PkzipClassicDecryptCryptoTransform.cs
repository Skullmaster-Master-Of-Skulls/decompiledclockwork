using System;
using System.Security.Cryptography;

namespace ICSharpCode.SharpZipLib.Encryption
{
	/// <summary>
	/// PkzipClassic CryptoTransform for decryption.
	/// </summary>
	// Token: 0x0200006E RID: 110
	internal class PkzipClassicDecryptCryptoTransform : PkzipClassicCryptoBase, ICryptoTransform, IDisposable
	{
		/// <summary>
		/// Initialise a new instance of <see cref="T:ICSharpCode.SharpZipLib.Encryption.PkzipClassicDecryptCryptoTransform"></see>.
		/// </summary>
		/// <param name="keyBlock">The key block to decrypt with.</param>
		// Token: 0x06000448 RID: 1096 RVA: 0x00016EEC File Offset: 0x00015EEC
		internal PkzipClassicDecryptCryptoTransform(byte[] keyBlock)
		{
			base.SetKeys(keyBlock);
		}

		/// <summary>
		/// Transforms the specified region of the specified byte array.
		/// </summary>
		/// <param name="inputBuffer">The input for which to compute the transform.</param>
		/// <param name="inputOffset">The offset into the byte array from which to begin using data.</param>
		/// <param name="inputCount">The number of bytes in the byte array to use as data.</param>
		/// <returns>The computed transform.</returns>
		// Token: 0x06000449 RID: 1097 RVA: 0x00016EFC File Offset: 0x00015EFC
		public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
		{
			byte[] array = new byte[inputCount];
			this.TransformBlock(inputBuffer, inputOffset, inputCount, array, 0);
			return array;
		}

		/// <summary>
		/// Transforms the specified region of the input byte array and copies 
		/// the resulting transform to the specified region of the output byte array.
		/// </summary>
		/// <param name="inputBuffer">The input for which to compute the transform.</param>
		/// <param name="inputOffset">The offset into the input byte array from which to begin using data.</param>
		/// <param name="inputCount">The number of bytes in the input byte array to use as data.</param>
		/// <param name="outputBuffer">The output to which to write the transform.</param>
		/// <param name="outputOffset">The offset into the output byte array from which to begin writing data.</param>
		/// <returns>The number of bytes written.</returns>
		// Token: 0x0600044A RID: 1098 RVA: 0x00016F20 File Offset: 0x00015F20
		public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
		{
			for (int i = inputOffset; i < inputOffset + inputCount; i++)
			{
				byte b = inputBuffer[i] ^ base.TransformByte();
				outputBuffer[outputOffset++] = b;
				base.UpdateKeys(b);
			}
			return inputCount;
		}

		/// <summary>
		/// Gets a value indicating whether the current transform can be reused.
		/// </summary>
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00016F5A File Offset: 0x00015F5A
		public bool CanReuseTransform
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Gets the size of the input data blocks in bytes.
		/// </summary>
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x00016F5D File Offset: 0x00015F5D
		public int InputBlockSize
		{
			get
			{
				return 1;
			}
		}

		/// <summary>
		/// Gets the size of the output data blocks in bytes.
		/// </summary>
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00016F60 File Offset: 0x00015F60
		public int OutputBlockSize
		{
			get
			{
				return 1;
			}
		}

		/// <summary>
		/// Gets a value indicating whether multiple blocks can be transformed.
		/// </summary>
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x00016F63 File Offset: 0x00015F63
		public bool CanTransformMultipleBlocks
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Cleanup internal state.
		/// </summary>
		// Token: 0x0600044F RID: 1103 RVA: 0x00016F66 File Offset: 0x00015F66
		public void Dispose()
		{
			base.Reset();
		}
	}
}
