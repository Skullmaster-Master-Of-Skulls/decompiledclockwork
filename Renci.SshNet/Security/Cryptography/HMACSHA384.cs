using System;
using System.Security.Cryptography;

namespace Renci.SshNet.Security.Cryptography
{
	/// <summary>
	/// Computes a Hash-based Message Authentication Code (HMAC) by using the <see cref="T:System.Security.Cryptography.SHA384" /> hash function.
	/// </summary>
	// Token: 0x02000079 RID: 121
	public class HMACSHA384 : HMACSHA384
	{
		/// <summary>
		/// Initializes a <see cref="T:Renci.SshNet.Security.Cryptography.HMACSHA384" /> with the specified key.
		/// </summary>
		/// <param name="key">The key.</param>
		// Token: 0x060006BB RID: 1723 RVA: 0x00014FA8 File Offset: 0x000131A8
		public HMACSHA384(byte[] key)
			: base(key)
		{
			this._hashSize = base.HashSize;
		}

		/// <summary>
		/// Initializes a <see cref="T:Renci.SshNet.Security.Cryptography.HMACSHA384" /> with the specified key and size of the computed hash code.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <param name="hashSize">The size, in bits, of the computed hash code.</param>
		// Token: 0x060006BC RID: 1724 RVA: 0x00014FBD File Offset: 0x000131BD
		public HMACSHA384(byte[] key, int hashSize)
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
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x00014FCD File Offset: 0x000131CD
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
		// Token: 0x060006BE RID: 1726 RVA: 0x00014F39 File Offset: 0x00013139
		protected override byte[] HashFinal()
		{
			return base.HashFinal().Take(this.HashSize / 8);
		}

		// Token: 0x04000260 RID: 608
		private readonly int _hashSize;
	}
}
