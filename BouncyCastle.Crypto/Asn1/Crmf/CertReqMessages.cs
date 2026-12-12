using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x02000067 RID: 103
	public class CertReqMessages : Asn1Encodable
	{
		// Token: 0x060002CB RID: 715 RVA: 0x0000B7B8 File Offset: 0x0000A7B8
		private CertReqMessages(Asn1Sequence seq)
		{
			this.content = seq;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000B7D4 File Offset: 0x0000A7D4
		public static CertReqMessages GetInstance(object obj)
		{
			if (obj is CertReqMessages)
			{
				return (CertReqMessages)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CertReqMessages((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000B820 File Offset: 0x0000A820
		public CertReqMessages(params CertReqMsg[] msgs)
		{
			this.content = new DerSequence(msgs);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000B840 File Offset: 0x0000A840
		public virtual CertReqMsg[] ToCertReqMsgArray()
		{
			CertReqMsg[] array = new CertReqMsg[this.content.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = CertReqMsg.GetInstance(this.content[num]);
			}
			return array;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000B884 File Offset: 0x0000A884
		public override Asn1Object ToAsn1Object()
		{
			return this.content;
		}

		// Token: 0x0400018C RID: 396
		private readonly Asn1Sequence content;
	}
}
