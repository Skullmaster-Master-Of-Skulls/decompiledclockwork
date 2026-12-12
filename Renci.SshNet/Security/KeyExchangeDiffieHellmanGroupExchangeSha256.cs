using System;
using System.Security.Cryptography;
using Renci.SshNet.Abstractions;

namespace Renci.SshNet.Security
{
	/// <summary>
	/// Represents "diffie-hellman-group-exchange-sha256" algorithm implementation.
	/// </summary>
	// Token: 0x02000074 RID: 116
	public class KeyExchangeDiffieHellmanGroupExchangeSha256 : KeyExchangeDiffieHellmanGroupExchangeShaBase
	{
		/// <summary>
		/// Gets algorithm name.
		/// </summary>
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x00014E08 File Offset: 0x00013008
		public override string Name
		{
			get
			{
				return "diffie-hellman-group-exchange-sha256";
			}
		}

		/// <summary>
		/// Hashes the specified data bytes.
		/// </summary>
		/// <param name="hashBytes">Data to hash.</param>
		/// <returns>
		/// Hashed bytes
		/// </returns>
		// Token: 0x060006A6 RID: 1702 RVA: 0x00014E10 File Offset: 0x00013010
		protected override byte[] Hash(byte[] hashBytes)
		{
			byte[] array;
			using (SHA256 sha = CryptoAbstraction.CreateSHA256())
			{
				array = sha.ComputeHash(hashBytes);
			}
			return array;
		}
	}
}
