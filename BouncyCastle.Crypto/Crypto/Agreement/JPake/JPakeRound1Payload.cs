using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Agreement.JPake
{
	// Token: 0x020002A4 RID: 676
	public class JPakeRound1Payload
	{
		// Token: 0x0600108C RID: 4236 RVA: 0x0004340C File Offset: 0x0004240C
		public JPakeRound1Payload(string participantId, BigInteger gx1, BigInteger gx2, BigInteger[] knowledgeProofForX1, BigInteger[] knowledgeProofForX2)
		{
			JPakeUtilities.ValidateNotNull(participantId, "participantId");
			JPakeUtilities.ValidateNotNull(gx1, "gx1");
			JPakeUtilities.ValidateNotNull(gx2, "gx2");
			JPakeUtilities.ValidateNotNull(knowledgeProofForX1, "knowledgeProofForX1");
			JPakeUtilities.ValidateNotNull(knowledgeProofForX2, "knowledgeProofForX2");
			this.participantId = participantId;
			this.gx1 = gx1;
			this.gx2 = gx2;
			this.knowledgeProofForX1 = new BigInteger[knowledgeProofForX1.Length];
			Array.Copy(knowledgeProofForX1, this.knowledgeProofForX1, knowledgeProofForX1.Length);
			this.knowledgeProofForX2 = new BigInteger[knowledgeProofForX2.Length];
			Array.Copy(knowledgeProofForX2, this.knowledgeProofForX2, knowledgeProofForX2.Length);
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x0600108D RID: 4237 RVA: 0x000434B0 File Offset: 0x000424B0
		public virtual string ParticipantId
		{
			get
			{
				return this.participantId;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x000434C4 File Offset: 0x000424C4
		public virtual BigInteger Gx1
		{
			get
			{
				return this.gx1;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x0600108F RID: 4239 RVA: 0x000434D8 File Offset: 0x000424D8
		public virtual BigInteger Gx2
		{
			get
			{
				return this.gx2;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x000434EC File Offset: 0x000424EC
		public virtual BigInteger[] KnowledgeProofForX1
		{
			get
			{
				BigInteger[] array = new BigInteger[this.knowledgeProofForX1.Length];
				Array.Copy(this.knowledgeProofForX1, array, this.knowledgeProofForX1.Length);
				return array;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06001091 RID: 4241 RVA: 0x0004351C File Offset: 0x0004251C
		public virtual BigInteger[] KnowledgeProofForX2
		{
			get
			{
				BigInteger[] array = new BigInteger[this.knowledgeProofForX2.Length];
				Array.Copy(this.knowledgeProofForX2, array, this.knowledgeProofForX2.Length);
				return array;
			}
		}

		// Token: 0x04000A32 RID: 2610
		private readonly string participantId;

		// Token: 0x04000A33 RID: 2611
		private readonly BigInteger gx1;

		// Token: 0x04000A34 RID: 2612
		private readonly BigInteger gx2;

		// Token: 0x04000A35 RID: 2613
		private readonly BigInteger[] knowledgeProofForX1;

		// Token: 0x04000A36 RID: 2614
		private readonly BigInteger[] knowledgeProofForX2;
	}
}
