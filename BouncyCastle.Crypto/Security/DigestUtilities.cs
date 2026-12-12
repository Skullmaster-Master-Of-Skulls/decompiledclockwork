using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.CryptoPro;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Oiw;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.TeleTrust;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Security
{
	// Token: 0x020005F5 RID: 1525
	public sealed class DigestUtilities
	{
		// Token: 0x0600300D RID: 12301 RVA: 0x00102A4C File Offset: 0x00101A4C
		private DigestUtilities()
		{
		}

		// Token: 0x0600300E RID: 12302 RVA: 0x00102A60 File Offset: 0x00101A60
		static DigestUtilities()
		{
			((DigestUtilities.DigestAlgorithm)Enums.GetArbitraryValue(typeof(DigestUtilities.DigestAlgorithm))).ToString();
			DigestUtilities.algorithms[PkcsObjectIdentifiers.MD2.Id] = "MD2";
			DigestUtilities.algorithms[PkcsObjectIdentifiers.MD4.Id] = "MD4";
			DigestUtilities.algorithms[PkcsObjectIdentifiers.MD5.Id] = "MD5";
			DigestUtilities.algorithms["SHA1"] = "SHA-1";
			DigestUtilities.algorithms[OiwObjectIdentifiers.IdSha1.Id] = "SHA-1";
			DigestUtilities.algorithms["SHA224"] = "SHA-224";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha224.Id] = "SHA-224";
			DigestUtilities.algorithms["SHA256"] = "SHA-256";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha256.Id] = "SHA-256";
			DigestUtilities.algorithms["SHA384"] = "SHA-384";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha384.Id] = "SHA-384";
			DigestUtilities.algorithms["SHA512"] = "SHA-512";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha512.Id] = "SHA-512";
			DigestUtilities.algorithms["SHA512/224"] = "SHA-512/224";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha512_224.Id] = "SHA-512/224";
			DigestUtilities.algorithms["SHA512/256"] = "SHA-512/256";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha512_256.Id] = "SHA-512/256";
			DigestUtilities.algorithms["RIPEMD-128"] = "RIPEMD128";
			DigestUtilities.algorithms[TeleTrusTObjectIdentifiers.RipeMD128.Id] = "RIPEMD128";
			DigestUtilities.algorithms["RIPEMD-160"] = "RIPEMD160";
			DigestUtilities.algorithms[TeleTrusTObjectIdentifiers.RipeMD160.Id] = "RIPEMD160";
			DigestUtilities.algorithms["RIPEMD-256"] = "RIPEMD256";
			DigestUtilities.algorithms[TeleTrusTObjectIdentifiers.RipeMD256.Id] = "RIPEMD256";
			DigestUtilities.algorithms["RIPEMD-320"] = "RIPEMD320";
			DigestUtilities.algorithms[CryptoProObjectIdentifiers.GostR3411.Id] = "GOST3411";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha3_224.Id] = "SHA3-224";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha3_256.Id] = "SHA3-256";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha3_384.Id] = "SHA3-384";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha3_512.Id] = "SHA3-512";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdShake128.Id] = "SHAKE128";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdShake256.Id] = "SHAKE256";
			DigestUtilities.oids["MD2"] = PkcsObjectIdentifiers.MD2;
			DigestUtilities.oids["MD4"] = PkcsObjectIdentifiers.MD4;
			DigestUtilities.oids["MD5"] = PkcsObjectIdentifiers.MD5;
			DigestUtilities.oids["SHA-1"] = OiwObjectIdentifiers.IdSha1;
			DigestUtilities.oids["SHA-224"] = NistObjectIdentifiers.IdSha224;
			DigestUtilities.oids["SHA-256"] = NistObjectIdentifiers.IdSha256;
			DigestUtilities.oids["SHA-384"] = NistObjectIdentifiers.IdSha384;
			DigestUtilities.oids["SHA-512"] = NistObjectIdentifiers.IdSha512;
			DigestUtilities.oids["SHA-512/224"] = NistObjectIdentifiers.IdSha512_224;
			DigestUtilities.oids["SHA-512/256"] = NistObjectIdentifiers.IdSha512_256;
			DigestUtilities.oids["SHA3-224"] = NistObjectIdentifiers.IdSha3_224;
			DigestUtilities.oids["SHA3-256"] = NistObjectIdentifiers.IdSha3_256;
			DigestUtilities.oids["SHA3-384"] = NistObjectIdentifiers.IdSha3_384;
			DigestUtilities.oids["SHA3-512"] = NistObjectIdentifiers.IdSha3_512;
			DigestUtilities.oids["SHAKE128"] = NistObjectIdentifiers.IdShake128;
			DigestUtilities.oids["SHAKE256"] = NistObjectIdentifiers.IdShake256;
			DigestUtilities.oids["RIPEMD128"] = TeleTrusTObjectIdentifiers.RipeMD128;
			DigestUtilities.oids["RIPEMD160"] = TeleTrusTObjectIdentifiers.RipeMD160;
			DigestUtilities.oids["RIPEMD256"] = TeleTrusTObjectIdentifiers.RipeMD256;
			DigestUtilities.oids["GOST3411"] = CryptoProObjectIdentifiers.GostR3411;
		}

		// Token: 0x0600300F RID: 12303 RVA: 0x00102F04 File Offset: 0x00101F04
		public static DerObjectIdentifier GetObjectIdentifier(string mechanism)
		{
			if (mechanism == null)
			{
				throw new ArgumentNullException("mechanism");
			}
			mechanism = Platform.ToUpperInvariant(mechanism);
			string text = (string)DigestUtilities.algorithms[mechanism];
			if (text != null)
			{
				mechanism = text;
			}
			return (DerObjectIdentifier)DigestUtilities.oids[mechanism];
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06003010 RID: 12304 RVA: 0x00102F50 File Offset: 0x00101F50
		public static ICollection Algorithms
		{
			get
			{
				return DigestUtilities.oids.Keys;
			}
		}

		// Token: 0x06003011 RID: 12305 RVA: 0x00102F68 File Offset: 0x00101F68
		public static IDigest GetDigest(DerObjectIdentifier id)
		{
			return DigestUtilities.GetDigest(id.Id);
		}

		// Token: 0x06003012 RID: 12306 RVA: 0x00102F80 File Offset: 0x00101F80
		public static IDigest GetDigest(string algorithm)
		{
			string text = Platform.ToUpperInvariant(algorithm);
			string text2 = (string)DigestUtilities.algorithms[text];
			if (text2 == null)
			{
				text2 = text;
			}
			try
			{
				switch ((DigestUtilities.DigestAlgorithm)Enums.GetEnumValue(typeof(DigestUtilities.DigestAlgorithm), text2))
				{
				case DigestUtilities.DigestAlgorithm.GOST3411:
					return new Gost3411Digest();
				case DigestUtilities.DigestAlgorithm.KECCAK_224:
					return new KeccakDigest(224);
				case DigestUtilities.DigestAlgorithm.KECCAK_256:
					return new KeccakDigest(256);
				case DigestUtilities.DigestAlgorithm.KECCAK_288:
					return new KeccakDigest(288);
				case DigestUtilities.DigestAlgorithm.KECCAK_384:
					return new KeccakDigest(384);
				case DigestUtilities.DigestAlgorithm.KECCAK_512:
					return new KeccakDigest(512);
				case DigestUtilities.DigestAlgorithm.MD2:
					return new MD2Digest();
				case DigestUtilities.DigestAlgorithm.MD4:
					return new MD4Digest();
				case DigestUtilities.DigestAlgorithm.MD5:
					return new MD5Digest();
				case DigestUtilities.DigestAlgorithm.RIPEMD128:
					return new RipeMD128Digest();
				case DigestUtilities.DigestAlgorithm.RIPEMD160:
					return new RipeMD160Digest();
				case DigestUtilities.DigestAlgorithm.RIPEMD256:
					return new RipeMD256Digest();
				case DigestUtilities.DigestAlgorithm.RIPEMD320:
					return new RipeMD320Digest();
				case DigestUtilities.DigestAlgorithm.SHA_1:
					return new Sha1Digest();
				case DigestUtilities.DigestAlgorithm.SHA_224:
					return new Sha224Digest();
				case DigestUtilities.DigestAlgorithm.SHA_256:
					return new Sha256Digest();
				case DigestUtilities.DigestAlgorithm.SHA_384:
					return new Sha384Digest();
				case DigestUtilities.DigestAlgorithm.SHA_512:
					return new Sha512Digest();
				case DigestUtilities.DigestAlgorithm.SHA_512_224:
					return new Sha512tDigest(224);
				case DigestUtilities.DigestAlgorithm.SHA_512_256:
					return new Sha512tDigest(256);
				case DigestUtilities.DigestAlgorithm.SHA3_224:
					return new Sha3Digest(224);
				case DigestUtilities.DigestAlgorithm.SHA3_256:
					return new Sha3Digest(256);
				case DigestUtilities.DigestAlgorithm.SHA3_384:
					return new Sha3Digest(384);
				case DigestUtilities.DigestAlgorithm.SHA3_512:
					return new Sha3Digest(512);
				case DigestUtilities.DigestAlgorithm.SHAKE128:
					return new ShakeDigest(128);
				case DigestUtilities.DigestAlgorithm.SHAKE256:
					return new ShakeDigest(256);
				case DigestUtilities.DigestAlgorithm.TIGER:
					return new TigerDigest();
				case DigestUtilities.DigestAlgorithm.WHIRLPOOL:
					return new WhirlpoolDigest();
				}
			}
			catch (ArgumentException)
			{
			}
			throw new SecurityUtilityException("Digest " + text2 + " not recognised.");
		}

		// Token: 0x06003013 RID: 12307 RVA: 0x001031D4 File Offset: 0x001021D4
		public static string GetAlgorithmName(DerObjectIdentifier oid)
		{
			return (string)DigestUtilities.algorithms[oid.Id];
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x001031F8 File Offset: 0x001021F8
		public static byte[] CalculateDigest(string algorithm, byte[] input)
		{
			IDigest digest = DigestUtilities.GetDigest(algorithm);
			digest.BlockUpdate(input, 0, input.Length);
			return DigestUtilities.DoFinal(digest);
		}

		// Token: 0x06003015 RID: 12309 RVA: 0x00103220 File Offset: 0x00102220
		public static byte[] DoFinal(IDigest digest)
		{
			byte[] array = new byte[digest.GetDigestSize()];
			digest.DoFinal(array, 0);
			return array;
		}

		// Token: 0x06003016 RID: 12310 RVA: 0x00103244 File Offset: 0x00102244
		public static byte[] DoFinal(IDigest digest, byte[] input)
		{
			digest.BlockUpdate(input, 0, input.Length);
			return DigestUtilities.DoFinal(digest);
		}

		// Token: 0x040017BD RID: 6077
		private static readonly IDictionary algorithms = Platform.CreateHashtable();

		// Token: 0x040017BE RID: 6078
		private static readonly IDictionary oids = Platform.CreateHashtable();

		// Token: 0x020005F6 RID: 1526
		private enum DigestAlgorithm
		{
			// Token: 0x040017C0 RID: 6080
			GOST3411,
			// Token: 0x040017C1 RID: 6081
			KECCAK_224,
			// Token: 0x040017C2 RID: 6082
			KECCAK_256,
			// Token: 0x040017C3 RID: 6083
			KECCAK_288,
			// Token: 0x040017C4 RID: 6084
			KECCAK_384,
			// Token: 0x040017C5 RID: 6085
			KECCAK_512,
			// Token: 0x040017C6 RID: 6086
			MD2,
			// Token: 0x040017C7 RID: 6087
			MD4,
			// Token: 0x040017C8 RID: 6088
			MD5,
			// Token: 0x040017C9 RID: 6089
			RIPEMD128,
			// Token: 0x040017CA RID: 6090
			RIPEMD160,
			// Token: 0x040017CB RID: 6091
			RIPEMD256,
			// Token: 0x040017CC RID: 6092
			RIPEMD320,
			// Token: 0x040017CD RID: 6093
			SHA_1,
			// Token: 0x040017CE RID: 6094
			SHA_224,
			// Token: 0x040017CF RID: 6095
			SHA_256,
			// Token: 0x040017D0 RID: 6096
			SHA_384,
			// Token: 0x040017D1 RID: 6097
			SHA_512,
			// Token: 0x040017D2 RID: 6098
			SHA_512_224,
			// Token: 0x040017D3 RID: 6099
			SHA_512_256,
			// Token: 0x040017D4 RID: 6100
			SHA3_224,
			// Token: 0x040017D5 RID: 6101
			SHA3_256,
			// Token: 0x040017D6 RID: 6102
			SHA3_384,
			// Token: 0x040017D7 RID: 6103
			SHA3_512,
			// Token: 0x040017D8 RID: 6104
			SHAKE128,
			// Token: 0x040017D9 RID: 6105
			SHAKE256,
			// Token: 0x040017DA RID: 6106
			TIGER,
			// Token: 0x040017DB RID: 6107
			WHIRLPOOL
		}
	}
}
