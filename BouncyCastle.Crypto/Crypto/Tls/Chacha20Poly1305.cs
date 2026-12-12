using System;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200042C RID: 1068
	public class Chacha20Poly1305 : TlsCipher
	{
		// Token: 0x06001CAA RID: 7338 RVA: 0x000987A8 File Offset: 0x000977A8
		public Chacha20Poly1305(TlsContext context)
		{
			if (!TlsUtilities.IsTlsV12(context))
			{
				throw new TlsFatalAlert(80);
			}
			this.context = context;
			byte[] array = TlsUtilities.CalculateKeyBlock(context, 64);
			KeyParameter keyParameter = new KeyParameter(array, 0, 32);
			KeyParameter keyParameter2 = new KeyParameter(array, 32, 32);
			this.encryptCipher = new ChaChaEngine(20);
			this.decryptCipher = new ChaChaEngine(20);
			KeyParameter keyParameter3;
			KeyParameter keyParameter4;
			if (context.IsServer)
			{
				keyParameter3 = keyParameter2;
				keyParameter4 = keyParameter;
			}
			else
			{
				keyParameter3 = keyParameter;
				keyParameter4 = keyParameter2;
			}
			byte[] array2 = new byte[8];
			this.encryptCipher.Init(true, new ParametersWithIV(keyParameter3, array2));
			this.decryptCipher.Init(false, new ParametersWithIV(keyParameter4, array2));
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x00098850 File Offset: 0x00097850
		public virtual int GetPlaintextLimit(int ciphertextLimit)
		{
			return ciphertextLimit - 16;
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x00098864 File Offset: 0x00097864
		public virtual byte[] EncodePlaintext(long seqNo, byte type, byte[] plaintext, int offset, int len)
		{
			int num = len + 16;
			KeyParameter keyParameter = this.InitRecordMac(this.encryptCipher, true, seqNo);
			byte[] array = new byte[num];
			this.encryptCipher.ProcessBytes(plaintext, offset, len, array, 0);
			byte[] additionalData = this.GetAdditionalData(seqNo, type, len);
			byte[] array2 = this.CalculateRecordMac(keyParameter, additionalData, array, 0, len);
			Array.Copy(array2, 0, array, len, array2.Length);
			return array;
		}

		// Token: 0x06001CAD RID: 7341 RVA: 0x000988C8 File Offset: 0x000978C8
		public virtual byte[] DecodeCiphertext(long seqNo, byte type, byte[] ciphertext, int offset, int len)
		{
			if (this.GetPlaintextLimit(len) < 0)
			{
				throw new TlsFatalAlert(50);
			}
			int num = len - 16;
			byte[] array = Arrays.CopyOfRange(ciphertext, offset + num, offset + len);
			KeyParameter keyParameter = this.InitRecordMac(this.decryptCipher, false, seqNo);
			byte[] additionalData = this.GetAdditionalData(seqNo, type, num);
			byte[] array2 = this.CalculateRecordMac(keyParameter, additionalData, ciphertext, offset, num);
			if (!Arrays.ConstantTimeAreEqual(array2, array))
			{
				throw new TlsFatalAlert(20);
			}
			byte[] array3 = new byte[num];
			this.decryptCipher.ProcessBytes(ciphertext, offset, num, array3, 0);
			return array3;
		}

		// Token: 0x06001CAE RID: 7342 RVA: 0x00098954 File Offset: 0x00097954
		protected virtual KeyParameter InitRecordMac(ChaChaEngine cipher, bool forEncryption, long seqNo)
		{
			byte[] array = new byte[8];
			TlsUtilities.WriteUint64(seqNo, array, 0);
			cipher.Init(forEncryption, new ParametersWithIV(null, array));
			byte[] array2 = new byte[64];
			cipher.ProcessBytes(array2, 0, array2.Length, array2, 0);
			Array.Copy(array2, 0, array2, 32, 16);
			KeyParameter keyParameter = new KeyParameter(array2, 16, 32);
			Poly1305KeyGenerator.Clamp(keyParameter.GetKey());
			return keyParameter;
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x000989B8 File Offset: 0x000979B8
		protected virtual byte[] CalculateRecordMac(KeyParameter macKey, byte[] additionalData, byte[] buf, int off, int len)
		{
			IMac mac = new Poly1305();
			mac.Init(macKey);
			this.UpdateRecordMac(mac, additionalData, 0, additionalData.Length);
			this.UpdateRecordMac(mac, buf, off, len);
			return MacUtilities.DoFinal(mac);
		}

		// Token: 0x06001CB0 RID: 7344 RVA: 0x000989F0 File Offset: 0x000979F0
		protected virtual void UpdateRecordMac(IMac mac, byte[] buf, int off, int len)
		{
			mac.BlockUpdate(buf, off, len);
			byte[] array = Pack.UInt64_To_LE((ulong)((long)len));
			mac.BlockUpdate(array, 0, array.Length);
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x00098A1C File Offset: 0x00097A1C
		protected virtual byte[] GetAdditionalData(long seqNo, byte type, int len)
		{
			byte[] array = new byte[13];
			TlsUtilities.WriteUint64(seqNo, array, 0);
			TlsUtilities.WriteUint8(type, array, 8);
			TlsUtilities.WriteVersion(this.context.ServerVersion, array, 9);
			TlsUtilities.WriteUint16(len, array, 11);
			return array;
		}

		// Token: 0x0400112F RID: 4399
		protected readonly TlsContext context;

		// Token: 0x04001130 RID: 4400
		protected readonly ChaChaEngine encryptCipher;

		// Token: 0x04001131 RID: 4401
		protected readonly ChaChaEngine decryptCipher;
	}
}
