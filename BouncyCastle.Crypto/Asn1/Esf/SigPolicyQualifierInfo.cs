using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x0200009D RID: 157
	public class SigPolicyQualifierInfo : Asn1Encodable
	{
		// Token: 0x06000435 RID: 1077 RVA: 0x00010FA0 File Offset: 0x0000FFA0
		public static SigPolicyQualifierInfo GetInstance(object obj)
		{
			if (obj == null || obj is SigPolicyQualifierInfo)
			{
				return (SigPolicyQualifierInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new SigPolicyQualifierInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'SigPolicyQualifierInfo' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00010FF0 File Offset: 0x0000FFF0
		private SigPolicyQualifierInfo(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.sigPolicyQualifierId = (DerObjectIdentifier)seq[0].ToAsn1Object();
			this.sigQualifier = seq[1].ToAsn1Object();
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00011064 File Offset: 0x00010064
		public SigPolicyQualifierInfo(DerObjectIdentifier sigPolicyQualifierId, Asn1Encodable sigQualifier)
		{
			this.sigPolicyQualifierId = sigPolicyQualifierId;
			this.sigQualifier = sigQualifier.ToAsn1Object();
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x0001108C File Offset: 0x0001008C
		public DerObjectIdentifier SigPolicyQualifierId
		{
			get
			{
				return this.sigPolicyQualifierId;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x000110A0 File Offset: 0x000100A0
		public Asn1Object SigQualifier
		{
			get
			{
				return this.sigQualifier;
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x000110B4 File Offset: 0x000100B4
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.sigPolicyQualifierId, this.sigQualifier });
		}

		// Token: 0x04000262 RID: 610
		private readonly DerObjectIdentifier sigPolicyQualifierId;

		// Token: 0x04000263 RID: 611
		private readonly Asn1Object sigQualifier;
	}
}
