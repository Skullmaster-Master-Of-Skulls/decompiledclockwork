using System;
using System.Collections;
using System.Globalization;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Oiw;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.TeleTrust;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Security
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x020004B4 RID: 1204
	public sealed class PbeUtilities
	{
		// Token: 0x060028AD RID: 10413 RVA: 0x000F68A6 File Offset: 0x000F58A6
		private PbeUtilities()
		{
		}

		// Token: 0x060028AE RID: 10414 RVA: 0x000F68B0 File Offset: 0x000F58B0
		static PbeUtilities()
		{
			PbeUtilities.algorithms["PKCS5SCHEME1"] = "Pkcs5scheme1";
			PbeUtilities.algorithms["PKCS5SCHEME2"] = "Pkcs5scheme2";
			PbeUtilities.algorithms[PkcsObjectIdentifiers.IdPbeS2.Id] = "Pkcs5scheme2";
			PbeUtilities.algorithms["PBEWITHMD2ANDDES-CBC"] = "PBEwithMD2andDES-CBC";
			PbeUtilities.algorithms[PkcsObjectIdentifiers.PbeWithMD2AndDesCbc.Id] = "PBEwithMD2andDES-CBC";
			PbeUtilities.algorithms["PBEWITHMD2ANDRC2-CBC"] = "PBEwithMD2andRC2-CBC";
			PbeUtilities.algorithms[PkcsObjectIdentifiers.PbeWithMD2AndRC2Cbc.Id] = "PBEwithMD2andRC2-CBC";
			PbeUtilities.algorithms["PBEWITHMD5ANDDES-CBC"] = "PBEwithMD5andDES-CBC";
			PbeUtilities.algorithms[PkcsObjectIdentifiers.PbeWithMD5AndDesCbc.Id] = "PBEwithMD5andDES-CBC";
			PbeUtilities.algorithms["PBEWITHMD5ANDRC2-CBC"] = "PBEwithMD5andRC2-CBC";
			PbeUtilities.algorithms[PkcsObjectIdentifiers.PbeWithMD5AndRC2Cbc.Id] = "PBEwithMD5andRC2-CBC";
			PbeUtilities.algorithms["PBEWITHSHA1ANDDES"] = "PBEwithSHA-1andDES-CBC";
			PbeUtilities.algorithms["PBEWITHSHA-1ANDDES"] = "PBEwithSHA-1andDES-CBC";
			PbeUtilities.algorithms["PBEWITHSHA1ANDDES-CBC"] = "PBEwithSHA-1andDES-CBC";
			PbeUtilities.algorithms["PBEWITHSHA-1ANDDES-CBC"] = "PBEwithSHA-1andDES-CBC";
			PbeUtilities.algorithms[PkcsObjectIdentifiers.PbeWithSha1AndDesCbc.Id] = "PBEwithSHA-1andDES-CBC";
			PbeUtilities.algorithms["PBEWITHSHA1ANDRC2"] = "PBEwithSHA-1andRC2-CBC";
			PbeUtilities.algorithms["PBEWITHSHA-1ANDRC2"] = "PBEwithSHA-1andRC2-CBC";
			PbeUtilities.algorithms["PBEWITHSHA1ANDRC2-CBC"] = "PBEwithSHA-1andRC2-CBC";
			PbeUtilities.algorithms["PBEWITHSHA-1ANDRC2-CBC"] = "PBEwithSHA-1andRC2-CBC";
			PbeUtilities.algorithms[PkcsObjectIdentifiers.PbeWithSha1AndRC2Cbc.Id] = "PBEwithSHA-1andRC2-CBC";
			PbeUtilities.algorithms["PKCS12"] = "Pkcs12";
			PbeUtilities.algorithms["PBEWITHSHAAND128BITRC4"] = "PBEwithSHA-1and128bitRC4";
			PbeUtilities.algorithms["PBEWITHSHA1AND128BITRC4"] = "PBEwithSHA-1and128bitRC4";
			PbeUtilities.algorithms["PBEWITHSHA-1AND128BITRC4"] = "PBEwithSHA-1and128bitRC4";
			PbeUtilities.algorithms[PkcsObjectIdentifiers.PbeWithShaAnd128BitRC4.Id] = "PBEwithSHA-1and128bitRC4";
			PbeUtilities.algorithms["PBEWITHSHAAND40BITRC4"] = "PBEwithSHA-1and40bitRC4";
			PbeUtilities.algorithms["PBEWITHSHA1AND40BITRC4"] = "PBEwithSHA-1and40bitRC4";
			PbeUtilities.algorithms["PBEWITHSHA-1AND40BITRC4"] = "PBEwithSHA-1and40bitRC4";
			PbeUtilities.algorithms[PkcsObjectIdentifiers.PbeWithShaAnd40BitRC4.Id] = "PBEwithSHA-1and40bitRC4";
			PbeUtilities.algorithms["PBEWITHSHAAND3-KEYDESEDE-CBC"] = "PBEwithSHA-1and3-keyDESEDE-CBC";
			PbeUtilities.algorithms["PBEWITHSHAAND3-KEYTRIPLEDES-CBC"] = "PBEwithSHA-1and3-keyDESEDE-CBC";
			PbeUtilities.algorithms["PBEWITHSHA1AND3-KEYDESEDE-CBC"] = "PBEwithSHA-1and3-keyDESEDE-CBC";
			PbeUtilities.algorithms["PBEWITHSHA1AND3-KEYTRIPLEDES-CBC"] = "PBEwithSHA-1and3-keyDESEDE-CBC";
			PbeUtilities.algorithms["PBEWITHSHA-1AND3-KEYDESEDE-CBC"] = "PBEwithSHA-1and3-keyDESEDE-CBC";
			PbeUtilities.algorithms["PBEWITHSHA-1AND3-KEYTRIPLEDES-CBC"] = "PBEwithSHA-1and3-keyDESEDE-CBC";
			PbeUtilities.algorithms[PkcsObjectIdentifiers.PbeWithShaAnd3KeyTripleDesCbc.Id] = "PBEwithSHA-1and3-keyDESEDE-CBC";
			PbeUtilities.algorithms["PBEWITHSHAAND2-KEYDESEDE-CBC"] = "PBEwithSHA-1and2-keyDESEDE-CBC";
			PbeUtilities.algorithms["PBEWITHSHAAND2-KEYTRIPLEDES-CBC"] = "PBEwithSHA-1and2-keyDESEDE-CBC";
			PbeUtilities.algorithms["PBEWITHSHA1AND2-KEYDESEDE-CBC"] = "PBEwithSHA-1and2-keyDESEDE-CBC";
			PbeUtilities.algorithms["PBEWITHSHA1AND2-KEYTRIPLEDES-CBC"] = "PBEwithSHA-1and2-keyDESEDE-CBC";
			PbeUtilities.algorithms["PBEWITHSHA-1AND2-KEYDESEDE-CBC"] = "PBEwithSHA-1and2-keyDESEDE-CBC";
			PbeUtilities.algorithms["PBEWITHSHA-1AND2-KEYTRIPLEDES-CBC"] = "PBEwithSHA-1and2-keyDESEDE-CBC";
			PbeUtilities.algorithms[PkcsObjectIdentifiers.PbeWithShaAnd2KeyTripleDesCbc.Id] = "PBEwithSHA-1and2-keyDESEDE-CBC";
			PbeUtilities.algorithms["PBEWITHSHAAND128BITRC2-CBC"] = "PBEwithSHA-1and128bitRC2-CBC";
			PbeUtilities.algorithms["PBEWITHSHA1AND128BITRC2-CBC"] = "PBEwithSHA-1and128bitRC2-CBC";
			PbeUtilities.algorithms["PBEWITHSHA-1AND128BITRC2-CBC"] = "PBEwithSHA-1and128bitRC2-CBC";
			PbeUtilities.algorithms[PkcsObjectIdentifiers.PbeWithShaAnd128BitRC2Cbc.Id] = "PBEwithSHA-1and128bitRC2-CBC";
			PbeUtilities.algorithms["PBEWITHSHAAND40BITRC2-CBC"] = "PBEwithSHA-1and40bitRC2-CBC";
			PbeUtilities.algorithms["PBEWITHSHA1AND40BITRC2-CBC"] = "PBEwithSHA-1and40bitRC2-CBC";
			PbeUtilities.algorithms["PBEWITHSHA-1AND40BITRC2-CBC"] = "PBEwithSHA-1and40bitRC2-CBC";
			PbeUtilities.algorithms[PkcsObjectIdentifiers.PbewithShaAnd40BitRC2Cbc.Id] = "PBEwithSHA-1and40bitRC2-CBC";
			PbeUtilities.algorithms["PBEWITHSHAAND128BITAES-CBC-BC"] = "PBEwithSHA-1and128bitAES-CBC-BC";
			PbeUtilities.algorithms["PBEWITHSHA1AND128BITAES-CBC-BC"] = "PBEwithSHA-1and128bitAES-CBC-BC";
			PbeUtilities.algorithms["PBEWITHSHA-1AND128BITAES-CBC-BC"] = "PBEwithSHA-1and128bitAES-CBC-BC";
			PbeUtilities.algorithms["PBEWITHSHAAND192BITAES-CBC-BC"] = "PBEwithSHA-1and192bitAES-CBC-BC";
			PbeUtilities.algorithms["PBEWITHSHA1AND192BITAES-CBC-BC"] = "PBEwithSHA-1and192bitAES-CBC-BC";
			PbeUtilities.algorithms["PBEWITHSHA-1AND192BITAES-CBC-BC"] = "PBEwithSHA-1and192bitAES-CBC-BC";
			PbeUtilities.algorithms["PBEWITHSHAAND256BITAES-CBC-BC"] = "PBEwithSHA-1and256bitAES-CBC-BC";
			PbeUtilities.algorithms["PBEWITHSHA1AND256BITAES-CBC-BC"] = "PBEwithSHA-1and256bitAES-CBC-BC";
			PbeUtilities.algorithms["PBEWITHSHA-1AND256BITAES-CBC-BC"] = "PBEwithSHA-1and256bitAES-CBC-BC";
			PbeUtilities.algorithms["PBEWITHSHA256AND128BITAES-CBC-BC"] = "PBEwithSHA-256and128bitAES-CBC-BC";
			PbeUtilities.algorithms["PBEWITHSHA-256AND128BITAES-CBC-BC"] = "PBEwithSHA-256and128bitAES-CBC-BC";
			PbeUtilities.algorithms["PBEWITHSHA256AND192BITAES-CBC-BC"] = "PBEwithSHA-256and192bitAES-CBC-BC";
			PbeUtilities.algorithms["PBEWITHSHA-256AND192BITAES-CBC-BC"] = "PBEwithSHA-256and192bitAES-CBC-BC";
			PbeUtilities.algorithms["PBEWITHSHA256AND256BITAES-CBC-BC"] = "PBEwithSHA-256and256bitAES-CBC-BC";
			PbeUtilities.algorithms["PBEWITHSHA-256AND256BITAES-CBC-BC"] = "PBEwithSHA-256and256bitAES-CBC-BC";
			PbeUtilities.algorithms["PBEWITHSHAANDIDEA"] = "PBEwithSHA-1andIDEA-CBC";
			PbeUtilities.algorithms["PBEWITHSHAANDIDEA-CBC"] = "PBEwithSHA-1andIDEA-CBC";
			PbeUtilities.algorithms["PBEWITHSHAANDTWOFISH"] = "PBEwithSHA-1andTWOFISH-CBC";
			PbeUtilities.algorithms["PBEWITHSHAANDTWOFISH-CBC"] = "PBEwithSHA-1andTWOFISH-CBC";
			PbeUtilities.algorithms["PBEWITHHMACSHA1"] = "PBEwithHmacSHA-1";
			PbeUtilities.algorithms["PBEWITHHMACSHA-1"] = "PBEwithHmacSHA-1";
			PbeUtilities.algorithms[OiwObjectIdentifiers.IdSha1.Id] = "PBEwithHmacSHA-1";
			PbeUtilities.algorithms["PBEWITHHMACSHA224"] = "PBEwithHmacSHA-224";
			PbeUtilities.algorithms["PBEWITHHMACSHA-224"] = "PBEwithHmacSHA-224";
			PbeUtilities.algorithms[NistObjectIdentifiers.IdSha224.Id] = "PBEwithHmacSHA-224";
			PbeUtilities.algorithms["PBEWITHHMACSHA256"] = "PBEwithHmacSHA-256";
			PbeUtilities.algorithms["PBEWITHHMACSHA-256"] = "PBEwithHmacSHA-256";
			PbeUtilities.algorithms[NistObjectIdentifiers.IdSha256.Id] = "PBEwithHmacSHA-256";
			PbeUtilities.algorithms["PBEWITHHMACRIPEMD128"] = "PBEwithHmacRipeMD128";
			PbeUtilities.algorithms[TeleTrusTObjectIdentifiers.RipeMD128.Id] = "PBEwithHmacRipeMD128";
			PbeUtilities.algorithms["PBEWITHHMACRIPEMD160"] = "PBEwithHmacRipeMD160";
			PbeUtilities.algorithms[TeleTrusTObjectIdentifiers.RipeMD160.Id] = "PBEwithHmacRipeMD160";
			PbeUtilities.algorithms["PBEWITHHMACRIPEMD256"] = "PBEwithHmacRipeMD256";
			PbeUtilities.algorithms[TeleTrusTObjectIdentifiers.RipeMD256.Id] = "PBEwithHmacRipeMD256";
			PbeUtilities.algorithms["PBEWITHHMACTIGER"] = "PBEwithHmacTiger";
			PbeUtilities.algorithms["PBEWITHMD5AND128BITAES-CBC-OPENSSL"] = "PBEwithMD5and128bitAES-CBC-OpenSSL";
			PbeUtilities.algorithms["PBEWITHMD5AND192BITAES-CBC-OPENSSL"] = "PBEwithMD5and192bitAES-CBC-OpenSSL";
			PbeUtilities.algorithms["PBEWITHMD5AND256BITAES-CBC-OPENSSL"] = "PBEwithMD5and256bitAES-CBC-OpenSSL";
			PbeUtilities.algorithmType["Pkcs5scheme1"] = "Pkcs5S1";
			PbeUtilities.algorithmType["Pkcs5scheme2"] = "Pkcs5S2";
			PbeUtilities.algorithmType["PBEwithMD2andDES-CBC"] = "Pkcs5S1";
			PbeUtilities.algorithmType["PBEwithMD2andRC2-CBC"] = "Pkcs5S1";
			PbeUtilities.algorithmType["PBEwithMD5andDES-CBC"] = "Pkcs5S1";
			PbeUtilities.algorithmType["PBEwithMD5andRC2-CBC"] = "Pkcs5S1";
			PbeUtilities.algorithmType["PBEwithSHA-1andDES-CBC"] = "Pkcs5S1";
			PbeUtilities.algorithmType["PBEwithSHA-1andRC2-CBC"] = "Pkcs5S1";
			PbeUtilities.algorithmType["Pkcs12"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithSHA-1and128bitRC4"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithSHA-1and40bitRC4"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithSHA-1and3-keyDESEDE-CBC"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithSHA-1and2-keyDESEDE-CBC"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithSHA-1and128bitRC2-CBC"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithSHA-1and40bitRC2-CBC"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithSHA-1and128bitAES-CBC-BC"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithSHA-1and192bitAES-CBC-BC"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithSHA-1and256bitAES-CBC-BC"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithSHA-256and128bitAES-CBC-BC"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithSHA-256and192bitAES-CBC-BC"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithSHA-256and256bitAES-CBC-BC"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithSHA-1andIDEA-CBC"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithSHA-1andTWOFISH-CBC"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithHmacSHA-1"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithHmacSHA-224"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithHmacSHA-256"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithHmacRipeMD128"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithHmacRipeMD160"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithHmacRipeMD256"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithHmacTiger"] = "Pkcs12";
			PbeUtilities.algorithmType["PBEwithMD5and128bitAES-CBC-OpenSSL"] = "OpenSsl";
			PbeUtilities.algorithmType["PBEwithMD5and192bitAES-CBC-OpenSSL"] = "OpenSsl";
			PbeUtilities.algorithmType["PBEwithMD5and256bitAES-CBC-OpenSSL"] = "OpenSsl";
			PbeUtilities.oids["PBEwithMD2andDES-CBC"] = PkcsObjectIdentifiers.PbeWithMD2AndDesCbc;
			PbeUtilities.oids["PBEwithMD2andRC2-CBC"] = PkcsObjectIdentifiers.PbeWithMD2AndRC2Cbc;
			PbeUtilities.oids["PBEwithMD5andDES-CBC"] = PkcsObjectIdentifiers.PbeWithMD5AndDesCbc;
			PbeUtilities.oids["PBEwithMD5andRC2-CBC"] = PkcsObjectIdentifiers.PbeWithMD5AndRC2Cbc;
			PbeUtilities.oids["PBEwithSHA-1andDES-CBC"] = PkcsObjectIdentifiers.PbeWithSha1AndDesCbc;
			PbeUtilities.oids["PBEwithSHA-1andRC2-CBC"] = PkcsObjectIdentifiers.PbeWithSha1AndRC2Cbc;
			PbeUtilities.oids["PBEwithSHA-1and128bitRC4"] = PkcsObjectIdentifiers.PbeWithShaAnd128BitRC4;
			PbeUtilities.oids["PBEwithSHA-1and40bitRC4"] = PkcsObjectIdentifiers.PbeWithShaAnd40BitRC4;
			PbeUtilities.oids["PBEwithSHA-1and3-keyDESEDE-CBC"] = PkcsObjectIdentifiers.PbeWithShaAnd3KeyTripleDesCbc;
			PbeUtilities.oids["PBEwithSHA-1and2-keyDESEDE-CBC"] = PkcsObjectIdentifiers.PbeWithShaAnd2KeyTripleDesCbc;
			PbeUtilities.oids["PBEwithSHA-1and128bitRC2-CBC"] = PkcsObjectIdentifiers.PbeWithShaAnd128BitRC2Cbc;
			PbeUtilities.oids["PBEwithSHA-1and40bitRC2-CBC"] = PkcsObjectIdentifiers.PbewithShaAnd40BitRC2Cbc;
			PbeUtilities.oids["PBEwithHmacSHA-1"] = OiwObjectIdentifiers.IdSha1;
			PbeUtilities.oids["PBEwithHmacSHA-224"] = NistObjectIdentifiers.IdSha224;
			PbeUtilities.oids["PBEwithHmacSHA-256"] = NistObjectIdentifiers.IdSha256;
			PbeUtilities.oids["PBEwithHmacRipeMD128"] = TeleTrusTObjectIdentifiers.RipeMD128;
			PbeUtilities.oids["PBEwithHmacRipeMD160"] = TeleTrusTObjectIdentifiers.RipeMD160;
			PbeUtilities.oids["PBEwithHmacRipeMD256"] = TeleTrusTObjectIdentifiers.RipeMD256;
			PbeUtilities.oids["Pkcs5scheme2"] = PkcsObjectIdentifiers.IdPbeS2;
		}

		// Token: 0x060028AF RID: 10415 RVA: 0x000F7454 File Offset: 0x000F6454
		private static PbeParametersGenerator MakePbeGenerator(string type, IDigest digest, byte[] key, byte[] salt, int iterationCount)
		{
			PbeParametersGenerator pbeParametersGenerator;
			if (type.Equals("Pkcs5S1"))
			{
				pbeParametersGenerator = new Pkcs5S1ParametersGenerator(digest);
			}
			else if (type.Equals("Pkcs5S2"))
			{
				pbeParametersGenerator = new Pkcs5S2ParametersGenerator();
			}
			else if (type.Equals("Pkcs12"))
			{
				pbeParametersGenerator = new Pkcs12ParametersGenerator(digest);
			}
			else
			{
				if (!type.Equals("OpenSsl"))
				{
					throw new ArgumentException("Unknown PBE type: " + type, "type");
				}
				pbeParametersGenerator = new OpenSslPbeParametersGenerator();
			}
			pbeParametersGenerator.Init(key, salt, iterationCount);
			return pbeParametersGenerator;
		}

		/// <summary>
		/// Returns a ObjectIdentifier for a give encoding.
		/// </summary>
		/// <param name="mechanism">A string representation of the encoding.</param>
		/// <returns>A DerObjectIdentifier, null if the Oid is not available.</returns>
		// Token: 0x060028B0 RID: 10416 RVA: 0x000F74D8 File Offset: 0x000F64D8
		public static DerObjectIdentifier GetObjectIdentifier(string mechanism)
		{
			mechanism = (string)PbeUtilities.algorithms[mechanism.ToUpper(CultureInfo.InvariantCulture)];
			if (mechanism != null)
			{
				return (DerObjectIdentifier)PbeUtilities.oids[mechanism];
			}
			return null;
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060028B1 RID: 10417 RVA: 0x000F750B File Offset: 0x000F650B
		public static ICollection Algorithms
		{
			get
			{
				return PbeUtilities.oids.Keys;
			}
		}

		// Token: 0x060028B2 RID: 10418 RVA: 0x000F7518 File Offset: 0x000F6518
		public static bool IsPkcs12(string algorithm)
		{
			string text = (string)PbeUtilities.algorithms[algorithm.ToUpper(CultureInfo.InvariantCulture)];
			return text != null && "Pkcs12".Equals(PbeUtilities.algorithmType[text]);
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x000F755C File Offset: 0x000F655C
		public static bool IsPkcs5Scheme1(string algorithm)
		{
			string text = (string)PbeUtilities.algorithms[algorithm.ToUpper(CultureInfo.InvariantCulture)];
			return text != null && "Pkcs5S1".Equals(PbeUtilities.algorithmType[text]);
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x000F75A0 File Offset: 0x000F65A0
		public static bool IsPkcs5Scheme2(string algorithm)
		{
			string text = (string)PbeUtilities.algorithms[algorithm.ToUpper(CultureInfo.InvariantCulture)];
			return text != null && "Pkcs5S2".Equals(PbeUtilities.algorithmType[text]);
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x000F75E4 File Offset: 0x000F65E4
		public static bool IsOpenSsl(string algorithm)
		{
			string text = (string)PbeUtilities.algorithms[algorithm.ToUpper(CultureInfo.InvariantCulture)];
			return text != null && "OpenSsl".Equals(PbeUtilities.algorithmType[text]);
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x000F7628 File Offset: 0x000F6628
		public static bool IsPbeAlgorithm(string algorithm)
		{
			string text = (string)PbeUtilities.algorithms[algorithm.ToUpper(CultureInfo.InvariantCulture)];
			return text != null && PbeUtilities.algorithmType[text] != null;
		}

		// Token: 0x060028B7 RID: 10423 RVA: 0x000F7666 File Offset: 0x000F6666
		public static Asn1Encodable GenerateAlgorithmParameters(DerObjectIdentifier algorithmOid, byte[] salt, int iterationCount)
		{
			return PbeUtilities.GenerateAlgorithmParameters(algorithmOid.Id, salt, iterationCount);
		}

		// Token: 0x060028B8 RID: 10424 RVA: 0x000F7675 File Offset: 0x000F6675
		public static Asn1Encodable GenerateAlgorithmParameters(string algorithm, byte[] salt, int iterationCount)
		{
			if (PbeUtilities.IsPkcs12(algorithm))
			{
				return new Pkcs12PbeParams(salt, iterationCount);
			}
			if (PbeUtilities.IsPkcs5Scheme2(algorithm))
			{
				return new Pbkdf2Params(salt, iterationCount);
			}
			return new PbeParameter(salt, iterationCount);
		}

		// Token: 0x060028B9 RID: 10425 RVA: 0x000F769E File Offset: 0x000F669E
		public static ICipherParameters GenerateCipherParameters(DerObjectIdentifier algorithmOid, char[] password, Asn1Encodable pbeParameters)
		{
			return PbeUtilities.GenerateCipherParameters(algorithmOid.Id, password, false, pbeParameters);
		}

		// Token: 0x060028BA RID: 10426 RVA: 0x000F76AE File Offset: 0x000F66AE
		public static ICipherParameters GenerateCipherParameters(DerObjectIdentifier algorithmOid, char[] password, bool wrongPkcs12Zero, Asn1Encodable pbeParameters)
		{
			return PbeUtilities.GenerateCipherParameters(algorithmOid.Id, password, wrongPkcs12Zero, pbeParameters);
		}

		// Token: 0x060028BB RID: 10427 RVA: 0x000F76BE File Offset: 0x000F66BE
		public static ICipherParameters GenerateCipherParameters(AlgorithmIdentifier algID, char[] password)
		{
			return PbeUtilities.GenerateCipherParameters(algID.ObjectID.Id, password, false, algID.Parameters);
		}

		// Token: 0x060028BC RID: 10428 RVA: 0x000F76D8 File Offset: 0x000F66D8
		public static ICipherParameters GenerateCipherParameters(AlgorithmIdentifier algID, char[] password, bool wrongPkcs12Zero)
		{
			return PbeUtilities.GenerateCipherParameters(algID.ObjectID.Id, password, wrongPkcs12Zero, algID.Parameters);
		}

		// Token: 0x060028BD RID: 10429 RVA: 0x000F76F2 File Offset: 0x000F66F2
		public static ICipherParameters GenerateCipherParameters(string algorithm, char[] password, Asn1Encodable pbeParameters)
		{
			return PbeUtilities.GenerateCipherParameters(algorithm, password, false, pbeParameters);
		}

		// Token: 0x060028BE RID: 10430 RVA: 0x000F7700 File Offset: 0x000F6700
		public static ICipherParameters GenerateCipherParameters(string algorithm, char[] password, bool wrongPkcs12Zero, Asn1Encodable pbeParameters)
		{
			string text = (string)PbeUtilities.algorithms[algorithm.ToUpper(CultureInfo.InvariantCulture)];
			byte[] array = null;
			byte[] array2 = null;
			int num = 0;
			if (PbeUtilities.IsPkcs12(text))
			{
				Pkcs12PbeParams instance = Pkcs12PbeParams.GetInstance(pbeParameters);
				array2 = instance.GetIV();
				num = instance.Iterations.IntValue;
				array = PbeParametersGenerator.Pkcs12PasswordToBytes(password, wrongPkcs12Zero);
			}
			else if (!PbeUtilities.IsPkcs5Scheme2(text))
			{
				PbeParameter instance2 = PbeParameter.GetInstance(pbeParameters);
				array2 = instance2.GetSalt();
				num = instance2.IterationCount.IntValue;
				array = PbeParametersGenerator.Pkcs5PasswordToBytes(password);
			}
			ICipherParameters cipherParameters = null;
			if (PbeUtilities.IsPkcs5Scheme2(text))
			{
				PbeS2Parameters instance3 = PbeS2Parameters.GetInstance(pbeParameters.ToAsn1Object());
				AlgorithmIdentifier encryptionScheme = instance3.EncryptionScheme;
				DerObjectIdentifier objectID = encryptionScheme.ObjectID;
				Asn1Object asn1Object = encryptionScheme.Parameters.ToAsn1Object();
				Pbkdf2Params instance4 = Pbkdf2Params.GetInstance(instance3.KeyDerivationFunc.Parameters.ToAsn1Object());
				byte[] array3;
				if (objectID.Equals(PkcsObjectIdentifiers.RC2Cbc))
				{
					RC2CbcParameter instance5 = RC2CbcParameter.GetInstance(asn1Object);
					array3 = instance5.GetIV();
				}
				else
				{
					array3 = Asn1OctetString.GetInstance(asn1Object).GetOctets();
				}
				array2 = instance4.GetSalt();
				num = instance4.IterationCount.IntValue;
				array = PbeParametersGenerator.Pkcs5PasswordToBytes(password);
				int num2 = ((instance4.KeyLength != null) ? (instance4.KeyLength.IntValue * 8) : GeneratorUtilities.GetDefaultKeySize(objectID));
				PbeParametersGenerator pbeParametersGenerator = PbeUtilities.MakePbeGenerator((string)PbeUtilities.algorithmType[text], null, array, array2, num);
				cipherParameters = pbeParametersGenerator.GenerateDerivedParameters(objectID.Id, num2);
				if (array3 != null && !Arrays.AreEqual(array3, new byte[array3.Length]))
				{
					cipherParameters = new ParametersWithIV(cipherParameters, array3);
				}
			}
			else if (text.StartsWith("PBEwithSHA-1"))
			{
				PbeParametersGenerator pbeParametersGenerator2 = PbeUtilities.MakePbeGenerator((string)PbeUtilities.algorithmType[text], new Sha1Digest(), array, array2, num);
				if (text.Equals("PBEwithSHA-1and128bitRC4"))
				{
					cipherParameters = pbeParametersGenerator2.GenerateDerivedParameters("RC4", 128);
				}
				else if (text.Equals("PBEwithSHA-1and40bitRC4"))
				{
					cipherParameters = pbeParametersGenerator2.GenerateDerivedParameters("RC4", 40);
				}
				else if (text.Equals("PBEwithSHA-1and3-keyDESEDE-CBC"))
				{
					cipherParameters = pbeParametersGenerator2.GenerateDerivedParameters("DESEDE", 192, 64);
				}
				else if (text.Equals("PBEwithSHA-1and2-keyDESEDE-CBC"))
				{
					cipherParameters = pbeParametersGenerator2.GenerateDerivedParameters("DESEDE", 128, 64);
				}
				else if (text.Equals("PBEwithSHA-1and128bitRC2-CBC"))
				{
					cipherParameters = pbeParametersGenerator2.GenerateDerivedParameters("RC2", 128, 64);
				}
				else if (text.Equals("PBEwithSHA-1and40bitRC2-CBC"))
				{
					cipherParameters = pbeParametersGenerator2.GenerateDerivedParameters("RC2", 40, 64);
				}
				else if (text.Equals("PBEwithSHA-1andDES-CBC"))
				{
					cipherParameters = pbeParametersGenerator2.GenerateDerivedParameters("DES", 64, 64);
				}
				else if (text.Equals("PBEwithSHA-1andRC2-CBC"))
				{
					cipherParameters = pbeParametersGenerator2.GenerateDerivedParameters("RC2", 64, 64);
				}
				else if (text.Equals("PBEwithSHA-1and128bitAES-CBC-BC"))
				{
					cipherParameters = pbeParametersGenerator2.GenerateDerivedParameters("AES", 128, 128);
				}
				else if (text.Equals("PBEwithSHA-1and192bitAES-CBC-BC"))
				{
					cipherParameters = pbeParametersGenerator2.GenerateDerivedParameters("AES", 192, 128);
				}
				else if (text.Equals("PBEwithSHA-1and256bitAES-CBC-BC"))
				{
					cipherParameters = pbeParametersGenerator2.GenerateDerivedParameters("AES", 256, 128);
				}
			}
			else if (text.StartsWith("PBEwithSHA-256"))
			{
				PbeParametersGenerator pbeParametersGenerator3 = PbeUtilities.MakePbeGenerator((string)PbeUtilities.algorithmType[text], new Sha256Digest(), array, array2, num);
				if (text.Equals("PBEwithSHA-256and128bitAES-CBC-BC"))
				{
					cipherParameters = pbeParametersGenerator3.GenerateDerivedParameters("AES", 128, 128);
				}
				else if (text.Equals("PBEwithSHA-256and192bitAES-CBC-BC"))
				{
					cipherParameters = pbeParametersGenerator3.GenerateDerivedParameters("AES", 192, 128);
				}
				else if (text.Equals("PBEwithSHA-256and256bitAES-CBC-BC"))
				{
					cipherParameters = pbeParametersGenerator3.GenerateDerivedParameters("AES", 256, 128);
				}
			}
			else if (text.StartsWith("PBEwithMD5"))
			{
				PbeParametersGenerator pbeParametersGenerator4 = PbeUtilities.MakePbeGenerator((string)PbeUtilities.algorithmType[text], new MD5Digest(), array, array2, num);
				if (text.Equals("PBEwithMD5andDES-CBC"))
				{
					cipherParameters = pbeParametersGenerator4.GenerateDerivedParameters("DES", 64, 64);
				}
				else if (text.Equals("PBEwithMD5andRC2-CBC"))
				{
					cipherParameters = pbeParametersGenerator4.GenerateDerivedParameters("RC2", 64, 64);
				}
				else if (text.Equals("PBEwithMD5and128bitAES-CBC-OpenSSL"))
				{
					cipherParameters = pbeParametersGenerator4.GenerateDerivedParameters("AES", 128, 128);
				}
				else if (text.Equals("PBEwithMD5and192bitAES-CBC-OpenSSL"))
				{
					cipherParameters = pbeParametersGenerator4.GenerateDerivedParameters("AES", 192, 128);
				}
				else if (text.Equals("PBEwithMD5and256bitAES-CBC-OpenSSL"))
				{
					cipherParameters = pbeParametersGenerator4.GenerateDerivedParameters("AES", 256, 128);
				}
			}
			else if (text.StartsWith("PBEwithMD2"))
			{
				PbeParametersGenerator pbeParametersGenerator5 = PbeUtilities.MakePbeGenerator((string)PbeUtilities.algorithmType[text], new MD2Digest(), array, array2, num);
				if (text.Equals("PBEwithMD2andDES-CBC"))
				{
					cipherParameters = pbeParametersGenerator5.GenerateDerivedParameters("DES", 64, 64);
				}
				else if (text.Equals("PBEwithMD2andRC2-CBC"))
				{
					cipherParameters = pbeParametersGenerator5.GenerateDerivedParameters("RC2", 64, 64);
				}
			}
			else if (text.StartsWith("PBEwithHmac"))
			{
				string text2 = text.Substring("PBEwithHmac".Length);
				IDigest digest = DigestUtilities.GetDigest(text2);
				PbeParametersGenerator pbeParametersGenerator6 = PbeUtilities.MakePbeGenerator((string)PbeUtilities.algorithmType[text], digest, array, array2, num);
				int num3 = digest.GetDigestSize() * 8;
				cipherParameters = pbeParametersGenerator6.GenerateDerivedMacParameters(num3);
			}
			Array.Clear(array, 0, array.Length);
			return cipherParameters;
		}

		// Token: 0x060028BF RID: 10431 RVA: 0x000F7CF7 File Offset: 0x000F6CF7
		public static object CreateEngine(DerObjectIdentifier algorithmOid)
		{
			return PbeUtilities.CreateEngine(algorithmOid.Id);
		}

		// Token: 0x060028C0 RID: 10432 RVA: 0x000F7D04 File Offset: 0x000F6D04
		public static object CreateEngine(AlgorithmIdentifier algID)
		{
			string id = algID.ObjectID.Id;
			if (PbeUtilities.IsPkcs5Scheme2(id))
			{
				PbeS2Parameters instance = PbeS2Parameters.GetInstance(algID.Parameters.ToAsn1Object());
				AlgorithmIdentifier encryptionScheme = instance.EncryptionScheme;
				return CipherUtilities.GetCipher(encryptionScheme.ObjectID);
			}
			return PbeUtilities.CreateEngine(id);
		}

		// Token: 0x060028C1 RID: 10433 RVA: 0x000F7D50 File Offset: 0x000F6D50
		private static bool EndsWith(string s, string ending)
		{
			int num = s.Length - ending.Length;
			return num >= 0 && s.Substring(num) == ending;
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x000F7D80 File Offset: 0x000F6D80
		public static object CreateEngine(string algorithm)
		{
			string text = (string)PbeUtilities.algorithms[algorithm.ToUpper(CultureInfo.InvariantCulture)];
			if (text.StartsWith("PBEwithHmac"))
			{
				string text2 = text.Substring("PBEwithHmac".Length);
				return MacUtilities.GetMac("HMAC/" + text2);
			}
			if (text.StartsWith("PBEwithMD2") || text.StartsWith("PBEwithMD5") || text.StartsWith("PBEwithSHA-1"))
			{
				if (PbeUtilities.EndsWith(text, "RC2-CBC"))
				{
					return CipherUtilities.GetCipher("RC2/CBC");
				}
				if (PbeUtilities.EndsWith(text, "RC4"))
				{
					return CipherUtilities.GetCipher("RC4");
				}
				if (PbeUtilities.EndsWith(text, "DES-CBC"))
				{
					return CipherUtilities.GetCipher("DES/CBC");
				}
				if (PbeUtilities.EndsWith(text, "DESEDE-CBC"))
				{
					return CipherUtilities.GetCipher("DESEDE/CBC");
				}
			}
			return null;
		}

		// Token: 0x060028C3 RID: 10435 RVA: 0x000F7E5F File Offset: 0x000F6E5F
		public static string GetEncodingName(DerObjectIdentifier oid)
		{
			return (string)PbeUtilities.algorithms[oid.Id];
		}

		// Token: 0x04001CB4 RID: 7348
		private const string Pkcs5S1 = "Pkcs5S1";

		// Token: 0x04001CB5 RID: 7349
		private const string Pkcs5S2 = "Pkcs5S2";

		// Token: 0x04001CB6 RID: 7350
		private const string Pkcs12 = "Pkcs12";

		// Token: 0x04001CB7 RID: 7351
		private const string OpenSsl = "OpenSsl";

		// Token: 0x04001CB8 RID: 7352
		private static readonly Hashtable algorithms = new Hashtable();

		// Token: 0x04001CB9 RID: 7353
		private static readonly Hashtable algorithmType = new Hashtable();

		// Token: 0x04001CBA RID: 7354
		private static readonly Hashtable oids = new Hashtable();
	}
}
