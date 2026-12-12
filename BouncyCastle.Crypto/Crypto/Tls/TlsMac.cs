using System;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000499 RID: 1177
	public class TlsMac
	{
		// Token: 0x06001F98 RID: 8088 RVA: 0x000A55F8 File Offset: 0x000A45F8
		public TlsMac(TlsContext context, IDigest digest, byte[] key, int keyOff, int keyLen)
		{
			this.context = context;
			KeyParameter keyParameter = new KeyParameter(key, keyOff, keyLen);
			this.secret = Arrays.Clone(keyParameter.GetKey());
			if (digest is LongDigest)
			{
				this.digestBlockSize = 128;
				this.digestOverhead = 16;
			}
			else
			{
				this.digestBlockSize = 64;
				this.digestOverhead = 8;
			}
			if (TlsUtilities.IsSsl(context))
			{
				this.mac = new Ssl3Mac(digest);
				if (digest.GetDigestSize() == 20)
				{
					this.digestOverhead = 4;
				}
			}
			else
			{
				this.mac = new HMac(digest);
			}
			this.mac.Init(keyParameter);
			this.macLength = this.mac.GetMacSize();
			if (context.SecurityParameters.truncatedHMac)
			{
				this.macLength = Math.Min(this.macLength, 10);
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06001F99 RID: 8089 RVA: 0x000A56CC File Offset: 0x000A46CC
		public virtual byte[] MacSecret
		{
			get
			{
				return this.secret;
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06001F9A RID: 8090 RVA: 0x000A56E0 File Offset: 0x000A46E0
		public virtual int Size
		{
			get
			{
				return this.macLength;
			}
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x000A56F4 File Offset: 0x000A46F4
		public virtual byte[] CalculateMac(long seqNo, byte type, byte[] message, int offset, int length)
		{
			ProtocolVersion serverVersion = this.context.ServerVersion;
			bool isSsl = serverVersion.IsSsl;
			byte[] array = new byte[isSsl ? 11 : 13];
			TlsUtilities.WriteUint64(seqNo, array, 0);
			TlsUtilities.WriteUint8(type, array, 8);
			if (!isSsl)
			{
				TlsUtilities.WriteVersion(serverVersion, array, 9);
			}
			TlsUtilities.WriteUint16(length, array, array.Length - 2);
			this.mac.BlockUpdate(array, 0, array.Length);
			this.mac.BlockUpdate(message, offset, length);
			return this.Truncate(MacUtilities.DoFinal(this.mac));
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x000A5780 File Offset: 0x000A4780
		public virtual byte[] CalculateMacConstantTime(long seqNo, byte type, byte[] message, int offset, int length, int fullLength, byte[] dummyData)
		{
			byte[] array = this.CalculateMac(seqNo, type, message, offset, length);
			int num = (TlsUtilities.IsSsl(this.context) ? 11 : 13);
			int num2 = this.GetDigestBlockCount(num + fullLength) - this.GetDigestBlockCount(num + length);
			while (--num2 >= 0)
			{
				this.mac.BlockUpdate(dummyData, 0, this.digestBlockSize);
			}
			this.mac.Update(dummyData[0]);
			this.mac.Reset();
			return array;
		}

		// Token: 0x06001F9D RID: 8093 RVA: 0x000A5800 File Offset: 0x000A4800
		protected virtual int GetDigestBlockCount(int inputLength)
		{
			return (inputLength + this.digestOverhead) / this.digestBlockSize;
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x000A581C File Offset: 0x000A481C
		protected virtual byte[] Truncate(byte[] bs)
		{
			if (bs.Length <= this.macLength)
			{
				return bs;
			}
			return Arrays.CopyOf(bs, this.macLength);
		}

		// Token: 0x04001446 RID: 5190
		protected readonly TlsContext context;

		// Token: 0x04001447 RID: 5191
		protected readonly byte[] secret;

		// Token: 0x04001448 RID: 5192
		protected readonly IMac mac;

		// Token: 0x04001449 RID: 5193
		protected readonly int digestBlockSize;

		// Token: 0x0400144A RID: 5194
		protected readonly int digestOverhead;

		// Token: 0x0400144B RID: 5195
		protected readonly int macLength;
	}
}
