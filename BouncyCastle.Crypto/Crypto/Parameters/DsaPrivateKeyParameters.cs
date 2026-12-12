using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003AA RID: 938
	public class DsaPrivateKeyParameters : DsaKeyParameters
	{
		// Token: 0x06001959 RID: 6489 RVA: 0x0008D844 File Offset: 0x0008C844
		public DsaPrivateKeyParameters(BigInteger x, DsaParameters parameters)
			: base(true, parameters)
		{
			if (x == null)
			{
				throw new ArgumentNullException("x");
			}
			this.x = x;
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x0600195A RID: 6490 RVA: 0x0008D870 File Offset: 0x0008C870
		public BigInteger X
		{
			get
			{
				return this.x;
			}
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x0008D884 File Offset: 0x0008C884
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DsaPrivateKeyParameters dsaPrivateKeyParameters = obj as DsaPrivateKeyParameters;
			return dsaPrivateKeyParameters != null && this.Equals(dsaPrivateKeyParameters);
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x0008D8AC File Offset: 0x0008C8AC
		protected bool Equals(DsaPrivateKeyParameters other)
		{
			return this.x.Equals(other.x) && base.Equals(other);
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x0008D8D8 File Offset: 0x0008C8D8
		public override int GetHashCode()
		{
			return this.x.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x04000F8D RID: 3981
		private readonly BigInteger x;
	}
}
