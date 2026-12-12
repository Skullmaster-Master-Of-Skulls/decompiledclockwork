using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.IO;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x02000590 RID: 1424
	public class PgpEncryptedDataGenerator : IStreamGenerator
	{
		// Token: 0x06002C6C RID: 11372 RVA: 0x000EA708 File Offset: 0x000E9708
		public PgpEncryptedDataGenerator(SymmetricKeyAlgorithmTag encAlgorithm)
		{
			this.defAlgorithm = encAlgorithm;
			this.rand = new SecureRandom();
		}

		// Token: 0x06002C6D RID: 11373 RVA: 0x000EA738 File Offset: 0x000E9738
		public PgpEncryptedDataGenerator(SymmetricKeyAlgorithmTag encAlgorithm, bool withIntegrityPacket)
		{
			this.defAlgorithm = encAlgorithm;
			this.withIntegrityPacket = withIntegrityPacket;
			this.rand = new SecureRandom();
		}

		// Token: 0x06002C6E RID: 11374 RVA: 0x000EA770 File Offset: 0x000E9770
		public PgpEncryptedDataGenerator(SymmetricKeyAlgorithmTag encAlgorithm, SecureRandom rand)
		{
			this.defAlgorithm = encAlgorithm;
			this.rand = rand;
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x000EA79C File Offset: 0x000E979C
		public PgpEncryptedDataGenerator(SymmetricKeyAlgorithmTag encAlgorithm, bool withIntegrityPacket, SecureRandom rand)
		{
			this.defAlgorithm = encAlgorithm;
			this.rand = rand;
			this.withIntegrityPacket = withIntegrityPacket;
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x000EA7D0 File Offset: 0x000E97D0
		public PgpEncryptedDataGenerator(SymmetricKeyAlgorithmTag encAlgorithm, SecureRandom rand, bool oldFormat)
		{
			this.defAlgorithm = encAlgorithm;
			this.rand = rand;
			this.oldFormat = oldFormat;
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x000EA804 File Offset: 0x000E9804
		[Obsolete("Use version that takes an explicit s2kDigest parameter")]
		public void AddMethod(char[] passPhrase)
		{
			this.AddMethod(passPhrase, HashAlgorithmTag.Sha1);
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x000EA81C File Offset: 0x000E981C
		public void AddMethod(char[] passPhrase, HashAlgorithmTag s2kDigest)
		{
			this.DoAddMethod(PgpUtilities.EncodePassPhrase(passPhrase, false), true, s2kDigest);
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x000EA838 File Offset: 0x000E9838
		public void AddMethodUtf8(char[] passPhrase, HashAlgorithmTag s2kDigest)
		{
			this.DoAddMethod(PgpUtilities.EncodePassPhrase(passPhrase, true), true, s2kDigest);
		}

		// Token: 0x06002C74 RID: 11380 RVA: 0x000EA854 File Offset: 0x000E9854
		public void AddMethodRaw(byte[] rawPassPhrase, HashAlgorithmTag s2kDigest)
		{
			this.DoAddMethod(rawPassPhrase, false, s2kDigest);
		}

		// Token: 0x06002C75 RID: 11381 RVA: 0x000EA86C File Offset: 0x000E986C
		internal void DoAddMethod(byte[] rawPassPhrase, bool clearPassPhrase, HashAlgorithmTag s2kDigest)
		{
			S2k s2k = PgpUtilities.GenerateS2k(s2kDigest, 96, this.rand);
			this.methods.Add(new PgpEncryptedDataGenerator.PbeMethod(this.defAlgorithm, s2k, PgpUtilities.DoMakeKeyFromPassPhrase(this.defAlgorithm, s2k, rawPassPhrase, clearPassPhrase)));
		}

		// Token: 0x06002C76 RID: 11382 RVA: 0x000EA8B0 File Offset: 0x000E98B0
		public void AddMethod(PgpPublicKey key)
		{
			if (!key.IsEncryptionKey)
			{
				throw new ArgumentException("passed in key not an encryption key!");
			}
			this.methods.Add(new PgpEncryptedDataGenerator.PubMethod(key));
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x000EA8E4 File Offset: 0x000E98E4
		private void AddCheckSum(byte[] sessionInfo)
		{
			int num = 0;
			for (int i = 1; i < sessionInfo.Length - 2; i++)
			{
				num += (int)sessionInfo[i];
			}
			sessionInfo[sessionInfo.Length - 2] = (byte)(num >> 8);
			sessionInfo[sessionInfo.Length - 1] = (byte)num;
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x000EA920 File Offset: 0x000E9920
		private byte[] CreateSessionInfo(SymmetricKeyAlgorithmTag algorithm, KeyParameter key)
		{
			byte[] key2 = key.GetKey();
			byte[] array = new byte[key2.Length + 3];
			array[0] = (byte)algorithm;
			key2.CopyTo(array, 1);
			this.AddCheckSum(array);
			return array;
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x000EA954 File Offset: 0x000E9954
		private Stream Open(Stream outStr, long length, byte[] buffer)
		{
			if (this.cOut != null)
			{
				throw new InvalidOperationException("generator already in open state");
			}
			if (this.methods.Count == 0)
			{
				throw new InvalidOperationException("No encryption methods specified");
			}
			if (outStr == null)
			{
				throw new ArgumentNullException("outStr");
			}
			this.pOut = new BcpgOutputStream(outStr);
			KeyParameter keyParameter;
			if (this.methods.Count == 1)
			{
				if (this.methods[0] is PgpEncryptedDataGenerator.PbeMethod)
				{
					PgpEncryptedDataGenerator.PbeMethod pbeMethod = (PgpEncryptedDataGenerator.PbeMethod)this.methods[0];
					keyParameter = pbeMethod.GetKey();
				}
				else
				{
					keyParameter = PgpUtilities.MakeRandomKey(this.defAlgorithm, this.rand);
					byte[] array = this.CreateSessionInfo(this.defAlgorithm, keyParameter);
					PgpEncryptedDataGenerator.PubMethod pubMethod = (PgpEncryptedDataGenerator.PubMethod)this.methods[0];
					try
					{
						pubMethod.AddSessionInfo(array, this.rand);
					}
					catch (Exception ex)
					{
						throw new PgpException("exception encrypting session key", ex);
					}
				}
				this.pOut.WritePacket((ContainedPacket)this.methods[0]);
			}
			else
			{
				keyParameter = PgpUtilities.MakeRandomKey(this.defAlgorithm, this.rand);
				byte[] array2 = this.CreateSessionInfo(this.defAlgorithm, keyParameter);
				for (int num = 0; num != this.methods.Count; num++)
				{
					PgpEncryptedDataGenerator.EncMethod encMethod = (PgpEncryptedDataGenerator.EncMethod)this.methods[num];
					try
					{
						encMethod.AddSessionInfo(array2, this.rand);
					}
					catch (Exception ex2)
					{
						throw new PgpException("exception encrypting session key", ex2);
					}
					this.pOut.WritePacket(encMethod);
				}
			}
			string text = PgpUtilities.GetSymmetricCipherName(this.defAlgorithm);
			if (text == null)
			{
				throw new PgpException("null cipher specified");
			}
			Stream stream2;
			try
			{
				if (this.withIntegrityPacket)
				{
					text += "/CFB/NoPadding";
				}
				else
				{
					text += "/OpenPGPCFB/NoPadding";
				}
				this.c = CipherUtilities.GetCipher(text);
				byte[] array3 = new byte[this.c.GetBlockSize()];
				this.c.Init(true, new ParametersWithRandom(new ParametersWithIV(keyParameter, array3), this.rand));
				if (buffer == null)
				{
					if (this.withIntegrityPacket)
					{
						this.pOut = new BcpgOutputStream(outStr, PacketTag.SymmetricEncryptedIntegrityProtected, length + (long)this.c.GetBlockSize() + 2L + 1L + 22L);
						this.pOut.WriteByte(1);
					}
					else
					{
						this.pOut = new BcpgOutputStream(outStr, PacketTag.SymmetricKeyEncrypted, length + (long)this.c.GetBlockSize() + 2L, this.oldFormat);
					}
				}
				else if (this.withIntegrityPacket)
				{
					this.pOut = new BcpgOutputStream(outStr, PacketTag.SymmetricEncryptedIntegrityProtected, buffer);
					this.pOut.WriteByte(1);
				}
				else
				{
					this.pOut = new BcpgOutputStream(outStr, PacketTag.SymmetricKeyEncrypted, buffer);
				}
				int blockSize = this.c.GetBlockSize();
				byte[] array4 = new byte[blockSize + 2];
				this.rand.NextBytes(array4, 0, blockSize);
				Array.Copy(array4, array4.Length - 4, array4, array4.Length - 2, 2);
				Stream stream = (this.cOut = new CipherStream(this.pOut, null, this.c));
				if (this.withIntegrityPacket)
				{
					string digestName = PgpUtilities.GetDigestName(HashAlgorithmTag.Sha1);
					IDigest digest = DigestUtilities.GetDigest(digestName);
					stream = (this.digestOut = new DigestStream(stream, null, digest));
				}
				stream.Write(array4, 0, array4.Length);
				stream2 = new WrappedGeneratorStream(this, stream);
			}
			catch (Exception ex3)
			{
				throw new PgpException("Exception creating cipher", ex3);
			}
			return stream2;
		}

		// Token: 0x06002C7A RID: 11386 RVA: 0x000EACF0 File Offset: 0x000E9CF0
		public Stream Open(Stream outStr, long length)
		{
			return this.Open(outStr, length, null);
		}

		// Token: 0x06002C7B RID: 11387 RVA: 0x000EAD08 File Offset: 0x000E9D08
		public Stream Open(Stream outStr, byte[] buffer)
		{
			return this.Open(outStr, 0L, buffer);
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x000EAD20 File Offset: 0x000E9D20
		public void Close()
		{
			if (this.cOut != null)
			{
				if (this.digestOut != null)
				{
					BcpgOutputStream bcpgOutputStream = new BcpgOutputStream(this.digestOut, PacketTag.ModificationDetectionCode, 20L);
					bcpgOutputStream.Flush();
					this.digestOut.Flush();
					byte[] array = DigestUtilities.DoFinal(this.digestOut.WriteDigest());
					this.cOut.Write(array, 0, array.Length);
				}
				this.cOut.Flush();
				try
				{
					this.pOut.Write(this.c.DoFinal());
					this.pOut.Finish();
				}
				catch (Exception ex)
				{
					throw new IOException(ex.Message, ex);
				}
				this.cOut = null;
				this.pOut = null;
			}
		}

		// Token: 0x0400165E RID: 5726
		private BcpgOutputStream pOut;

		// Token: 0x0400165F RID: 5727
		private CipherStream cOut;

		// Token: 0x04001660 RID: 5728
		private IBufferedCipher c;

		// Token: 0x04001661 RID: 5729
		private bool withIntegrityPacket;

		// Token: 0x04001662 RID: 5730
		private bool oldFormat;

		// Token: 0x04001663 RID: 5731
		private DigestStream digestOut;

		// Token: 0x04001664 RID: 5732
		private readonly IList methods = Platform.CreateArrayList();

		// Token: 0x04001665 RID: 5733
		private readonly SymmetricKeyAlgorithmTag defAlgorithm;

		// Token: 0x04001666 RID: 5734
		private readonly SecureRandom rand;

		// Token: 0x02000591 RID: 1425
		private abstract class EncMethod : ContainedPacket
		{
			// Token: 0x06002C7D RID: 11389
			public abstract void AddSessionInfo(byte[] si, SecureRandom random);

			// Token: 0x04001667 RID: 5735
			protected byte[] sessionInfo;

			// Token: 0x04001668 RID: 5736
			protected SymmetricKeyAlgorithmTag encAlgorithm;

			// Token: 0x04001669 RID: 5737
			protected KeyParameter key;
		}

		// Token: 0x02000592 RID: 1426
		private class PbeMethod : PgpEncryptedDataGenerator.EncMethod
		{
			// Token: 0x06002C7F RID: 11391 RVA: 0x000EAE00 File Offset: 0x000E9E00
			internal PbeMethod(SymmetricKeyAlgorithmTag encAlgorithm, S2k s2k, KeyParameter key)
			{
				this.encAlgorithm = encAlgorithm;
				this.s2k = s2k;
				this.key = key;
			}

			// Token: 0x06002C80 RID: 11392 RVA: 0x000EAE28 File Offset: 0x000E9E28
			public KeyParameter GetKey()
			{
				return this.key;
			}

			// Token: 0x06002C81 RID: 11393 RVA: 0x000EAE3C File Offset: 0x000E9E3C
			public override void AddSessionInfo(byte[] si, SecureRandom random)
			{
				string symmetricCipherName = PgpUtilities.GetSymmetricCipherName(this.encAlgorithm);
				IBufferedCipher cipher = CipherUtilities.GetCipher(symmetricCipherName + "/CFB/NoPadding");
				byte[] array = new byte[cipher.GetBlockSize()];
				cipher.Init(true, new ParametersWithRandom(new ParametersWithIV(this.key, array), random));
				this.sessionInfo = cipher.DoFinal(si, 0, si.Length - 2);
			}

			// Token: 0x06002C82 RID: 11394 RVA: 0x000EAEA0 File Offset: 0x000E9EA0
			public override void Encode(BcpgOutputStream pOut)
			{
				SymmetricKeyEncSessionPacket symmetricKeyEncSessionPacket = new SymmetricKeyEncSessionPacket(this.encAlgorithm, this.s2k, this.sessionInfo);
				pOut.WritePacket(symmetricKeyEncSessionPacket);
			}

			// Token: 0x0400166A RID: 5738
			private S2k s2k;
		}

		// Token: 0x02000593 RID: 1427
		private class PubMethod : PgpEncryptedDataGenerator.EncMethod
		{
			// Token: 0x06002C83 RID: 11395 RVA: 0x000EAECC File Offset: 0x000E9ECC
			internal PubMethod(PgpPublicKey pubKey)
			{
				this.pubKey = pubKey;
			}

			// Token: 0x06002C84 RID: 11396 RVA: 0x000EAEE8 File Offset: 0x000E9EE8
			public override void AddSessionInfo(byte[] sessionInfo, SecureRandom random)
			{
				byte[] array = this.EncryptSessionInfo(sessionInfo, random);
				this.data = this.ProcessSessionInfo(array);
			}

			// Token: 0x06002C85 RID: 11397 RVA: 0x000EAF0C File Offset: 0x000E9F0C
			private byte[] EncryptSessionInfo(byte[] sessionInfo, SecureRandom random)
			{
				if (this.pubKey.Algorithm != PublicKeyAlgorithmTag.EC)
				{
					PublicKeyAlgorithmTag algorithm = this.pubKey.Algorithm;
					IBufferedCipher bufferedCipher;
					switch (algorithm)
					{
					case PublicKeyAlgorithmTag.RsaGeneral:
					case PublicKeyAlgorithmTag.RsaEncrypt:
						bufferedCipher = CipherUtilities.GetCipher("RSA//PKCS1Padding");
						break;
					default:
						switch (algorithm)
						{
						case PublicKeyAlgorithmTag.ElGamalEncrypt:
						case PublicKeyAlgorithmTag.ElGamalGeneral:
							bufferedCipher = CipherUtilities.GetCipher("ElGamal/ECB/PKCS1Padding");
							goto IL_00A0;
						case PublicKeyAlgorithmTag.Dsa:
							throw new PgpException("Can't use DSA for encryption.");
						case PublicKeyAlgorithmTag.ECDsa:
							throw new PgpException("Can't use ECDSA for encryption.");
						}
						throw new PgpException("unknown asymmetric algorithm: " + this.pubKey.Algorithm);
					}
					IL_00A0:
					AsymmetricKeyParameter key = this.pubKey.GetKey();
					bufferedCipher.Init(true, new ParametersWithRandom(key, random));
					return bufferedCipher.DoFinal(sessionInfo);
				}
				ECDHPublicBcpgKey ecdhpublicBcpgKey = (ECDHPublicBcpgKey)this.pubKey.PublicKeyPacket.Key;
				IAsymmetricCipherKeyPairGenerator keyPairGenerator = GeneratorUtilities.GetKeyPairGenerator("ECDH");
				keyPairGenerator.Init(new ECKeyGenerationParameters(ecdhpublicBcpgKey.CurveOid, random));
				AsymmetricCipherKeyPair asymmetricCipherKeyPair = keyPairGenerator.GenerateKeyPair();
				ECPrivateKeyParameters ecprivateKeyParameters = (ECPrivateKeyParameters)asymmetricCipherKeyPair.Private;
				ECPublicKeyParameters ecpublicKeyParameters = (ECPublicKeyParameters)asymmetricCipherKeyPair.Public;
				ECPublicKeyParameters ecpublicKeyParameters2 = (ECPublicKeyParameters)this.pubKey.GetKey();
				ECPoint ecpoint = ecpublicKeyParameters2.Q.Multiply(ecprivateKeyParameters.D).Normalize();
				KeyParameter keyParameter = new KeyParameter(Rfc6637Utilities.CreateKey(this.pubKey.PublicKeyPacket, ecpoint));
				IWrapper wrapper = PgpUtilities.CreateWrapper(ecdhpublicBcpgKey.SymmetricKeyAlgorithm);
				wrapper.Init(true, new ParametersWithRandom(keyParameter, random));
				byte[] array = PgpPad.PadSessionData(sessionInfo);
				byte[] array2 = wrapper.Wrap(array, 0, array.Length);
				byte[] encoded = new MPInteger(new BigInteger(1, ecpublicKeyParameters.Q.GetEncoded(false))).GetEncoded();
				byte[] array3 = new byte[encoded.Length + 1 + array2.Length];
				Array.Copy(encoded, 0, array3, 0, encoded.Length);
				array3[encoded.Length] = (byte)array2.Length;
				Array.Copy(array2, 0, array3, encoded.Length + 1, array2.Length);
				return array3;
			}

			// Token: 0x06002C86 RID: 11398 RVA: 0x000EB110 File Offset: 0x000EA110
			private byte[][] ProcessSessionInfo(byte[] encryptedSessionInfo)
			{
				PublicKeyAlgorithmTag algorithm = this.pubKey.Algorithm;
				byte[][] array;
				switch (algorithm)
				{
				case PublicKeyAlgorithmTag.RsaGeneral:
				case PublicKeyAlgorithmTag.RsaEncrypt:
					array = new byte[][] { this.ConvertToEncodedMpi(encryptedSessionInfo) };
					break;
				default:
					switch (algorithm)
					{
					case PublicKeyAlgorithmTag.ElGamalEncrypt:
					case PublicKeyAlgorithmTag.ElGamalGeneral:
					{
						int num = encryptedSessionInfo.Length / 2;
						byte[] array2 = new byte[num];
						byte[] array3 = new byte[num];
						Array.Copy(encryptedSessionInfo, 0, array2, 0, num);
						Array.Copy(encryptedSessionInfo, num, array3, 0, num);
						return new byte[][]
						{
							this.ConvertToEncodedMpi(array2),
							this.ConvertToEncodedMpi(array3)
						};
					}
					case PublicKeyAlgorithmTag.EC:
						return new byte[][] { encryptedSessionInfo };
					}
					throw new PgpException("unknown asymmetric algorithm: " + this.pubKey.Algorithm);
				}
				return array;
			}

			// Token: 0x06002C87 RID: 11399 RVA: 0x000EB1F4 File Offset: 0x000EA1F4
			private byte[] ConvertToEncodedMpi(byte[] encryptedSessionInfo)
			{
				byte[] encoded;
				try
				{
					encoded = new MPInteger(new BigInteger(1, encryptedSessionInfo)).GetEncoded();
				}
				catch (IOException ex)
				{
					throw new PgpException("Invalid MPI encoding: " + ex.Message, ex);
				}
				return encoded;
			}

			// Token: 0x06002C88 RID: 11400 RVA: 0x000EB24C File Offset: 0x000EA24C
			public override void Encode(BcpgOutputStream pOut)
			{
				PublicKeyEncSessionPacket publicKeyEncSessionPacket = new PublicKeyEncSessionPacket(this.pubKey.KeyId, this.pubKey.Algorithm, this.data);
				pOut.WritePacket(publicKeyEncSessionPacket);
			}

			// Token: 0x0400166B RID: 5739
			internal PgpPublicKey pubKey;

			// Token: 0x0400166C RID: 5740
			internal byte[][] data;
		}
	}
}
