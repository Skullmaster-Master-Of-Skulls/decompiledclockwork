using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003A4 RID: 932
	public class DHPublicKeyParameters : DHKeyParameters
	{
		// Token: 0x06001936 RID: 6454 RVA: 0x0008D36C File Offset: 0x0008C36C
		public DHPublicKeyParameters(BigInteger y, DHParameters parameters)
			: base(false, parameters)
		{
			if (y == null)
			{
				throw new ArgumentNullException("y");
			}
			this.y = y;
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x0008D398 File Offset: 0x0008C398
		public DHPublicKeyParameters(BigInteger y, DHParameters parameters, DerObjectIdentifier algorithmOid)
			: base(false, parameters, algorithmOid)
		{
			if (y == null)
			{
				throw new ArgumentNullException("y");
			}
			this.y = y;
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06001938 RID: 6456 RVA: 0x0008D3C4 File Offset: 0x0008C3C4
		public BigInteger Y
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x0008D3D8 File Offset: 0x0008C3D8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DHPublicKeyParameters dhpublicKeyParameters = obj as DHPublicKeyParameters;
			return dhpublicKeyParameters != null && this.Equals(dhpublicKeyParameters);
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x0008D400 File Offset: 0x0008C400
		protected bool Equals(DHPublicKeyParameters other)
		{
			return this.y.Equals(other.y) && base.Equals(other);
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x0008D42C File Offset: 0x0008C42C
		public override int GetHashCode()
		{
			return this.y.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x04000F7D RID: 3965
		private readonly BigInteger y;
	}
}
