using System;
using Renci.SshNet.Security.Cryptography.Ciphers;

namespace Renci.SshNet.Security.Cryptography
{
	/// <summary>
	/// Base class for block cipher implementations.
	/// </summary>
	// Token: 0x0200007C RID: 124
	public abstract class BlockCipher : SymmetricCipher
	{
		/// <summary>
		/// Gets the minimum data size.
		/// </summary>
		/// <value>
		/// The minimum data size.
		/// </value>
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x0001500A File Offset: 0x0001320A
		public override byte MinimumSize
		{
			get
			{
				return this.BlockSize;
			}
		}

		/// <summary>
		/// Gets the size of the block.
		/// </summary>
		/// <value>
		/// The size of the block.
		/// </value>
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00015012 File Offset: 0x00013212
		public byte BlockSize
		{
			get
			{
				return this._blockSize;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Security.Cryptography.BlockCipher" /> class.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <param name="blockSize">Size of the block.</param>
		/// <param name="mode">Cipher mode.</param>
		/// <param name="padding">Cipher padding.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="key" /> is <c>null</c>.</exception>
		// Token: 0x060006C7 RID: 1735 RVA: 0x0001501A File Offset: 0x0001321A
		protected BlockCipher(byte[] key, byte blockSize, CipherMode mode, CipherPadding padding)
			: base(key)
		{
			this._blockSize = blockSize;
			this._mode = mode;
			this._padding = padding;
			if (this._mode != null)
			{
				this._mode.Init(this);
			}
		}

		/// <summary>
		/// Encrypts the specified data.
		/// </summary>
		/// <param name="data">The data.</param>
		/// <param name="offset">The zero-based offset in <paramref name="data" /> at which to begin encrypting.</param>
		/// <param name="length">The number of bytes to encrypt from <paramref name="data" />.</param>
		/// <returns>Encrypted data</returns>
		// Token: 0x060006C8 RID: 1736 RVA: 0x00015050 File Offset: 0x00013250
		public override byte[] Encrypt(byte[] data, int offset, int length)
		{
			if (length % (int)this._blockSize > 0)
			{
				if (this._padding == null)
				{
					throw new ArgumentException("data");
				}
				int num = (int)this._blockSize - length % (int)this._blockSize;
				data = this._padding.Pad(data, num);
				length += num;
			}
			byte[] array = new byte[length];
			int num2 = 0;
			for (int i = 0; i < length / (int)this._blockSize; i++)
			{
				if (this._mode == null)
				{
					num2 += this.EncryptBlock(data, offset + i * (int)this._blockSize, (int)this._blockSize, array, i * (int)this._blockSize);
				}
				else
				{
					num2 += this._mode.EncryptBlock(data, offset + i * (int)this._blockSize, (int)this._blockSize, array, i * (int)this._blockSize);
				}
			}
			if (num2 < length)
			{
				throw new InvalidOperationException("Encryption error.");
			}
			return array;
		}

		/// <summary>
		/// Decrypts the specified data.
		/// </summary>
		/// <param name="data">The data.</param>
		/// <returns>Decrypted data</returns>
		// Token: 0x060006C9 RID: 1737 RVA: 0x00015120 File Offset: 0x00013320
		public override byte[] Decrypt(byte[] data)
		{
			if (data.Length % (int)this._blockSize > 0)
			{
				if (this._padding == null)
				{
					throw new ArgumentException("data");
				}
				data = this._padding.Pad((int)this._blockSize, data);
			}
			byte[] array = new byte[data.Length];
			int num = 0;
			for (int i = 0; i < data.Length / (int)this._blockSize; i++)
			{
				if (this._mode == null)
				{
					num += this.DecryptBlock(data, i * (int)this._blockSize, (int)this._blockSize, array, i * (int)this._blockSize);
				}
				else
				{
					num += this._mode.DecryptBlock(data, i * (int)this._blockSize, (int)this._blockSize, array, i * (int)this._blockSize);
				}
			}
			if (num < data.Length)
			{
				throw new InvalidOperationException("Encryption error.");
			}
			return array;
		}

		// Token: 0x04000262 RID: 610
		private readonly CipherMode _mode;

		// Token: 0x04000263 RID: 611
		private readonly CipherPadding _padding;

		/// <summary>
		/// Gets the size of the block in bytes.
		/// </summary>
		/// <value>
		/// The size of the block in bytes.
		/// </value>
		// Token: 0x04000264 RID: 612
		private readonly byte _blockSize;
	}
}
