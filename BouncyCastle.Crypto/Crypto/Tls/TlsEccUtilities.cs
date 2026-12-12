using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto.Agreement;
using Org.BouncyCastle.Crypto.EC;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Math.Field;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000493 RID: 1171
	public abstract class TlsEccUtilities
	{
		// Token: 0x06001F36 RID: 7990 RVA: 0x000A3EB0 File Offset: 0x000A2EB0
		public static void AddSupportedEllipticCurvesExtension(IDictionary extensions, int[] namedCurves)
		{
			extensions[10] = TlsEccUtilities.CreateSupportedEllipticCurvesExtension(namedCurves);
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x000A3ED0 File Offset: 0x000A2ED0
		public static void AddSupportedPointFormatsExtension(IDictionary extensions, byte[] ecPointFormats)
		{
			extensions[11] = TlsEccUtilities.CreateSupportedPointFormatsExtension(ecPointFormats);
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x000A3EF0 File Offset: 0x000A2EF0
		public static int[] GetSupportedEllipticCurvesExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 10);
			if (extensionData != null)
			{
				return TlsEccUtilities.ReadSupportedEllipticCurvesExtension(extensionData);
			}
			return null;
		}

		// Token: 0x06001F39 RID: 7993 RVA: 0x000A3F14 File Offset: 0x000A2F14
		public static byte[] GetSupportedPointFormatsExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 11);
			if (extensionData != null)
			{
				return TlsEccUtilities.ReadSupportedPointFormatsExtension(extensionData);
			}
			return null;
		}

		// Token: 0x06001F3A RID: 7994 RVA: 0x000A3F38 File Offset: 0x000A2F38
		public static byte[] CreateSupportedEllipticCurvesExtension(int[] namedCurves)
		{
			if (namedCurves == null || namedCurves.Length < 1)
			{
				throw new TlsFatalAlert(80);
			}
			return TlsUtilities.EncodeUint16ArrayWithUint16Length(namedCurves);
		}

		// Token: 0x06001F3B RID: 7995 RVA: 0x000A3F5C File Offset: 0x000A2F5C
		public static byte[] CreateSupportedPointFormatsExtension(byte[] ecPointFormats)
		{
			if (ecPointFormats == null || !Arrays.Contains(ecPointFormats, 0))
			{
				ecPointFormats = Arrays.Append(ecPointFormats, 0);
			}
			return TlsUtilities.EncodeUint8ArrayWithUint8Length(ecPointFormats);
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x000A3F84 File Offset: 0x000A2F84
		public static int[] ReadSupportedEllipticCurvesExtension(byte[] extensionData)
		{
			if (extensionData == null)
			{
				throw new ArgumentNullException("extensionData");
			}
			MemoryStream memoryStream = new MemoryStream(extensionData, false);
			int num = TlsUtilities.ReadUint16(memoryStream);
			if (num < 2 || (num & 1) != 0)
			{
				throw new TlsFatalAlert(50);
			}
			int[] array = TlsUtilities.ReadUint16Array(num / 2, memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
			return array;
		}

		// Token: 0x06001F3D RID: 7997 RVA: 0x000A3FD0 File Offset: 0x000A2FD0
		public static byte[] ReadSupportedPointFormatsExtension(byte[] extensionData)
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
			if (!Arrays.Contains(array, 0))
			{
				throw new TlsFatalAlert(47);
			}
			return array;
		}

		// Token: 0x06001F3E RID: 7998 RVA: 0x000A4028 File Offset: 0x000A3028
		public static string GetNameOfNamedCurve(int namedCurve)
		{
			if (!TlsEccUtilities.IsSupportedNamedCurve(namedCurve))
			{
				return null;
			}
			return TlsEccUtilities.CurveNames[namedCurve - 1];
		}

		// Token: 0x06001F3F RID: 7999 RVA: 0x000A4048 File Offset: 0x000A3048
		public static ECDomainParameters GetParametersForNamedCurve(int namedCurve)
		{
			string nameOfNamedCurve = TlsEccUtilities.GetNameOfNamedCurve(namedCurve);
			if (nameOfNamedCurve == null)
			{
				return null;
			}
			X9ECParameters x9ECParameters = CustomNamedCurves.GetByName(nameOfNamedCurve);
			if (x9ECParameters == null)
			{
				x9ECParameters = ECNamedCurveTable.GetByName(nameOfNamedCurve);
				if (x9ECParameters == null)
				{
					return null;
				}
			}
			return new ECDomainParameters(x9ECParameters.Curve, x9ECParameters.G, x9ECParameters.N, x9ECParameters.H, x9ECParameters.GetSeed());
		}

		// Token: 0x06001F40 RID: 8000 RVA: 0x000A409C File Offset: 0x000A309C
		public static bool HasAnySupportedNamedCurves()
		{
			return TlsEccUtilities.CurveNames.Length > 0;
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x000A40B4 File Offset: 0x000A30B4
		public static bool ContainsEccCipherSuites(int[] cipherSuites)
		{
			for (int i = 0; i < cipherSuites.Length; i++)
			{
				if (TlsEccUtilities.IsEccCipherSuite(cipherSuites[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001F42 RID: 8002 RVA: 0x000A40DC File Offset: 0x000A30DC
		public static bool IsEccCipherSuite(int cipherSuite)
		{
			if (cipherSuite <= 49307)
			{
				switch (cipherSuite)
				{
				case 49153:
				case 49154:
				case 49155:
				case 49156:
				case 49157:
				case 49158:
				case 49159:
				case 49160:
				case 49161:
				case 49162:
				case 49163:
				case 49164:
				case 49165:
				case 49166:
				case 49167:
				case 49168:
				case 49169:
				case 49170:
				case 49171:
				case 49172:
				case 49173:
				case 49174:
				case 49175:
				case 49176:
				case 49177:
				case 49187:
				case 49188:
				case 49189:
				case 49190:
				case 49191:
				case 49192:
				case 49193:
				case 49194:
				case 49195:
				case 49196:
				case 49197:
				case 49198:
				case 49199:
				case 49200:
				case 49201:
				case 49202:
				case 49203:
				case 49204:
				case 49205:
				case 49206:
				case 49207:
				case 49208:
				case 49209:
				case 49210:
				case 49211:
					break;
				case 49178:
				case 49179:
				case 49180:
				case 49181:
				case 49182:
				case 49183:
				case 49184:
				case 49185:
				case 49186:
					return false;
				default:
					switch (cipherSuite)
					{
					case 49266:
					case 49267:
					case 49268:
					case 49269:
					case 49270:
					case 49271:
					case 49272:
					case 49273:
					case 49286:
					case 49287:
					case 49288:
					case 49289:
					case 49290:
					case 49291:
					case 49292:
					case 49293:
						break;
					case 49274:
					case 49275:
					case 49276:
					case 49277:
					case 49278:
					case 49279:
					case 49280:
					case 49281:
					case 49282:
					case 49283:
					case 49284:
					case 49285:
						return false;
					default:
						switch (cipherSuite)
						{
						case 49306:
						case 49307:
							break;
						default:
							return false;
						}
						break;
					}
					break;
				}
			}
			else
			{
				switch (cipherSuite)
				{
				case 49324:
				case 49325:
				case 49326:
				case 49327:
					break;
				default:
					switch (cipherSuite)
					{
					case 52243:
					case 52244:
						break;
					default:
						switch (cipherSuite)
						{
						case 58386:
						case 58387:
						case 58388:
						case 58389:
						case 58392:
						case 58393:
							break;
						case 58390:
						case 58391:
							return false;
						default:
							return false;
						}
						break;
					}
					break;
				}
			}
			return true;
		}

		// Token: 0x06001F43 RID: 8003 RVA: 0x000A42E4 File Offset: 0x000A32E4
		public static bool AreOnSameCurve(ECDomainParameters a, ECDomainParameters b)
		{
			return a.Curve.Equals(b.Curve) && a.G.Equals(b.G) && a.N.Equals(b.N) && a.H.Equals(b.H);
		}

		// Token: 0x06001F44 RID: 8004 RVA: 0x000A4340 File Offset: 0x000A3340
		public static bool IsSupportedNamedCurve(int namedCurve)
		{
			return namedCurve > 0 && namedCurve <= TlsEccUtilities.CurveNames.Length;
		}

		// Token: 0x06001F45 RID: 8005 RVA: 0x000A4360 File Offset: 0x000A3360
		public static bool IsCompressionPreferred(byte[] ecPointFormats, byte compressionFormat)
		{
			if (ecPointFormats == null)
			{
				return false;
			}
			foreach (byte b in ecPointFormats)
			{
				if (b == 0)
				{
					return false;
				}
				if (b == compressionFormat)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001F46 RID: 8006 RVA: 0x000A4390 File Offset: 0x000A3390
		public static byte[] SerializeECFieldElement(int fieldSize, BigInteger x)
		{
			return BigIntegers.AsUnsignedByteArray((fieldSize + 7) / 8, x);
		}

		// Token: 0x06001F47 RID: 8007 RVA: 0x000A43A8 File Offset: 0x000A33A8
		public static byte[] SerializeECPoint(byte[] ecPointFormats, ECPoint point)
		{
			ECCurve curve = point.Curve;
			bool flag = false;
			if (ECAlgorithms.IsFpCurve(curve))
			{
				flag = TlsEccUtilities.IsCompressionPreferred(ecPointFormats, 1);
			}
			else if (ECAlgorithms.IsF2mCurve(curve))
			{
				flag = TlsEccUtilities.IsCompressionPreferred(ecPointFormats, 2);
			}
			return point.GetEncoded(flag);
		}

		// Token: 0x06001F48 RID: 8008 RVA: 0x000A43E8 File Offset: 0x000A33E8
		public static byte[] SerializeECPublicKey(byte[] ecPointFormats, ECPublicKeyParameters keyParameters)
		{
			return TlsEccUtilities.SerializeECPoint(ecPointFormats, keyParameters.Q);
		}

		// Token: 0x06001F49 RID: 8009 RVA: 0x000A4404 File Offset: 0x000A3404
		public static BigInteger DeserializeECFieldElement(int fieldSize, byte[] encoding)
		{
			int num = (fieldSize + 7) / 8;
			if (encoding.Length != num)
			{
				throw new TlsFatalAlert(50);
			}
			return new BigInteger(1, encoding);
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x000A442C File Offset: 0x000A342C
		public static ECPoint DeserializeECPoint(byte[] ecPointFormats, ECCurve curve, byte[] encoding)
		{
			if (encoding == null || encoding.Length < 1)
			{
				throw new TlsFatalAlert(47);
			}
			byte b;
			switch (encoding[0])
			{
			case 2:
			case 3:
				if (ECAlgorithms.IsF2mCurve(curve))
				{
					b = 2;
					goto IL_0069;
				}
				if (ECAlgorithms.IsFpCurve(curve))
				{
					b = 1;
					goto IL_0069;
				}
				throw new TlsFatalAlert(47);
			case 4:
				b = 0;
				goto IL_0069;
			}
			throw new TlsFatalAlert(47);
			IL_0069:
			if (b != 0 && (ecPointFormats == null || !Arrays.Contains(ecPointFormats, b)))
			{
				throw new TlsFatalAlert(47);
			}
			return curve.DecodePoint(encoding);
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x000A44C0 File Offset: 0x000A34C0
		public static ECPublicKeyParameters DeserializeECPublicKey(byte[] ecPointFormats, ECDomainParameters curve_params, byte[] encoding)
		{
			ECPublicKeyParameters ecpublicKeyParameters;
			try
			{
				ECPoint ecpoint = TlsEccUtilities.DeserializeECPoint(ecPointFormats, curve_params.Curve, encoding);
				ecpublicKeyParameters = new ECPublicKeyParameters(ecpoint, curve_params);
			}
			catch (Exception ex)
			{
				throw new TlsFatalAlert(47, ex);
			}
			return ecpublicKeyParameters;
		}

		// Token: 0x06001F4C RID: 8012 RVA: 0x000A450C File Offset: 0x000A350C
		public static byte[] CalculateECDHBasicAgreement(ECPublicKeyParameters publicKey, ECPrivateKeyParameters privateKey)
		{
			ECDHBasicAgreement ecdhbasicAgreement = new ECDHBasicAgreement();
			ecdhbasicAgreement.Init(privateKey);
			BigInteger bigInteger = ecdhbasicAgreement.CalculateAgreement(publicKey);
			return BigIntegers.AsUnsignedByteArray(ecdhbasicAgreement.GetFieldSize(), bigInteger);
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x000A453C File Offset: 0x000A353C
		public static AsymmetricCipherKeyPair GenerateECKeyPair(SecureRandom random, ECDomainParameters ecParams)
		{
			ECKeyPairGenerator eckeyPairGenerator = new ECKeyPairGenerator();
			eckeyPairGenerator.Init(new ECKeyGenerationParameters(ecParams, random));
			return eckeyPairGenerator.GenerateKeyPair();
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x000A4564 File Offset: 0x000A3564
		public static ECPrivateKeyParameters GenerateEphemeralClientKeyExchange(SecureRandom random, byte[] ecPointFormats, ECDomainParameters ecParams, Stream output)
		{
			AsymmetricCipherKeyPair asymmetricCipherKeyPair = TlsEccUtilities.GenerateECKeyPair(random, ecParams);
			ECPublicKeyParameters ecpublicKeyParameters = (ECPublicKeyParameters)asymmetricCipherKeyPair.Public;
			TlsEccUtilities.WriteECPoint(ecPointFormats, ecpublicKeyParameters.Q, output);
			return (ECPrivateKeyParameters)asymmetricCipherKeyPair.Private;
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x000A45A0 File Offset: 0x000A35A0
		internal static ECPrivateKeyParameters GenerateEphemeralServerKeyExchange(SecureRandom random, int[] namedCurves, byte[] ecPointFormats, Stream output)
		{
			int num = -1;
			if (namedCurves == null)
			{
				num = 23;
			}
			else
			{
				foreach (int num2 in namedCurves)
				{
					if (NamedCurve.IsValid(num2) && TlsEccUtilities.IsSupportedNamedCurve(num2))
					{
						num = num2;
						break;
					}
				}
			}
			ECDomainParameters ecdomainParameters = null;
			if (num >= 0)
			{
				ecdomainParameters = TlsEccUtilities.GetParametersForNamedCurve(num);
			}
			else if (Arrays.Contains(namedCurves, 65281))
			{
				ecdomainParameters = TlsEccUtilities.GetParametersForNamedCurve(23);
			}
			else if (Arrays.Contains(namedCurves, 65282))
			{
				ecdomainParameters = TlsEccUtilities.GetParametersForNamedCurve(10);
			}
			if (ecdomainParameters == null)
			{
				throw new TlsFatalAlert(80);
			}
			if (num < 0)
			{
				TlsEccUtilities.WriteExplicitECParameters(ecPointFormats, ecdomainParameters, output);
			}
			else
			{
				TlsEccUtilities.WriteNamedECParameters(num, output);
			}
			return TlsEccUtilities.GenerateEphemeralClientKeyExchange(random, ecPointFormats, ecdomainParameters, output);
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x000A4644 File Offset: 0x000A3644
		public static ECPublicKeyParameters ValidateECPublicKey(ECPublicKeyParameters key)
		{
			return key;
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x000A4654 File Offset: 0x000A3654
		public static int ReadECExponent(int fieldSize, Stream input)
		{
			BigInteger bigInteger = TlsEccUtilities.ReadECParameter(input);
			if (bigInteger.BitLength < 32)
			{
				int intValue = bigInteger.IntValue;
				if (intValue > 0 && intValue < fieldSize)
				{
					return intValue;
				}
			}
			throw new TlsFatalAlert(47);
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x000A468C File Offset: 0x000A368C
		public static BigInteger ReadECFieldElement(int fieldSize, Stream input)
		{
			return TlsEccUtilities.DeserializeECFieldElement(fieldSize, TlsUtilities.ReadOpaque8(input));
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x000A46A8 File Offset: 0x000A36A8
		public static BigInteger ReadECParameter(Stream input)
		{
			return new BigInteger(1, TlsUtilities.ReadOpaque8(input));
		}

		// Token: 0x06001F54 RID: 8020 RVA: 0x000A46C4 File Offset: 0x000A36C4
		public static ECDomainParameters ReadECParameters(int[] namedCurves, byte[] ecPointFormats, Stream input)
		{
			ECDomainParameters ecdomainParameters;
			try
			{
				switch (TlsUtilities.ReadUint8(input))
				{
				case 1:
				{
					TlsEccUtilities.CheckNamedCurve(namedCurves, 65281);
					BigInteger bigInteger = TlsEccUtilities.ReadECParameter(input);
					BigInteger bigInteger2 = TlsEccUtilities.ReadECFieldElement(bigInteger.BitLength, input);
					BigInteger bigInteger3 = TlsEccUtilities.ReadECFieldElement(bigInteger.BitLength, input);
					byte[] array = TlsUtilities.ReadOpaque8(input);
					BigInteger bigInteger4 = TlsEccUtilities.ReadECParameter(input);
					BigInteger bigInteger5 = TlsEccUtilities.ReadECParameter(input);
					ECCurve eccurve = new FpCurve(bigInteger, bigInteger2, bigInteger3, bigInteger4, bigInteger5);
					ECPoint ecpoint = TlsEccUtilities.DeserializeECPoint(ecPointFormats, eccurve, array);
					ecdomainParameters = new ECDomainParameters(eccurve, ecpoint, bigInteger4, bigInteger5);
					break;
				}
				case 2:
				{
					TlsEccUtilities.CheckNamedCurve(namedCurves, 65282);
					int num = TlsUtilities.ReadUint16(input);
					byte b = TlsUtilities.ReadUint8(input);
					if (!ECBasisType.IsValid(b))
					{
						throw new TlsFatalAlert(47);
					}
					int num2 = TlsEccUtilities.ReadECExponent(num, input);
					int num3 = -1;
					int num4 = -1;
					if (b == 2)
					{
						num3 = TlsEccUtilities.ReadECExponent(num, input);
						num4 = TlsEccUtilities.ReadECExponent(num, input);
					}
					BigInteger bigInteger6 = TlsEccUtilities.ReadECFieldElement(num, input);
					BigInteger bigInteger7 = TlsEccUtilities.ReadECFieldElement(num, input);
					byte[] array2 = TlsUtilities.ReadOpaque8(input);
					BigInteger bigInteger8 = TlsEccUtilities.ReadECParameter(input);
					BigInteger bigInteger9 = TlsEccUtilities.ReadECParameter(input);
					ECCurve eccurve2 = ((b == 2) ? new F2mCurve(num, num2, num3, num4, bigInteger6, bigInteger7, bigInteger8, bigInteger9) : new F2mCurve(num, num2, bigInteger6, bigInteger7, bigInteger8, bigInteger9));
					ECPoint ecpoint2 = TlsEccUtilities.DeserializeECPoint(ecPointFormats, eccurve2, array2);
					ecdomainParameters = new ECDomainParameters(eccurve2, ecpoint2, bigInteger8, bigInteger9);
					break;
				}
				case 3:
				{
					int num5 = TlsUtilities.ReadUint16(input);
					if (!NamedCurve.RefersToASpecificNamedCurve(num5))
					{
						throw new TlsFatalAlert(47);
					}
					TlsEccUtilities.CheckNamedCurve(namedCurves, num5);
					ecdomainParameters = TlsEccUtilities.GetParametersForNamedCurve(num5);
					break;
				}
				default:
					throw new TlsFatalAlert(47);
				}
			}
			catch (Exception ex)
			{
				throw new TlsFatalAlert(47, ex);
			}
			return ecdomainParameters;
		}

		// Token: 0x06001F55 RID: 8021 RVA: 0x000A4894 File Offset: 0x000A3894
		private static void CheckNamedCurve(int[] namedCurves, int namedCurve)
		{
			if (namedCurves != null && !Arrays.Contains(namedCurves, namedCurve))
			{
				throw new TlsFatalAlert(47);
			}
		}

		// Token: 0x06001F56 RID: 8022 RVA: 0x000A48B8 File Offset: 0x000A38B8
		public static void WriteECExponent(int k, Stream output)
		{
			BigInteger bigInteger = BigInteger.ValueOf((long)k);
			TlsEccUtilities.WriteECParameter(bigInteger, output);
		}

		// Token: 0x06001F57 RID: 8023 RVA: 0x000A48D4 File Offset: 0x000A38D4
		public static void WriteECFieldElement(ECFieldElement x, Stream output)
		{
			TlsUtilities.WriteOpaque8(x.GetEncoded(), output);
		}

		// Token: 0x06001F58 RID: 8024 RVA: 0x000A48F0 File Offset: 0x000A38F0
		public static void WriteECFieldElement(int fieldSize, BigInteger x, Stream output)
		{
			TlsUtilities.WriteOpaque8(TlsEccUtilities.SerializeECFieldElement(fieldSize, x), output);
		}

		// Token: 0x06001F59 RID: 8025 RVA: 0x000A490C File Offset: 0x000A390C
		public static void WriteECParameter(BigInteger x, Stream output)
		{
			TlsUtilities.WriteOpaque8(BigIntegers.AsUnsignedByteArray(x), output);
		}

		// Token: 0x06001F5A RID: 8026 RVA: 0x000A4928 File Offset: 0x000A3928
		public static void WriteExplicitECParameters(byte[] ecPointFormats, ECDomainParameters ecParameters, Stream output)
		{
			ECCurve curve = ecParameters.Curve;
			if (ECAlgorithms.IsFpCurve(curve))
			{
				TlsUtilities.WriteUint8(1, output);
				TlsEccUtilities.WriteECParameter(curve.Field.Characteristic, output);
			}
			else
			{
				if (!ECAlgorithms.IsF2mCurve(curve))
				{
					throw new ArgumentException("'ecParameters' not a known curve type");
				}
				IPolynomialExtensionField polynomialExtensionField = (IPolynomialExtensionField)curve.Field;
				int[] exponentsPresent = polynomialExtensionField.MinimalPolynomial.GetExponentsPresent();
				TlsUtilities.WriteUint8(2, output);
				int num = exponentsPresent[exponentsPresent.Length - 1];
				TlsUtilities.CheckUint16(num);
				TlsUtilities.WriteUint16(num, output);
				if (exponentsPresent.Length == 3)
				{
					TlsUtilities.WriteUint8(1, output);
					TlsEccUtilities.WriteECExponent(exponentsPresent[1], output);
				}
				else
				{
					if (exponentsPresent.Length != 5)
					{
						throw new ArgumentException("Only trinomial and pentomial curves are supported");
					}
					TlsUtilities.WriteUint8(2, output);
					TlsEccUtilities.WriteECExponent(exponentsPresent[1], output);
					TlsEccUtilities.WriteECExponent(exponentsPresent[2], output);
					TlsEccUtilities.WriteECExponent(exponentsPresent[3], output);
				}
			}
			TlsEccUtilities.WriteECFieldElement(curve.A, output);
			TlsEccUtilities.WriteECFieldElement(curve.B, output);
			TlsUtilities.WriteOpaque8(TlsEccUtilities.SerializeECPoint(ecPointFormats, ecParameters.G), output);
			TlsEccUtilities.WriteECParameter(ecParameters.N, output);
			TlsEccUtilities.WriteECParameter(ecParameters.H, output);
		}

		// Token: 0x06001F5B RID: 8027 RVA: 0x000A4A3C File Offset: 0x000A3A3C
		public static void WriteECPoint(byte[] ecPointFormats, ECPoint point, Stream output)
		{
			TlsUtilities.WriteOpaque8(TlsEccUtilities.SerializeECPoint(ecPointFormats, point), output);
		}

		// Token: 0x06001F5C RID: 8028 RVA: 0x000A4A58 File Offset: 0x000A3A58
		public static void WriteNamedECParameters(int namedCurve, Stream output)
		{
			if (!NamedCurve.RefersToASpecificNamedCurve(namedCurve))
			{
				throw new TlsFatalAlert(80);
			}
			TlsUtilities.WriteUint8(3, output);
			TlsUtilities.CheckUint16(namedCurve);
			TlsUtilities.WriteUint16(namedCurve, output);
		}

		// Token: 0x0400143B RID: 5179
		private static readonly string[] CurveNames = new string[]
		{
			"sect163k1", "sect163r1", "sect163r2", "sect193r1", "sect193r2", "sect233k1", "sect233r1", "sect239k1", "sect283k1", "sect283r1",
			"sect409k1", "sect409r1", "sect571k1", "sect571r1", "secp160k1", "secp160r1", "secp160r2", "secp192k1", "secp192r1", "secp224k1",
			"secp224r1", "secp256k1", "secp256r1", "secp384r1", "secp521r1", "brainpoolP256r1", "brainpoolP384r1", "brainpoolP512r1"
		};
	}
}
