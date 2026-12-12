using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003CC RID: 972
	public class RC5Parameters : KeyParameter
	{
		// Token: 0x06001A0A RID: 6666 RVA: 0x0008F190 File Offset: 0x0008E190
		public RC5Parameters(byte[] key, int rounds)
			: base(key)
		{
			if (key.Length > 255)
			{
				throw new ArgumentException("RC5 key length can be no greater than 255");
			}
			this.rounds = rounds;
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06001A0B RID: 6667 RVA: 0x0008F1C0 File Offset: 0x0008E1C0
		public int Rounds
		{
			get
			{
				return this.rounds;
			}
		}

		// Token: 0x04000FD1 RID: 4049
		private readonly int rounds;
	}
}
