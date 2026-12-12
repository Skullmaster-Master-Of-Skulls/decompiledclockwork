using System;
using System.Security.Cryptography;

namespace ICSharpCode.SharpZipLib.Encryption
{
	/// <summary>
	/// PkzipClassic CryptoTransform for encryption.
	/// </summary>
	// Token: 0x0200006D RID: 109
	internal class PkzipClassicEncryptCryptoTransform : PkzipClassicCryptoBase, ICryptoTransform, IDisposable
	{
		/// <summary>
		/// Initialise a new instance of <see cref="T:ICSharpCode.SharpZipLib.Encryption.PkzipClassicEncryptCryptoTransform"></see>
		/// </summary>
		/// <param name="keyBlock">The key block to use.</param>
		// Token: 0x06000440 RID: 1088 RVA: 0x00016E67 File Offset: 0x00015E67
		internal PkzipClassicEncryptCryptoTransform(byte[] keyBlock)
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
		// Token: 0x06000441 RID: 1089 RVA: 0x00016E78 File Offset: 0x00015E78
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
		// Token: 0x06000442 RID: 1090 RVA: 0x00016E9C File Offset: 0x00015E9C
		public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
		{
			for (int i = inputOffset; i < inputOffset + inputCount; i++)
			{
				byte b = inputBuffer[i];
				outputBuffer[outputOffset++] = inputBuffer[i] ^ base.TransformByte();
				base.UpdateKeys(b);
			}
			return inputCount;
		}

		/// <summary>
		/// Gets a value indicating whether the current transform can be reused.
		/// </summary>
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x00016ED8 File Offset: 0x00015ED8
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
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x00016EDB File Offset: 0x00015EDB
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
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00016EDE File Offset: 0x00015EDE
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
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x00016EE1 File Offset: 0x00015EE1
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
		// Token: 0x06000447 RID: 1095 RVA: 0x00016EE4 File Offset: 0x00015EE4
		public void Dispose()
		{
			base.Reset();
		}
	}
}
