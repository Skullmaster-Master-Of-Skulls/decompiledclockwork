using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003A5 RID: 933
	public class DHValidationParameters
	{
		// Token: 0x0600193C RID: 6460 RVA: 0x0008D44C File Offset: 0x0008C44C
		public DHValidationParameters(byte[] seed, int counter)
		{
			if (seed == null)
			{
				throw new ArgumentNullException("seed");
			}
			this.seed = (byte[])seed.Clone();
			this.counter = counter;
		}

		// Token: 0x0600193D RID: 6461 RVA: 0x0008D488 File Offset: 0x0008C488
		public byte[] GetSeed()
		{
			return (byte[])this.seed.Clone();
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600193E RID: 6462 RVA: 0x0008D4A8 File Offset: 0x0008C4A8
		public int Counter
		{
			get
			{
				return this.counter;
			}
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x0008D4BC File Offset: 0x0008C4BC
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DHValidationParameters dhvalidationParameters = obj as DHValidationParameters;
			return dhvalidationParameters != null && this.Equals(dhvalidationParameters);
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x0008D4E4 File Offset: 0x0008C4E4
		protected bool Equals(DHValidationParameters other)
		{
			return this.counter == other.counter && Arrays.AreEqual(this.seed, other.seed);
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x0008D514 File Offset: 0x0008C514
		public override int GetHashCode()
		{
			return this.counter.GetHashCode() ^ Arrays.GetHashCode(this.seed);
		}

		// Token: 0x04000F7E RID: 3966
		private readonly byte[] seed;

		// Token: 0x04000F7F RID: 3967
		private readonly int counter;
	}
}
