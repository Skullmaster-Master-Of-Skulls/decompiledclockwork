using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Crypto.Agreement;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000490 RID: 1168
	public abstract class TlsDHUtilities
	{
		// Token: 0x06001F11 RID: 7953 RVA: 0x000A360C File Offset: 0x000A260C
		private static BigInteger FromHex(string hex)
		{
			return new BigInteger(1, Hex.Decode(hex));
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x000A3628 File Offset: 0x000A2628
		private static DHParameters FromSafeP(string hexP)
		{
			BigInteger bigInteger = TlsDHUtilities.FromHex(hexP);
			BigInteger bigInteger2 = bigInteger.ShiftRight(1);
			return new DHParameters(bigInteger, TlsDHUtilities.Two, bigInteger2);
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x000A3650 File Offset: 0x000A2650
		public static void AddNegotiatedDheGroupsClientExtension(IDictionary extensions, byte[] dheGroups)
		{
			extensions[ExtensionType.negotiated_ff_dhe_groups] = TlsDHUtilities.CreateNegotiatedDheGroupsClientExtension(dheGroups);
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x000A3674 File Offset: 0x000A2674
		public static void AddNegotiatedDheGroupsServerExtension(IDictionary extensions, byte dheGroup)
		{
			extensions[ExtensionType.negotiated_ff_dhe_groups] = TlsDHUtilities.CreateNegotiatedDheGroupsServerExtension(dheGroup);
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x000A3698 File Offset: 0x000A2698
		public static byte[] GetNegotiatedDheGroupsClientExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, ExtensionType.negotiated_ff_dhe_groups);
			if (extensionData != null)
			{
				return TlsDHUtilities.ReadNegotiatedDheGroupsClientExtension(extensionData);
			}
			return null;
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x000A36BC File Offset: 0x000A26BC
		public static short GetNegotiatedDheGroupsServerExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, ExtensionType.negotiated_ff_dhe_groups);
			if (extensionData != null)
			{
				return (short)TlsDHUtilities.ReadNegotiatedDheGroupsServerExtension(extensionData);
			}
			return -1;
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x000A36E0 File Offset: 0x000A26E0
		public static byte[] CreateNegotiatedDheGroupsClientExtension(byte[] dheGroups)
		{
			if (dheGroups == null || dheGroups.Length < 1 || dheGroups.Length > 255)
			{
				throw new TlsFatalAlert(80);
			}
			return TlsUtilities.EncodeUint8ArrayWithUint8Length(dheGroups);
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x000A3710 File Offset: 0x000A2710
		public static byte[] CreateNegotiatedDheGroupsServerExtension(byte dheGroup)
		{
			return new byte[] { dheGroup };
		}

		// Token: 0x06001F19 RID: 7961 RVA: 0x000A372C File Offset: 0x000A272C
		public static byte[] ReadNegotiatedDheGroupsClientExtension(byte[] extensionData)
		{
			if (extensionData == null)
			{
				throw new ArgumentNullException("extensionData");
			}
			MemoryStream memoryStream = new MemoryStream(extensionData, false);
			byte b = TlsUtilities.ReadUint8(memoryStream);
			if (b < 1)
			{
				throw new TlsFatalAlert(50);
			}
			byte[] array = TlsUtilities.ReadUint8Array((int)b, memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
			return array;
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x000A3774 File Offset: 0x000A2774
		public static byte ReadNegotiatedDheGroupsServerExtension(byte[] extensionData)
		{
			if (extensionData == null)
			{
				throw new ArgumentNullException("extensionData");
			}
			if (extensionData.Length != 1)
			{
				throw new TlsFatalAlert(50);
			}
			return extensionData[0];
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x000A37A0 File Offset: 0x000A27A0
		public static DHParameters GetParametersForDHEGroup(short dheGroup)
		{
			switch (dheGroup)
			{
			case 0:
				return TlsDHUtilities.draft_ffdhe2432;
			case 1:
				return TlsDHUtilities.draft_ffdhe3072;
			case 2:
				return TlsDHUtilities.draft_ffdhe4096;
			case 3:
				return TlsDHUtilities.draft_ffdhe6144;
			case 4:
				return TlsDHUtilities.draft_ffdhe8192;
			default:
				return null;
			}
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x000A37EC File Offset: 0x000A27EC
		public static bool ContainsDheCipherSuites(int[] cipherSuites)
		{
			for (int i = 0; i < cipherSuites.Length; i++)
			{
				if (TlsDHUtilities.IsDheCipherSuite(cipherSuites[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x000A3814 File Offset: 0x000A2814
		public static bool IsDheCipherSuite(int cipherSuite)
		{
			if (cipherSuite <= 163)
			{
				if (cipherSuite <= 57)
				{
					if (cipherSuite <= 45)
					{
						switch (cipherSuite)
						{
						case 17:
						case 18:
						case 19:
						case 20:
						case 21:
						case 22:
							break;
						default:
							if (cipherSuite != 45)
							{
								return false;
							}
							break;
						}
					}
					else
					{
						switch (cipherSuite)
						{
						case 50:
						case 51:
							break;
						default:
							switch (cipherSuite)
							{
							case 56:
							case 57:
								break;
							default:
								return false;
							}
							break;
						}
					}
				}
				else if (cipherSuite <= 69)
				{
					if (cipherSuite != 64)
					{
						switch (cipherSuite)
						{
						case 68:
						case 69:
							break;
						default:
							return false;
						}
					}
				}
				else
				{
					switch (cipherSuite)
					{
					case 103:
					case 106:
					case 107:
						break;
					case 104:
					case 105:
						return false;
					default:
						switch (cipherSuite)
						{
						case 135:
						case 136:
						case 142:
						case 143:
						case 144:
						case 145:
							break;
						case 137:
						case 138:
						case 139:
						case 140:
						case 141:
							return false;
						default:
							switch (cipherSuite)
							{
							case 153:
							case 154:
							case 158:
							case 159:
							case 162:
							case 163:
								break;
							case 155:
							case 156:
							case 157:
							case 160:
							case 161:
								return false;
							default:
								return false;
							}
							break;
						}
						break;
					}
				}
			}
			else if (cipherSuite <= 49281)
			{
				if (cipherSuite <= 181)
				{
					switch (cipherSuite)
					{
					case 170:
					case 171:
						break;
					default:
						switch (cipherSuite)
						{
						case 178:
						case 179:
						case 180:
						case 181:
							break;
						default:
							return false;
						}
						break;
					}
				}
				else
				{
					switch (cipherSuite)
					{
					case 189:
					case 190:
						break;
					default:
						switch (cipherSuite)
						{
						case 195:
						case 196:
							break;
						default:
							switch (cipherSuite)
							{
							case 49276:
							case 49277:
							case 49280:
							case 49281:
								break;
							case 49278:
							case 49279:
								return false;
							default:
								return false;
							}
							break;
						}
						break;
					}
				}
			}
			else if (cipherSuite <= 49303)
			{
				switch (cipherSuite)
				{
				case 49296:
				case 49297:
					break;
				default:
					switch (cipherSuite)
					{
					case 49302:
					case 49303:
						break;
					default:
						return false;
					}
					break;
				}
			}
			else
			{
				switch (cipherSuite)
				{
				case 49310:
				case 49311:
				case 49314:
				case 49315:
				case 49318:
				case 49319:
				case 49322:
				case 49323:
					break;
				case 49312:
				case 49313:
				case 49316:
				case 49317:
				case 49320:
				case 49321:
					return false;
				default:
					if (cipherSuite != 52245)
					{
						switch (cipherSuite)
						{
						case 58396:
						case 58397:
						case 58398:
						case 58399:
							break;
						default:
							return false;
						}
					}
					break;
				}
			}
			return true;
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x000A3A7C File Offset: 0x000A2A7C
		public static bool AreCompatibleParameters(DHParameters a, DHParameters b)
		{
			return a.P.Equals(b.P) && a.G.Equals(b.G);
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x000A3AB0 File Offset: 0x000A2AB0
		public static byte[] CalculateDHBasicAgreement(DHPublicKeyParameters publicKey, DHPrivateKeyParameters privateKey)
		{
			DHBasicAgreement dhbasicAgreement = new DHBasicAgreement();
			dhbasicAgreement.Init(privateKey);
			BigInteger bigInteger = dhbasicAgreement.CalculateAgreement(publicKey);
			return BigIntegers.AsUnsignedByteArray(bigInteger);
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x000A3AD8 File Offset: 0x000A2AD8
		public static AsymmetricCipherKeyPair GenerateDHKeyPair(SecureRandom random, DHParameters dhParams)
		{
			DHBasicKeyPairGenerator dhbasicKeyPairGenerator = new DHBasicKeyPairGenerator();
			dhbasicKeyPairGenerator.Init(new DHKeyGenerationParameters(random, dhParams));
			return dhbasicKeyPairGenerator.GenerateKeyPair();
		}

		// Token: 0x06001F21 RID: 7969 RVA: 0x000A3B00 File Offset: 0x000A2B00
		public static DHPrivateKeyParameters GenerateEphemeralClientKeyExchange(SecureRandom random, DHParameters dhParams, Stream output)
		{
			AsymmetricCipherKeyPair asymmetricCipherKeyPair = TlsDHUtilities.GenerateDHKeyPair(random, dhParams);
			DHPublicKeyParameters dhpublicKeyParameters = (DHPublicKeyParameters)asymmetricCipherKeyPair.Public;
			TlsDHUtilities.WriteDHParameter(dhpublicKeyParameters.Y, output);
			return (DHPrivateKeyParameters)asymmetricCipherKeyPair.Private;
		}

		// Token: 0x06001F22 RID: 7970 RVA: 0x000A3B38 File Offset: 0x000A2B38
		public static DHPrivateKeyParameters GenerateEphemeralServerKeyExchange(SecureRandom random, DHParameters dhParams, Stream output)
		{
			AsymmetricCipherKeyPair asymmetricCipherKeyPair = TlsDHUtilities.GenerateDHKeyPair(random, dhParams);
			DHPublicKeyParameters dhpublicKeyParameters = (DHPublicKeyParameters)asymmetricCipherKeyPair.Public;
			new ServerDHParams(dhpublicKeyParameters).Encode(output);
			return (DHPrivateKeyParameters)asymmetricCipherKeyPair.Private;
		}

		// Token: 0x06001F23 RID: 7971 RVA: 0x000A3B70 File Offset: 0x000A2B70
		public static DHParameters ValidateDHParameters(DHParameters parameters)
		{
			BigInteger p = parameters.P;
			BigInteger g = parameters.G;
			if (!p.IsProbablePrime(2))
			{
				throw new TlsFatalAlert(47);
			}
			if (g.CompareTo(TlsDHUtilities.Two) < 0 || g.CompareTo(p.Subtract(TlsDHUtilities.Two)) > 0)
			{
				throw new TlsFatalAlert(47);
			}
			return parameters;
		}

		// Token: 0x06001F24 RID: 7972 RVA: 0x000A3BC8 File Offset: 0x000A2BC8
		public static DHPublicKeyParameters ValidateDHPublicKey(DHPublicKeyParameters key)
		{
			DHParameters dhparameters = TlsDHUtilities.ValidateDHParameters(key.Parameters);
			BigInteger y = key.Y;
			if (y.CompareTo(TlsDHUtilities.Two) < 0 || y.CompareTo(dhparameters.P.Subtract(TlsDHUtilities.Two)) > 0)
			{
				throw new TlsFatalAlert(47);
			}
			return key;
		}

		// Token: 0x06001F25 RID: 7973 RVA: 0x000A3C18 File Offset: 0x000A2C18
		public static BigInteger ReadDHParameter(Stream input)
		{
			return new BigInteger(1, TlsUtilities.ReadOpaque16(input));
		}

		// Token: 0x06001F26 RID: 7974 RVA: 0x000A3C34 File Offset: 0x000A2C34
		public static void WriteDHParameter(BigInteger x, Stream output)
		{
			TlsUtilities.WriteOpaque16(BigIntegers.AsUnsignedByteArray(x), output);
		}

		// Token: 0x04001430 RID: 5168
		internal static readonly BigInteger Two = BigInteger.Two;

		// Token: 0x04001431 RID: 5169
		private static readonly string draft_ffdhe2432_p = "FFFFFFFFFFFFFFFFADF85458A2BB4A9AAFDC5620273D3CF1D8B9C583CE2D3695A9E13641146433FBCC939DCE249B3EF97D2FE363630C75D8F681B202AEC4617AD3DF1ED5D5FD65612433F51F5F066ED0856365553DED1AF3B557135E7F57C935984F0C70E0E68B77E2A689DAF3EFE8721DF158A136ADE73530ACCA4F483A797ABC0AB182B324FB61D108A94BB2C8E3FBB96ADAB760D7F4681D4F42A3DE394DF4AE56EDE76372BB190B07A7C8EE0A6D709E02FCE1CDF7E2ECC03404CD28342F619172FE9CE98583FF8E4F1232EEF28183C3FE3B1B4C6FAD733BB5FCBC2EC22005C58EF1837D1683B2C6F34A26C1B2EFFA886B4238611FCFDCDE355B3B6519035BBC34F4DEF99C023861B46FC9D6E6C9077AD91D2691F7F7EE598CB0FAC186D91CAEFE13098533C8B3FFFFFFFFFFFFFFFF";

		// Token: 0x04001432 RID: 5170
		internal static readonly DHParameters draft_ffdhe2432 = TlsDHUtilities.FromSafeP(TlsDHUtilities.draft_ffdhe2432_p);

		// Token: 0x04001433 RID: 5171
		private static readonly string draft_ffdhe3072_p = "FFFFFFFFFFFFFFFFADF85458A2BB4A9AAFDC5620273D3CF1D8B9C583CE2D3695A9E13641146433FBCC939DCE249B3EF97D2FE363630C75D8F681B202AEC4617AD3DF1ED5D5FD65612433F51F5F066ED0856365553DED1AF3B557135E7F57C935984F0C70E0E68B77E2A689DAF3EFE8721DF158A136ADE73530ACCA4F483A797ABC0AB182B324FB61D108A94BB2C8E3FBB96ADAB760D7F4681D4F42A3DE394DF4AE56EDE76372BB190B07A7C8EE0A6D709E02FCE1CDF7E2ECC03404CD28342F619172FE9CE98583FF8E4F1232EEF28183C3FE3B1B4C6FAD733BB5FCBC2EC22005C58EF1837D1683B2C6F34A26C1B2EFFA886B4238611FCFDCDE355B3B6519035BBC34F4DEF99C023861B46FC9D6E6C9077AD91D2691F7F7EE598CB0FAC186D91CAEFE130985139270B4130C93BC437944F4FD4452E2D74DD364F2E21E71F54BFF5CAE82AB9C9DF69EE86D2BC522363A0DABC521979B0DEADA1DBF9A42D5C4484E0ABCD06BFA53DDEF3C1B20EE3FD59D7C25E41D2B66C62E37FFFFFFFFFFFFFFFF";

		// Token: 0x04001434 RID: 5172
		internal static readonly DHParameters draft_ffdhe3072 = TlsDHUtilities.FromSafeP(TlsDHUtilities.draft_ffdhe3072_p);

		// Token: 0x04001435 RID: 5173
		private static readonly string draft_ffdhe4096_p = "FFFFFFFFFFFFFFFFADF85458A2BB4A9AAFDC5620273D3CF1D8B9C583CE2D3695A9E13641146433FBCC939DCE249B3EF97D2FE363630C75D8F681B202AEC4617AD3DF1ED5D5FD65612433F51F5F066ED0856365553DED1AF3B557135E7F57C935984F0C70E0E68B77E2A689DAF3EFE8721DF158A136ADE73530ACCA4F483A797ABC0AB182B324FB61D108A94BB2C8E3FBB96ADAB760D7F4681D4F42A3DE394DF4AE56EDE76372BB190B07A7C8EE0A6D709E02FCE1CDF7E2ECC03404CD28342F619172FE9CE98583FF8E4F1232EEF28183C3FE3B1B4C6FAD733BB5FCBC2EC22005C58EF1837D1683B2C6F34A26C1B2EFFA886B4238611FCFDCDE355B3B6519035BBC34F4DEF99C023861B46FC9D6E6C9077AD91D2691F7F7EE598CB0FAC186D91CAEFE130985139270B4130C93BC437944F4FD4452E2D74DD364F2E21E71F54BFF5CAE82AB9C9DF69EE86D2BC522363A0DABC521979B0DEADA1DBF9A42D5C4484E0ABCD06BFA53DDEF3C1B20EE3FD59D7C25E41D2B669E1EF16E6F52C3164DF4FB7930E9E4E58857B6AC7D5F42D69F6D187763CF1D5503400487F55BA57E31CC7A7135C886EFB4318AED6A1E012D9E6832A907600A918130C46DC778F971AD0038092999A333CB8B7A1A1DB93D7140003C2A4ECEA9F98D0ACC0A8291CDCEC97DCF8EC9B55A7F88A46B4DB5A851F44182E1C68A007E5E655F6AFFFFFFFFFFFFFFFF";

		// Token: 0x04001436 RID: 5174
		internal static readonly DHParameters draft_ffdhe4096 = TlsDHUtilities.FromSafeP(TlsDHUtilities.draft_ffdhe4096_p);

		// Token: 0x04001437 RID: 5175
		private static readonly string draft_ffdhe6144_p = "FFFFFFFFFFFFFFFFADF85458A2BB4A9AAFDC5620273D3CF1D8B9C583CE2D3695A9E13641146433FBCC939DCE249B3EF97D2FE363630C75D8F681B202AEC4617AD3DF1ED5D5FD65612433F51F5F066ED0856365553DED1AF3B557135E7F57C935984F0C70E0E68B77E2A689DAF3EFE8721DF158A136ADE73530ACCA4F483A797ABC0AB182B324FB61D108A94BB2C8E3FBB96ADAB760D7F4681D4F42A3DE394DF4AE56EDE76372BB190B07A7C8EE0A6D709E02FCE1CDF7E2ECC03404CD28342F619172FE9CE98583FF8E4F1232EEF28183C3FE3B1B4C6FAD733BB5FCBC2EC22005C58EF1837D1683B2C6F34A26C1B2EFFA886B4238611FCFDCDE355B3B6519035BBC34F4DEF99C023861B46FC9D6E6C9077AD91D2691F7F7EE598CB0FAC186D91CAEFE130985139270B4130C93BC437944F4FD4452E2D74DD364F2E21E71F54BFF5CAE82AB9C9DF69EE86D2BC522363A0DABC521979B0DEADA1DBF9A42D5C4484E0ABCD06BFA53DDEF3C1B20EE3FD59D7C25E41D2B669E1EF16E6F52C3164DF4FB7930E9E4E58857B6AC7D5F42D69F6D187763CF1D5503400487F55BA57E31CC7A7135C886EFB4318AED6A1E012D9E6832A907600A918130C46DC778F971AD0038092999A333CB8B7A1A1DB93D7140003C2A4ECEA9F98D0ACC0A8291CDCEC97DCF8EC9B55A7F88A46B4DB5A851F44182E1C68A007E5E0DD9020BFD64B645036C7A4E677D2C38532A3A23BA4442CAF53EA63BB454329B7624C8917BDD64B1C0FD4CB38E8C334C701C3ACDAD0657FCCFEC719B1F5C3E4E46041F388147FB4CFDB477A52471F7A9A96910B855322EDB6340D8A00EF092350511E30ABEC1FFF9E3A26E7FB29F8C183023C3587E38DA0077D9B4763E4E4B94B2BBC194C6651E77CAF992EEAAC0232A281BF6B3A739C1226116820AE8DB5847A67CBEF9C9091B462D538CD72B03746AE77F5E62292C311562A846505DC82DB854338AE49F5235C95B91178CCF2DD5CACEF403EC9D1810C6272B045B3B71F9DC6B80D63FDD4A8E9ADB1E6962A69526D43161C1A41D570D7938DAD4A40E329CD0E40E65FFFFFFFFFFFFFFFF";

		// Token: 0x04001438 RID: 5176
		internal static readonly DHParameters draft_ffdhe6144 = TlsDHUtilities.FromSafeP(TlsDHUtilities.draft_ffdhe6144_p);

		// Token: 0x04001439 RID: 5177
		private static readonly string draft_ffdhe8192_p = "FFFFFFFFFFFFFFFFADF85458A2BB4A9AAFDC5620273D3CF1D8B9C583CE2D3695A9E13641146433FBCC939DCE249B3EF97D2FE363630C75D8F681B202AEC4617AD3DF1ED5D5FD65612433F51F5F066ED0856365553DED1AF3B557135E7F57C935984F0C70E0E68B77E2A689DAF3EFE8721DF158A136ADE73530ACCA4F483A797ABC0AB182B324FB61D108A94BB2C8E3FBB96ADAB760D7F4681D4F42A3DE394DF4AE56EDE76372BB190B07A7C8EE0A6D709E02FCE1CDF7E2ECC03404CD28342F619172FE9CE98583FF8E4F1232EEF28183C3FE3B1B4C6FAD733BB5FCBC2EC22005C58EF1837D1683B2C6F34A26C1B2EFFA886B4238611FCFDCDE355B3B6519035BBC34F4DEF99C023861B46FC9D6E6C9077AD91D2691F7F7EE598CB0FAC186D91CAEFE130985139270B4130C93BC437944F4FD4452E2D74DD364F2E21E71F54BFF5CAE82AB9C9DF69EE86D2BC522363A0DABC521979B0DEADA1DBF9A42D5C4484E0ABCD06BFA53DDEF3C1B20EE3FD59D7C25E41D2B669E1EF16E6F52C3164DF4FB7930E9E4E58857B6AC7D5F42D69F6D187763CF1D5503400487F55BA57E31CC7A7135C886EFB4318AED6A1E012D9E6832A907600A918130C46DC778F971AD0038092999A333CB8B7A1A1DB93D7140003C2A4ECEA9F98D0ACC0A8291CDCEC97DCF8EC9B55A7F88A46B4DB5A851F44182E1C68A007E5E0DD9020BFD64B645036C7A4E677D2C38532A3A23BA4442CAF53EA63BB454329B7624C8917BDD64B1C0FD4CB38E8C334C701C3ACDAD0657FCCFEC719B1F5C3E4E46041F388147FB4CFDB477A52471F7A9A96910B855322EDB6340D8A00EF092350511E30ABEC1FFF9E3A26E7FB29F8C183023C3587E38DA0077D9B4763E4E4B94B2BBC194C6651E77CAF992EEAAC0232A281BF6B3A739C1226116820AE8DB5847A67CBEF9C9091B462D538CD72B03746AE77F5E62292C311562A846505DC82DB854338AE49F5235C95B91178CCF2DD5CACEF403EC9D1810C6272B045B3B71F9DC6B80D63FDD4A8E9ADB1E6962A69526D43161C1A41D570D7938DAD4A40E329CCFF46AAA36AD004CF600C8381E425A31D951AE64FDB23FCEC9509D43687FEB69EDD1CC5E0B8CC3BDF64B10EF86B63142A3AB8829555B2F747C932665CB2C0F1CC01BD70229388839D2AF05E454504AC78B7582822846C0BA35C35F5C59160CC046FD8251541FC68C9C86B022BB7099876A460E7451A8A93109703FEE1C217E6C3826E52C51AA691E0E423CFC99E9E31650C1217B624816CDAD9A95F9D5B8019488D9C0A0A1FE3075A577E23183F81D4A3F2FA4571EFC8CE0BA8A4FE8B6855DFE72B0A66EDED2FBABFBE58A30FAFABE1C5D71A87E2F741EF8C1FE86FEA6BBFDE530677F0D97D11D49F7A8443D0822E506A9F4614E011E2A94838FF88CD68C8BB7C5C6424CFFFFFFFFFFFFFFFF";

		// Token: 0x0400143A RID: 5178
		internal static readonly DHParameters draft_ffdhe8192 = TlsDHUtilities.FromSafeP(TlsDHUtilities.draft_ffdhe8192_p);
	}
}
