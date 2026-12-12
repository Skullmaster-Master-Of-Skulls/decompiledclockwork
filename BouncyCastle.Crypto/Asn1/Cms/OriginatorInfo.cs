using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000051 RID: 81
	public class OriginatorInfo : Asn1Encodable
	{
		// Token: 0x0600021D RID: 541 RVA: 0x000092A0 File Offset: 0x000082A0
		public OriginatorInfo(Asn1Set certs, Asn1Set crls)
		{
			this.certs = certs;
			this.crls = crls;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x000092C4 File Offset: 0x000082C4
		public OriginatorInfo(Asn1Sequence seq)
		{
			switch (seq.Count)
			{
			case 0:
				return;
			case 1:
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)seq[0];
				switch (asn1TaggedObject.TagNo)
				{
				case 0:
					this.certs = Asn1Set.GetInstance(asn1TaggedObject, false);
					return;
				case 1:
					this.crls = Asn1Set.GetInstance(asn1TaggedObject, false);
					return;
				default:
					throw new ArgumentException("Bad tag in OriginatorInfo: " + asn1TaggedObject.TagNo);
				}
				break;
			}
			case 2:
				this.certs = Asn1Set.GetInstance((Asn1TaggedObject)seq[0], false);
				this.crls = Asn1Set.GetInstance((Asn1TaggedObject)seq[1], false);
				return;
			default:
				throw new ArgumentException("OriginatorInfo too big");
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000938C File Offset: 0x0000838C
		public static OriginatorInfo GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return OriginatorInfo.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000220 RID: 544 RVA: 0x000093A8 File Offset: 0x000083A8
		public static OriginatorInfo GetInstance(object obj)
		{
			if (obj == null || obj is OriginatorInfo)
			{
				return (OriginatorInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new OriginatorInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid OriginatorInfo: " + Platform.GetTypeName(obj));
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000221 RID: 545 RVA: 0x000093F0 File Offset: 0x000083F0
		public Asn1Set Certificates
		{
			get
			{
				return this.certs;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000222 RID: 546 RVA: 0x00009404 File Offset: 0x00008404
		public Asn1Set Crls
		{
			get
			{
				return this.crls;
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00009418 File Offset: 0x00008418
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.certs != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.certs)
				});
			}
			if (this.crls != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.crls)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000149 RID: 329
		private Asn1Set certs;

		// Token: 0x0400014A RID: 330
		private Asn1Set crls;
	}
}
