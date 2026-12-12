using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.CryptoPro;
using Org.BouncyCastle.Asn1.Kisa;
using Org.BouncyCastle.Asn1.Misc;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Ntt;
using Org.BouncyCastle.Asn1.Oiw;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Security
{
	// Token: 0x020005FE RID: 1534
	public sealed class ParameterUtilities
	{
		// Token: 0x0600304F RID: 12367 RVA: 0x00104C7C File Offset: 0x00103C7C
		private ParameterUtilities()
		{
		}

		// Token: 0x06003050 RID: 12368 RVA: 0x00104C90 File Offset: 0x00103C90
		static ParameterUtilities()
		{
			ParameterUtilities.AddAlgorithm("AES", new object[] { "AESWRAP" });
			ParameterUtilities.AddAlgorithm("AES128", new object[]
			{
				"2.16.840.1.101.3.4.2",
				NistObjectIdentifiers.IdAes128Cbc,
				NistObjectIdentifiers.IdAes128Cfb,
				NistObjectIdentifiers.IdAes128Ecb,
				NistObjectIdentifiers.IdAes128Ofb,
				NistObjectIdentifiers.IdAes128Wrap
			});
			ParameterUtilities.AddAlgorithm("AES192", new object[]
			{
				"2.16.840.1.101.3.4.22",
				NistObjectIdentifiers.IdAes192Cbc,
				NistObjectIdentifiers.IdAes192Cfb,
				NistObjectIdentifiers.IdAes192Ecb,
				NistObjectIdentifiers.IdAes192Ofb,
				NistObjectIdentifiers.IdAes192Wrap
			});
			ParameterUtilities.AddAlgorithm("AES256", new object[]
			{
				"2.16.840.1.101.3.4.42",
				NistObjectIdentifiers.IdAes256Cbc,
				NistObjectIdentifiers.IdAes256Cfb,
				NistObjectIdentifiers.IdAes256Ecb,
				NistObjectIdentifiers.IdAes256Ofb,
				NistObjectIdentifiers.IdAes256Wrap
			});
			ParameterUtilities.AddAlgorithm("BLOWFISH", new object[] { "1.3.6.1.4.1.3029.1.2" });
			ParameterUtilities.AddAlgorithm("CAMELLIA", new object[] { "CAMELLIAWRAP" });
			ParameterUtilities.AddAlgorithm("CAMELLIA128", new object[]
			{
				NttObjectIdentifiers.IdCamellia128Cbc,
				NttObjectIdentifiers.IdCamellia128Wrap
			});
			ParameterUtilities.AddAlgorithm("CAMELLIA192", new object[]
			{
				NttObjectIdentifiers.IdCamellia192Cbc,
				NttObjectIdentifiers.IdCamellia192Wrap
			});
			ParameterUtilities.AddAlgorithm("CAMELLIA256", new object[]
			{
				NttObjectIdentifiers.IdCamellia256Cbc,
				NttObjectIdentifiers.IdCamellia256Wrap
			});
			ParameterUtilities.AddAlgorithm("CAST5", new object[] { "1.2.840.113533.7.66.10" });
			ParameterUtilities.AddAlgorithm("CAST6", new object[0]);
			ParameterUtilities.AddAlgorithm("DES", new object[]
			{
				OiwObjectIdentifiers.DesCbc,
				OiwObjectIdentifiers.DesCfb,
				OiwObjectIdentifiers.DesEcb,
				OiwObjectIdentifiers.DesOfb
			});
			ParameterUtilities.AddAlgorithm("DESEDE", new object[]
			{
				"DESEDEWRAP",
				"TDEA",
				OiwObjectIdentifiers.DesEde,
				PkcsObjectIdentifiers.IdAlgCms3DesWrap
			});
			ParameterUtilities.AddAlgorithm("DESEDE3", new object[] { PkcsObjectIdentifiers.DesEde3Cbc });
			ParameterUtilities.AddAlgorithm("GOST28147", new object[]
			{
				"GOST",
				"GOST-28147",
				CryptoProObjectIdentifiers.GostR28147Cbc
			});
			ParameterUtilities.AddAlgorithm("HC128", new object[0]);
			ParameterUtilities.AddAlgorithm("HC256", new object[0]);
			ParameterUtilities.AddAlgorithm("IDEA", new object[] { "1.3.6.1.4.1.188.7.1.1.2" });
			ParameterUtilities.AddAlgorithm("NOEKEON", new object[0]);
			ParameterUtilities.AddAlgorithm("RC2", new object[]
			{
				PkcsObjectIdentifiers.RC2Cbc,
				PkcsObjectIdentifiers.IdAlgCmsRC2Wrap
			});
			ParameterUtilities.AddAlgorithm("RC4", new object[] { "ARC4", "1.2.840.113549.3.4" });
			ParameterUtilities.AddAlgorithm("RC5", new object[] { "RC5-32" });
			ParameterUtilities.AddAlgorithm("RC5-64", new object[0]);
			ParameterUtilities.AddAlgorithm("RC6", new object[0]);
			ParameterUtilities.AddAlgorithm("RIJNDAEL", new object[0]);
			ParameterUtilities.AddAlgorithm("SALSA20", new object[0]);
			ParameterUtilities.AddAlgorithm("SEED", new object[]
			{
				KisaObjectIdentifiers.IdNpkiAppCmsSeedWrap,
				KisaObjectIdentifiers.IdSeedCbc
			});
			ParameterUtilities.AddAlgorithm("SERPENT", new object[0]);
			ParameterUtilities.AddAlgorithm("SKIPJACK", new object[0]);
			ParameterUtilities.AddAlgorithm("TEA", new object[0]);
			ParameterUtilities.AddAlgorithm("THREEFISH-256", new object[0]);
			ParameterUtilities.AddAlgorithm("THREEFISH-512", new object[0]);
			ParameterUtilities.AddAlgorithm("THREEFISH-1024", new object[0]);
			ParameterUtilities.AddAlgorithm("TNEPRES", new object[0]);
			ParameterUtilities.AddAlgorithm("TWOFISH", new object[0]);
			ParameterUtilities.AddAlgorithm("VMPC", new object[0]);
			ParameterUtilities.AddAlgorithm("VMPC-KSA3", new object[0]);
			ParameterUtilities.AddAlgorithm("XTEA", new object[0]);
			ParameterUtilities.AddBasicIVSizeEntries(8, new string[] { "BLOWFISH", "DES", "DESEDE", "DESEDE3" });
			ParameterUtilities.AddBasicIVSizeEntries(16, new string[] { "AES", "AES128", "AES192", "AES256", "CAMELLIA", "CAMELLIA128", "CAMELLIA192", "CAMELLIA256", "NOEKEON", "SEED" });
		}

		// Token: 0x06003051 RID: 12369 RVA: 0x00105148 File Offset: 0x00104148
		private static void AddAlgorithm(string canonicalName, params object[] aliases)
		{
			ParameterUtilities.algorithms[canonicalName] = canonicalName;
			foreach (object obj in aliases)
			{
				ParameterUtilities.algorithms[obj.ToString()] = canonicalName;
			}
		}

		// Token: 0x06003052 RID: 12370 RVA: 0x00105188 File Offset: 0x00104188
		private static void AddBasicIVSizeEntries(int size, params string[] algorithms)
		{
			foreach (string text in algorithms)
			{
				ParameterUtilities.basicIVSizes.Add(text, size);
			}
		}

		// Token: 0x06003053 RID: 12371 RVA: 0x001051BC File Offset: 0x001041BC
		public static string GetCanonicalAlgorithmName(string algorithm)
		{
			return (string)ParameterUtilities.algorithms[Platform.ToUpperInvariant(algorithm)];
		}

		// Token: 0x06003054 RID: 12372 RVA: 0x001051E0 File Offset: 0x001041E0
		public static KeyParameter CreateKeyParameter(DerObjectIdentifier algOid, byte[] keyBytes)
		{
			return ParameterUtilities.CreateKeyParameter(algOid.Id, keyBytes, 0, keyBytes.Length);
		}

		// Token: 0x06003055 RID: 12373 RVA: 0x00105200 File Offset: 0x00104200
		public static KeyParameter CreateKeyParameter(string algorithm, byte[] keyBytes)
		{
			return ParameterUtilities.CreateKeyParameter(algorithm, keyBytes, 0, keyBytes.Length);
		}

		// Token: 0x06003056 RID: 12374 RVA: 0x00105218 File Offset: 0x00104218
		public static KeyParameter CreateKeyParameter(DerObjectIdentifier algOid, byte[] keyBytes, int offset, int length)
		{
			return ParameterUtilities.CreateKeyParameter(algOid.Id, keyBytes, offset, length);
		}

		// Token: 0x06003057 RID: 12375 RVA: 0x00105234 File Offset: 0x00104234
		public static KeyParameter CreateKeyParameter(string algorithm, byte[] keyBytes, int offset, int length)
		{
			if (algorithm == null)
			{
				throw new ArgumentNullException("algorithm");
			}
			string canonicalAlgorithmName = ParameterUtilities.GetCanonicalAlgorithmName(algorithm);
			if (canonicalAlgorithmName == null)
			{
				throw new SecurityUtilityException("Algorithm " + algorithm + " not recognised.");
			}
			if (canonicalAlgorithmName == "DES")
			{
				return new DesParameters(keyBytes, offset, length);
			}
			if (canonicalAlgorithmName == "DESEDE" || canonicalAlgorithmName == "DESEDE3")
			{
				return new DesEdeParameters(keyBytes, offset, length);
			}
			if (canonicalAlgorithmName == "RC2")
			{
				return new RC2Parameters(keyBytes, offset, length);
			}
			return new KeyParameter(keyBytes, offset, length);
		}

		// Token: 0x06003058 RID: 12376 RVA: 0x001052C8 File Offset: 0x001042C8
		public static ICipherParameters GetCipherParameters(DerObjectIdentifier algOid, ICipherParameters key, Asn1Object asn1Params)
		{
			return ParameterUtilities.GetCipherParameters(algOid.Id, key, asn1Params);
		}

		// Token: 0x06003059 RID: 12377 RVA: 0x001052E4 File Offset: 0x001042E4
		public static ICipherParameters GetCipherParameters(string algorithm, ICipherParameters key, Asn1Object asn1Params)
		{
			if (algorithm == null)
			{
				throw new ArgumentNullException("algorithm");
			}
			string canonicalAlgorithmName = ParameterUtilities.GetCanonicalAlgorithmName(algorithm);
			if (canonicalAlgorithmName == null)
			{
				throw new SecurityUtilityException("Algorithm " + algorithm + " not recognised.");
			}
			byte[] array = null;
			try
			{
				int num = ParameterUtilities.FindBasicIVSize(canonicalAlgorithmName);
				if (num != -1 || canonicalAlgorithmName == "RIJNDAEL" || canonicalAlgorithmName == "SKIPJACK" || canonicalAlgorithmName == "TWOFISH")
				{
					array = ((Asn1OctetString)asn1Params).GetOctets();
				}
				else if (canonicalAlgorithmName == "CAST5")
				{
					array = Cast5CbcParameters.GetInstance(asn1Params).GetIV();
				}
				else if (canonicalAlgorithmName == "IDEA")
				{
					array = IdeaCbcPar.GetInstance(asn1Params).GetIV();
				}
				else if (canonicalAlgorithmName == "RC2")
				{
					array = RC2CbcParameter.GetInstance(asn1Params).GetIV();
				}
			}
			catch (Exception ex)
			{
				throw new ArgumentException("Could not process ASN.1 parameters", ex);
			}
			if (array != null)
			{
				return new ParametersWithIV(key, array);
			}
			throw new SecurityUtilityException("Algorithm " + algorithm + " not recognised.");
		}

		// Token: 0x0600305A RID: 12378 RVA: 0x001053FC File Offset: 0x001043FC
		public static Asn1Encodable GenerateParameters(DerObjectIdentifier algID, SecureRandom random)
		{
			return ParameterUtilities.GenerateParameters(algID.Id, random);
		}

		// Token: 0x0600305B RID: 12379 RVA: 0x00105418 File Offset: 0x00104418
		public static Asn1Encodable GenerateParameters(string algorithm, SecureRandom random)
		{
			if (algorithm == null)
			{
				throw new ArgumentNullException("algorithm");
			}
			string canonicalAlgorithmName = ParameterUtilities.GetCanonicalAlgorithmName(algorithm);
			if (canonicalAlgorithmName == null)
			{
				throw new SecurityUtilityException("Algorithm " + algorithm + " not recognised.");
			}
			int num = ParameterUtilities.FindBasicIVSize(canonicalAlgorithmName);
			if (num != -1)
			{
				return ParameterUtilities.CreateIVOctetString(random, num);
			}
			if (canonicalAlgorithmName == "CAST5")
			{
				return new Cast5CbcParameters(ParameterUtilities.CreateIV(random, 8), 128);
			}
			if (canonicalAlgorithmName == "IDEA")
			{
				return new IdeaCbcPar(ParameterUtilities.CreateIV(random, 8));
			}
			if (canonicalAlgorithmName == "RC2")
			{
				return new RC2CbcParameter(ParameterUtilities.CreateIV(random, 8));
			}
			throw new SecurityUtilityException("Algorithm " + algorithm + " not recognised.");
		}

		// Token: 0x0600305C RID: 12380 RVA: 0x001054D0 File Offset: 0x001044D0
		private static Asn1OctetString CreateIVOctetString(SecureRandom random, int ivLength)
		{
			return new DerOctetString(ParameterUtilities.CreateIV(random, ivLength));
		}

		// Token: 0x0600305D RID: 12381 RVA: 0x001054EC File Offset: 0x001044EC
		private static byte[] CreateIV(SecureRandom random, int ivLength)
		{
			byte[] array = new byte[ivLength];
			random.NextBytes(array);
			return array;
		}

		// Token: 0x0600305E RID: 12382 RVA: 0x00105508 File Offset: 0x00104508
		private static int FindBasicIVSize(string canonicalName)
		{
			if (!ParameterUtilities.basicIVSizes.Contains(canonicalName))
			{
				return -1;
			}
			return (int)ParameterUtilities.basicIVSizes[canonicalName];
		}

		// Token: 0x040017E0 RID: 6112
		private static readonly IDictionary algorithms = Platform.CreateHashtable();

		// Token: 0x040017E1 RID: 6113
		private static readonly IDictionary basicIVSizes = Platform.CreateHashtable();
	}
}
