using System;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Agreement.JPake
{
	// Token: 0x020002A1 RID: 673
	public class JPakeParticipant
	{
		// Token: 0x06001079 RID: 4217 RVA: 0x00042AC8 File Offset: 0x00041AC8
		public JPakeParticipant(string participantId, char[] password)
			: this(participantId, password, JPakePrimeOrderGroups.NIST_3072)
		{
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x00042AE4 File Offset: 0x00041AE4
		public JPakeParticipant(string participantId, char[] password, JPakePrimeOrderGroup group)
			: this(participantId, password, group, new Sha256Digest(), new SecureRandom())
		{
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x00042B04 File Offset: 0x00041B04
		public JPakeParticipant(string participantId, char[] password, JPakePrimeOrderGroup group, IDigest digest, SecureRandom random)
		{
			JPakeUtilities.ValidateNotNull(participantId, "participantId");
			JPakeUtilities.ValidateNotNull(password, "password");
			JPakeUtilities.ValidateNotNull(group, "p");
			JPakeUtilities.ValidateNotNull(digest, "digest");
			JPakeUtilities.ValidateNotNull(random, "random");
			if (password.Length == 0)
			{
				throw new ArgumentException("Password must not be empty.");
			}
			this.participantId = participantId;
			this.password = new char[password.Length];
			Array.Copy(password, this.password, password.Length);
			this.p = group.P;
			this.q = group.Q;
			this.g = group.G;
			this.digest = digest;
			this.random = random;
			this.state = JPakeParticipant.STATE_INITIALIZED;
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x0600107C RID: 4220 RVA: 0x00042BC4 File Offset: 0x00041BC4
		public virtual int State
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x00042BD8 File Offset: 0x00041BD8
		public virtual JPakeRound1Payload CreateRound1PayloadToSend()
		{
			if (this.state >= JPakeParticipant.STATE_ROUND_1_CREATED)
			{
				throw new InvalidOperationException("Round 1 payload already created for " + this.participantId);
			}
			this.x1 = JPakeUtilities.GenerateX1(this.q, this.random);
			this.x2 = JPakeUtilities.GenerateX2(this.q, this.random);
			this.gx1 = JPakeUtilities.CalculateGx(this.p, this.g, this.x1);
			this.gx2 = JPakeUtilities.CalculateGx(this.p, this.g, this.x2);
			BigInteger[] array = JPakeUtilities.CalculateZeroKnowledgeProof(this.p, this.q, this.g, this.gx1, this.x1, this.participantId, this.digest, this.random);
			BigInteger[] array2 = JPakeUtilities.CalculateZeroKnowledgeProof(this.p, this.q, this.g, this.gx2, this.x2, this.participantId, this.digest, this.random);
			this.state = JPakeParticipant.STATE_ROUND_1_CREATED;
			return new JPakeRound1Payload(this.participantId, this.gx1, this.gx2, array, array2);
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x00042D00 File Offset: 0x00041D00
		public virtual void ValidateRound1PayloadReceived(JPakeRound1Payload round1PayloadReceived)
		{
			if (this.state >= JPakeParticipant.STATE_ROUND_1_VALIDATED)
			{
				throw new InvalidOperationException("Validation already attempted for round 1 payload for " + this.participantId);
			}
			this.partnerParticipantId = round1PayloadReceived.ParticipantId;
			this.gx3 = round1PayloadReceived.Gx1;
			this.gx4 = round1PayloadReceived.Gx2;
			BigInteger[] knowledgeProofForX = round1PayloadReceived.KnowledgeProofForX1;
			BigInteger[] knowledgeProofForX2 = round1PayloadReceived.KnowledgeProofForX2;
			JPakeUtilities.ValidateParticipantIdsDiffer(this.participantId, round1PayloadReceived.ParticipantId);
			JPakeUtilities.ValidateGx4(this.gx4);
			JPakeUtilities.ValidateZeroKnowledgeProof(this.p, this.q, this.g, this.gx3, knowledgeProofForX, round1PayloadReceived.ParticipantId, this.digest);
			JPakeUtilities.ValidateZeroKnowledgeProof(this.p, this.q, this.g, this.gx4, knowledgeProofForX2, round1PayloadReceived.ParticipantId, this.digest);
			this.state = JPakeParticipant.STATE_ROUND_1_VALIDATED;
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x00042DE0 File Offset: 0x00041DE0
		public virtual JPakeRound2Payload CreateRound2PayloadToSend()
		{
			if (this.state >= JPakeParticipant.STATE_ROUND_2_CREATED)
			{
				throw new InvalidOperationException("Round 2 payload already created for " + this.participantId);
			}
			if (this.state < JPakeParticipant.STATE_ROUND_1_VALIDATED)
			{
				throw new InvalidOperationException("Round 1 payload must be validated prior to creating round 2 payload for " + this.participantId);
			}
			BigInteger bigInteger = JPakeUtilities.CalculateGA(this.p, this.gx1, this.gx3, this.gx4);
			BigInteger bigInteger2 = JPakeUtilities.CalculateS(this.password);
			BigInteger bigInteger3 = JPakeUtilities.CalculateX2s(this.q, this.x2, bigInteger2);
			BigInteger bigInteger4 = JPakeUtilities.CalculateA(this.p, this.q, bigInteger, bigInteger3);
			BigInteger[] array = JPakeUtilities.CalculateZeroKnowledgeProof(this.p, this.q, bigInteger, bigInteger4, bigInteger3, this.participantId, this.digest, this.random);
			this.state = JPakeParticipant.STATE_ROUND_2_CREATED;
			return new JPakeRound2Payload(this.participantId, bigInteger4, array);
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x00042EC8 File Offset: 0x00041EC8
		public virtual void ValidateRound2PayloadReceived(JPakeRound2Payload round2PayloadReceived)
		{
			if (this.state >= JPakeParticipant.STATE_ROUND_2_VALIDATED)
			{
				throw new InvalidOperationException("Validation already attempted for round 2 payload for " + this.participantId);
			}
			if (this.state < JPakeParticipant.STATE_ROUND_1_VALIDATED)
			{
				throw new InvalidOperationException("Round 1 payload must be validated prior to validation round 2 payload for " + this.participantId);
			}
			BigInteger bigInteger = JPakeUtilities.CalculateGA(this.p, this.gx3, this.gx1, this.gx2);
			this.b = round2PayloadReceived.A;
			BigInteger[] knowledgeProofForX2s = round2PayloadReceived.KnowledgeProofForX2s;
			JPakeUtilities.ValidateParticipantIdsDiffer(this.participantId, round2PayloadReceived.ParticipantId);
			JPakeUtilities.ValidateParticipantIdsEqual(this.partnerParticipantId, round2PayloadReceived.ParticipantId);
			JPakeUtilities.ValidateGa(bigInteger);
			JPakeUtilities.ValidateZeroKnowledgeProof(this.p, this.q, bigInteger, this.b, knowledgeProofForX2s, round2PayloadReceived.ParticipantId, this.digest);
			this.state = JPakeParticipant.STATE_ROUND_2_VALIDATED;
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x00042FA4 File Offset: 0x00041FA4
		public virtual BigInteger CalculateKeyingMaterial()
		{
			if (this.state >= JPakeParticipant.STATE_KEY_CALCULATED)
			{
				throw new InvalidOperationException("Key already calculated for " + this.participantId);
			}
			if (this.state < JPakeParticipant.STATE_ROUND_2_VALIDATED)
			{
				throw new InvalidOperationException("Round 2 payload must be validated prior to creating key for " + this.participantId);
			}
			BigInteger bigInteger = JPakeUtilities.CalculateS(this.password);
			Array.Clear(this.password, 0, this.password.Length);
			this.password = null;
			BigInteger bigInteger2 = JPakeUtilities.CalculateKeyingMaterial(this.p, this.q, this.gx4, this.x2, bigInteger, this.b);
			this.x1 = null;
			this.x2 = null;
			this.b = null;
			this.state = JPakeParticipant.STATE_KEY_CALCULATED;
			return bigInteger2;
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x00043064 File Offset: 0x00042064
		public virtual JPakeRound3Payload CreateRound3PayloadToSend(BigInteger keyingMaterial)
		{
			if (this.state >= JPakeParticipant.STATE_ROUND_3_CREATED)
			{
				throw new InvalidOperationException("Round 3 payload already created for " + this.participantId);
			}
			if (this.state < JPakeParticipant.STATE_KEY_CALCULATED)
			{
				throw new InvalidOperationException("Keying material must be calculated prior to creating round 3 payload for " + this.participantId);
			}
			BigInteger bigInteger = JPakeUtilities.CalculateMacTag(this.participantId, this.partnerParticipantId, this.gx1, this.gx2, this.gx3, this.gx4, keyingMaterial, this.digest);
			this.state = JPakeParticipant.STATE_ROUND_3_CREATED;
			return new JPakeRound3Payload(this.participantId, bigInteger);
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x00043100 File Offset: 0x00042100
		public virtual void ValidateRound3PayloadReceived(JPakeRound3Payload round3PayloadReceived, BigInteger keyingMaterial)
		{
			if (this.state >= JPakeParticipant.STATE_ROUND_3_VALIDATED)
			{
				throw new InvalidOperationException("Validation already attempted for round 3 payload for " + this.participantId);
			}
			if (this.state < JPakeParticipant.STATE_KEY_CALCULATED)
			{
				throw new InvalidOperationException("Keying material must be calculated prior to validating round 3 payload for " + this.participantId);
			}
			JPakeUtilities.ValidateParticipantIdsDiffer(this.participantId, round3PayloadReceived.ParticipantId);
			JPakeUtilities.ValidateParticipantIdsEqual(this.partnerParticipantId, round3PayloadReceived.ParticipantId);
			JPakeUtilities.ValidateMacTag(this.participantId, this.partnerParticipantId, this.gx1, this.gx2, this.gx3, this.gx4, keyingMaterial, this.digest, round3PayloadReceived.MacTag);
			this.gx1 = null;
			this.gx2 = null;
			this.gx3 = null;
			this.gx4 = null;
			this.state = JPakeParticipant.STATE_ROUND_3_VALIDATED;
		}

		// Token: 0x04000A14 RID: 2580
		public static readonly int STATE_INITIALIZED = 0;

		// Token: 0x04000A15 RID: 2581
		public static readonly int STATE_ROUND_1_CREATED = 10;

		// Token: 0x04000A16 RID: 2582
		public static readonly int STATE_ROUND_1_VALIDATED = 20;

		// Token: 0x04000A17 RID: 2583
		public static readonly int STATE_ROUND_2_CREATED = 30;

		// Token: 0x04000A18 RID: 2584
		public static readonly int STATE_ROUND_2_VALIDATED = 40;

		// Token: 0x04000A19 RID: 2585
		public static readonly int STATE_KEY_CALCULATED = 50;

		// Token: 0x04000A1A RID: 2586
		public static readonly int STATE_ROUND_3_CREATED = 60;

		// Token: 0x04000A1B RID: 2587
		public static readonly int STATE_ROUND_3_VALIDATED = 70;

		// Token: 0x04000A1C RID: 2588
		private string participantId;

		// Token: 0x04000A1D RID: 2589
		private char[] password;

		// Token: 0x04000A1E RID: 2590
		private IDigest digest;

		// Token: 0x04000A1F RID: 2591
		private readonly SecureRandom random;

		// Token: 0x04000A20 RID: 2592
		private readonly BigInteger p;

		// Token: 0x04000A21 RID: 2593
		private readonly BigInteger q;

		// Token: 0x04000A22 RID: 2594
		private readonly BigInteger g;

		// Token: 0x04000A23 RID: 2595
		private string partnerParticipantId;

		// Token: 0x04000A24 RID: 2596
		private BigInteger x1;

		// Token: 0x04000A25 RID: 2597
		private BigInteger x2;

		// Token: 0x04000A26 RID: 2598
		private BigInteger gx1;

		// Token: 0x04000A27 RID: 2599
		private BigInteger gx2;

		// Token: 0x04000A28 RID: 2600
		private BigInteger gx3;

		// Token: 0x04000A29 RID: 2601
		private BigInteger gx4;

		// Token: 0x04000A2A RID: 2602
		private BigInteger b;

		// Token: 0x04000A2B RID: 2603
		private int state;
	}
}
