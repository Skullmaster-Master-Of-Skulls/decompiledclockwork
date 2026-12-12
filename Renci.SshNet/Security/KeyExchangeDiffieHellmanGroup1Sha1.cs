using System;
using System.Globalization;
using Renci.SshNet.Common;

namespace Renci.SshNet.Security
{
	/// <summary>
	/// Represents "diffie-hellman-group1-sha1" algorithm implementation.
	/// </summary>
	// Token: 0x02000072 RID: 114
	public class KeyExchangeDiffieHellmanGroup1Sha1 : KeyExchangeDiffieHellmanGroupSha1
	{
		/// <summary>
		/// Gets algorithm name.
		/// </summary>
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x00014DCD File Offset: 0x00012FCD
		public override string Name
		{
			get
			{
				return "diffie-hellman-group1-sha1";
			}
		}

		/// <summary>
		/// Gets the group prime.
		/// </summary>
		/// <value>
		/// The group prime.
		/// </value>
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x00014DD4 File Offset: 0x00012FD4
		public override BigInteger GroupPrime
		{
			get
			{
				BigInteger bigInteger;
				BigInteger.TryParse("00FFFFFFFFFFFFFFFFC90FDAA22168C234C4C6628B80DC1CD129024E088A67CC74020BBEA63B139B22514A08798E3404DDEF9519B3CD3A431B302B0A6DF25F14374FE1356D6D51C245E485B576625E7EC6F44C42E9A637ED6B0BFF5CB6F406B7EDEE386BFB5A899FA5AE9F24117C4B1FE649286651ECE65381FFFFFFFFFFFFFFFF", NumberStyles.AllowHexSpecifier, NumberFormatInfo.CurrentInfo, out bigInteger);
				return bigInteger;
			}
		}

		// Token: 0x0400025B RID: 603
		private const string SecondOkleyGroup = "00FFFFFFFFFFFFFFFFC90FDAA22168C234C4C6628B80DC1CD129024E088A67CC74020BBEA63B139B22514A08798E3404DDEF9519B3CD3A431B302B0A6DF25F14374FE1356D6D51C245E485B576625E7EC6F44C42E9A637ED6B0BFF5CB6F406B7EDEE386BFB5A899FA5AE9F24117C4B1FE649286651ECE65381FFFFFFFFFFFFFFFF";
	}
}
