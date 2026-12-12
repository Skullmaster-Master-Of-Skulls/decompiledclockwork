using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020004AC RID: 1196
	public class TlsStreamCipher : TlsCipher
	{
		// Token: 0x06002020 RID: 8224 RVA: 0x000A803C File Offset: 0x000A703C
		public TlsStreamCipher(TlsContext context, IStreamCipher clientWriteCipher, IStreamCipher serverWriteCipher, IDigest clientWriteDigest, IDigest serverWriteDigest, int cipherKeySize, bool usesNonce)
		{
			bool isServer = context.IsServer;
			this.context = context;
			this.usesNonce = usesNonce;
			this.encryptCipher = clientWriteCipher;
			this.decryptCipher = serverWriteCipher;
			int num = 2 * cipherKeySize + clientWriteDigest.GetDigestSize() + serverWriteDigest.GetDigestSize();
			byte[] array = TlsUtilities.CalculateKeyBlock(context, num);
			int num2 = 0;
			TlsMac tlsMac = new TlsMac(context, clientWriteDigest, array, num2, clientWriteDigest.GetDigestSize());
			num2 += clientWriteDigest.GetDigestSize();
			TlsMac tlsMac2 = new TlsMac(context, serverWriteDigest, array, num2, serverWriteDigest.GetDigestSize());
			num2 += serverWriteDigest.GetDigestSize();
			KeyParameter keyParameter = new KeyParameter(array, num2, cipherKeySize);
			num2 += cipherKeySize;
			KeyParameter keyParameter2 = new KeyParameter(array, num2, cipherKeySize);
			num2 += cipherKeySize;
			if (num2 != num)
			{
				throw new TlsFatalAlert(80);
			}
			ICipherParameters cipherParameters;
			ICipherParameters cipherParameters2;
			if (isServer)
			{
				this.writeMac = tlsMac2;
				this.readMac = tlsMac;
				this.encryptCipher = serverWriteCipher;
				this.decryptCipher = clientWriteCipher;
				cipherParameters = keyParameter2;
				cipherParameters2 = keyParameter;
			}
			else
			{
				this.writeMac = tlsMac;
				this.readMac = tlsMac2;
				this.encryptCipher = clientWriteCipher;
				this.decryptCipher = serverWriteCipher;
				cipherParameters = keyParameter;
				cipherParameters2 = keyParameter2;
			}
			if (usesNonce)
			{
				byte[] array2 = new byte[8];
				cipherParameters = new ParametersWithIV(cipherParameters, array2);
				cipherParameters2 = new ParametersWithIV(cipherParameters2, array2);
			}
			this.encryptCipher.Init(true, cipherParameters);
			this.decryptCipher.Init(false, cipherParameters2);
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x000A8188 File Offset: 0x000A7188
		public virtual int GetPlaintextLimit(int ciphertextLimit)
		{
			return ciphertextLimit - this.writeMac.Size;
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x000A81A4 File Offset: 0x000A71A4
		public virtual byte[] EncodePlaintext(long seqNo, byte type, byte[] plaintext, int offset, int len)
		{
			if (this.usesNonce)
			{
				this.UpdateIV(this.encryptCipher, true, seqNo);
			}
			byte[] array = new byte[len + this.writeMac.Size];
			this.encryptCipher.ProcessBytes(plaintext, offset, len, array, 0);
			byte[] array2 = this.writeMac.CalculateMac(seqNo, type, plaintext, offset, len);
			this.encryptCipher.ProcessBytes(array2, 0, array2.Length, array, len);
			return array;
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x000A8214 File Offset: 0x000A7214
		public virtual byte[] DecodeCiphertext(long seqNo, byte type, byte[] ciphertext, int offset, int len)
		{
			if (this.usesNonce)
			{
				this.UpdateIV(this.decryptCipher, false, seqNo);
			}
			int size = this.readMac.Size;
			if (len < size)
			{
				throw new TlsFatalAlert(50);
			}
			int num = len - size;
			byte[] array = new byte[len];
			this.decryptCipher.ProcessBytes(ciphertext, offset, len, array, 0);
			this.CheckMac(seqNo, type, array, num, len, array, 0, num);
			return Arrays.CopyOfRange(array, 0, num);
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x000A8288 File Offset: 0x000A7288
		protected virtual void CheckMac(long seqNo, byte type, byte[] recBuf, int recStart, int recEnd, byte[] calcBuf, int calcOff, int calcLen)
		{
			byte[] array = Arrays.CopyOfRange(recBuf, recStart, recEnd);
			byte[] array2 = this.readMac.CalculateMac(seqNo, type, calcBuf, calcOff, calcLen);
			if (!Arrays.ConstantTimeAreEqual(array, array2))
			{
				throw new TlsFatalAlert(20);
			}
		}

		// Token: 0x06002025 RID: 8229 RVA: 0x000A82C8 File Offset: 0x000A72C8
		protected virtual void UpdateIV(IStreamCipher cipher, bool forEncryption, long seqNo)
		{
			byte[] array = new byte[8];
			TlsUtilities.WriteUint64(seqNo, array, 0);
			cipher.Init(forEncryption, new ParametersWithIV(null, array));
		}

		// Token: 0x0400147C RID: 5244
		protected readonly TlsContext context;

		// Token: 0x0400147D RID: 5245
		protected readonly IStreamCipher encryptCipher;

		// Token: 0x0400147E RID: 5246
		protected readonly IStreamCipher decryptCipher;

		// Token: 0x0400147F RID: 5247
		protected readonly TlsMac writeMac;

		// Token: 0x04001480 RID: 5248
		protected readonly TlsMac readMac;

		// Token: 0x04001481 RID: 5249
		protected readonly bool usesNonce;
	}
}
