using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001D1 RID: 465
	public class DerNull : Asn1Null
	{
		// Token: 0x06000B9B RID: 2971 RVA: 0x0002ED7C File Offset: 0x0002DD7C
		[Obsolete("Use static Instance object")]
		public DerNull()
		{
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0002ED9C File Offset: 0x0002DD9C
		protected internal DerNull(int dummy)
		{
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0002EDBC File Offset: 0x0002DDBC
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(5, this.zeroBytes);
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x0002EDD8 File Offset: 0x0002DDD8
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			return asn1Object is DerNull;
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0002EDF0 File Offset: 0x0002DDF0
		protected override int Asn1GetHashCode()
		{
			return -1;
		}

		// Token: 0x0400079E RID: 1950
		public static readonly DerNull Instance = new DerNull(0);

		// Token: 0x0400079F RID: 1951
		private byte[] zeroBytes = new byte[0];
	}
}
