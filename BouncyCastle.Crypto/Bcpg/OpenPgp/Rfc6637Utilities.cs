using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005B4 RID: 1460
	public sealed class Rfc6637Utilities
	{
		// Token: 0x06002E1E RID: 11806 RVA: 0x000F30C0 File Offset: 0x000F20C0
		private Rfc6637Utilities()
		{
		}

		// Token: 0x06002E1F RID: 11807 RVA: 0x000F30D4 File Offset: 0x000F20D4
		public static string GetAgreementAlgorithm(PublicKeyPacket pubKeyData)
		{
			ECDHPublicBcpgKey ecdhpublicBcpgKey = (ECDHPublicBcpgKey)pubKeyData.Key;
			switch (ecdhpublicBcpgKey.HashAlgorithm)
			{
			case HashAlgorithmTag.Sha256:
				return "ECCDHwithSHA256CKDF";
			case HashAlgorithmTag.Sha384:
				return "ECCDHwithSHA384CKDF";
			case HashAlgorithmTag.Sha512:
				return "ECCDHwithSHA512CKDF";
			default:
				throw new ArgumentException("Unknown hash algorithm specified: " + ecdhpublicBcpgKey.HashAlgorithm);
			}
		}

		// Token: 0x06002E20 RID: 11808 RVA: 0x000F3138 File Offset: 0x000F2138
		public static DerObjectIdentifier GetKeyEncryptionOID(SymmetricKeyAlgorithmTag algID)
		{
			switch (algID)
			{
			case SymmetricKeyAlgorithmTag.Aes128:
				return NistObjectIdentifiers.IdAes128Wrap;
			case SymmetricKeyAlgorithmTag.Aes192:
				return NistObjectIdentifiers.IdAes192Wrap;
			case SymmetricKeyAlgorithmTag.Aes256:
				return NistObjectIdentifiers.IdAes256Wrap;
			default:
				throw new PgpException("unknown symmetric algorithm ID: " + algID);
			}
		}

		// Token: 0x06002E21 RID: 11809 RVA: 0x000F3184 File Offset: 0x000F2184
		public static int GetKeyLength(SymmetricKeyAlgorithmTag algID)
		{
			switch (algID)
			{
			case SymmetricKeyAlgorithmTag.Aes128:
				return 16;
			case SymmetricKeyAlgorithmTag.Aes192:
				return 24;
			case SymmetricKeyAlgorithmTag.Aes256:
				return 32;
			default:
				throw new PgpException("unknown symmetric algorithm ID: " + algID);
			}
		}

		// Token: 0x06002E22 RID: 11810 RVA: 0x000F31C8 File Offset: 0x000F21C8
		public static byte[] CreateKey(PublicKeyPacket pubKeyData, ECPoint s)
		{
			byte[] array = Rfc6637Utilities.CreateUserKeyingMaterial(pubKeyData);
			ECDHPublicBcpgKey ecdhpublicBcpgKey = (ECDHPublicBcpgKey)pubKeyData.Key;
			return Rfc6637Utilities.Kdf(ecdhpublicBcpgKey.HashAlgorithm, s, Rfc6637Utilities.GetKeyLength(ecdhpublicBcpgKey.SymmetricKeyAlgorithm), array);
		}

		// Token: 0x06002E23 RID: 11811 RVA: 0x000F3200 File Offset: 0x000F2200
		public static byte[] CreateUserKeyingMaterial(PublicKeyPacket pubKeyData)
		{
			MemoryStream memoryStream = new MemoryStream();
			ECDHPublicBcpgKey ecdhpublicBcpgKey = (ECDHPublicBcpgKey)pubKeyData.Key;
			byte[] encoded = ecdhpublicBcpgKey.CurveOid.GetEncoded();
			memoryStream.Write(encoded, 1, encoded.Length - 1);
			memoryStream.WriteByte((byte)pubKeyData.Algorithm);
			memoryStream.WriteByte(3);
			memoryStream.WriteByte(1);
			memoryStream.WriteByte((byte)ecdhpublicBcpgKey.HashAlgorithm);
			memoryStream.WriteByte((byte)ecdhpublicBcpgKey.SymmetricKeyAlgorithm);
			memoryStream.Write(Rfc6637Utilities.ANONYMOUS_SENDER, 0, Rfc6637Utilities.ANONYMOUS_SENDER.Length);
			byte[] array = PgpPublicKey.CalculateFingerprint(pubKeyData);
			memoryStream.Write(array, 0, array.Length);
			return memoryStream.ToArray();
		}

		// Token: 0x06002E24 RID: 11812 RVA: 0x000F3298 File Offset: 0x000F2298
		private static byte[] Kdf(HashAlgorithmTag digestAlg, ECPoint s, int keyLen, byte[] parameters)
		{
			byte[] encoded = s.XCoord.GetEncoded();
			string digestName = PgpUtilities.GetDigestName(digestAlg);
			IDigest digest = DigestUtilities.GetDigest(digestName);
			digest.Update(0);
			digest.Update(0);
			digest.Update(0);
			digest.Update(1);
			digest.BlockUpdate(encoded, 0, encoded.Length);
			digest.BlockUpdate(parameters, 0, parameters.Length);
			byte[] array = DigestUtilities.DoFinal(digest);
			return Arrays.CopyOfRange(array, 0, keyLen);
		}

		// Token: 0x040016D8 RID: 5848
		private static readonly byte[] ANONYMOUS_SENDER = Hex.Decode("416E6F6E796D6F75732053656E64657220202020");
	}
}
