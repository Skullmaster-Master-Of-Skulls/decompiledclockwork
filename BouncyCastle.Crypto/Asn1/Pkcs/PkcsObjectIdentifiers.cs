using System;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000EF RID: 239
	public abstract class PkcsObjectIdentifiers
	{
		// Token: 0x040003D1 RID: 977
		public const string Pkcs1 = "1.2.840.113549.1.1";

		// Token: 0x040003D2 RID: 978
		public const string Pkcs3 = "1.2.840.113549.1.3";

		// Token: 0x040003D3 RID: 979
		public const string Pkcs5 = "1.2.840.113549.1.5";

		// Token: 0x040003D4 RID: 980
		public const string EncryptionAlgorithm = "1.2.840.113549.3";

		// Token: 0x040003D5 RID: 981
		public const string DigestAlgorithm = "1.2.840.113549.2";

		// Token: 0x040003D6 RID: 982
		public const string Pkcs7 = "1.2.840.113549.1.7";

		// Token: 0x040003D7 RID: 983
		public const string Pkcs9 = "1.2.840.113549.1.9";

		// Token: 0x040003D8 RID: 984
		public const string CertTypes = "1.2.840.113549.1.9.22";

		// Token: 0x040003D9 RID: 985
		public const string CrlTypes = "1.2.840.113549.1.9.23";

		// Token: 0x040003DA RID: 986
		public const string IdCT = "1.2.840.113549.1.9.16.1";

		// Token: 0x040003DB RID: 987
		public const string IdCti = "1.2.840.113549.1.9.16.6";

		// Token: 0x040003DC RID: 988
		public const string IdAA = "1.2.840.113549.1.9.16.2";

		// Token: 0x040003DD RID: 989
		public const string IdSpq = "1.2.840.113549.1.9.16.5";

		// Token: 0x040003DE RID: 990
		public const string Pkcs12 = "1.2.840.113549.1.12";

		// Token: 0x040003DF RID: 991
		public const string BagTypes = "1.2.840.113549.1.12.10.1";

		// Token: 0x040003E0 RID: 992
		public const string Pkcs12PbeIds = "1.2.840.113549.1.12.1";

		// Token: 0x040003E1 RID: 993
		public static readonly DerObjectIdentifier RsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.1");

		// Token: 0x040003E2 RID: 994
		public static readonly DerObjectIdentifier MD2WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.2");

		// Token: 0x040003E3 RID: 995
		public static readonly DerObjectIdentifier MD4WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.3");

		// Token: 0x040003E4 RID: 996
		public static readonly DerObjectIdentifier MD5WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.4");

		// Token: 0x040003E5 RID: 997
		public static readonly DerObjectIdentifier Sha1WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.5");

		// Token: 0x040003E6 RID: 998
		public static readonly DerObjectIdentifier SrsaOaepEncryptionSet = new DerObjectIdentifier("1.2.840.113549.1.1.6");

		// Token: 0x040003E7 RID: 999
		public static readonly DerObjectIdentifier IdRsaesOaep = new DerObjectIdentifier("1.2.840.113549.1.1.7");

		// Token: 0x040003E8 RID: 1000
		public static readonly DerObjectIdentifier IdMgf1 = new DerObjectIdentifier("1.2.840.113549.1.1.8");

		// Token: 0x040003E9 RID: 1001
		public static readonly DerObjectIdentifier IdPSpecified = new DerObjectIdentifier("1.2.840.113549.1.1.9");

		// Token: 0x040003EA RID: 1002
		public static readonly DerObjectIdentifier IdRsassaPss = new DerObjectIdentifier("1.2.840.113549.1.1.10");

		// Token: 0x040003EB RID: 1003
		public static readonly DerObjectIdentifier Sha256WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.11");

		// Token: 0x040003EC RID: 1004
		public static readonly DerObjectIdentifier Sha384WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.12");

		// Token: 0x040003ED RID: 1005
		public static readonly DerObjectIdentifier Sha512WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.13");

		// Token: 0x040003EE RID: 1006
		public static readonly DerObjectIdentifier Sha224WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.14");

		// Token: 0x040003EF RID: 1007
		public static readonly DerObjectIdentifier DhKeyAgreement = new DerObjectIdentifier("1.2.840.113549.1.3.1");

		// Token: 0x040003F0 RID: 1008
		public static readonly DerObjectIdentifier PbeWithMD2AndDesCbc = new DerObjectIdentifier("1.2.840.113549.1.5.1");

		// Token: 0x040003F1 RID: 1009
		public static readonly DerObjectIdentifier PbeWithMD2AndRC2Cbc = new DerObjectIdentifier("1.2.840.113549.1.5.4");

		// Token: 0x040003F2 RID: 1010
		public static readonly DerObjectIdentifier PbeWithMD5AndDesCbc = new DerObjectIdentifier("1.2.840.113549.1.5.3");

		// Token: 0x040003F3 RID: 1011
		public static readonly DerObjectIdentifier PbeWithMD5AndRC2Cbc = new DerObjectIdentifier("1.2.840.113549.1.5.6");

		// Token: 0x040003F4 RID: 1012
		public static readonly DerObjectIdentifier PbeWithSha1AndDesCbc = new DerObjectIdentifier("1.2.840.113549.1.5.10");

		// Token: 0x040003F5 RID: 1013
		public static readonly DerObjectIdentifier PbeWithSha1AndRC2Cbc = new DerObjectIdentifier("1.2.840.113549.1.5.11");

		// Token: 0x040003F6 RID: 1014
		public static readonly DerObjectIdentifier IdPbeS2 = new DerObjectIdentifier("1.2.840.113549.1.5.13");

		// Token: 0x040003F7 RID: 1015
		public static readonly DerObjectIdentifier IdPbkdf2 = new DerObjectIdentifier("1.2.840.113549.1.5.12");

		// Token: 0x040003F8 RID: 1016
		public static readonly DerObjectIdentifier DesEde3Cbc = new DerObjectIdentifier("1.2.840.113549.3.7");

		// Token: 0x040003F9 RID: 1017
		public static readonly DerObjectIdentifier RC2Cbc = new DerObjectIdentifier("1.2.840.113549.3.2");

		// Token: 0x040003FA RID: 1018
		public static readonly DerObjectIdentifier MD2 = new DerObjectIdentifier("1.2.840.113549.2.2");

		// Token: 0x040003FB RID: 1019
		public static readonly DerObjectIdentifier MD4 = new DerObjectIdentifier("1.2.840.113549.2.4");

		// Token: 0x040003FC RID: 1020
		public static readonly DerObjectIdentifier MD5 = new DerObjectIdentifier("1.2.840.113549.2.5");

		// Token: 0x040003FD RID: 1021
		public static readonly DerObjectIdentifier IdHmacWithSha1 = new DerObjectIdentifier("1.2.840.113549.2.7");

		// Token: 0x040003FE RID: 1022
		public static readonly DerObjectIdentifier IdHmacWithSha224 = new DerObjectIdentifier("1.2.840.113549.2.8");

		// Token: 0x040003FF RID: 1023
		public static readonly DerObjectIdentifier IdHmacWithSha256 = new DerObjectIdentifier("1.2.840.113549.2.9");

		// Token: 0x04000400 RID: 1024
		public static readonly DerObjectIdentifier IdHmacWithSha384 = new DerObjectIdentifier("1.2.840.113549.2.10");

		// Token: 0x04000401 RID: 1025
		public static readonly DerObjectIdentifier IdHmacWithSha512 = new DerObjectIdentifier("1.2.840.113549.2.11");

		// Token: 0x04000402 RID: 1026
		public static readonly DerObjectIdentifier Data = new DerObjectIdentifier("1.2.840.113549.1.7.1");

		// Token: 0x04000403 RID: 1027
		public static readonly DerObjectIdentifier SignedData = new DerObjectIdentifier("1.2.840.113549.1.7.2");

		// Token: 0x04000404 RID: 1028
		public static readonly DerObjectIdentifier EnvelopedData = new DerObjectIdentifier("1.2.840.113549.1.7.3");

		// Token: 0x04000405 RID: 1029
		public static readonly DerObjectIdentifier SignedAndEnvelopedData = new DerObjectIdentifier("1.2.840.113549.1.7.4");

		// Token: 0x04000406 RID: 1030
		public static readonly DerObjectIdentifier DigestedData = new DerObjectIdentifier("1.2.840.113549.1.7.5");

		// Token: 0x04000407 RID: 1031
		public static readonly DerObjectIdentifier EncryptedData = new DerObjectIdentifier("1.2.840.113549.1.7.6");

		// Token: 0x04000408 RID: 1032
		public static readonly DerObjectIdentifier Pkcs9AtEmailAddress = new DerObjectIdentifier("1.2.840.113549.1.9.1");

		// Token: 0x04000409 RID: 1033
		public static readonly DerObjectIdentifier Pkcs9AtUnstructuredName = new DerObjectIdentifier("1.2.840.113549.1.9.2");

		// Token: 0x0400040A RID: 1034
		public static readonly DerObjectIdentifier Pkcs9AtContentType = new DerObjectIdentifier("1.2.840.113549.1.9.3");

		// Token: 0x0400040B RID: 1035
		public static readonly DerObjectIdentifier Pkcs9AtMessageDigest = new DerObjectIdentifier("1.2.840.113549.1.9.4");

		// Token: 0x0400040C RID: 1036
		public static readonly DerObjectIdentifier Pkcs9AtSigningTime = new DerObjectIdentifier("1.2.840.113549.1.9.5");

		// Token: 0x0400040D RID: 1037
		public static readonly DerObjectIdentifier Pkcs9AtCounterSignature = new DerObjectIdentifier("1.2.840.113549.1.9.6");

		// Token: 0x0400040E RID: 1038
		public static readonly DerObjectIdentifier Pkcs9AtChallengePassword = new DerObjectIdentifier("1.2.840.113549.1.9.7");

		// Token: 0x0400040F RID: 1039
		public static readonly DerObjectIdentifier Pkcs9AtUnstructuredAddress = new DerObjectIdentifier("1.2.840.113549.1.9.8");

		// Token: 0x04000410 RID: 1040
		public static readonly DerObjectIdentifier Pkcs9AtExtendedCertificateAttributes = new DerObjectIdentifier("1.2.840.113549.1.9.9");

		// Token: 0x04000411 RID: 1041
		public static readonly DerObjectIdentifier Pkcs9AtSigningDescription = new DerObjectIdentifier("1.2.840.113549.1.9.13");

		// Token: 0x04000412 RID: 1042
		public static readonly DerObjectIdentifier Pkcs9AtExtensionRequest = new DerObjectIdentifier("1.2.840.113549.1.9.14");

		// Token: 0x04000413 RID: 1043
		public static readonly DerObjectIdentifier Pkcs9AtSmimeCapabilities = new DerObjectIdentifier("1.2.840.113549.1.9.15");

		// Token: 0x04000414 RID: 1044
		public static readonly DerObjectIdentifier IdSmime = new DerObjectIdentifier("1.2.840.113549.1.9.16");

		// Token: 0x04000415 RID: 1045
		public static readonly DerObjectIdentifier Pkcs9AtFriendlyName = new DerObjectIdentifier("1.2.840.113549.1.9.20");

		// Token: 0x04000416 RID: 1046
		public static readonly DerObjectIdentifier Pkcs9AtLocalKeyID = new DerObjectIdentifier("1.2.840.113549.1.9.21");

		// Token: 0x04000417 RID: 1047
		[Obsolete("Use X509Certificate instead")]
		public static readonly DerObjectIdentifier X509CertType = new DerObjectIdentifier("1.2.840.113549.1.9.22.1");

		// Token: 0x04000418 RID: 1048
		public static readonly DerObjectIdentifier X509Certificate = new DerObjectIdentifier("1.2.840.113549.1.9.22.1");

		// Token: 0x04000419 RID: 1049
		public static readonly DerObjectIdentifier SdsiCertificate = new DerObjectIdentifier("1.2.840.113549.1.9.22.2");

		// Token: 0x0400041A RID: 1050
		public static readonly DerObjectIdentifier X509Crl = new DerObjectIdentifier("1.2.840.113549.1.9.23.1");

		// Token: 0x0400041B RID: 1051
		public static readonly DerObjectIdentifier IdAlg = PkcsObjectIdentifiers.IdSmime.Branch("3");

		// Token: 0x0400041C RID: 1052
		public static readonly DerObjectIdentifier IdAlgEsdh = PkcsObjectIdentifiers.IdAlg.Branch("5");

		// Token: 0x0400041D RID: 1053
		public static readonly DerObjectIdentifier IdAlgCms3DesWrap = PkcsObjectIdentifiers.IdAlg.Branch("6");

		// Token: 0x0400041E RID: 1054
		public static readonly DerObjectIdentifier IdAlgCmsRC2Wrap = PkcsObjectIdentifiers.IdAlg.Branch("7");

		// Token: 0x0400041F RID: 1055
		public static readonly DerObjectIdentifier IdAlgPwriKek = PkcsObjectIdentifiers.IdAlg.Branch("9");

		// Token: 0x04000420 RID: 1056
		public static readonly DerObjectIdentifier IdAlgSsdh = PkcsObjectIdentifiers.IdAlg.Branch("10");

		// Token: 0x04000421 RID: 1057
		public static readonly DerObjectIdentifier IdRsaKem = PkcsObjectIdentifiers.IdAlg.Branch("14");

		// Token: 0x04000422 RID: 1058
		public static readonly DerObjectIdentifier PreferSignedData = PkcsObjectIdentifiers.Pkcs9AtSmimeCapabilities.Branch("1");

		// Token: 0x04000423 RID: 1059
		public static readonly DerObjectIdentifier CannotDecryptAny = PkcsObjectIdentifiers.Pkcs9AtSmimeCapabilities.Branch("2");

		// Token: 0x04000424 RID: 1060
		public static readonly DerObjectIdentifier SmimeCapabilitiesVersions = PkcsObjectIdentifiers.Pkcs9AtSmimeCapabilities.Branch("3");

		// Token: 0x04000425 RID: 1061
		public static readonly DerObjectIdentifier IdAAReceiptRequest = PkcsObjectIdentifiers.IdSmime.Branch("2.1");

		// Token: 0x04000426 RID: 1062
		public static readonly DerObjectIdentifier IdCTAuthData = new DerObjectIdentifier("1.2.840.113549.1.9.16.1.2");

		// Token: 0x04000427 RID: 1063
		public static readonly DerObjectIdentifier IdCTTstInfo = new DerObjectIdentifier("1.2.840.113549.1.9.16.1.4");

		// Token: 0x04000428 RID: 1064
		public static readonly DerObjectIdentifier IdCTCompressedData = new DerObjectIdentifier("1.2.840.113549.1.9.16.1.9");

		// Token: 0x04000429 RID: 1065
		public static readonly DerObjectIdentifier IdCTAuthEnvelopedData = new DerObjectIdentifier("1.2.840.113549.1.9.16.1.23");

		// Token: 0x0400042A RID: 1066
		public static readonly DerObjectIdentifier IdCTTimestampedData = new DerObjectIdentifier("1.2.840.113549.1.9.16.1.31");

		// Token: 0x0400042B RID: 1067
		public static readonly DerObjectIdentifier IdCtiEtsProofOfOrigin = new DerObjectIdentifier("1.2.840.113549.1.9.16.6.1");

		// Token: 0x0400042C RID: 1068
		public static readonly DerObjectIdentifier IdCtiEtsProofOfReceipt = new DerObjectIdentifier("1.2.840.113549.1.9.16.6.2");

		// Token: 0x0400042D RID: 1069
		public static readonly DerObjectIdentifier IdCtiEtsProofOfDelivery = new DerObjectIdentifier("1.2.840.113549.1.9.16.6.3");

		// Token: 0x0400042E RID: 1070
		public static readonly DerObjectIdentifier IdCtiEtsProofOfSender = new DerObjectIdentifier("1.2.840.113549.1.9.16.6.4");

		// Token: 0x0400042F RID: 1071
		public static readonly DerObjectIdentifier IdCtiEtsProofOfApproval = new DerObjectIdentifier("1.2.840.113549.1.9.16.6.5");

		// Token: 0x04000430 RID: 1072
		public static readonly DerObjectIdentifier IdCtiEtsProofOfCreation = new DerObjectIdentifier("1.2.840.113549.1.9.16.6.6");

		// Token: 0x04000431 RID: 1073
		public static readonly DerObjectIdentifier IdAAContentHint = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.4");

		// Token: 0x04000432 RID: 1074
		public static readonly DerObjectIdentifier IdAAMsgSigDigest = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.5");

		// Token: 0x04000433 RID: 1075
		public static readonly DerObjectIdentifier IdAAContentReference = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.10");

		// Token: 0x04000434 RID: 1076
		public static readonly DerObjectIdentifier IdAAEncrypKeyPref = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.11");

		// Token: 0x04000435 RID: 1077
		public static readonly DerObjectIdentifier IdAASigningCertificate = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.12");

		// Token: 0x04000436 RID: 1078
		public static readonly DerObjectIdentifier IdAASigningCertificateV2 = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.47");

		// Token: 0x04000437 RID: 1079
		public static readonly DerObjectIdentifier IdAAContentIdentifier = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.7");

		// Token: 0x04000438 RID: 1080
		public static readonly DerObjectIdentifier IdAASignatureTimeStampToken = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.14");

		// Token: 0x04000439 RID: 1081
		public static readonly DerObjectIdentifier IdAAEtsSigPolicyID = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.15");

		// Token: 0x0400043A RID: 1082
		public static readonly DerObjectIdentifier IdAAEtsCommitmentType = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.16");

		// Token: 0x0400043B RID: 1083
		public static readonly DerObjectIdentifier IdAAEtsSignerLocation = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.17");

		// Token: 0x0400043C RID: 1084
		public static readonly DerObjectIdentifier IdAAEtsSignerAttr = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.18");

		// Token: 0x0400043D RID: 1085
		public static readonly DerObjectIdentifier IdAAEtsOtherSigCert = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.19");

		// Token: 0x0400043E RID: 1086
		public static readonly DerObjectIdentifier IdAAEtsContentTimestamp = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.20");

		// Token: 0x0400043F RID: 1087
		public static readonly DerObjectIdentifier IdAAEtsCertificateRefs = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.21");

		// Token: 0x04000440 RID: 1088
		public static readonly DerObjectIdentifier IdAAEtsRevocationRefs = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.22");

		// Token: 0x04000441 RID: 1089
		public static readonly DerObjectIdentifier IdAAEtsCertValues = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.23");

		// Token: 0x04000442 RID: 1090
		public static readonly DerObjectIdentifier IdAAEtsRevocationValues = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.24");

		// Token: 0x04000443 RID: 1091
		public static readonly DerObjectIdentifier IdAAEtsEscTimeStamp = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.25");

		// Token: 0x04000444 RID: 1092
		public static readonly DerObjectIdentifier IdAAEtsCertCrlTimestamp = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.26");

		// Token: 0x04000445 RID: 1093
		public static readonly DerObjectIdentifier IdAAEtsArchiveTimestamp = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.27");

		// Token: 0x04000446 RID: 1094
		[Obsolete("Use 'IdAAEtsSigPolicyID' instead")]
		public static readonly DerObjectIdentifier IdAASigPolicyID = PkcsObjectIdentifiers.IdAAEtsSigPolicyID;

		// Token: 0x04000447 RID: 1095
		[Obsolete("Use 'IdAAEtsCommitmentType' instead")]
		public static readonly DerObjectIdentifier IdAACommitmentType = PkcsObjectIdentifiers.IdAAEtsCommitmentType;

		// Token: 0x04000448 RID: 1096
		[Obsolete("Use 'IdAAEtsSignerLocation' instead")]
		public static readonly DerObjectIdentifier IdAASignerLocation = PkcsObjectIdentifiers.IdAAEtsSignerLocation;

		// Token: 0x04000449 RID: 1097
		[Obsolete("Use 'IdAAEtsOtherSigCert' instead")]
		public static readonly DerObjectIdentifier IdAAOtherSigCert = PkcsObjectIdentifiers.IdAAEtsOtherSigCert;

		// Token: 0x0400044A RID: 1098
		public static readonly DerObjectIdentifier IdSpqEtsUri = new DerObjectIdentifier("1.2.840.113549.1.9.16.5.1");

		// Token: 0x0400044B RID: 1099
		public static readonly DerObjectIdentifier IdSpqEtsUNotice = new DerObjectIdentifier("1.2.840.113549.1.9.16.5.2");

		// Token: 0x0400044C RID: 1100
		public static readonly DerObjectIdentifier KeyBag = new DerObjectIdentifier("1.2.840.113549.1.12.10.1.1");

		// Token: 0x0400044D RID: 1101
		public static readonly DerObjectIdentifier Pkcs8ShroudedKeyBag = new DerObjectIdentifier("1.2.840.113549.1.12.10.1.2");

		// Token: 0x0400044E RID: 1102
		public static readonly DerObjectIdentifier CertBag = new DerObjectIdentifier("1.2.840.113549.1.12.10.1.3");

		// Token: 0x0400044F RID: 1103
		public static readonly DerObjectIdentifier CrlBag = new DerObjectIdentifier("1.2.840.113549.1.12.10.1.4");

		// Token: 0x04000450 RID: 1104
		public static readonly DerObjectIdentifier SecretBag = new DerObjectIdentifier("1.2.840.113549.1.12.10.1.5");

		// Token: 0x04000451 RID: 1105
		public static readonly DerObjectIdentifier SafeContentsBag = new DerObjectIdentifier("1.2.840.113549.1.12.10.1.6");

		// Token: 0x04000452 RID: 1106
		public static readonly DerObjectIdentifier PbeWithShaAnd128BitRC4 = new DerObjectIdentifier("1.2.840.113549.1.12.1.1");

		// Token: 0x04000453 RID: 1107
		public static readonly DerObjectIdentifier PbeWithShaAnd40BitRC4 = new DerObjectIdentifier("1.2.840.113549.1.12.1.2");

		// Token: 0x04000454 RID: 1108
		public static readonly DerObjectIdentifier PbeWithShaAnd3KeyTripleDesCbc = new DerObjectIdentifier("1.2.840.113549.1.12.1.3");

		// Token: 0x04000455 RID: 1109
		public static readonly DerObjectIdentifier PbeWithShaAnd2KeyTripleDesCbc = new DerObjectIdentifier("1.2.840.113549.1.12.1.4");

		// Token: 0x04000456 RID: 1110
		public static readonly DerObjectIdentifier PbeWithShaAnd128BitRC2Cbc = new DerObjectIdentifier("1.2.840.113549.1.12.1.5");

		// Token: 0x04000457 RID: 1111
		public static readonly DerObjectIdentifier PbewithShaAnd40BitRC2Cbc = new DerObjectIdentifier("1.2.840.113549.1.12.1.6");
	}
}
