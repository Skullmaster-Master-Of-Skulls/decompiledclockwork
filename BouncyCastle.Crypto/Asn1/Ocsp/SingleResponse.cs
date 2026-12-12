using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000D8 RID: 216
	public class SingleResponse : Asn1Encodable
	{
		// Token: 0x0600059C RID: 1436 RVA: 0x000168C4 File Offset: 0x000158C4
		public SingleResponse(CertID certID, CertStatus certStatus, DerGeneralizedTime thisUpdate, DerGeneralizedTime nextUpdate, X509Extensions singleExtensions)
		{
			this.certID = certID;
			this.certStatus = certStatus;
			this.thisUpdate = thisUpdate;
			this.nextUpdate = nextUpdate;
			this.singleExtensions = singleExtensions;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x000168FC File Offset: 0x000158FC
		public SingleResponse(Asn1Sequence seq)
		{
			this.certID = CertID.GetInstance(seq[0]);
			this.certStatus = CertStatus.GetInstance(seq[1]);
			this.thisUpdate = (DerGeneralizedTime)seq[2];
			if (seq.Count > 4)
			{
				this.nextUpdate = DerGeneralizedTime.GetInstance((Asn1TaggedObject)seq[3], true);
				this.singleExtensions = X509Extensions.GetInstance((Asn1TaggedObject)seq[4], true);
				return;
			}
			if (seq.Count > 3)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)seq[3];
				if (asn1TaggedObject.TagNo == 0)
				{
					this.nextUpdate = DerGeneralizedTime.GetInstance(asn1TaggedObject, true);
					return;
				}
				this.singleExtensions = X509Extensions.GetInstance(asn1TaggedObject, true);
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x000169B8 File Offset: 0x000159B8
		public static SingleResponse GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return SingleResponse.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x000169D4 File Offset: 0x000159D4
		public static SingleResponse GetInstance(object obj)
		{
			if (obj == null || obj is SingleResponse)
			{
				return (SingleResponse)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new SingleResponse((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x00016A24 File Offset: 0x00015A24
		public CertID CertId
		{
			get
			{
				return this.certID;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00016A38 File Offset: 0x00015A38
		public CertStatus CertStatus
		{
			get
			{
				return this.certStatus;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x00016A4C File Offset: 0x00015A4C
		public DerGeneralizedTime ThisUpdate
		{
			get
			{
				return this.thisUpdate;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00016A60 File Offset: 0x00015A60
		public DerGeneralizedTime NextUpdate
		{
			get
			{
				return this.nextUpdate;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x00016A74 File Offset: 0x00015A74
		public X509Extensions SingleExtensions
		{
			get
			{
				return this.singleExtensions;
			}
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00016A88 File Offset: 0x00015A88
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.certID, this.certStatus, this.thisUpdate });
			if (this.nextUpdate != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.nextUpdate)
				});
			}
			if (this.singleExtensions != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 1, this.singleExtensions)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000390 RID: 912
		private readonly CertID certID;

		// Token: 0x04000391 RID: 913
		private readonly CertStatus certStatus;

		// Token: 0x04000392 RID: 914
		private readonly DerGeneralizedTime thisUpdate;

		// Token: 0x04000393 RID: 915
		private readonly DerGeneralizedTime nextUpdate;

		// Token: 0x04000394 RID: 916
		private readonly X509Extensions singleExtensions;
	}
}
