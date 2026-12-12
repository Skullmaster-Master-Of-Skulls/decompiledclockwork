using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x0200009A RID: 154
	public class SignaturePolicyIdentifier : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x06000422 RID: 1058 RVA: 0x00010B0C File Offset: 0x0000FB0C
		public static SignaturePolicyIdentifier GetInstance(object obj)
		{
			if (obj == null || obj is SignaturePolicyIdentifier)
			{
				return (SignaturePolicyIdentifier)obj;
			}
			if (obj is SignaturePolicyId)
			{
				return new SignaturePolicyIdentifier((SignaturePolicyId)obj);
			}
			if (obj is Asn1Null)
			{
				return new SignaturePolicyIdentifier();
			}
			throw new ArgumentException("Unknown object in 'SignaturePolicyIdentifier' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00010B68 File Offset: 0x0000FB68
		public SignaturePolicyIdentifier()
		{
			this.sigPolicy = null;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00010B84 File Offset: 0x0000FB84
		public SignaturePolicyIdentifier(SignaturePolicyId signaturePolicyId)
		{
			if (signaturePolicyId == null)
			{
				throw new ArgumentNullException("signaturePolicyId");
			}
			this.sigPolicy = signaturePolicyId;
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x00010BAC File Offset: 0x0000FBAC
		public SignaturePolicyId SignaturePolicyId
		{
			get
			{
				return this.sigPolicy;
			}
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00010BC0 File Offset: 0x0000FBC0
		public override Asn1Object ToAsn1Object()
		{
			if (this.sigPolicy != null)
			{
				return this.sigPolicy.ToAsn1Object();
			}
			return DerNull.Instance;
		}

		// Token: 0x0400025C RID: 604
		private readonly SignaturePolicyId sigPolicy;
	}
}
