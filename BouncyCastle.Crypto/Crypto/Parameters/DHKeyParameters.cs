using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003A1 RID: 929
	public class DHKeyParameters : AsymmetricKeyParameter
	{
		// Token: 0x06001918 RID: 6424 RVA: 0x0008CE90 File Offset: 0x0008BE90
		protected DHKeyParameters(bool isPrivate, DHParameters parameters)
			: this(isPrivate, parameters, PkcsObjectIdentifiers.DhKeyAgreement)
		{
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x0008CEAC File Offset: 0x0008BEAC
		protected DHKeyParameters(bool isPrivate, DHParameters parameters, DerObjectIdentifier algorithmOid)
			: base(isPrivate)
		{
			this.parameters = parameters;
			this.algorithmOid = algorithmOid;
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x0600191A RID: 6426 RVA: 0x0008CED0 File Offset: 0x0008BED0
		public DHParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x0600191B RID: 6427 RVA: 0x0008CEE4 File Offset: 0x0008BEE4
		public DerObjectIdentifier AlgorithmOid
		{
			get
			{
				return this.algorithmOid;
			}
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x0008CEF8 File Offset: 0x0008BEF8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DHKeyParameters dhkeyParameters = obj as DHKeyParameters;
			return dhkeyParameters != null && this.Equals(dhkeyParameters);
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x0008CF20 File Offset: 0x0008BF20
		protected bool Equals(DHKeyParameters other)
		{
			return object.Equals(this.parameters, other.parameters) && base.Equals(other);
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x0008CF4C File Offset: 0x0008BF4C
		public override int GetHashCode()
		{
			int num = base.GetHashCode();
			if (this.parameters != null)
			{
				num ^= this.parameters.GetHashCode();
			}
			return num;
		}

		// Token: 0x04000F72 RID: 3954
		private readonly DHParameters parameters;

		// Token: 0x04000F73 RID: 3955
		private readonly DerObjectIdentifier algorithmOid;
	}
}
