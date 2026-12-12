using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003A7 RID: 935
	public abstract class DsaKeyParameters : AsymmetricKeyParameter
	{
		// Token: 0x06001944 RID: 6468 RVA: 0x0008D578 File Offset: 0x0008C578
		protected DsaKeyParameters(bool isPrivate, DsaParameters parameters)
			: base(isPrivate)
		{
			this.parameters = parameters;
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001945 RID: 6469 RVA: 0x0008D594 File Offset: 0x0008C594
		public DsaParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x0008D5A8 File Offset: 0x0008C5A8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DsaKeyParameters dsaKeyParameters = obj as DsaKeyParameters;
			return dsaKeyParameters != null && this.Equals(dsaKeyParameters);
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x0008D5D0 File Offset: 0x0008C5D0
		protected bool Equals(DsaKeyParameters other)
		{
			return object.Equals(this.parameters, other.parameters) && base.Equals(other);
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x0008D5FC File Offset: 0x0008C5FC
		public override int GetHashCode()
		{
			int num = base.GetHashCode();
			if (this.parameters != null)
			{
				num ^= this.parameters.GetHashCode();
			}
			return num;
		}

		// Token: 0x04000F81 RID: 3969
		private readonly DsaParameters parameters;
	}
}
