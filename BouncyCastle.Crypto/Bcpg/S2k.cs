using System;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200023D RID: 573
	public class S2k : BcpgObject
	{
		// Token: 0x06000E13 RID: 3603 RVA: 0x000370D0 File Offset: 0x000360D0
		internal S2k(Stream inStr)
		{
			this.type = inStr.ReadByte();
			this.algorithm = (HashAlgorithmTag)inStr.ReadByte();
			if (this.type != 101)
			{
				if (this.type != 0)
				{
					this.iv = new byte[8];
					if (Streams.ReadFully(inStr, this.iv, 0, this.iv.Length) < this.iv.Length)
					{
						throw new EndOfStreamException();
					}
					if (this.type == 3)
					{
						this.itCount = inStr.ReadByte();
						return;
					}
				}
			}
			else
			{
				inStr.ReadByte();
				inStr.ReadByte();
				inStr.ReadByte();
				this.protectionMode = inStr.ReadByte();
			}
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x00037184 File Offset: 0x00036184
		public S2k(HashAlgorithmTag algorithm)
		{
			this.type = 0;
			this.algorithm = algorithm;
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x000371B4 File Offset: 0x000361B4
		public S2k(HashAlgorithmTag algorithm, byte[] iv)
		{
			this.type = 1;
			this.algorithm = algorithm;
			this.iv = iv;
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x000371EC File Offset: 0x000361EC
		public S2k(HashAlgorithmTag algorithm, byte[] iv, int itCount)
		{
			this.type = 3;
			this.algorithm = algorithm;
			this.iv = iv;
			this.itCount = itCount;
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x0003722C File Offset: 0x0003622C
		public virtual int Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x00037240 File Offset: 0x00036240
		public virtual HashAlgorithmTag HashAlgorithm
		{
			get
			{
				return this.algorithm;
			}
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x00037254 File Offset: 0x00036254
		public virtual byte[] GetIV()
		{
			return Arrays.Clone(this.iv);
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0003726C File Offset: 0x0003626C
		[Obsolete("Use 'IterationCount' property instead")]
		public long GetIterationCount()
		{
			return this.IterationCount;
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000E1B RID: 3611 RVA: 0x00037280 File Offset: 0x00036280
		public virtual long IterationCount
		{
			get
			{
				return (long)((long)(16 + (this.itCount & 15)) << (this.itCount >> 4) + 6);
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000E1C RID: 3612 RVA: 0x000372A8 File Offset: 0x000362A8
		public virtual int ProtectionMode
		{
			get
			{
				return this.protectionMode;
			}
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x000372BC File Offset: 0x000362BC
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WriteByte((byte)this.type);
			bcpgOut.WriteByte((byte)this.algorithm);
			if (this.type != 101)
			{
				if (this.type != 0)
				{
					bcpgOut.Write(this.iv);
				}
				if (this.type == 3)
				{
					bcpgOut.WriteByte((byte)this.itCount);
					return;
				}
			}
			else
			{
				bcpgOut.WriteByte(71);
				bcpgOut.WriteByte(78);
				bcpgOut.WriteByte(85);
				bcpgOut.WriteByte((byte)this.protectionMode);
			}
		}

		// Token: 0x040008A1 RID: 2209
		private const int ExpBias = 6;

		// Token: 0x040008A2 RID: 2210
		public const int Simple = 0;

		// Token: 0x040008A3 RID: 2211
		public const int Salted = 1;

		// Token: 0x040008A4 RID: 2212
		public const int SaltedAndIterated = 3;

		// Token: 0x040008A5 RID: 2213
		public const int GnuDummyS2K = 101;

		// Token: 0x040008A6 RID: 2214
		public const int GnuProtectionModeNoPrivateKey = 1;

		// Token: 0x040008A7 RID: 2215
		public const int GnuProtectionModeDivertToCard = 2;

		// Token: 0x040008A8 RID: 2216
		internal int type;

		// Token: 0x040008A9 RID: 2217
		internal HashAlgorithmTag algorithm;

		// Token: 0x040008AA RID: 2218
		internal byte[] iv;

		// Token: 0x040008AB RID: 2219
		internal int itCount = -1;

		// Token: 0x040008AC RID: 2220
		internal int protectionMode = -1;
	}
}
