using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003A3 RID: 931
	public class DHPrivateKeyParameters : DHKeyParameters
	{
		// Token: 0x06001930 RID: 6448 RVA: 0x0008D2A8 File Offset: 0x0008C2A8
		public DHPrivateKeyParameters(BigInteger x, DHParameters parameters)
			: base(true, parameters)
		{
			this.x = x;
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x0008D2C4 File Offset: 0x0008C2C4
		public DHPrivateKeyParameters(BigInteger x, DHParameters parameters, DerObjectIdentifier algorithmOid)
			: base(true, parameters, algorithmOid)
		{
			this.x = x;
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06001932 RID: 6450 RVA: 0x0008D2E4 File Offset: 0x0008C2E4
		public BigInteger X
		{
			get
			{
				return this.x;
			}
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x0008D2F8 File Offset: 0x0008C2F8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DHPrivateKeyParameters dhprivateKeyParameters = obj as DHPrivateKeyParameters;
			return dhprivateKeyParameters != null && this.Equals(dhprivateKeyParameters);
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x0008D320 File Offset: 0x0008C320
		protected bool Equals(DHPrivateKeyParameters other)
		{
			return this.x.Equals(other.x) && base.Equals(other);
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x0008D34C File Offset: 0x0008C34C
		public override int GetHashCode()
		{
			return this.x.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x04000F7C RID: 3964
		private readonly BigInteger x;
	}
}
