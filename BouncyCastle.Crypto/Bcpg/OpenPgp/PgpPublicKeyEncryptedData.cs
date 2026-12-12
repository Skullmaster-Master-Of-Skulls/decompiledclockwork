using System;
using System.IO;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.IO;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005A5 RID: 1445
	public class PgpPublicKeyEncryptedData : PgpEncryptedData
	{
		// Token: 0x06002D13 RID: 11539 RVA: 0x000EDD6C File Offset: 0x000ECD6C
		internal PgpPublicKeyEncryptedData(PublicKeyEncSessionPacket keyData, InputStreamPacket encData)
			: base(encData)
		{
			this.keyData = keyData;
		}

		// Token: 0x06002D14 RID: 11540 RVA: 0x000EDD88 File Offset: 0x000ECD88
		private static IBufferedCipher GetKeyCipher(PublicKeyAlgorithmTag algorithm)
		{
			IBufferedCipher bufferedCipher;
			try
			{
				switch (algorithm)
				{
				case PublicKeyAlgorithmTag.RsaGeneral:
				case PublicKeyAlgorithmTag.RsaEncrypt:
					bufferedCipher = CipherUtilities.GetCipher("RSA//PKCS1Padding");
					break;
				default:
					if (algorithm != PublicKeyAlgorithmTag.ElGamalEncrypt && algorithm != PublicKeyAlgorithmTag.ElGamalGeneral)
					{
						throw new PgpException("unknown asymmetric algorithm: " + algorithm);
					}
					bufferedCipher = CipherUtilities.GetCipher("ElGamal/ECB/PKCS1Padding");
					break;
				}
			}
			catch (PgpException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new PgpException("Exception creating cipher", ex2);
			}
			return bufferedCipher;
		}

		// Token: 0x06002D15 RID: 11541 RVA: 0x000EDE28 File Offset: 0x000ECE28
		private bool ConfirmCheckSum(byte[] sessionInfo)
		{
			int num = 0;
			for (int num2 = 1; num2 != sessionInfo.Length - 2; num2++)
			{
				num += (int)(sessionInfo[num2] & byte.MaxValue);
			}
			return sessionInfo[sessionInfo.Length - 2] == (byte)(num >> 8) && sessionInfo[sessionInfo.Length - 1] == (byte)num;
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06002D16 RID: 11542 RVA: 0x000EDE70 File Offset: 0x000ECE70
		public long KeyId
		{
			get
			{
				return this.keyData.KeyId;
			}
		}

		// Token: 0x06002D17 RID: 11543 RVA: 0x000EDE88 File Offset: 0x000ECE88
		public SymmetricKeyAlgorithmTag GetSymmetricAlgorithm(PgpPrivateKey privKey)
		{
			byte[] array = this.RecoverSessionData(privKey);
			return (SymmetricKeyAlgorithmTag)array[0];
		}

		// Token: 0x06002D18 RID: 11544 RVA: 0x000EDEA0 File Offset: 0x000ECEA0
		public Stream GetDataStream(PgpPrivateKey privKey)
		{
			byte[] array = this.RecoverSessionData(privKey);
			if (!this.ConfirmCheckSum(array))
			{
				throw new PgpKeyValidationException("key checksum failed");
			}
			SymmetricKeyAlgorithmTag symmetricKeyAlgorithmTag = (SymmetricKeyAlgorithmTag)array[0];
			if (symmetricKeyAlgorithmTag == SymmetricKeyAlgorithmTag.Null)
			{
				return this.encData.GetInputStream();
			}
			string symmetricCipherName = PgpUtilities.GetSymmetricCipherName(symmetricKeyAlgorithmTag);
			string text = symmetricCipherName;
			IBufferedCipher cipher;
			try
			{
				if (this.encData is SymmetricEncIntegrityPacket)
				{
					text += "/CFB/NoPadding";
				}
				else
				{
					text += "/OpenPGPCFB/NoPadding";
				}
				cipher = CipherUtilities.GetCipher(text);
			}
			catch (PgpException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new PgpException("exception creating cipher", ex2);
			}
			Stream encStream;
			try
			{
				KeyParameter keyParameter = ParameterUtilities.CreateKeyParameter(symmetricCipherName, array, 1, array.Length - 3);
				byte[] array2 = new byte[cipher.GetBlockSize()];
				cipher.Init(false, new ParametersWithIV(keyParameter, array2));
				this.encStream = BcpgInputStream.Wrap(new CipherStream(this.encData.GetInputStream(), cipher, null));
				if (this.encData is SymmetricEncIntegrityPacket)
				{
					this.truncStream = new PgpEncryptedData.TruncatedStream(this.encStream);
					string digestName = PgpUtilities.GetDigestName(HashAlgorithmTag.Sha1);
					IDigest digest = DigestUtilities.GetDigest(digestName);
					this.encStream = new DigestStream(this.truncStream, digest, null);
				}
				if (Streams.ReadFully(this.encStream, array2, 0, array2.Length) < array2.Length)
				{
					throw new EndOfStreamException("unexpected end of stream.");
				}
				int num = this.encStream.ReadByte();
				int num2 = this.encStream.ReadByte();
				if (num < 0 || num2 < 0)
				{
					throw new EndOfStreamException("unexpected end of stream.");
				}
				encStream = this.encStream;
			}
			catch (PgpException ex3)
			{
				throw ex3;
			}
			catch (Exception ex4)
			{
				throw new PgpException("Exception starting decryption", ex4);
			}
			return encStream;
		}

		// Token: 0x06002D19 RID: 11545 RVA: 0x000EE094 File Offset: 0x000ED094
		private byte[] RecoverSessionData(PgpPrivateKey privKey)
		{
			byte[][] encSessionKey = this.keyData.GetEncSessionKey();
			if (this.keyData.Algorithm == PublicKeyAlgorithmTag.EC)
			{
				ECDHPublicBcpgKey ecdhpublicBcpgKey = (ECDHPublicBcpgKey)privKey.PublicKeyPacket.Key;
				X9ECParameters x9ECParameters = ECKeyPairGenerator.FindECCurveByOid(ecdhpublicBcpgKey.CurveOid);
				byte[] array = encSessionKey[0];
				int num = (((int)(array[0] & byte.MaxValue) << 8) + (int)(array[1] & byte.MaxValue) + 7) / 8;
				byte[] array2 = new byte[num];
				Array.Copy(array, 2, array2, 0, num);
				byte[] array3 = new byte[(int)array[num + 2]];
				Array.Copy(array, 2 + num + 1, array3, 0, array3.Length);
				ECPoint ecpoint = x9ECParameters.Curve.DecodePoint(array2);
				ECPrivateKeyParameters ecprivateKeyParameters = (ECPrivateKeyParameters)privKey.Key;
				ECPoint ecpoint2 = ecpoint.Multiply(ecprivateKeyParameters.D).Normalize();
				KeyParameter keyParameter = new KeyParameter(Rfc6637Utilities.CreateKey(privKey.PublicKeyPacket, ecpoint2));
				IWrapper wrapper = PgpUtilities.CreateWrapper(ecdhpublicBcpgKey.SymmetricKeyAlgorithm);
				wrapper.Init(false, keyParameter);
				return PgpPad.UnpadSessionData(wrapper.Unwrap(array3, 0, array3.Length));
			}
			IBufferedCipher keyCipher = PgpPublicKeyEncryptedData.GetKeyCipher(this.keyData.Algorithm);
			try
			{
				keyCipher.Init(false, privKey.Key);
			}
			catch (InvalidKeyException ex)
			{
				throw new PgpException("error setting asymmetric cipher", ex);
			}
			if (this.keyData.Algorithm == PublicKeyAlgorithmTag.RsaEncrypt || this.keyData.Algorithm == PublicKeyAlgorithmTag.RsaGeneral)
			{
				byte[] array4 = encSessionKey[0];
				keyCipher.ProcessBytes(array4, 2, array4.Length - 2);
			}
			else
			{
				ElGamalPrivateKeyParameters elGamalPrivateKeyParameters = (ElGamalPrivateKeyParameters)privKey.Key;
				int num2 = (elGamalPrivateKeyParameters.Parameters.P.BitLength + 7) / 8;
				PgpPublicKeyEncryptedData.ProcessEncodedMpi(keyCipher, num2, encSessionKey[0]);
				PgpPublicKeyEncryptedData.ProcessEncodedMpi(keyCipher, num2, encSessionKey[1]);
			}
			byte[] array5;
			try
			{
				array5 = keyCipher.DoFinal();
			}
			catch (Exception ex2)
			{
				throw new PgpException("exception decrypting secret key", ex2);
			}
			return array5;
		}

		// Token: 0x06002D1A RID: 11546 RVA: 0x000EE294 File Offset: 0x000ED294
		private static void ProcessEncodedMpi(IBufferedCipher cipher, int size, byte[] mpiEnc)
		{
			if (mpiEnc.Length - 2 > size)
			{
				cipher.ProcessBytes(mpiEnc, 3, mpiEnc.Length - 3);
				return;
			}
			byte[] array = new byte[size];
			Array.Copy(mpiEnc, 2, array, array.Length - (mpiEnc.Length - 2), mpiEnc.Length - 2);
			cipher.ProcessBytes(array, 0, array.Length);
		}

		// Token: 0x040016A4 RID: 5796
		private PublicKeyEncSessionPacket keyData;
	}
}
