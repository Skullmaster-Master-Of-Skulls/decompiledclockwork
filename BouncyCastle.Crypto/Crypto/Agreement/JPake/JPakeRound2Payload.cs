using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Agreement.JPake
{
	// Token: 0x020002A5 RID: 677
	public class JPakeRound2Payload
	{
		// Token: 0x06001092 RID: 4242 RVA: 0x0004354C File Offset: 0x0004254C
		public JPakeRound2Payload(string participantId, BigInteger a, BigInteger[] knowledgeProofForX2s)
		{
			JPakeUtilities.ValidateNotNull(participantId, "participantId");
			JPakeUtilities.ValidateNotNull(a, "a");
			JPakeUtilities.ValidateNotNull(knowledgeProofForX2s, "knowledgeProofForX2s");
			this.participantId = participantId;
			this.a = a;
			this.knowledgeProofForX2s = new BigInteger[knowledgeProofForX2s.Length];
			knowledgeProofForX2s.CopyTo(this.knowledgeProofForX2s, 0);
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06001093 RID: 4243 RVA: 0x000435AC File Offset: 0x000425AC
		public virtual string ParticipantId
		{
			get
			{
				return this.participantId;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x000435C0 File Offset: 0x000425C0
		public virtual BigInteger A
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x000435D4 File Offset: 0x000425D4
		public virtual BigInteger[] KnowledgeProofForX2s
		{
			get
			{
				BigInteger[] array = new BigInteger[this.knowledgeProofForX2s.Length];
				Array.Copy(this.knowledgeProofForX2s, array, this.knowledgeProofForX2s.Length);
				return array;
			}
		}

		// Token: 0x04000A37 RID: 2615
		private readonly string participantId;

		// Token: 0x04000A38 RID: 2616
		private readonly BigInteger a;

		// Token: 0x04000A39 RID: 2617
		private readonly BigInteger[] knowledgeProofForX2s;
	}
}
