using System;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000483 RID: 1155
	public class TlsAeadCipher : TlsCipher
	{
		// Token: 0x06001E81 RID: 7809 RVA: 0x0009FBC0 File Offset: 0x0009EBC0
		public TlsAeadCipher(TlsContext context, IAeadBlockCipher clientWriteCipher, IAeadBlockCipher serverWriteCipher, int cipherKeySize, int macSize)
		{
			if (!TlsUtilities.IsTlsV12(context))
			{
				throw new TlsFatalAlert(80);
			}
			this.context = context;
			this.macSize = macSize;
			this.nonce_explicit_length = 8;
			int num = 4;
			int num2 = 2 * cipherKeySize + 2 * num;
			byte[] array = TlsUtilities.CalculateKeyBlock(context, num2);
			int num3 = 0;
			KeyParameter keyParameter = new KeyParameter(array, num3, cipherKeySize);
			num3 += cipherKeySize;
			KeyParameter keyParameter2 = new KeyParameter(array, num3, cipherKeySize);
			num3 += cipherKeySize;
			byte[] array2 = Arrays.CopyOfRange(array, num3, num3 + num);
			num3 += num;
			byte[] array3 = Arrays.CopyOfRange(array, num3, num3 + num);
			num3 += num;
			if (num3 != num2)
			{
				throw new TlsFatalAlert(80);
			}
			KeyParameter keyParameter3;
			KeyParameter keyParameter4;
			if (context.IsServer)
			{
				this.encryptCipher = serverWriteCipher;
				this.decryptCipher = clientWriteCipher;
				this.encryptImplicitNonce = array3;
				this.decryptImplicitNonce = array2;
				keyParameter3 = keyParameter2;
				keyParameter4 = keyParameter;
			}
			else
			{
				this.encryptCipher = clientWriteCipher;
				this.decryptCipher = serverWriteCipher;
				this.encryptImplicitNonce = array2;
				this.decryptImplicitNonce = array3;
				keyParameter3 = keyParameter;
				keyParameter4 = keyParameter2;
			}
			byte[] array4 = new byte[num + this.nonce_explicit_length];
			this.encryptCipher.Init(true, new AeadParameters(keyParameter3, 8 * macSize, array4));
			this.decryptCipher.Init(false, new AeadParameters(keyParameter4, 8 * macSize, array4));
		}

		// Token: 0x06001E82 RID: 7810 RVA: 0x0009FCF4 File Offset: 0x0009ECF4
		public virtual int GetPlaintextLimit(int ciphertextLimit)
		{
			return ciphertextLimit - this.macSize - this.nonce_explicit_length;
		}

		// Token: 0x06001E83 RID: 7811 RVA: 0x0009FD10 File Offset: 0x0009ED10
		public virtual byte[] EncodePlaintext(long seqNo, byte type, byte[] plaintext, int offset, int len)
		{
			byte[] array = new byte[this.encryptImplicitNonce.Length + this.nonce_explicit_length];
			Array.Copy(this.encryptImplicitNonce, 0, array, 0, this.encryptImplicitNonce.Length);
			TlsUtilities.WriteUint64(seqNo, array, this.encryptImplicitNonce.Length);
			int outputSize = this.encryptCipher.GetOutputSize(len);
			byte[] array2 = new byte[this.nonce_explicit_length + outputSize];
			Array.Copy(array, this.encryptImplicitNonce.Length, array2, 0, this.nonce_explicit_length);
			int num = this.nonce_explicit_length;
			byte[] additionalData = this.GetAdditionalData(seqNo, type, len);
			AeadParameters aeadParameters = new AeadParameters(null, 8 * this.macSize, array, additionalData);
			try
			{
				this.encryptCipher.Init(true, aeadParameters);
				num += this.encryptCipher.ProcessBytes(plaintext, offset, len, array2, num);
				num += this.encryptCipher.DoFinal(array2, num);
			}
			catch (Exception ex)
			{
				throw new TlsFatalAlert(80, ex);
			}
			if (num != array2.Length)
			{
				throw new TlsFatalAlert(80);
			}
			return array2;
		}

		// Token: 0x06001E84 RID: 7812 RVA: 0x0009FE2C File Offset: 0x0009EE2C
		public virtual byte[] DecodeCiphertext(long seqNo, byte type, byte[] ciphertext, int offset, int len)
		{
			if (this.GetPlaintextLimit(len) < 0)
			{
				throw new TlsFatalAlert(50);
			}
			byte[] array = new byte[this.decryptImplicitNonce.Length + this.nonce_explicit_length];
			Array.Copy(this.decryptImplicitNonce, 0, array, 0, this.decryptImplicitNonce.Length);
			Array.Copy(ciphertext, offset, array, this.decryptImplicitNonce.Length, this.nonce_explicit_length);
			int num = offset + this.nonce_explicit_length;
			int num2 = len - this.nonce_explicit_length;
			int outputSize = this.decryptCipher.GetOutputSize(num2);
			byte[] array2 = new byte[outputSize];
			int num3 = 0;
			byte[] additionalData = this.GetAdditionalData(seqNo, type, outputSize);
			AeadParameters aeadParameters = new AeadParameters(null, 8 * this.macSize, array, additionalData);
			try
			{
				this.decryptCipher.Init(false, aeadParameters);
				num3 += this.decryptCipher.ProcessBytes(ciphertext, num, num2, array2, num3);
				num3 += this.decryptCipher.DoFinal(array2, num3);
			}
			catch (Exception ex)
			{
				throw new TlsFatalAlert(20, ex);
			}
			if (num3 != array2.Length)
			{
				throw new TlsFatalAlert(80);
			}
			return array2;
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x0009FF50 File Offset: 0x0009EF50
		protected virtual byte[] GetAdditionalData(long seqNo, byte type, int len)
		{
			byte[] array = new byte[13];
			TlsUtilities.WriteUint64(seqNo, array, 0);
			TlsUtilities.WriteUint8(type, array, 8);
			TlsUtilities.WriteVersion(this.context.ServerVersion, array, 9);
			TlsUtilities.WriteUint16(len, array, 11);
			return array;
		}

		// Token: 0x040013D7 RID: 5079
		protected readonly TlsContext context;

		// Token: 0x040013D8 RID: 5080
		protected readonly int macSize;

		// Token: 0x040013D9 RID: 5081
		protected readonly int nonce_explicit_length;

		// Token: 0x040013DA RID: 5082
		protected readonly IAeadBlockCipher encryptCipher;

		// Token: 0x040013DB RID: 5083
		protected readonly IAeadBlockCipher decryptCipher;

		// Token: 0x040013DC RID: 5084
		protected readonly byte[] encryptImplicitNonce;

		// Token: 0x040013DD RID: 5085
		protected readonly byte[] decryptImplicitNonce;
	}
}
