using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000484 RID: 1156
	public class TlsBlockCipher : TlsCipher
	{
		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06001E86 RID: 7814 RVA: 0x0009FF94 File Offset: 0x0009EF94
		public virtual TlsMac WriteMac
		{
			get
			{
				return this.mWriteMac;
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06001E87 RID: 7815 RVA: 0x0009FFA8 File Offset: 0x0009EFA8
		public virtual TlsMac ReadMac
		{
			get
			{
				return this.mReadMac;
			}
		}

		// Token: 0x06001E88 RID: 7816 RVA: 0x0009FFBC File Offset: 0x0009EFBC
		public TlsBlockCipher(TlsContext context, IBlockCipher clientWriteCipher, IBlockCipher serverWriteCipher, IDigest clientWriteDigest, IDigest serverWriteDigest, int cipherKeySize)
		{
			this.context = context;
			this.randomData = new byte[256];
			context.NonceRandomGenerator.NextBytes(this.randomData);
			this.useExplicitIV = TlsUtilities.IsTlsV11(context);
			this.encryptThenMac = context.SecurityParameters.encryptThenMac;
			int num = 2 * cipherKeySize + clientWriteDigest.GetDigestSize() + serverWriteDigest.GetDigestSize();
			if (!this.useExplicitIV)
			{
				num += clientWriteCipher.GetBlockSize() + serverWriteCipher.GetBlockSize();
			}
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
			byte[] array2;
			byte[] array3;
			if (this.useExplicitIV)
			{
				array2 = new byte[clientWriteCipher.GetBlockSize()];
				array3 = new byte[serverWriteCipher.GetBlockSize()];
			}
			else
			{
				array2 = Arrays.CopyOfRange(array, num2, num2 + clientWriteCipher.GetBlockSize());
				num2 += clientWriteCipher.GetBlockSize();
				array3 = Arrays.CopyOfRange(array, num2, num2 + serverWriteCipher.GetBlockSize());
				num2 += serverWriteCipher.GetBlockSize();
			}
			if (num2 != num)
			{
				throw new TlsFatalAlert(80);
			}
			ICipherParameters cipherParameters;
			ICipherParameters cipherParameters2;
			if (context.IsServer)
			{
				this.mWriteMac = tlsMac2;
				this.mReadMac = tlsMac;
				this.encryptCipher = serverWriteCipher;
				this.decryptCipher = clientWriteCipher;
				cipherParameters = new ParametersWithIV(keyParameter2, array3);
				cipherParameters2 = new ParametersWithIV(keyParameter, array2);
			}
			else
			{
				this.mWriteMac = tlsMac;
				this.mReadMac = tlsMac2;
				this.encryptCipher = clientWriteCipher;
				this.decryptCipher = serverWriteCipher;
				cipherParameters = new ParametersWithIV(keyParameter, array2);
				cipherParameters2 = new ParametersWithIV(keyParameter2, array3);
			}
			this.encryptCipher.Init(true, cipherParameters);
			this.decryptCipher.Init(false, cipherParameters2);
		}

		// Token: 0x06001E89 RID: 7817 RVA: 0x000A0194 File Offset: 0x0009F194
		public virtual int GetPlaintextLimit(int ciphertextLimit)
		{
			int blockSize = this.encryptCipher.GetBlockSize();
			int size = this.mWriteMac.Size;
			int num = ciphertextLimit;
			if (this.useExplicitIV)
			{
				num -= blockSize;
			}
			if (this.encryptThenMac)
			{
				num -= size;
				num -= num % blockSize;
			}
			else
			{
				num -= num % blockSize;
				num -= size;
			}
			return num - 1;
		}

		// Token: 0x06001E8A RID: 7818 RVA: 0x000A01EC File Offset: 0x0009F1EC
		public virtual byte[] EncodePlaintext(long seqNo, byte type, byte[] plaintext, int offset, int len)
		{
			int blockSize = this.encryptCipher.GetBlockSize();
			int size = this.mWriteMac.Size;
			ProtocolVersion serverVersion = this.context.ServerVersion;
			int num = len;
			if (!this.encryptThenMac)
			{
				num += size;
			}
			int num2 = blockSize - 1 - num % blockSize;
			if (!serverVersion.IsDtls && !serverVersion.IsSsl)
			{
				int num3 = (255 - num2) / blockSize;
				int num4 = this.ChooseExtraPadBlocks(this.context.SecureRandom, num3);
				num2 += num4 * blockSize;
			}
			int num5 = len + size + num2 + 1;
			if (this.useExplicitIV)
			{
				num5 += blockSize;
			}
			byte[] array = new byte[num5];
			int num6 = 0;
			if (this.useExplicitIV)
			{
				byte[] array2 = new byte[blockSize];
				this.context.NonceRandomGenerator.NextBytes(array2);
				this.encryptCipher.Init(true, new ParametersWithIV(null, array2));
				Array.Copy(array2, 0, array, num6, blockSize);
				num6 += blockSize;
			}
			int num7 = num6;
			Array.Copy(plaintext, offset, array, num6, len);
			num6 += len;
			if (!this.encryptThenMac)
			{
				byte[] array3 = this.mWriteMac.CalculateMac(seqNo, type, plaintext, offset, len);
				Array.Copy(array3, 0, array, num6, array3.Length);
				num6 += array3.Length;
			}
			for (int i = 0; i <= num2; i++)
			{
				array[num6++] = (byte)num2;
			}
			for (int j = num7; j < num6; j += blockSize)
			{
				this.encryptCipher.ProcessBlock(array, j, array, j);
			}
			if (this.encryptThenMac)
			{
				byte[] array4 = this.mWriteMac.CalculateMac(seqNo, type, array, 0, num6);
				Array.Copy(array4, 0, array, num6, array4.Length);
				num6 += array4.Length;
			}
			return array;
		}

		// Token: 0x06001E8B RID: 7819 RVA: 0x000A03A8 File Offset: 0x0009F3A8
		public virtual byte[] DecodeCiphertext(long seqNo, byte type, byte[] ciphertext, int offset, int len)
		{
			int blockSize = this.decryptCipher.GetBlockSize();
			int size = this.mReadMac.Size;
			int num = blockSize;
			if (this.encryptThenMac)
			{
				num += size;
			}
			else
			{
				num = Math.Max(num, size + 1);
			}
			if (this.useExplicitIV)
			{
				num += blockSize;
			}
			if (len < num)
			{
				throw new TlsFatalAlert(50);
			}
			int num2 = len;
			if (this.encryptThenMac)
			{
				num2 -= size;
			}
			if (num2 % blockSize != 0)
			{
				throw new TlsFatalAlert(21);
			}
			if (this.encryptThenMac)
			{
				int num3 = offset + len;
				byte[] array = Arrays.CopyOfRange(ciphertext, num3 - size, num3);
				byte[] array2 = this.mReadMac.CalculateMac(seqNo, type, ciphertext, offset, len - size);
				bool flag = !Arrays.ConstantTimeAreEqual(array2, array);
				if (flag)
				{
					throw new TlsFatalAlert(20);
				}
			}
			if (this.useExplicitIV)
			{
				this.decryptCipher.Init(false, new ParametersWithIV(null, ciphertext, offset, blockSize));
				offset += blockSize;
				num2 -= blockSize;
			}
			for (int i = 0; i < num2; i += blockSize)
			{
				this.decryptCipher.ProcessBlock(ciphertext, offset + i, ciphertext, offset + i);
			}
			int num4 = this.CheckPaddingConstantTime(ciphertext, offset, num2, blockSize, this.encryptThenMac ? 0 : size);
			bool flag2 = num4 == 0;
			int num5 = num2 - num4;
			if (!this.encryptThenMac)
			{
				num5 -= size;
				int num6 = num5;
				int num7 = offset + num6;
				byte[] array3 = Arrays.CopyOfRange(ciphertext, num7, num7 + size);
				byte[] array4 = this.mReadMac.CalculateMacConstantTime(seqNo, type, ciphertext, offset, num6, num2 - size, this.randomData);
				flag2 |= !Arrays.ConstantTimeAreEqual(array4, array3);
			}
			if (flag2)
			{
				throw new TlsFatalAlert(20);
			}
			return Arrays.CopyOfRange(ciphertext, offset, offset + num5);
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x000A0550 File Offset: 0x0009F550
		protected virtual int CheckPaddingConstantTime(byte[] buf, int off, int len, int blockSize, int macSize)
		{
			int num = off + len;
			byte b = buf[num - 1];
			int num2 = (int)(b & byte.MaxValue);
			int num3 = num2 + 1;
			int i = 0;
			byte b2 = 0;
			if ((TlsUtilities.IsSsl(this.context) && num3 > blockSize) || macSize + num3 > len)
			{
				num3 = 0;
			}
			else
			{
				int num4 = num - num3;
				do
				{
					b2 |= buf[num4++] ^ b;
				}
				while (num4 < num);
				i = num3;
				if (b2 != 0)
				{
					num3 = 0;
				}
			}
			byte[] array = this.randomData;
			while (i < 256)
			{
				b2 |= array[i++] ^ b;
			}
			byte[] array2;
			(array2 = array)[0] = array2[0] ^ b2;
			return num3;
		}

		// Token: 0x06001E8D RID: 7821 RVA: 0x000A05F4 File Offset: 0x0009F5F4
		protected virtual int ChooseExtraPadBlocks(SecureRandom r, int max)
		{
			int num = r.NextInt();
			int num2 = this.LowestBitSet(num);
			return Math.Min(num2, max);
		}

		// Token: 0x06001E8E RID: 7822 RVA: 0x000A0618 File Offset: 0x0009F618
		protected virtual int LowestBitSet(int x)
		{
			if (x == 0)
			{
				return 32;
			}
			uint num = (uint)x;
			int num2 = 0;
			while ((num & 1U) == 0U)
			{
				num2++;
				num >>= 1;
			}
			return num2;
		}

		// Token: 0x040013DE RID: 5086
		protected readonly TlsContext context;

		// Token: 0x040013DF RID: 5087
		protected readonly byte[] randomData;

		// Token: 0x040013E0 RID: 5088
		protected readonly bool useExplicitIV;

		// Token: 0x040013E1 RID: 5089
		protected readonly bool encryptThenMac;

		// Token: 0x040013E2 RID: 5090
		protected readonly IBlockCipher encryptCipher;

		// Token: 0x040013E3 RID: 5091
		protected readonly IBlockCipher decryptCipher;

		// Token: 0x040013E4 RID: 5092
		protected readonly TlsMac mWriteMac;

		// Token: 0x040013E5 RID: 5093
		protected readonly TlsMac mReadMac;
	}
}
