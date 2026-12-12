using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000018 RID: 24
	public class InfoTypeAndValue : Asn1Encodable
	{
		// Token: 0x0600006F RID: 111 RVA: 0x00003870 File Offset: 0x00002870
		private InfoTypeAndValue(Asn1Sequence seq)
		{
			this.infoType = DerObjectIdentifier.GetInstance(seq[0]);
			if (seq.Count > 1)
			{
				this.infoValue = seq[1];
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000038AC File Offset: 0x000028AC
		public static InfoTypeAndValue GetInstance(object obj)
		{
			if (obj is InfoTypeAndValue)
			{
				return (InfoTypeAndValue)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new InfoTypeAndValue((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000038F8 File Offset: 0x000028F8
		public InfoTypeAndValue(DerObjectIdentifier infoType)
		{
			this.infoType = infoType;
			this.infoValue = null;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000391C File Offset: 0x0000291C
		public InfoTypeAndValue(DerObjectIdentifier infoType, Asn1Encodable optionalValue)
		{
			this.infoType = infoType;
			this.infoValue = optionalValue;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00003940 File Offset: 0x00002940
		public virtual DerObjectIdentifier InfoType
		{
			get
			{
				return this.infoType;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00003954 File Offset: 0x00002954
		public virtual Asn1Encodable InfoValue
		{
			get
			{
				return this.infoValue;
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003968 File Offset: 0x00002968
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.infoType });
			if (this.infoValue != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.infoValue });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000051 RID: 81
		private readonly DerObjectIdentifier infoType;

		// Token: 0x04000052 RID: 82
		private readonly Asn1Encodable infoValue;
	}
}
