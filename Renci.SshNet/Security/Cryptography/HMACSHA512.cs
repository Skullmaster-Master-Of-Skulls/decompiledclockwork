using System;
using System.Security.Cryptography;

namespace Renci.SshNet.Security.Cryptography
{
	/// <summary>
	/// Computes a Hash-based Message Authentication Code (HMAC) by using the <see cref="T:System.Security.Cryptography.SHA512" /> hash function.
	/// </summary>
	// Token: 0x0200007A RID: 122
	public class HMACSHA512 : HMACSHA512
	{
		/// <summary>
		/// Initializes a <see cref="T:Renci.SshNet.Security.Cryptography.HMACSHA512" /> with the specified key.
		/// </summary>
		/// <param name="key">The key.</param>
		// Token: 0x060006BF RID: 1727 RVA: 0x00014FD5 File Offset: 0x000131D5
		public HMACSHA512(byte[] key)
			: base(key)
		{
			this._hashSize = base.HashSize;
		}

		/// <summary>
		/// Initializes a <see cref="T:Renci.SshNet.Security.Cryptography.HMACSHA512" /> with the specified key and size of the computed hash code.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <param name="hashSize">The size, in bits, of the computed hash code.</param>
		// Token: 0x060006C0 RID: 1728 RVA: 0x00014FEA File Offset: 0x000131EA
		public HMACSHA512(byte[] key, int hashSize)
			: base(key)
		{
			this._hashSize = hashSize;
		}

		/// <summary>
		/// Gets the size, in bits, of the computed hash code.
		/// </summary>
		/// <value>
		/// The size, in bits, of the computed hash code.
		/// </value>
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00014FFA File Offset: 0x000131FA
		public override int HashSize
		{
			get
			{
				return this._hashSize;
			}
		}

		/// <summary>
		/// Finalizes the hash computation after the last data is processed by the cryptographic stream object.
		/// </summary>
		/// <returns>
		/// The computed hash code.
		/// </returns>
		// Token: 0x060006C2 RID: 1730 RVA: 0x00014F39 File Offset: 0x00013139
		protected override byte[] HashFinal()
		{
			return base.HashFinal().Take(this.HashSize / 8);
		}

		// Token: 0x04000261 RID: 609
		private readonly int _hashSize;
	}
}
