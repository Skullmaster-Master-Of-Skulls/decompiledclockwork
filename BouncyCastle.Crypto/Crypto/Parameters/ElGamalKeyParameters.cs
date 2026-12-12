using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003B3 RID: 947
	public class ElGamalKeyParameters : AsymmetricKeyParameter
	{
		// Token: 0x06001999 RID: 6553 RVA: 0x0008E264 File Offset: 0x0008D264
		protected ElGamalKeyParameters(bool isPrivate, ElGamalParameters parameters)
			: base(isPrivate)
		{
			this.parameters = parameters;
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x0600199A RID: 6554 RVA: 0x0008E280 File Offset: 0x0008D280
		public ElGamalParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x0008E294 File Offset: 0x0008D294
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ElGamalKeyParameters elGamalKeyParameters = obj as ElGamalKeyParameters;
			return elGamalKeyParameters != null && this.Equals(elGamalKeyParameters);
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x0008E2BC File Offset: 0x0008D2BC
		protected bool Equals(ElGamalKeyParameters other)
		{
			return object.Equals(this.parameters, other.parameters) && base.Equals(other);
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x0008E2E8 File Offset: 0x0008D2E8
		public override int GetHashCode()
		{
			int num = base.GetHashCode();
			if (this.parameters != null)
			{
				num ^= this.parameters.GetHashCode();
			}
			return num;
		}

		// Token: 0x04000FA0 RID: 4000
		private readonly ElGamalParameters parameters;
	}
}
