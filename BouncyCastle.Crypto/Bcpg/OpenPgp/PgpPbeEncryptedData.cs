using System;
using System.IO;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.IO;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005A2 RID: 1442
	public class PgpPbeEncryptedData : PgpEncryptedData
	{
		// Token: 0x06002CD9 RID: 11481 RVA: 0x000EC4D0 File Offset: 0x000EB4D0
		internal PgpPbeEncryptedData(SymmetricKeyEncSessionPacket keyData, InputStreamPacket encData)
			: base(encData)
		{
			this.keyData = keyData;
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x000EC4EC File Offset: 0x000EB4EC
		public override Stream GetInputStream()
		{
			return this.encData.GetInputStream();
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x000EC504 File Offset: 0x000EB504
		public Stream GetDataStream(char[] passPhrase)
		{
			return this.DoGetDataStream(PgpUtilities.EncodePassPhrase(passPhrase, false), true);
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x000EC520 File Offset: 0x000EB520
		public Stream GetDataStreamUtf8(char[] passPhrase)
		{
			return this.DoGetDataStream(PgpUtilities.EncodePassPhrase(passPhrase, true), true);
		}

		// Token: 0x06002CDD RID: 11485 RVA: 0x000EC53C File Offset: 0x000EB53C
		public Stream GetDataStreamRaw(byte[] rawPassPhrase)
		{
			return this.DoGetDataStream(rawPassPhrase, false);
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x000EC554 File Offset: 0x000EB554
		internal Stream DoGetDataStream(byte[] rawPassPhrase, bool clearPassPhrase)
		{
			Stream encStream;
			try
			{
				SymmetricKeyAlgorithmTag symmetricKeyAlgorithmTag = this.keyData.EncAlgorithm;
				KeyParameter keyParameter = PgpUtilities.DoMakeKeyFromPassPhrase(symmetricKeyAlgorithmTag, this.keyData.S2k, rawPassPhrase, clearPassPhrase);
				byte[] secKeyData = this.keyData.GetSecKeyData();
				if (secKeyData != null && secKeyData.Length > 0)
				{
					IBufferedCipher cipher = CipherUtilities.GetCipher(PgpUtilities.GetSymmetricCipherName(symmetricKeyAlgorithmTag) + "/CFB/NoPadding");
					cipher.Init(false, new ParametersWithIV(keyParameter, new byte[cipher.GetBlockSize()]));
					byte[] array = cipher.DoFinal(secKeyData);
					symmetricKeyAlgorithmTag = (SymmetricKeyAlgorithmTag)array[0];
					keyParameter = ParameterUtilities.CreateKeyParameter(PgpUtilities.GetSymmetricCipherName(symmetricKeyAlgorithmTag), array, 1, array.Length - 1);
				}
				IBufferedCipher bufferedCipher = this.CreateStreamCipher(symmetricKeyAlgorithmTag);
				byte[] array2 = new byte[bufferedCipher.GetBlockSize()];
				bufferedCipher.Init(false, new ParametersWithIV(keyParameter, array2));
				this.encStream = BcpgInputStream.Wrap(new CipherStream(this.encData.GetInputStream(), bufferedCipher, null));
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
				bool flag = array2[array2.Length - 2] == (byte)num && array2[array2.Length - 1] == (byte)num2;
				bool flag2 = num == 0 && num2 == 0;
				if (!flag && !flag2)
				{
					throw new PgpDataValidationException("quick check failed.");
				}
				encStream = this.encStream;
			}
			catch (PgpException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new PgpException("Exception creating cipher", ex2);
			}
			return encStream;
		}

		// Token: 0x06002CDF RID: 11487 RVA: 0x000EC758 File Offset: 0x000EB758
		private IBufferedCipher CreateStreamCipher(SymmetricKeyAlgorithmTag keyAlgorithm)
		{
			string text = ((this.encData is SymmetricEncIntegrityPacket) ? "CFB" : "OpenPGPCFB");
			string text2 = PgpUtilities.GetSymmetricCipherName(keyAlgorithm) + "/" + text + "/NoPadding";
			return CipherUtilities.GetCipher(text2);
		}

		// Token: 0x04001695 RID: 5781
		private readonly SymmetricKeyEncSessionPacket keyData;
	}
}
