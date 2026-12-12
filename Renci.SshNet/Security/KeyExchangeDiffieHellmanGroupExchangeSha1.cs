using System;

namespace Renci.SshNet.Security
{
	/// <summary>
	/// Represents "diffie-hellman-group-exchange-sha1" algorithm implementation.
	/// </summary>
	// Token: 0x02000073 RID: 115
	public class KeyExchangeDiffieHellmanGroupExchangeSha1 : KeyExchangeDiffieHellmanGroupExchangeShaBase
	{
		/// <summary>
		/// Gets algorithm name.
		/// </summary>
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00014DF9 File Offset: 0x00012FF9
		public override string Name
		{
			get
			{
				return "diffie-hellman-group-exchange-sha1";
			}
		}
	}
}
