using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003AB RID: 939
	public class DsaPublicKeyParameters : DsaKeyParameters
	{
		// Token: 0x0600195E RID: 6494 RVA: 0x0008D8F8 File Offset: 0x0008C8F8
		public DsaPublicKeyParameters(BigInteger y, DsaParameters parameters)
			: base(false, parameters)
		{
			if (y == null)
			{
				throw new ArgumentNullException("y");
			}
			this.y = y;
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x0600195F RID: 6495 RVA: 0x0008D924 File Offset: 0x0008C924
		public BigInteger Y
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x0008D938 File Offset: 0x0008C938
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DsaPublicKeyParameters dsaPublicKeyParameters = obj as DsaPublicKeyParameters;
			return dsaPublicKeyParameters != null && this.Equals(dsaPublicKeyParameters);
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x0008D960 File Offset: 0x0008C960
		protected bool Equals(DsaPublicKeyParameters other)
		{
			return this.y.Equals(other.y) && base.Equals(other);
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x0008D98C File Offset: 0x0008C98C
		public override int GetHashCode()
		{
			return this.y.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x04000F8E RID: 3982
		private readonly BigInteger y;
	}
}
