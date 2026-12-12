using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Agreement;
using Org.BouncyCastle.Crypto.Agreement.Kdf;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Security
{
	// Token: 0x020005F0 RID: 1520
	public sealed class AgreementUtilities
	{
		// Token: 0x06002FFD RID: 12285 RVA: 0x00101650 File Offset: 0x00100650
		private AgreementUtilities()
		{
		}

		// Token: 0x06002FFE RID: 12286 RVA: 0x00101664 File Offset: 0x00100664
		static AgreementUtilities()
		{
			AgreementUtilities.algorithms[X9ObjectIdentifiers.DHSinglePassCofactorDHSha1KdfScheme.Id] = "ECCDHWITHSHA1KDF";
			AgreementUtilities.algorithms[X9ObjectIdentifiers.DHSinglePassStdDHSha1KdfScheme.Id] = "ECDHWITHSHA1KDF";
			AgreementUtilities.algorithms[X9ObjectIdentifiers.MqvSinglePassSha1KdfScheme.Id] = "ECMQVWITHSHA1KDF";
		}

		// Token: 0x06002FFF RID: 12287 RVA: 0x001016C8 File Offset: 0x001006C8
		public static IBasicAgreement GetBasicAgreement(DerObjectIdentifier oid)
		{
			return AgreementUtilities.GetBasicAgreement(oid.Id);
		}

		// Token: 0x06003000 RID: 12288 RVA: 0x001016E0 File Offset: 0x001006E0
		public static IBasicAgreement GetBasicAgreement(string algorithm)
		{
			string text = Platform.ToUpperInvariant(algorithm);
			string text2 = (string)AgreementUtilities.algorithms[text];
			if (text2 == null)
			{
				text2 = text;
			}
			if (text2 == "DH" || text2 == "DIFFIEHELLMAN")
			{
				return new DHBasicAgreement();
			}
			if (text2 == "ECDH")
			{
				return new ECDHBasicAgreement();
			}
			if (text2 == "ECDHC" || text2 == "ECCDH")
			{
				return new ECDHCBasicAgreement();
			}
			if (text2 == "ECMQV")
			{
				return new ECMqvBasicAgreement();
			}
			throw new SecurityUtilityException("Basic Agreement " + algorithm + " not recognised.");
		}

		// Token: 0x06003001 RID: 12289 RVA: 0x00101788 File Offset: 0x00100788
		public static IBasicAgreement GetBasicAgreementWithKdf(DerObjectIdentifier oid, string wrapAlgorithm)
		{
			return AgreementUtilities.GetBasicAgreementWithKdf(oid.Id, wrapAlgorithm);
		}

		// Token: 0x06003002 RID: 12290 RVA: 0x001017A4 File Offset: 0x001007A4
		public static IBasicAgreement GetBasicAgreementWithKdf(string agreeAlgorithm, string wrapAlgorithm)
		{
			string text = Platform.ToUpperInvariant(agreeAlgorithm);
			string text2 = (string)AgreementUtilities.algorithms[text];
			if (text2 == null)
			{
				text2 = text;
			}
			if (text2 == "DHWITHSHA1KDF" || text2 == "ECDHWITHSHA1KDF")
			{
				return new ECDHWithKdfBasicAgreement(wrapAlgorithm, new ECDHKekGenerator(new Sha1Digest()));
			}
			if (text2 == "ECMQVWITHSHA1KDF")
			{
				return new ECMqvWithKdfBasicAgreement(wrapAlgorithm, new ECDHKekGenerator(new Sha1Digest()));
			}
			throw new SecurityUtilityException("Basic Agreement (with KDF) " + agreeAlgorithm + " not recognised.");
		}

		// Token: 0x06003003 RID: 12291 RVA: 0x0010182C File Offset: 0x0010082C
		public static string GetAlgorithmName(DerObjectIdentifier oid)
		{
			return (string)AgreementUtilities.algorithms[oid.Id];
		}

		// Token: 0x04001766 RID: 5990
		private static readonly IDictionary algorithms = Platform.CreateHashtable();
	}
}
