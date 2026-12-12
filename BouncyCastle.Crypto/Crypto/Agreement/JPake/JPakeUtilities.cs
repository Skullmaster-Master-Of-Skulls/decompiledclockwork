using System;
using System.Text;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Agreement.JPake
{
	// Token: 0x020002A7 RID: 679
	public abstract class JPakeUtilities
	{
		// Token: 0x06001099 RID: 4249 RVA: 0x00043650 File Offset: 0x00042650
		public static BigInteger GenerateX1(BigInteger q, SecureRandom random)
		{
			BigInteger zero = JPakeUtilities.Zero;
			BigInteger bigInteger = q.Subtract(JPakeUtilities.One);
			return BigIntegers.CreateRandomInRange(zero, bigInteger, random);
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x00043678 File Offset: 0x00042678
		public static BigInteger GenerateX2(BigInteger q, SecureRandom random)
		{
			BigInteger one = JPakeUtilities.One;
			BigInteger bigInteger = q.Subtract(JPakeUtilities.One);
			return BigIntegers.CreateRandomInRange(one, bigInteger, random);
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x000436A0 File Offset: 0x000426A0
		public static BigInteger CalculateS(char[] password)
		{
			return new BigInteger(Encoding.UTF8.GetBytes(password));
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x000436C0 File Offset: 0x000426C0
		public static BigInteger CalculateGx(BigInteger p, BigInteger g, BigInteger x)
		{
			return g.ModPow(x, p);
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x000436D8 File Offset: 0x000426D8
		public static BigInteger CalculateGA(BigInteger p, BigInteger gx1, BigInteger gx3, BigInteger gx4)
		{
			return gx1.Multiply(gx3).Multiply(gx4).Mod(p);
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x000436F8 File Offset: 0x000426F8
		public static BigInteger CalculateX2s(BigInteger q, BigInteger x2, BigInteger s)
		{
			return x2.Multiply(s).Mod(q);
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x00043714 File Offset: 0x00042714
		public static BigInteger CalculateA(BigInteger p, BigInteger q, BigInteger gA, BigInteger x2s)
		{
			return gA.ModPow(x2s, p);
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x0004372C File Offset: 0x0004272C
		public static BigInteger[] CalculateZeroKnowledgeProof(BigInteger p, BigInteger q, BigInteger g, BigInteger gx, BigInteger x, string participantId, IDigest digest, SecureRandom random)
		{
			BigInteger zero = JPakeUtilities.Zero;
			BigInteger bigInteger = q.Subtract(JPakeUtilities.One);
			BigInteger bigInteger2 = BigIntegers.CreateRandomInRange(zero, bigInteger, random);
			BigInteger bigInteger3 = g.ModPow(bigInteger2, p);
			BigInteger bigInteger4 = JPakeUtilities.CalculateHashForZeroKnowledgeProof(g, bigInteger3, gx, participantId, digest);
			return new BigInteger[]
			{
				bigInteger3,
				bigInteger2.Subtract(x.Multiply(bigInteger4)).Mod(q)
			};
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x00043794 File Offset: 0x00042794
		private static BigInteger CalculateHashForZeroKnowledgeProof(BigInteger g, BigInteger gr, BigInteger gx, string participantId, IDigest digest)
		{
			digest.Reset();
			JPakeUtilities.UpdateDigestIncludingSize(digest, g);
			JPakeUtilities.UpdateDigestIncludingSize(digest, gr);
			JPakeUtilities.UpdateDigestIncludingSize(digest, gx);
			JPakeUtilities.UpdateDigestIncludingSize(digest, participantId);
			byte[] array = DigestUtilities.DoFinal(digest);
			return new BigInteger(array);
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x000437D8 File Offset: 0x000427D8
		public static void ValidateGx4(BigInteger gx4)
		{
			if (gx4.Equals(JPakeUtilities.One))
			{
				throw new CryptoException("g^x validation failed.  g^x should not be 1.");
			}
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x00043800 File Offset: 0x00042800
		public static void ValidateGa(BigInteger ga)
		{
			if (ga.Equals(JPakeUtilities.One))
			{
				throw new CryptoException("ga is equal to 1.  It should not be.  The chances of this happening are on the order of 2^160 for a 160-bit q.  Try again.");
			}
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x00043828 File Offset: 0x00042828
		public static void ValidateZeroKnowledgeProof(BigInteger p, BigInteger q, BigInteger g, BigInteger gx, BigInteger[] zeroKnowledgeProof, string participantId, IDigest digest)
		{
			BigInteger bigInteger = zeroKnowledgeProof[0];
			BigInteger bigInteger2 = zeroKnowledgeProof[1];
			BigInteger bigInteger3 = JPakeUtilities.CalculateHashForZeroKnowledgeProof(g, bigInteger, gx, participantId, digest);
			if (gx.CompareTo(JPakeUtilities.Zero) != 1 || gx.CompareTo(p) != -1 || gx.ModPow(q, p).CompareTo(JPakeUtilities.One) != 0 || g.ModPow(bigInteger2, p).Multiply(gx.ModPow(bigInteger3, p)).Mod(p)
				.CompareTo(bigInteger) != 0)
			{
				throw new CryptoException("Zero-knowledge proof validation failed");
			}
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x000438A8 File Offset: 0x000428A8
		public static BigInteger CalculateKeyingMaterial(BigInteger p, BigInteger q, BigInteger gx4, BigInteger x2, BigInteger s, BigInteger B)
		{
			return gx4.ModPow(x2.Multiply(s).Negate().Mod(q), p).Multiply(B).ModPow(x2, p);
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x000438E0 File Offset: 0x000428E0
		public static void ValidateParticipantIdsDiffer(string participantId1, string participantId2)
		{
			if (participantId1.Equals(participantId2))
			{
				throw new CryptoException("Both participants are using the same participantId (" + participantId1 + "). This is not allowed. Each participant must use a unique participantId.");
			}
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x0004390C File Offset: 0x0004290C
		public static void ValidateParticipantIdsEqual(string expectedParticipantId, string actualParticipantId)
		{
			if (!expectedParticipantId.Equals(actualParticipantId))
			{
				throw new CryptoException(string.Concat(new string[] { "Received payload from incorrect partner (", actualParticipantId, "). Expected to receive payload from ", expectedParticipantId, "." }));
			}
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x00043958 File Offset: 0x00042958
		public static void ValidateNotNull(object obj, string description)
		{
			if (obj == null)
			{
				throw new ArgumentNullException(description);
			}
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x00043970 File Offset: 0x00042970
		public static BigInteger CalculateMacTag(string participantId, string partnerParticipantId, BigInteger gx1, BigInteger gx2, BigInteger gx3, BigInteger gx4, BigInteger keyingMaterial, IDigest digest)
		{
			byte[] array = JPakeUtilities.CalculateMacKey(keyingMaterial, digest);
			HMac hmac = new HMac(digest);
			hmac.Init(new KeyParameter(array));
			Arrays.Fill(array, 0);
			JPakeUtilities.UpdateMac(hmac, "KC_1_U");
			JPakeUtilities.UpdateMac(hmac, participantId);
			JPakeUtilities.UpdateMac(hmac, partnerParticipantId);
			JPakeUtilities.UpdateMac(hmac, gx1);
			JPakeUtilities.UpdateMac(hmac, gx2);
			JPakeUtilities.UpdateMac(hmac, gx3);
			JPakeUtilities.UpdateMac(hmac, gx4);
			byte[] array2 = MacUtilities.DoFinal(hmac);
			return new BigInteger(array2);
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x000439E8 File Offset: 0x000429E8
		private static byte[] CalculateMacKey(BigInteger keyingMaterial, IDigest digest)
		{
			digest.Reset();
			JPakeUtilities.UpdateDigest(digest, keyingMaterial);
			JPakeUtilities.UpdateDigest(digest, "JPAKE_KC");
			return DigestUtilities.DoFinal(digest);
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x00043A14 File Offset: 0x00042A14
		public static void ValidateMacTag(string participantId, string partnerParticipantId, BigInteger gx1, BigInteger gx2, BigInteger gx3, BigInteger gx4, BigInteger keyingMaterial, IDigest digest, BigInteger partnerMacTag)
		{
			BigInteger bigInteger = JPakeUtilities.CalculateMacTag(partnerParticipantId, participantId, gx3, gx4, gx1, gx2, keyingMaterial, digest);
			if (!bigInteger.Equals(partnerMacTag))
			{
				throw new CryptoException("Partner MacTag validation failed. Therefore, the password, MAC, or digest algorithm of each participant does not match.");
			}
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x00043A48 File Offset: 0x00042A48
		private static void UpdateDigest(IDigest digest, BigInteger bigInteger)
		{
			JPakeUtilities.UpdateDigest(digest, BigIntegers.AsUnsignedByteArray(bigInteger));
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x00043A64 File Offset: 0x00042A64
		private static void UpdateDigest(IDigest digest, string str)
		{
			JPakeUtilities.UpdateDigest(digest, Encoding.UTF8.GetBytes(str));
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x00043A84 File Offset: 0x00042A84
		private static void UpdateDigest(IDigest digest, byte[] bytes)
		{
			digest.BlockUpdate(bytes, 0, bytes.Length);
			Arrays.Fill(bytes, 0);
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x00043AA4 File Offset: 0x00042AA4
		private static void UpdateDigestIncludingSize(IDigest digest, BigInteger bigInteger)
		{
			JPakeUtilities.UpdateDigestIncludingSize(digest, BigIntegers.AsUnsignedByteArray(bigInteger));
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x00043AC0 File Offset: 0x00042AC0
		private static void UpdateDigestIncludingSize(IDigest digest, string str)
		{
			JPakeUtilities.UpdateDigestIncludingSize(digest, Encoding.UTF8.GetBytes(str));
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x00043AE0 File Offset: 0x00042AE0
		private static void UpdateDigestIncludingSize(IDigest digest, byte[] bytes)
		{
			digest.BlockUpdate(JPakeUtilities.IntToByteArray(bytes.Length), 0, 4);
			digest.BlockUpdate(bytes, 0, bytes.Length);
			Arrays.Fill(bytes, 0);
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x00043B10 File Offset: 0x00042B10
		private static void UpdateMac(IMac mac, BigInteger bigInteger)
		{
			JPakeUtilities.UpdateMac(mac, BigIntegers.AsUnsignedByteArray(bigInteger));
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x00043B2C File Offset: 0x00042B2C
		private static void UpdateMac(IMac mac, string str)
		{
			JPakeUtilities.UpdateMac(mac, Encoding.UTF8.GetBytes(str));
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x00043B4C File Offset: 0x00042B4C
		private static void UpdateMac(IMac mac, byte[] bytes)
		{
			mac.BlockUpdate(bytes, 0, bytes.Length);
			Arrays.Fill(bytes, 0);
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x00043B6C File Offset: 0x00042B6C
		private static byte[] IntToByteArray(int value)
		{
			return Pack.UInt32_To_BE((uint)value);
		}

		// Token: 0x04000A3C RID: 2620
		public static readonly BigInteger Zero = BigInteger.Zero;

		// Token: 0x04000A3D RID: 2621
		public static readonly BigInteger One = BigInteger.One;
	}
}
