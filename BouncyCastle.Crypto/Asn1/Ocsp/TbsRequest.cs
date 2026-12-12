using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000D9 RID: 217
	public class TbsRequest : Asn1Encodable
	{
		// Token: 0x060005A6 RID: 1446 RVA: 0x00016B10 File Offset: 0x00015B10
		public static TbsRequest GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return TbsRequest.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00016B2C File Offset: 0x00015B2C
		public static TbsRequest GetInstance(object obj)
		{
			if (obj == null || obj is TbsRequest)
			{
				return (TbsRequest)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new TbsRequest((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00016B7C File Offset: 0x00015B7C
		public TbsRequest(GeneralName requestorName, Asn1Sequence requestList, X509Extensions requestExtensions)
		{
			this.version = TbsRequest.V1;
			this.requestorName = requestorName;
			this.requestList = requestList;
			this.requestExtensions = requestExtensions;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00016BB0 File Offset: 0x00015BB0
		private TbsRequest(Asn1Sequence seq)
		{
			int num = 0;
			Asn1Encodable asn1Encodable = seq[0];
			if (asn1Encodable is Asn1TaggedObject)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)asn1Encodable;
				if (asn1TaggedObject.TagNo == 0)
				{
					this.versionSet = true;
					this.version = DerInteger.GetInstance(asn1TaggedObject, true);
					num++;
				}
				else
				{
					this.version = TbsRequest.V1;
				}
			}
			else
			{
				this.version = TbsRequest.V1;
			}
			if (seq[num] is Asn1TaggedObject)
			{
				this.requestorName = GeneralName.GetInstance((Asn1TaggedObject)seq[num++], true);
			}
			this.requestList = (Asn1Sequence)seq[num++];
			if (seq.Count == num + 1)
			{
				this.requestExtensions = X509Extensions.GetInstance((Asn1TaggedObject)seq[num], true);
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x00016C7C File Offset: 0x00015C7C
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x00016C90 File Offset: 0x00015C90
		public GeneralName RequestorName
		{
			get
			{
				return this.requestorName;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x00016CA4 File Offset: 0x00015CA4
		public Asn1Sequence RequestList
		{
			get
			{
				return this.requestList;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00016CB8 File Offset: 0x00015CB8
		public X509Extensions RequestExtensions
		{
			get
			{
				return this.requestExtensions;
			}
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00016CCC File Offset: 0x00015CCC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (!this.version.Equals(TbsRequest.V1) || this.versionSet)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.version)
				});
			}
			if (this.requestorName != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 1, this.requestorName)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.requestList });
			if (this.requestExtensions != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 2, this.requestExtensions)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000395 RID: 917
		private static readonly DerInteger V1 = new DerInteger(0);

		// Token: 0x04000396 RID: 918
		private readonly DerInteger version;

		// Token: 0x04000397 RID: 919
		private readonly GeneralName requestorName;

		// Token: 0x04000398 RID: 920
		private readonly Asn1Sequence requestList;

		// Token: 0x04000399 RID: 921
		private readonly X509Extensions requestExtensions;

		// Token: 0x0400039A RID: 922
		private bool versionSet;
	}
}
