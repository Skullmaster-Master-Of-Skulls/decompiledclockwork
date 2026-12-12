using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001D2 RID: 466
	public class BerNull : DerNull
	{
		// Token: 0x06000BA1 RID: 2977 RVA: 0x0002EE18 File Offset: 0x0002DE18
		[Obsolete("Use static Instance object")]
		public BerNull()
		{
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0002EE2C File Offset: 0x0002DE2C
		private BerNull(int dummy)
			: base(dummy)
		{
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0002EE40 File Offset: 0x0002DE40
		internal override void Encode(DerOutputStream derOut)
		{
			if (derOut is Asn1OutputStream || derOut is BerOutputStream)
			{
				derOut.WriteByte(5);
				return;
			}
			base.Encode(derOut);
		}

		// Token: 0x040007A0 RID: 1952
		public new static readonly BerNull Instance = new BerNull(0);
	}
}
