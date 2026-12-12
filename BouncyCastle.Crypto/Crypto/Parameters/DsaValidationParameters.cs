using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003AC RID: 940
	public class DsaValidationParameters
	{
		// Token: 0x06001963 RID: 6499 RVA: 0x0008D9AC File Offset: 0x0008C9AC
		public DsaValidationParameters(byte[] seed, int counter)
			: this(seed, counter, -1)
		{
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x0008D9C4 File Offset: 0x0008C9C4
		public DsaValidationParameters(byte[] seed, int counter, int usageIndex)
		{
			if (seed == null)
			{
				throw new ArgumentNullException("seed");
			}
			this.seed = (byte[])seed.Clone();
			this.counter = counter;
			this.usageIndex = usageIndex;
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x0008DA04 File Offset: 0x0008CA04
		public virtual byte[] GetSeed()
		{
			return (byte[])this.seed.Clone();
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06001966 RID: 6502 RVA: 0x0008DA24 File Offset: 0x0008CA24
		public virtual int Counter
		{
			get
			{
				return this.counter;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06001967 RID: 6503 RVA: 0x0008DA38 File Offset: 0x0008CA38
		public virtual int UsageIndex
		{
			get
			{
				return this.usageIndex;
			}
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x0008DA4C File Offset: 0x0008CA4C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DsaValidationParameters dsaValidationParameters = obj as DsaValidationParameters;
			return dsaValidationParameters != null && this.Equals(dsaValidationParameters);
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x0008DA74 File Offset: 0x0008CA74
		protected virtual bool Equals(DsaValidationParameters other)
		{
			return this.counter == other.counter && Arrays.AreEqual(this.seed, other.seed);
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x0008DAA4 File Offset: 0x0008CAA4
		public override int GetHashCode()
		{
			return this.counter.GetHashCode() ^ Arrays.GetHashCode(this.seed);
		}

		// Token: 0x04000F8F RID: 3983
		private readonly byte[] seed;

		// Token: 0x04000F90 RID: 3984
		private readonly int counter;

		// Token: 0x04000F91 RID: 3985
		private readonly int usageIndex;
	}
}
