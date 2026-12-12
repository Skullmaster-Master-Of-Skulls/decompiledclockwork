using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Agreement.JPake
{
	// Token: 0x020002A6 RID: 678
	public class JPakeRound3Payload
	{
		// Token: 0x06001096 RID: 4246 RVA: 0x00043604 File Offset: 0x00042604
		public JPakeRound3Payload(string participantId, BigInteger magTag)
		{
			this.participantId = participantId;
			this.macTag = magTag;
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06001097 RID: 4247 RVA: 0x00043628 File Offset: 0x00042628
		public virtual string ParticipantId
		{
			get
			{
				return this.participantId;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06001098 RID: 4248 RVA: 0x0004363C File Offset: 0x0004263C
		public virtual BigInteger MacTag
		{
			get
			{
				return this.macTag;
			}
		}

		// Token: 0x04000A3A RID: 2618
		private readonly string participantId;

		// Token: 0x04000A3B RID: 2619
		private readonly BigInteger macTag;
	}
}
