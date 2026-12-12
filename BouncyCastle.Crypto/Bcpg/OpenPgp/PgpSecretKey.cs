using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005A8 RID: 1448
	public class PgpSecretKey
	{
		// Token: 0x06002D37 RID: 11575 RVA: 0x000EEB98 File Offset: 0x000EDB98
		internal PgpSecretKey(SecretKeyPacket secret, PgpPublicKey pub)
		{
			this.secret = secret;
			this.pub = pub;
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x000EEBBC File Offset: 0x000EDBBC
		internal PgpSecretKey(PgpPrivateKey privKey, PgpPublicKey pubKey, SymmetricKeyAlgorithmTag encAlgorithm, byte[] rawPassPhrase, bool clearPassPhrase, bool useSha1, SecureRandom rand, bool isMasterKey)
		{
			this.pub = pubKey;
			PublicKeyAlgorithmTag algorithm = pubKey.Algorithm;
			BcpgObject bcpgObject;
			switch (algorithm)
			{
			case PublicKeyAlgorithmTag.RsaGeneral:
			case PublicKeyAlgorithmTag.RsaEncrypt:
			case PublicKeyAlgorithmTag.RsaSign:
			{
				RsaPrivateCrtKeyParameters rsaPrivateCrtKeyParameters = (RsaPrivateCrtKeyParameters)privKey.Key;
				bcpgObject = new RsaSecretBcpgKey(rsaPrivateCrtKeyParameters.Exponent, rsaPrivateCrtKeyParameters.P, rsaPrivateCrtKeyParameters.Q);
				break;
			}
			default:
				switch (algorithm)
				{
				case PublicKeyAlgorithmTag.ElGamalEncrypt:
				case PublicKeyAlgorithmTag.ElGamalGeneral:
				{
					ElGamalPrivateKeyParameters elGamalPrivateKeyParameters = (ElGamalPrivateKeyParameters)privKey.Key;
					bcpgObject = new ElGamalSecretBcpgKey(elGamalPrivateKeyParameters.X);
					break;
				}
				case PublicKeyAlgorithmTag.Dsa:
				{
					DsaPrivateKeyParameters dsaPrivateKeyParameters = (DsaPrivateKeyParameters)privKey.Key;
					bcpgObject = new DsaSecretBcpgKey(dsaPrivateKeyParameters.X);
					break;
				}
				case PublicKeyAlgorithmTag.EC:
				case PublicKeyAlgorithmTag.ECDsa:
				{
					ECPrivateKeyParameters ecprivateKeyParameters = (ECPrivateKeyParameters)privKey.Key;
					bcpgObject = new ECSecretBcpgKey(ecprivateKeyParameters.D);
					break;
				}
				default:
					throw new PgpException("unknown key class");
				}
				break;
			}
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				BcpgOutputStream bcpgOutputStream = new BcpgOutputStream(memoryStream);
				bcpgOutputStream.WriteObject(bcpgObject);
				byte[] array = memoryStream.ToArray();
				byte[] array2 = PgpSecretKey.Checksum(useSha1, array, array.Length);
				array = Arrays.Concatenate(array, array2);
				if (encAlgorithm == SymmetricKeyAlgorithmTag.Null)
				{
					if (isMasterKey)
					{
						this.secret = new SecretKeyPacket(this.pub.publicPk, encAlgorithm, null, null, array);
					}
					else
					{
						this.secret = new SecretSubkeyPacket(this.pub.publicPk, encAlgorithm, null, null, array);
					}
				}
				else
				{
					S2k s2k;
					byte[] array4;
					byte[] array3;
					if (this.pub.Version >= 4)
					{
						array3 = PgpSecretKey.EncryptKeyDataV4(array, encAlgorithm, HashAlgorithmTag.Sha1, rawPassPhrase, clearPassPhrase, rand, out s2k, out array4);
					}
					else
					{
						array3 = PgpSecretKey.EncryptKeyDataV3(array, encAlgorithm, rawPassPhrase, clearPassPhrase, rand, out s2k, out array4);
					}
					int num = (useSha1 ? 254 : 255);
					if (isMasterKey)
					{
						this.secret = new SecretKeyPacket(this.pub.publicPk, encAlgorithm, num, s2k, array4, array3);
					}
					else
					{
						this.secret = new SecretSubkeyPacket(this.pub.publicPk, encAlgorithm, num, s2k, array4, array3);
					}
				}
			}
			catch (PgpException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new PgpException("Exception encrypting key", ex2);
			}
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x000EEDF0 File Offset: 0x000EDDF0
		[Obsolete("Use the constructor taking an explicit 'useSha1' parameter instead")]
		public PgpSecretKey(int certificationLevel, PgpKeyPair keyPair, string id, SymmetricKeyAlgorithmTag encAlgorithm, char[] passPhrase, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(certificationLevel, keyPair, id, encAlgorithm, passPhrase, false, hashedPackets, unhashedPackets, rand)
		{
		}

		// Token: 0x06002D3A RID: 11578 RVA: 0x000EEE14 File Offset: 0x000EDE14
		public PgpSecretKey(int certificationLevel, PgpKeyPair keyPair, string id, SymmetricKeyAlgorithmTag encAlgorithm, char[] passPhrase, bool useSha1, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(certificationLevel, keyPair, id, encAlgorithm, false, passPhrase, useSha1, hashedPackets, unhashedPackets, rand)
		{
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x000EEE38 File Offset: 0x000EDE38
		public PgpSecretKey(int certificationLevel, PgpKeyPair keyPair, string id, SymmetricKeyAlgorithmTag encAlgorithm, bool utf8PassPhrase, char[] passPhrase, bool useSha1, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(certificationLevel, keyPair, id, encAlgorithm, PgpUtilities.EncodePassPhrase(passPhrase, utf8PassPhrase), true, useSha1, hashedPackets, unhashedPackets, rand)
		{
		}

		// Token: 0x06002D3C RID: 11580 RVA: 0x000EEE64 File Offset: 0x000EDE64
		public PgpSecretKey(int certificationLevel, PgpKeyPair keyPair, string id, SymmetricKeyAlgorithmTag encAlgorithm, byte[] rawPassPhrase, bool useSha1, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(certificationLevel, keyPair, id, encAlgorithm, rawPassPhrase, false, useSha1, hashedPackets, unhashedPackets, rand)
		{
		}

		// Token: 0x06002D3D RID: 11581 RVA: 0x000EEE88 File Offset: 0x000EDE88
		internal PgpSecretKey(int certificationLevel, PgpKeyPair keyPair, string id, SymmetricKeyAlgorithmTag encAlgorithm, byte[] rawPassPhrase, bool clearPassPhrase, bool useSha1, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(keyPair.PrivateKey, PgpSecretKey.CertifiedPublicKey(certificationLevel, keyPair, id, hashedPackets, unhashedPackets), encAlgorithm, rawPassPhrase, clearPassPhrase, useSha1, rand, true)
		{
		}

		// Token: 0x06002D3E RID: 11582 RVA: 0x000EEEB8 File Offset: 0x000EDEB8
		public PgpSecretKey(int certificationLevel, PgpKeyPair keyPair, string id, SymmetricKeyAlgorithmTag encAlgorithm, HashAlgorithmTag hashAlgorithm, char[] passPhrase, bool useSha1, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(certificationLevel, keyPair, id, encAlgorithm, hashAlgorithm, false, passPhrase, useSha1, hashedPackets, unhashedPackets, rand)
		{
		}

		// Token: 0x06002D3F RID: 11583 RVA: 0x000EEEE0 File Offset: 0x000EDEE0
		public PgpSecretKey(int certificationLevel, PgpKeyPair keyPair, string id, SymmetricKeyAlgorithmTag encAlgorithm, HashAlgorithmTag hashAlgorithm, bool utf8PassPhrase, char[] passPhrase, bool useSha1, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(certificationLevel, keyPair, id, encAlgorithm, hashAlgorithm, PgpUtilities.EncodePassPhrase(passPhrase, utf8PassPhrase), true, useSha1, hashedPackets, unhashedPackets, rand)
		{
		}

		// Token: 0x06002D40 RID: 11584 RVA: 0x000EEF0C File Offset: 0x000EDF0C
		public PgpSecretKey(int certificationLevel, PgpKeyPair keyPair, string id, SymmetricKeyAlgorithmTag encAlgorithm, HashAlgorithmTag hashAlgorithm, byte[] rawPassPhrase, bool useSha1, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(certificationLevel, keyPair, id, encAlgorithm, hashAlgorithm, rawPassPhrase, false, useSha1, hashedPackets, unhashedPackets, rand)
		{
		}

		// Token: 0x06002D41 RID: 11585 RVA: 0x000EEF34 File Offset: 0x000EDF34
		internal PgpSecretKey(int certificationLevel, PgpKeyPair keyPair, string id, SymmetricKeyAlgorithmTag encAlgorithm, HashAlgorithmTag hashAlgorithm, byte[] rawPassPhrase, bool clearPassPhrase, bool useSha1, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(keyPair.PrivateKey, PgpSecretKey.CertifiedPublicKey(certificationLevel, keyPair, id, hashedPackets, unhashedPackets, hashAlgorithm), encAlgorithm, rawPassPhrase, clearPassPhrase, useSha1, rand, true)
		{
		}

		// Token: 0x06002D42 RID: 11586 RVA: 0x000EEF68 File Offset: 0x000EDF68
		private static PgpPublicKey CertifiedPublicKey(int certificationLevel, PgpKeyPair keyPair, string id, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets)
		{
			PgpSignatureGenerator pgpSignatureGenerator;
			try
			{
				pgpSignatureGenerator = new PgpSignatureGenerator(keyPair.PublicKey.Algorithm, HashAlgorithmTag.Sha1);
			}
			catch (Exception ex)
			{
				throw new PgpException("Creating signature generator: " + ex.Message, ex);
			}
			pgpSignatureGenerator.InitSign(certificationLevel, keyPair.PrivateKey);
			pgpSignatureGenerator.SetHashedSubpackets(hashedPackets);
			pgpSignatureGenerator.SetUnhashedSubpackets(unhashedPackets);
			PgpPublicKey pgpPublicKey;
			try
			{
				PgpSignature pgpSignature = pgpSignatureGenerator.GenerateCertification(id, keyPair.PublicKey);
				pgpPublicKey = PgpPublicKey.AddCertification(keyPair.PublicKey, id, pgpSignature);
			}
			catch (Exception ex2)
			{
				throw new PgpException("Exception doing certification: " + ex2.Message, ex2);
			}
			return pgpPublicKey;
		}

		// Token: 0x06002D43 RID: 11587 RVA: 0x000EF02C File Offset: 0x000EE02C
		private static PgpPublicKey CertifiedPublicKey(int certificationLevel, PgpKeyPair keyPair, string id, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, HashAlgorithmTag hashAlgorithm)
		{
			PgpSignatureGenerator pgpSignatureGenerator;
			try
			{
				pgpSignatureGenerator = new PgpSignatureGenerator(keyPair.PublicKey.Algorithm, hashAlgorithm);
			}
			catch (Exception ex)
			{
				throw new PgpException("Creating signature generator: " + ex.Message, ex);
			}
			pgpSignatureGenerator.InitSign(certificationLevel, keyPair.PrivateKey);
			pgpSignatureGenerator.SetHashedSubpackets(hashedPackets);
			pgpSignatureGenerator.SetUnhashedSubpackets(unhashedPackets);
			PgpPublicKey pgpPublicKey;
			try
			{
				PgpSignature pgpSignature = pgpSignatureGenerator.GenerateCertification(id, keyPair.PublicKey);
				pgpPublicKey = PgpPublicKey.AddCertification(keyPair.PublicKey, id, pgpSignature);
			}
			catch (Exception ex2)
			{
				throw new PgpException("Exception doing certification: " + ex2.Message, ex2);
			}
			return pgpPublicKey;
		}

		// Token: 0x06002D44 RID: 11588 RVA: 0x000EF0F0 File Offset: 0x000EE0F0
		public PgpSecretKey(int certificationLevel, PublicKeyAlgorithmTag algorithm, AsymmetricKeyParameter pubKey, AsymmetricKeyParameter privKey, DateTime time, string id, SymmetricKeyAlgorithmTag encAlgorithm, char[] passPhrase, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(certificationLevel, new PgpKeyPair(algorithm, pubKey, privKey, time), id, encAlgorithm, passPhrase, false, hashedPackets, unhashedPackets, rand)
		{
		}

		// Token: 0x06002D45 RID: 11589 RVA: 0x000EF11C File Offset: 0x000EE11C
		public PgpSecretKey(int certificationLevel, PublicKeyAlgorithmTag algorithm, AsymmetricKeyParameter pubKey, AsymmetricKeyParameter privKey, DateTime time, string id, SymmetricKeyAlgorithmTag encAlgorithm, char[] passPhrase, bool useSha1, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(certificationLevel, new PgpKeyPair(algorithm, pubKey, privKey, time), id, encAlgorithm, passPhrase, useSha1, hashedPackets, unhashedPackets, rand)
		{
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06002D46 RID: 11590 RVA: 0x000EF14C File Offset: 0x000EE14C
		public bool IsSigningKey
		{
			get
			{
				PublicKeyAlgorithmTag algorithm = this.pub.Algorithm;
				switch (algorithm)
				{
				case PublicKeyAlgorithmTag.RsaGeneral:
				case PublicKeyAlgorithmTag.RsaSign:
					break;
				case PublicKeyAlgorithmTag.RsaEncrypt:
					return false;
				default:
					switch (algorithm)
					{
					case PublicKeyAlgorithmTag.Dsa:
					case PublicKeyAlgorithmTag.ECDsa:
					case PublicKeyAlgorithmTag.ElGamalGeneral:
						break;
					case PublicKeyAlgorithmTag.EC:
						return false;
					default:
						return false;
					}
					break;
				}
				return true;
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06002D47 RID: 11591 RVA: 0x000EF198 File Offset: 0x000EE198
		public bool IsMasterKey
		{
			get
			{
				return this.pub.IsMasterKey;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06002D48 RID: 11592 RVA: 0x000EF1B0 File Offset: 0x000EE1B0
		public bool IsPrivateKeyEmpty
		{
			get
			{
				byte[] secretKeyData = this.secret.GetSecretKeyData();
				return secretKeyData == null || secretKeyData.Length < 1;
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06002D49 RID: 11593 RVA: 0x000EF1D4 File Offset: 0x000EE1D4
		public SymmetricKeyAlgorithmTag KeyEncryptionAlgorithm
		{
			get
			{
				return this.secret.EncAlgorithm;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06002D4A RID: 11594 RVA: 0x000EF1EC File Offset: 0x000EE1EC
		public long KeyId
		{
			get
			{
				return this.pub.KeyId;
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06002D4B RID: 11595 RVA: 0x000EF204 File Offset: 0x000EE204
		public int S2kUsage
		{
			get
			{
				return this.secret.S2kUsage;
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06002D4C RID: 11596 RVA: 0x000EF21C File Offset: 0x000EE21C
		public S2k S2k
		{
			get
			{
				return this.secret.S2k;
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06002D4D RID: 11597 RVA: 0x000EF234 File Offset: 0x000EE234
		public PgpPublicKey PublicKey
		{
			get
			{
				return this.pub;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06002D4E RID: 11598 RVA: 0x000EF248 File Offset: 0x000EE248
		public IEnumerable UserIds
		{
			get
			{
				return this.pub.GetUserIds();
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06002D4F RID: 11599 RVA: 0x000EF260 File Offset: 0x000EE260
		public IEnumerable UserAttributes
		{
			get
			{
				return this.pub.GetUserAttributes();
			}
		}

		// Token: 0x06002D50 RID: 11600 RVA: 0x000EF278 File Offset: 0x000EE278
		private byte[] ExtractKeyData(byte[] rawPassPhrase, bool clearPassPhrase)
		{
			SymmetricKeyAlgorithmTag encAlgorithm = this.secret.EncAlgorithm;
			byte[] secretKeyData = this.secret.GetSecretKeyData();
			if (encAlgorithm == SymmetricKeyAlgorithmTag.Null)
			{
				return secretKeyData;
			}
			byte[] array5;
			try
			{
				KeyParameter keyParameter = PgpUtilities.DoMakeKeyFromPassPhrase(this.secret.EncAlgorithm, this.secret.S2k, rawPassPhrase, clearPassPhrase);
				byte[] array = this.secret.GetIV();
				byte[] array2;
				if (this.secret.PublicKeyPacket.Version >= 4)
				{
					array2 = PgpSecretKey.RecoverKeyData(encAlgorithm, "/CFB/NoPadding", keyParameter, array, secretKeyData, 0, secretKeyData.Length);
					bool flag = this.secret.S2kUsage == 254;
					byte[] array3 = PgpSecretKey.Checksum(flag, array2, flag ? (array2.Length - 20) : (array2.Length - 2));
					for (int num = 0; num != array3.Length; num++)
					{
						if (array3[num] != array2[array2.Length - array3.Length + num])
						{
							throw new PgpException(string.Concat(new object[] { "Checksum mismatch at ", num, " of ", array3.Length }));
						}
					}
				}
				else
				{
					array2 = new byte[secretKeyData.Length];
					array = Arrays.Clone(array);
					int num2 = 0;
					for (int num3 = 0; num3 != 4; num3++)
					{
						int num4 = ((((int)secretKeyData[num2] << 8) | (int)(secretKeyData[num2 + 1] & byte.MaxValue)) + 7) / 8;
						array2[num2] = secretKeyData[num2];
						array2[num2 + 1] = secretKeyData[num2 + 1];
						num2 += 2;
						byte[] array4 = PgpSecretKey.RecoverKeyData(encAlgorithm, "/CFB/NoPadding", keyParameter, array, secretKeyData, num2, num4);
						Array.Copy(array4, 0, array2, num2, num4);
						num2 += num4;
						if (num3 != 3)
						{
							Array.Copy(secretKeyData, num2 - array.Length, array, 0, array.Length);
						}
					}
					array2[num2] = secretKeyData[num2];
					array2[num2 + 1] = secretKeyData[num2 + 1];
					int num5 = (((int)secretKeyData[num2] << 8) & 65280) | (int)(secretKeyData[num2 + 1] & byte.MaxValue);
					int num6 = 0;
					for (int i = 0; i < num2; i++)
					{
						num6 += (int)(array2[i] & byte.MaxValue);
					}
					num6 &= 65535;
					if (num6 != num5)
					{
						throw new PgpException("Checksum mismatch: passphrase wrong, expected " + num5.ToString("X") + " found " + num6.ToString("X"));
					}
				}
				array5 = array2;
			}
			catch (PgpException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new PgpException("Exception decrypting key", ex2);
			}
			return array5;
		}

		// Token: 0x06002D51 RID: 11601 RVA: 0x000EF510 File Offset: 0x000EE510
		private static byte[] RecoverKeyData(SymmetricKeyAlgorithmTag encAlgorithm, string modeAndPadding, KeyParameter key, byte[] iv, byte[] keyData, int keyOff, int keyLen)
		{
			IBufferedCipher cipher;
			try
			{
				string symmetricCipherName = PgpUtilities.GetSymmetricCipherName(encAlgorithm);
				cipher = CipherUtilities.GetCipher(symmetricCipherName + modeAndPadding);
			}
			catch (Exception ex)
			{
				throw new PgpException("Exception creating cipher", ex);
			}
			cipher.Init(false, new ParametersWithIV(key, iv));
			return cipher.DoFinal(keyData, keyOff, keyLen);
		}

		// Token: 0x06002D52 RID: 11602 RVA: 0x000EF578 File Offset: 0x000EE578
		public PgpPrivateKey ExtractPrivateKey(char[] passPhrase)
		{
			return this.DoExtractPrivateKey(PgpUtilities.EncodePassPhrase(passPhrase, false), true);
		}

		// Token: 0x06002D53 RID: 11603 RVA: 0x000EF594 File Offset: 0x000EE594
		public PgpPrivateKey ExtractPrivateKeyUtf8(char[] passPhrase)
		{
			return this.DoExtractPrivateKey(PgpUtilities.EncodePassPhrase(passPhrase, true), true);
		}

		// Token: 0x06002D54 RID: 11604 RVA: 0x000EF5B0 File Offset: 0x000EE5B0
		public PgpPrivateKey ExtractPrivateKeyRaw(byte[] rawPassPhrase)
		{
			return this.DoExtractPrivateKey(rawPassPhrase, false);
		}

		// Token: 0x06002D55 RID: 11605 RVA: 0x000EF5C8 File Offset: 0x000EE5C8
		internal PgpPrivateKey DoExtractPrivateKey(byte[] rawPassPhrase, bool clearPassPhrase)
		{
			if (this.IsPrivateKeyEmpty)
			{
				return null;
			}
			PublicKeyPacket publicKeyPacket = this.secret.PublicKeyPacket;
			PgpPrivateKey pgpPrivateKey;
			try
			{
				byte[] array = this.ExtractKeyData(rawPassPhrase, clearPassPhrase);
				BcpgInputStream bcpgInputStream = BcpgInputStream.Wrap(new MemoryStream(array, false));
				PublicKeyAlgorithmTag algorithm = publicKeyPacket.Algorithm;
				AsymmetricKeyParameter asymmetricKeyParameter;
				switch (algorithm)
				{
				case PublicKeyAlgorithmTag.RsaGeneral:
				case PublicKeyAlgorithmTag.RsaEncrypt:
				case PublicKeyAlgorithmTag.RsaSign:
				{
					RsaPublicBcpgKey rsaPublicBcpgKey = (RsaPublicBcpgKey)publicKeyPacket.Key;
					RsaSecretBcpgKey rsaSecretBcpgKey = new RsaSecretBcpgKey(bcpgInputStream);
					RsaPrivateCrtKeyParameters rsaPrivateCrtKeyParameters = new RsaPrivateCrtKeyParameters(rsaSecretBcpgKey.Modulus, rsaPublicBcpgKey.PublicExponent, rsaSecretBcpgKey.PrivateExponent, rsaSecretBcpgKey.PrimeP, rsaSecretBcpgKey.PrimeQ, rsaSecretBcpgKey.PrimeExponentP, rsaSecretBcpgKey.PrimeExponentQ, rsaSecretBcpgKey.CrtCoefficient);
					asymmetricKeyParameter = rsaPrivateCrtKeyParameters;
					break;
				}
				default:
					switch (algorithm)
					{
					case PublicKeyAlgorithmTag.ElGamalEncrypt:
					case PublicKeyAlgorithmTag.ElGamalGeneral:
					{
						ElGamalPublicBcpgKey elGamalPublicBcpgKey = (ElGamalPublicBcpgKey)publicKeyPacket.Key;
						ElGamalSecretBcpgKey elGamalSecretBcpgKey = new ElGamalSecretBcpgKey(bcpgInputStream);
						ElGamalParameters elGamalParameters = new ElGamalParameters(elGamalPublicBcpgKey.P, elGamalPublicBcpgKey.G);
						asymmetricKeyParameter = new ElGamalPrivateKeyParameters(elGamalSecretBcpgKey.X, elGamalParameters);
						break;
					}
					case PublicKeyAlgorithmTag.Dsa:
					{
						DsaPublicBcpgKey dsaPublicBcpgKey = (DsaPublicBcpgKey)publicKeyPacket.Key;
						DsaSecretBcpgKey dsaSecretBcpgKey = new DsaSecretBcpgKey(bcpgInputStream);
						DsaParameters dsaParameters = new DsaParameters(dsaPublicBcpgKey.P, dsaPublicBcpgKey.Q, dsaPublicBcpgKey.G);
						asymmetricKeyParameter = new DsaPrivateKeyParameters(dsaSecretBcpgKey.X, dsaParameters);
						break;
					}
					case PublicKeyAlgorithmTag.EC:
						asymmetricKeyParameter = this.GetECKey("ECDH", bcpgInputStream);
						break;
					case PublicKeyAlgorithmTag.ECDsa:
						asymmetricKeyParameter = this.GetECKey("ECDSA", bcpgInputStream);
						break;
					default:
						throw new PgpException("unknown public key algorithm encountered");
					}
					break;
				}
				pgpPrivateKey = new PgpPrivateKey(this.KeyId, publicKeyPacket, asymmetricKeyParameter);
			}
			catch (PgpException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new PgpException("Exception constructing key", ex2);
			}
			return pgpPrivateKey;
		}

		// Token: 0x06002D56 RID: 11606 RVA: 0x000EF7A0 File Offset: 0x000EE7A0
		private ECPrivateKeyParameters GetECKey(string algorithm, BcpgInputStream bcpgIn)
		{
			ECPublicBcpgKey ecpublicBcpgKey = (ECPublicBcpgKey)this.secret.PublicKeyPacket.Key;
			ECSecretBcpgKey ecsecretBcpgKey = new ECSecretBcpgKey(bcpgIn);
			return new ECPrivateKeyParameters(algorithm, ecsecretBcpgKey.X, ecpublicBcpgKey.CurveOid);
		}

		// Token: 0x06002D57 RID: 11607 RVA: 0x000EF7DC File Offset: 0x000EE7DC
		private static byte[] Checksum(bool useSha1, byte[] bytes, int length)
		{
			if (useSha1)
			{
				try
				{
					IDigest digest = DigestUtilities.GetDigest("SHA1");
					digest.BlockUpdate(bytes, 0, length);
					return DigestUtilities.DoFinal(digest);
				}
				catch (Exception ex)
				{
					throw new PgpException("Can't find SHA-1", ex);
				}
			}
			int num = 0;
			for (int num2 = 0; num2 != length; num2++)
			{
				num += (int)bytes[num2];
			}
			return new byte[]
			{
				(byte)(num >> 8),
				(byte)num
			};
		}

		// Token: 0x06002D58 RID: 11608 RVA: 0x000EF864 File Offset: 0x000EE864
		public byte[] GetEncoded()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.Encode(memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06002D59 RID: 11609 RVA: 0x000EF884 File Offset: 0x000EE884
		public void Encode(Stream outStr)
		{
			BcpgOutputStream bcpgOutputStream = BcpgOutputStream.Wrap(outStr);
			bcpgOutputStream.WritePacket(this.secret);
			if (this.pub.trustPk != null)
			{
				bcpgOutputStream.WritePacket(this.pub.trustPk);
			}
			if (this.pub.subSigs == null)
			{
				foreach (object obj in this.pub.keySigs)
				{
					PgpSignature pgpSignature = (PgpSignature)obj;
					pgpSignature.Encode(bcpgOutputStream);
				}
				for (int num = 0; num != this.pub.ids.Count; num++)
				{
					object obj2 = this.pub.ids[num];
					if (obj2 is string)
					{
						string text = (string)obj2;
						bcpgOutputStream.WritePacket(new UserIdPacket(text));
					}
					else
					{
						PgpUserAttributeSubpacketVector pgpUserAttributeSubpacketVector = (PgpUserAttributeSubpacketVector)obj2;
						bcpgOutputStream.WritePacket(new UserAttributePacket(pgpUserAttributeSubpacketVector.ToSubpacketArray()));
					}
					if (this.pub.idTrusts[num] != null)
					{
						bcpgOutputStream.WritePacket((ContainedPacket)this.pub.idTrusts[num]);
					}
					foreach (object obj3 in ((IList)this.pub.idSigs[num]))
					{
						PgpSignature pgpSignature2 = (PgpSignature)obj3;
						pgpSignature2.Encode(bcpgOutputStream);
					}
				}
				return;
			}
			foreach (object obj4 in this.pub.subSigs)
			{
				PgpSignature pgpSignature3 = (PgpSignature)obj4;
				pgpSignature3.Encode(bcpgOutputStream);
			}
		}

		// Token: 0x06002D5A RID: 11610 RVA: 0x000EFAA4 File Offset: 0x000EEAA4
		public static PgpSecretKey CopyWithNewPassword(PgpSecretKey key, char[] oldPassPhrase, char[] newPassPhrase, SymmetricKeyAlgorithmTag newEncAlgorithm, SecureRandom rand)
		{
			return PgpSecretKey.DoCopyWithNewPassword(key, PgpUtilities.EncodePassPhrase(oldPassPhrase, false), PgpUtilities.EncodePassPhrase(newPassPhrase, false), true, newEncAlgorithm, rand);
		}

		// Token: 0x06002D5B RID: 11611 RVA: 0x000EFACC File Offset: 0x000EEACC
		public static PgpSecretKey CopyWithNewPasswordUtf8(PgpSecretKey key, char[] oldPassPhrase, char[] newPassPhrase, SymmetricKeyAlgorithmTag newEncAlgorithm, SecureRandom rand)
		{
			return PgpSecretKey.DoCopyWithNewPassword(key, PgpUtilities.EncodePassPhrase(oldPassPhrase, true), PgpUtilities.EncodePassPhrase(newPassPhrase, true), true, newEncAlgorithm, rand);
		}

		// Token: 0x06002D5C RID: 11612 RVA: 0x000EFAF4 File Offset: 0x000EEAF4
		public static PgpSecretKey CopyWithNewPasswordRaw(PgpSecretKey key, byte[] rawOldPassPhrase, byte[] rawNewPassPhrase, SymmetricKeyAlgorithmTag newEncAlgorithm, SecureRandom rand)
		{
			return PgpSecretKey.DoCopyWithNewPassword(key, rawOldPassPhrase, rawNewPassPhrase, false, newEncAlgorithm, rand);
		}

		// Token: 0x06002D5D RID: 11613 RVA: 0x000EFB10 File Offset: 0x000EEB10
		internal static PgpSecretKey DoCopyWithNewPassword(PgpSecretKey key, byte[] rawOldPassPhrase, byte[] rawNewPassPhrase, bool clearPassPhrase, SymmetricKeyAlgorithmTag newEncAlgorithm, SecureRandom rand)
		{
			if (key.IsPrivateKeyEmpty)
			{
				throw new PgpException("no private key in this SecretKey - public key present only.");
			}
			byte[] array = key.ExtractKeyData(rawOldPassPhrase, clearPassPhrase);
			int num = key.secret.S2kUsage;
			byte[] array2 = null;
			S2k s2k = null;
			PublicKeyPacket publicKeyPacket = key.secret.PublicKeyPacket;
			byte[] array3;
			if (newEncAlgorithm == SymmetricKeyAlgorithmTag.Null)
			{
				num = 0;
				if (key.secret.S2kUsage == 254)
				{
					array3 = new byte[array.Length - 18];
					Array.Copy(array, 0, array3, 0, array3.Length - 2);
					byte[] array4 = PgpSecretKey.Checksum(false, array3, array3.Length - 2);
					array3[array3.Length - 2] = array4[0];
					array3[array3.Length - 1] = array4[1];
				}
				else
				{
					array3 = array;
				}
			}
			else
			{
				if (num == 0)
				{
					num = 255;
				}
				try
				{
					if (publicKeyPacket.Version >= 4)
					{
						array3 = PgpSecretKey.EncryptKeyDataV4(array, newEncAlgorithm, HashAlgorithmTag.Sha1, rawNewPassPhrase, clearPassPhrase, rand, out s2k, out array2);
					}
					else
					{
						array3 = PgpSecretKey.EncryptKeyDataV3(array, newEncAlgorithm, rawNewPassPhrase, clearPassPhrase, rand, out s2k, out array2);
					}
				}
				catch (PgpException ex)
				{
					throw ex;
				}
				catch (Exception ex2)
				{
					throw new PgpException("Exception encrypting key", ex2);
				}
			}
			SecretKeyPacket secretKeyPacket;
			if (key.secret is SecretSubkeyPacket)
			{
				secretKeyPacket = new SecretSubkeyPacket(publicKeyPacket, newEncAlgorithm, num, s2k, array2, array3);
			}
			else
			{
				secretKeyPacket = new SecretKeyPacket(publicKeyPacket, newEncAlgorithm, num, s2k, array2, array3);
			}
			return new PgpSecretKey(secretKeyPacket, key.pub);
		}

		// Token: 0x06002D5E RID: 11614 RVA: 0x000EFC7C File Offset: 0x000EEC7C
		public static PgpSecretKey ReplacePublicKey(PgpSecretKey secretKey, PgpPublicKey publicKey)
		{
			if (publicKey.KeyId != secretKey.KeyId)
			{
				throw new ArgumentException("KeyId's do not match");
			}
			return new PgpSecretKey(secretKey.secret, publicKey);
		}

		// Token: 0x06002D5F RID: 11615 RVA: 0x000EFCB0 File Offset: 0x000EECB0
		private static byte[] EncryptKeyDataV3(byte[] rawKeyData, SymmetricKeyAlgorithmTag encAlgorithm, byte[] rawPassPhrase, bool clearPassPhrase, SecureRandom random, out S2k s2k, out byte[] iv)
		{
			s2k = null;
			iv = null;
			KeyParameter keyParameter = PgpUtilities.DoMakeKeyFromPassPhrase(encAlgorithm, s2k, rawPassPhrase, clearPassPhrase);
			byte[] array = new byte[rawKeyData.Length];
			int num = 0;
			for (int num2 = 0; num2 != 4; num2++)
			{
				int num3 = ((((int)rawKeyData[num] << 8) | (int)(rawKeyData[num + 1] & byte.MaxValue)) + 7) / 8;
				array[num] = rawKeyData[num];
				array[num + 1] = rawKeyData[num + 1];
				byte[] array2;
				if (num2 == 0)
				{
					array2 = PgpSecretKey.EncryptData(encAlgorithm, keyParameter, rawKeyData, num + 2, num3, random, ref iv);
				}
				else
				{
					byte[] array3 = Arrays.CopyOfRange(array, num - iv.Length, num);
					array2 = PgpSecretKey.EncryptData(encAlgorithm, keyParameter, rawKeyData, num + 2, num3, random, ref array3);
				}
				Array.Copy(array2, 0, array, num + 2, array2.Length);
				num += 2 + num3;
			}
			array[num] = rawKeyData[num];
			array[num + 1] = rawKeyData[num + 1];
			return array;
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x000EFD78 File Offset: 0x000EED78
		private static byte[] EncryptKeyDataV4(byte[] rawKeyData, SymmetricKeyAlgorithmTag encAlgorithm, HashAlgorithmTag hashAlgorithm, byte[] rawPassPhrase, bool clearPassPhrase, SecureRandom random, out S2k s2k, out byte[] iv)
		{
			s2k = PgpUtilities.GenerateS2k(hashAlgorithm, 96, random);
			KeyParameter keyParameter = PgpUtilities.DoMakeKeyFromPassPhrase(encAlgorithm, s2k, rawPassPhrase, clearPassPhrase);
			iv = null;
			return PgpSecretKey.EncryptData(encAlgorithm, keyParameter, rawKeyData, 0, rawKeyData.Length, random, ref iv);
		}

		// Token: 0x06002D61 RID: 11617 RVA: 0x000EFDB4 File Offset: 0x000EEDB4
		private static byte[] EncryptData(SymmetricKeyAlgorithmTag encAlgorithm, KeyParameter key, byte[] data, int dataOff, int dataLen, SecureRandom random, ref byte[] iv)
		{
			IBufferedCipher cipher;
			try
			{
				string symmetricCipherName = PgpUtilities.GetSymmetricCipherName(encAlgorithm);
				cipher = CipherUtilities.GetCipher(symmetricCipherName + "/CFB/NoPadding");
			}
			catch (Exception ex)
			{
				throw new PgpException("Exception creating cipher", ex);
			}
			if (iv == null)
			{
				iv = PgpUtilities.GenerateIV(cipher.GetBlockSize(), random);
			}
			cipher.Init(true, new ParametersWithRandom(new ParametersWithIV(key, iv), random));
			return cipher.DoFinal(data, dataOff, dataLen);
		}

		// Token: 0x06002D62 RID: 11618 RVA: 0x000EFE3C File Offset: 0x000EEE3C
		public static PgpSecretKey ParseSecretKeyFromSExpr(Stream inputStream, char[] passPhrase, PgpPublicKey pubKey)
		{
			return PgpSecretKey.DoParseSecretKeyFromSExpr(inputStream, PgpUtilities.EncodePassPhrase(passPhrase, false), true, pubKey);
		}

		// Token: 0x06002D63 RID: 11619 RVA: 0x000EFE58 File Offset: 0x000EEE58
		public static PgpSecretKey ParseSecretKeyFromSExprUtf8(Stream inputStream, char[] passPhrase, PgpPublicKey pubKey)
		{
			return PgpSecretKey.DoParseSecretKeyFromSExpr(inputStream, PgpUtilities.EncodePassPhrase(passPhrase, true), true, pubKey);
		}

		// Token: 0x06002D64 RID: 11620 RVA: 0x000EFE74 File Offset: 0x000EEE74
		public static PgpSecretKey ParseSecretKeyFromSExprRaw(Stream inputStream, byte[] rawPassPhrase, PgpPublicKey pubKey)
		{
			return PgpSecretKey.DoParseSecretKeyFromSExpr(inputStream, rawPassPhrase, false, pubKey);
		}

		// Token: 0x06002D65 RID: 11621 RVA: 0x000EFE8C File Offset: 0x000EEE8C
		internal static PgpSecretKey DoParseSecretKeyFromSExpr(Stream inputStream, byte[] rawPassPhrase, bool clearPassPhrase, PgpPublicKey pubKey)
		{
			SXprUtilities.SkipOpenParenthesis(inputStream);
			string text = SXprUtilities.ReadString(inputStream, inputStream.ReadByte());
			if (!text.Equals("protected-private-key"))
			{
				throw new PgpException("unknown key type found");
			}
			SXprUtilities.SkipOpenParenthesis(inputStream);
			string text2 = SXprUtilities.ReadString(inputStream, inputStream.ReadByte());
			if (!text2.Equals("ecc"))
			{
				throw new PgpException("no curve details found");
			}
			SXprUtilities.SkipOpenParenthesis(inputStream);
			SXprUtilities.ReadString(inputStream, inputStream.ReadByte());
			string text3 = SXprUtilities.ReadString(inputStream, inputStream.ReadByte());
			SXprUtilities.SkipCloseParenthesis(inputStream);
			SXprUtilities.SkipOpenParenthesis(inputStream);
			text = SXprUtilities.ReadString(inputStream, inputStream.ReadByte());
			if (text.Equals("q"))
			{
				SXprUtilities.ReadBytes(inputStream, inputStream.ReadByte());
				SXprUtilities.SkipCloseParenthesis(inputStream);
				byte[] dvalue = PgpSecretKey.GetDValue(inputStream, rawPassPhrase, clearPassPhrase, text3);
				return new PgpSecretKey(new SecretKeyPacket(pubKey.PublicKeyPacket, SymmetricKeyAlgorithmTag.Null, null, null, new ECSecretBcpgKey(new BigInteger(1, dvalue)).GetEncoded()), pubKey);
			}
			throw new PgpException("no q value found");
		}

		// Token: 0x06002D66 RID: 11622 RVA: 0x000EFF8C File Offset: 0x000EEF8C
		public static PgpSecretKey ParseSecretKeyFromSExpr(Stream inputStream, char[] passPhrase)
		{
			return PgpSecretKey.DoParseSecretKeyFromSExpr(inputStream, PgpUtilities.EncodePassPhrase(passPhrase, false), true);
		}

		// Token: 0x06002D67 RID: 11623 RVA: 0x000EFFA8 File Offset: 0x000EEFA8
		public static PgpSecretKey ParseSecretKeyFromSExprUtf8(Stream inputStream, char[] passPhrase)
		{
			return PgpSecretKey.DoParseSecretKeyFromSExpr(inputStream, PgpUtilities.EncodePassPhrase(passPhrase, true), true);
		}

		// Token: 0x06002D68 RID: 11624 RVA: 0x000EFFC4 File Offset: 0x000EEFC4
		public static PgpSecretKey ParseSecretKeyFromSExprRaw(Stream inputStream, byte[] rawPassPhrase)
		{
			return PgpSecretKey.DoParseSecretKeyFromSExpr(inputStream, rawPassPhrase, false);
		}

		// Token: 0x06002D69 RID: 11625 RVA: 0x000EFFDC File Offset: 0x000EEFDC
		internal static PgpSecretKey DoParseSecretKeyFromSExpr(Stream inputStream, byte[] rawPassPhrase, bool clearPassPhrase)
		{
			SXprUtilities.SkipOpenParenthesis(inputStream);
			string text = SXprUtilities.ReadString(inputStream, inputStream.ReadByte());
			if (!text.Equals("protected-private-key"))
			{
				throw new PgpException("unknown key type found");
			}
			SXprUtilities.SkipOpenParenthesis(inputStream);
			string text2 = SXprUtilities.ReadString(inputStream, inputStream.ReadByte());
			if (!text2.Equals("ecc"))
			{
				throw new PgpException("no curve details found");
			}
			SXprUtilities.SkipOpenParenthesis(inputStream);
			SXprUtilities.ReadString(inputStream, inputStream.ReadByte());
			string text3 = SXprUtilities.ReadString(inputStream, inputStream.ReadByte());
			if (Platform.StartsWith(text3, "NIST "))
			{
				text3 = text3.Substring("NIST ".Length);
			}
			SXprUtilities.SkipCloseParenthesis(inputStream);
			SXprUtilities.SkipOpenParenthesis(inputStream);
			text = SXprUtilities.ReadString(inputStream, inputStream.ReadByte());
			if (text.Equals("q"))
			{
				byte[] array = SXprUtilities.ReadBytes(inputStream, inputStream.ReadByte());
				PublicKeyPacket publicKeyPacket = new PublicKeyPacket(PublicKeyAlgorithmTag.ECDsa, DateTime.UtcNow, new ECDsaPublicBcpgKey(ECNamedCurveTable.GetOid(text3), new BigInteger(1, array)));
				SXprUtilities.SkipCloseParenthesis(inputStream);
				byte[] dvalue = PgpSecretKey.GetDValue(inputStream, rawPassPhrase, clearPassPhrase, text3);
				return new PgpSecretKey(new SecretKeyPacket(publicKeyPacket, SymmetricKeyAlgorithmTag.Null, null, null, new ECSecretBcpgKey(new BigInteger(1, dvalue)).GetEncoded()), new PgpPublicKey(publicKeyPacket));
			}
			throw new PgpException("no q value found");
		}

		// Token: 0x06002D6A RID: 11626 RVA: 0x000F011C File Offset: 0x000EF11C
		private static byte[] GetDValue(Stream inputStream, byte[] rawPassPhrase, bool clearPassPhrase, string curveName)
		{
			SXprUtilities.SkipOpenParenthesis(inputStream);
			string text = SXprUtilities.ReadString(inputStream, inputStream.ReadByte());
			if (text.Equals("protected"))
			{
				SXprUtilities.ReadString(inputStream, inputStream.ReadByte());
				SXprUtilities.SkipOpenParenthesis(inputStream);
				S2k s2k = SXprUtilities.ParseS2k(inputStream);
				byte[] array = SXprUtilities.ReadBytes(inputStream, inputStream.ReadByte());
				SXprUtilities.SkipCloseParenthesis(inputStream);
				byte[] array2 = SXprUtilities.ReadBytes(inputStream, inputStream.ReadByte());
				KeyParameter keyParameter = PgpUtilities.DoMakeKeyFromPassPhrase(SymmetricKeyAlgorithmTag.Aes128, s2k, rawPassPhrase, clearPassPhrase);
				byte[] array3 = PgpSecretKey.RecoverKeyData(SymmetricKeyAlgorithmTag.Aes128, "/CBC/NoPadding", keyParameter, array, array2, 0, array2.Length);
				Stream stream = new MemoryStream(array3, false);
				SXprUtilities.SkipOpenParenthesis(stream);
				SXprUtilities.SkipOpenParenthesis(stream);
				SXprUtilities.SkipOpenParenthesis(stream);
				SXprUtilities.ReadString(stream, stream.ReadByte());
				return SXprUtilities.ReadBytes(stream, stream.ReadByte());
			}
			throw new PgpException("protected block not found");
		}

		// Token: 0x040016A8 RID: 5800
		private readonly SecretKeyPacket secret;

		// Token: 0x040016A9 RID: 5801
		private readonly PgpPublicKey pub;
	}
}
