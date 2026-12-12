using System;

namespace Renci.SshNet.Security.Cryptography.Ciphers.Paddings
{
	/// <summary>
	/// Implements PKCS7 cipher padding
	/// </summary>
	// Token: 0x02000090 RID: 144
	public class PKCS7Padding : CipherPadding
	{
		/// <summary>
		/// Transforms the specified input.
		/// </summary>
		/// <param name="blockSize">Size of the block.</param>
		/// <param name="input">The input.</param>
		/// <returns>
		/// Padded data array.
		/// </returns>
		// Token: 0x06000768 RID: 1896 RVA: 0x0001CD0C File Offset: 0x0001AF0C
		public override byte[] Pad(int blockSize, byte[] input)
		{
			int num = blockSize - input.Length % blockSize;
			return this.Pad(input, num);
		}

		/// <summary>
		/// Pads specified input with a given number of bytes to match the block size.
		/// </summary>
		/// <param name="input">The input.</param>
		/// <param name="length">The number of bytes to pad the input with.</param>
		/// <returns>
		/// The padded data array.
		/// </returns>
		// Token: 0x06000769 RID: 1897 RVA: 0x0001CD2C File Offset: 0x0001AF2C
		public override byte[] Pad(byte[] input, int length)
		{
			byte[] array = new byte[input.Length + length];
			Buffer.BlockCopy(input, 0, array, 0, input.Length);
			for (int i = 0; i < length; i++)
			{
				array[input.Length + i] = (byte)length;
			}
			return array;
		}
	}
}
