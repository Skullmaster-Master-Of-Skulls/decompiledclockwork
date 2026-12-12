using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000CD RID: 205
	public class OcspRequest : Asn1Encodable
	{
		// Token: 0x06000546 RID: 1350 RVA: 0x00015898 File Offset: 0x00014898
		public static OcspRequest GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return OcspRequest.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x000158B4 File Offset: 0x000148B4
		public static OcspRequest GetInstance(object obj)
		{
			if (obj == null || obj is OcspRequest)
			{
				return (OcspRequest)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new OcspRequest((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00015904 File Offset: 0x00014904
		public OcspRequest(TbsRequest tbsRequest, Signature optionalSignature)
		{
			if (tbsRequest == null)
			{
				throw new ArgumentNullException("tbsRequest");
			}
			this.tbsRequest = tbsRequest;
			this.optionalSignature = optionalSignature;
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00015934 File Offset: 0x00014934
		private OcspRequest(Asn1Sequence seq)
		{
			this.tbsRequest = TbsRequest.GetInstance(seq[0]);
			if (seq.Count == 2)
			{
				this.optionalSignature = Signature.GetInstance((Asn1TaggedObject)seq[1], true);
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x0001597C File Offset: 0x0001497C
		public TbsRequest TbsRequest
		{
			get
			{
				return this.tbsRequest;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x00015990 File Offset: 0x00014990
		public Signature OptionalSignature
		{
			get
			{
				return this.optionalSignature;
			}
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x000159A4 File Offset: 0x000149A4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.tbsRequest });
			if (this.optionalSignature != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.optionalSignature)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000371 RID: 881
		private readonly TbsRequest tbsRequest;

		// Token: 0x04000372 RID: 882
		private readonly Signature optionalSignature;
	}
}
