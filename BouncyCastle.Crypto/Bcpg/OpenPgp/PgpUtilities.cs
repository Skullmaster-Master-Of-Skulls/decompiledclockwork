using System;
using System.IO;
using System.Text;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005B2 RID: 1458
	public sealed class PgpUtilities
	{
		// Token: 0x06002DFD RID: 11773 RVA: 0x000F249C File Offset: 0x000F149C
		private PgpUtilities()
		{
		}

		// Token: 0x06002DFE RID: 11774 RVA: 0x000F24B0 File Offset: 0x000F14B0
		public static MPInteger[] DsaSigToMpi(byte[] encoding)
		{
			DerInteger derInteger;
			DerInteger derInteger2;
			try
			{
				Asn1Sequence asn1Sequence = (Asn1Sequence)Asn1Object.FromByteArray(encoding);
				derInteger = (DerInteger)asn1Sequence[0];
				derInteger2 = (DerInteger)asn1Sequence[1];
			}
			catch (IOException ex)
			{
				throw new PgpException("exception encoding signature", ex);
			}
			return new MPInteger[]
			{
				new MPInteger(derInteger.Value),
				new MPInteger(derInteger2.Value)
			};
		}

		// Token: 0x06002DFF RID: 11775 RVA: 0x000F2538 File Offset: 0x000F1538
		public static MPInteger[] RsaSigToMpi(byte[] encoding)
		{
			return new MPInteger[]
			{
				new MPInteger(new BigInteger(1, encoding))
			};
		}

		// Token: 0x06002E00 RID: 11776 RVA: 0x000F255C File Offset: 0x000F155C
		public static string GetDigestName(HashAlgorithmTag hashAlgorithm)
		{
			switch (hashAlgorithm)
			{
			case HashAlgorithmTag.MD5:
				return "MD5";
			case HashAlgorithmTag.Sha1:
				return "SHA1";
			case HashAlgorithmTag.RipeMD160:
				return "RIPEMD160";
			case HashAlgorithmTag.MD2:
				return "MD2";
			case HashAlgorithmTag.Sha256:
				return "SHA256";
			case HashAlgorithmTag.Sha384:
				return "SHA384";
			case HashAlgorithmTag.Sha512:
				return "SHA512";
			case HashAlgorithmTag.Sha224:
				return "SHA224";
			}
			throw new PgpException("unknown hash algorithm tag in GetDigestName: " + hashAlgorithm);
		}

		// Token: 0x06002E01 RID: 11777 RVA: 0x000F25E8 File Offset: 0x000F15E8
		public static string GetSignatureName(PublicKeyAlgorithmTag keyAlgorithm, HashAlgorithmTag hashAlgorithm)
		{
			string text;
			switch (keyAlgorithm)
			{
			case PublicKeyAlgorithmTag.RsaGeneral:
			case PublicKeyAlgorithmTag.RsaSign:
				text = "RSA";
				goto IL_0073;
			case PublicKeyAlgorithmTag.RsaEncrypt:
				break;
			default:
				switch (keyAlgorithm)
				{
				case PublicKeyAlgorithmTag.ElGamalEncrypt:
				case PublicKeyAlgorithmTag.ElGamalGeneral:
					text = "ElGamal";
					goto IL_0073;
				case PublicKeyAlgorithmTag.Dsa:
					text = "DSA";
					goto IL_0073;
				case PublicKeyAlgorithmTag.EC:
					text = "ECDH";
					goto IL_0073;
				case PublicKeyAlgorithmTag.ECDsa:
					text = "ECDSA";
					goto IL_0073;
				}
				break;
			}
			throw new PgpException("unknown algorithm tag in signature:" + keyAlgorithm);
			IL_0073:
			return PgpUtilities.GetDigestName(hashAlgorithm) + "with" + text;
		}

		// Token: 0x06002E02 RID: 11778 RVA: 0x000F267C File Offset: 0x000F167C
		public static string GetSymmetricCipherName(SymmetricKeyAlgorithmTag algorithm)
		{
			switch (algorithm)
			{
			case SymmetricKeyAlgorithmTag.Null:
				return null;
			case SymmetricKeyAlgorithmTag.Idea:
				return "IDEA";
			case SymmetricKeyAlgorithmTag.TripleDes:
				return "DESEDE";
			case SymmetricKeyAlgorithmTag.Cast5:
				return "CAST5";
			case SymmetricKeyAlgorithmTag.Blowfish:
				return "Blowfish";
			case SymmetricKeyAlgorithmTag.Safer:
				return "SAFER";
			case SymmetricKeyAlgorithmTag.Des:
				return "DES";
			case SymmetricKeyAlgorithmTag.Aes128:
				return "AES";
			case SymmetricKeyAlgorithmTag.Aes192:
				return "AES";
			case SymmetricKeyAlgorithmTag.Aes256:
				return "AES";
			case SymmetricKeyAlgorithmTag.Twofish:
				return "Twofish";
			case SymmetricKeyAlgorithmTag.Camellia128:
				return "Camellia";
			case SymmetricKeyAlgorithmTag.Camellia192:
				return "Camellia";
			case SymmetricKeyAlgorithmTag.Camellia256:
				return "Camellia";
			default:
				throw new PgpException("unknown symmetric algorithm: " + algorithm);
			}
		}

		// Token: 0x06002E03 RID: 11779 RVA: 0x000F2730 File Offset: 0x000F1730
		public static int GetKeySize(SymmetricKeyAlgorithmTag algorithm)
		{
			int num;
			switch (algorithm)
			{
			case SymmetricKeyAlgorithmTag.Idea:
			case SymmetricKeyAlgorithmTag.Cast5:
			case SymmetricKeyAlgorithmTag.Blowfish:
			case SymmetricKeyAlgorithmTag.Safer:
			case SymmetricKeyAlgorithmTag.Aes128:
			case SymmetricKeyAlgorithmTag.Camellia128:
				num = 128;
				break;
			case SymmetricKeyAlgorithmTag.TripleDes:
			case SymmetricKeyAlgorithmTag.Aes192:
			case SymmetricKeyAlgorithmTag.Camellia192:
				num = 192;
				break;
			case SymmetricKeyAlgorithmTag.Des:
				num = 64;
				break;
			case SymmetricKeyAlgorithmTag.Aes256:
			case SymmetricKeyAlgorithmTag.Twofish:
			case SymmetricKeyAlgorithmTag.Camellia256:
				num = 256;
				break;
			default:
				throw new PgpException("unknown symmetric algorithm: " + algorithm);
			}
			return num;
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x000F27B4 File Offset: 0x000F17B4
		public static KeyParameter MakeKey(SymmetricKeyAlgorithmTag algorithm, byte[] keyBytes)
		{
			string symmetricCipherName = PgpUtilities.GetSymmetricCipherName(algorithm);
			return ParameterUtilities.CreateKeyParameter(symmetricCipherName, keyBytes);
		}

		// Token: 0x06002E05 RID: 11781 RVA: 0x000F27D0 File Offset: 0x000F17D0
		public static KeyParameter MakeRandomKey(SymmetricKeyAlgorithmTag algorithm, SecureRandom random)
		{
			int keySize = PgpUtilities.GetKeySize(algorithm);
			byte[] array = new byte[(keySize + 7) / 8];
			random.NextBytes(array);
			return PgpUtilities.MakeKey(algorithm, array);
		}

		// Token: 0x06002E06 RID: 11782 RVA: 0x000F2800 File Offset: 0x000F1800
		internal static byte[] EncodePassPhrase(char[] passPhrase, bool utf8)
		{
			if (passPhrase == null)
			{
				return null;
			}
			if (!utf8)
			{
				return Strings.ToByteArray(passPhrase);
			}
			return Encoding.UTF8.GetBytes(passPhrase);
		}

		// Token: 0x06002E07 RID: 11783 RVA: 0x000F2828 File Offset: 0x000F1828
		public static KeyParameter MakeKeyFromPassPhrase(SymmetricKeyAlgorithmTag algorithm, S2k s2k, char[] passPhrase)
		{
			return PgpUtilities.DoMakeKeyFromPassPhrase(algorithm, s2k, PgpUtilities.EncodePassPhrase(passPhrase, false), true);
		}

		// Token: 0x06002E08 RID: 11784 RVA: 0x000F2844 File Offset: 0x000F1844
		public static KeyParameter MakeKeyFromPassPhraseUtf8(SymmetricKeyAlgorithmTag algorithm, S2k s2k, char[] passPhrase)
		{
			return PgpUtilities.DoMakeKeyFromPassPhrase(algorithm, s2k, PgpUtilities.EncodePassPhrase(passPhrase, true), true);
		}

		// Token: 0x06002E09 RID: 11785 RVA: 0x000F2860 File Offset: 0x000F1860
		public static KeyParameter MakeKeyFromPassPhraseRaw(SymmetricKeyAlgorithmTag algorithm, S2k s2k, byte[] rawPassPhrase)
		{
			return PgpUtilities.DoMakeKeyFromPassPhrase(algorithm, s2k, rawPassPhrase, false);
		}

		// Token: 0x06002E0A RID: 11786 RVA: 0x000F2878 File Offset: 0x000F1878
		internal static KeyParameter DoMakeKeyFromPassPhrase(SymmetricKeyAlgorithmTag algorithm, S2k s2k, byte[] rawPassPhrase, bool clearPassPhrase)
		{
			int keySize = PgpUtilities.GetKeySize(algorithm);
			byte[] array = new byte[(keySize + 7) / 8];
			int i = 0;
			int num = 0;
			while (i < array.Length)
			{
				IDigest digest;
				if (s2k != null)
				{
					string digestName = PgpUtilities.GetDigestName(s2k.HashAlgorithm);
					try
					{
						digest = DigestUtilities.GetDigest(digestName);
					}
					catch (Exception ex)
					{
						throw new PgpException("can't find S2k digest", ex);
					}
					for (int num2 = 0; num2 != num; num2++)
					{
						digest.Update(0);
					}
					byte[] iv = s2k.GetIV();
					switch (s2k.Type)
					{
					case 0:
						digest.BlockUpdate(rawPassPhrase, 0, rawPassPhrase.Length);
						goto IL_01B9;
					case 1:
						digest.BlockUpdate(iv, 0, iv.Length);
						digest.BlockUpdate(rawPassPhrase, 0, rawPassPhrase.Length);
						goto IL_01B9;
					case 3:
					{
						long num3 = s2k.IterationCount;
						digest.BlockUpdate(iv, 0, iv.Length);
						digest.BlockUpdate(rawPassPhrase, 0, rawPassPhrase.Length);
						num3 -= (long)(iv.Length + rawPassPhrase.Length);
						while (num3 > 0L)
						{
							if (num3 < (long)iv.Length)
							{
								digest.BlockUpdate(iv, 0, (int)num3);
								break;
							}
							digest.BlockUpdate(iv, 0, iv.Length);
							num3 -= (long)iv.Length;
							if (num3 < (long)rawPassPhrase.Length)
							{
								digest.BlockUpdate(rawPassPhrase, 0, (int)num3);
								num3 = 0L;
							}
							else
							{
								digest.BlockUpdate(rawPassPhrase, 0, rawPassPhrase.Length);
								num3 -= (long)rawPassPhrase.Length;
							}
						}
						goto IL_01B9;
					}
					}
					throw new PgpException("unknown S2k type: " + s2k.Type);
				}
				try
				{
					digest = DigestUtilities.GetDigest("MD5");
					for (int num4 = 0; num4 != num; num4++)
					{
						digest.Update(0);
					}
					digest.BlockUpdate(rawPassPhrase, 0, rawPassPhrase.Length);
				}
				catch (Exception ex2)
				{
					throw new PgpException("can't find MD5 digest", ex2);
				}
				IL_01B9:
				byte[] array2 = DigestUtilities.DoFinal(digest);
				if (array2.Length > array.Length - i)
				{
					Array.Copy(array2, 0, array, i, array.Length - i);
				}
				else
				{
					Array.Copy(array2, 0, array, i, array2.Length);
				}
				i += array2.Length;
				num++;
			}
			if (clearPassPhrase && rawPassPhrase != null)
			{
				Array.Clear(rawPassPhrase, 0, rawPassPhrase.Length);
			}
			return PgpUtilities.MakeKey(algorithm, array);
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x000F2AD4 File Offset: 0x000F1AD4
		public static void WriteFileToLiteralData(Stream output, char fileType, FileInfo file)
		{
			PgpLiteralDataGenerator pgpLiteralDataGenerator = new PgpLiteralDataGenerator();
			Stream stream = pgpLiteralDataGenerator.Open(output, fileType, file.Name, file.Length, file.LastWriteTime);
			PgpUtilities.PipeFileContents(file, stream, 4096);
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x000F2B10 File Offset: 0x000F1B10
		public static void WriteFileToLiteralData(Stream output, char fileType, FileInfo file, byte[] buffer)
		{
			PgpLiteralDataGenerator pgpLiteralDataGenerator = new PgpLiteralDataGenerator();
			Stream stream = pgpLiteralDataGenerator.Open(output, fileType, file.Name, file.LastWriteTime, buffer);
			PgpUtilities.PipeFileContents(file, stream, buffer.Length);
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x000F2B44 File Offset: 0x000F1B44
		private static void PipeFileContents(FileInfo file, Stream pOut, int bufSize)
		{
			FileStream fileStream = file.OpenRead();
			byte[] array = new byte[bufSize];
			int num;
			while ((num = fileStream.Read(array, 0, array.Length)) > 0)
			{
				pOut.Write(array, 0, num);
			}
			Platform.Dispose(pOut);
			Platform.Dispose(fileStream);
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x000F2B88 File Offset: 0x000F1B88
		private static bool IsPossiblyBase64(int ch)
		{
			return (ch >= 65 && ch <= 90) || (ch >= 97 && ch <= 122) || (ch >= 48 && ch <= 57) || ch == 43 || ch == 47 || ch == 13 || ch == 10;
		}

		// Token: 0x06002E0F RID: 11791 RVA: 0x000F2BCC File Offset: 0x000F1BCC
		public static Stream GetDecoderStream(Stream inputStream)
		{
			if (!inputStream.CanSeek)
			{
				throw new ArgumentException("inputStream must be seek-able", "inputStream");
			}
			long position = inputStream.Position;
			int num = inputStream.ReadByte();
			if ((num & 128) != 0)
			{
				inputStream.Position = position;
				return inputStream;
			}
			if (!PgpUtilities.IsPossiblyBase64(num))
			{
				inputStream.Position = position;
				return new ArmoredInputStream(inputStream);
			}
			byte[] array = new byte[60];
			int num2 = 1;
			int num3 = 1;
			array[0] = (byte)num;
			while (num2 != 60 && (num = inputStream.ReadByte()) >= 0)
			{
				if (!PgpUtilities.IsPossiblyBase64(num))
				{
					inputStream.Position = position;
					return new ArmoredInputStream(inputStream);
				}
				if (num != 10 && num != 13)
				{
					array[num3++] = (byte)num;
				}
				num2++;
			}
			inputStream.Position = position;
			if (num2 < 4)
			{
				return new ArmoredInputStream(inputStream);
			}
			byte[] array2 = new byte[8];
			Array.Copy(array, 0, array2, 0, array2.Length);
			byte[] array3 = Base64.Decode(array2);
			bool flag = (array3[0] & 128) == 0;
			return new ArmoredInputStream(inputStream, flag);
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x000F2CC4 File Offset: 0x000F1CC4
		internal static IWrapper CreateWrapper(SymmetricKeyAlgorithmTag encAlgorithm)
		{
			switch (encAlgorithm)
			{
			case SymmetricKeyAlgorithmTag.Aes128:
			case SymmetricKeyAlgorithmTag.Aes192:
			case SymmetricKeyAlgorithmTag.Aes256:
				return WrapperUtilities.GetWrapper("AESWRAP");
			case SymmetricKeyAlgorithmTag.Camellia128:
			case SymmetricKeyAlgorithmTag.Camellia192:
			case SymmetricKeyAlgorithmTag.Camellia256:
				return WrapperUtilities.GetWrapper("CAMELLIAWRAP");
			}
			throw new PgpException("unknown wrap algorithm: " + encAlgorithm);
		}

		// Token: 0x06002E11 RID: 11793 RVA: 0x000F2D24 File Offset: 0x000F1D24
		internal static byte[] GenerateIV(int length, SecureRandom random)
		{
			byte[] array = new byte[length];
			random.NextBytes(array);
			return array;
		}

		// Token: 0x06002E12 RID: 11794 RVA: 0x000F2D40 File Offset: 0x000F1D40
		internal static S2k GenerateS2k(HashAlgorithmTag hashAlgorithm, int s2kCount, SecureRandom random)
		{
			byte[] array = PgpUtilities.GenerateIV(8, random);
			return new S2k(hashAlgorithm, array, s2kCount);
		}

		// Token: 0x040016D0 RID: 5840
		private const int ReadAhead = 60;
	}
}
