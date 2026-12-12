using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x02000071 RID: 113
	public class OptionalValidity : Asn1Encodable
	{
		// Token: 0x0600031B RID: 795 RVA: 0x0000C674 File Offset: 0x0000B674
		private OptionalValidity(Asn1Sequence seq)
		{
			foreach (object obj in seq)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)obj;
				if (asn1TaggedObject.TagNo == 0)
				{
					this.notBefore = Time.GetInstance(asn1TaggedObject, true);
				}
				else
				{
					this.notAfter = Time.GetInstance(asn1TaggedObject, true);
				}
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000C6F8 File Offset: 0x0000B6F8
		public static OptionalValidity GetInstance(object obj)
		{
			if (obj == null || obj is OptionalValidity)
			{
				return (OptionalValidity)obj;
			}
			return new OptionalValidity(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600031D RID: 797 RVA: 0x0000C724 File Offset: 0x0000B724
		public virtual Time NotBefore
		{
			get
			{
				return this.notBefore;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600031E RID: 798 RVA: 0x0000C738 File Offset: 0x0000B738
		public virtual Time NotAfter
		{
			get
			{
				return this.notAfter;
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000C74C File Offset: 0x0000B74C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.notBefore != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.notBefore)
				});
			}
			if (this.notAfter != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 1, this.notAfter)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040001BB RID: 443
		private readonly Time notBefore;

		// Token: 0x040001BC RID: 444
		private readonly Time notAfter;
	}
}
