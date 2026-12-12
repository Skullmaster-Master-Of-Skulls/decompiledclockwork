using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000D4 RID: 212
	public class ResponseData : Asn1Encodable
	{
		// Token: 0x06000576 RID: 1398 RVA: 0x00016160 File Offset: 0x00015160
		public static ResponseData GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return ResponseData.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001617C File Offset: 0x0001517C
		public static ResponseData GetInstance(object obj)
		{
			if (obj == null || obj is ResponseData)
			{
				return (ResponseData)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new ResponseData((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x000161CC File Offset: 0x000151CC
		public ResponseData(DerInteger version, ResponderID responderID, DerGeneralizedTime producedAt, Asn1Sequence responses, X509Extensions responseExtensions)
		{
			this.version = version;
			this.responderID = responderID;
			this.producedAt = producedAt;
			this.responses = responses;
			this.responseExtensions = responseExtensions;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00016204 File Offset: 0x00015204
		public ResponseData(ResponderID responderID, DerGeneralizedTime producedAt, Asn1Sequence responses, X509Extensions responseExtensions)
			: this(ResponseData.V1, responderID, producedAt, responses, responseExtensions)
		{
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00016224 File Offset: 0x00015224
		private ResponseData(Asn1Sequence seq)
		{
			int num = 0;
			Asn1Encodable asn1Encodable = seq[0];
			if (asn1Encodable is Asn1TaggedObject)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)asn1Encodable;
				if (asn1TaggedObject.TagNo == 0)
				{
					this.versionPresent = true;
					this.version = DerInteger.GetInstance(asn1TaggedObject, true);
					num++;
				}
				else
				{
					this.version = ResponseData.V1;
				}
			}
			else
			{
				this.version = ResponseData.V1;
			}
			this.responderID = ResponderID.GetInstance(seq[num++]);
			this.producedAt = (DerGeneralizedTime)seq[num++];
			this.responses = (Asn1Sequence)seq[num++];
			if (seq.Count > num)
			{
				this.responseExtensions = X509Extensions.GetInstance((Asn1TaggedObject)seq[num], true);
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x000162F0 File Offset: 0x000152F0
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x00016304 File Offset: 0x00015304
		public ResponderID ResponderID
		{
			get
			{
				return this.responderID;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x00016318 File Offset: 0x00015318
		public DerGeneralizedTime ProducedAt
		{
			get
			{
				return this.producedAt;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x0001632C File Offset: 0x0001532C
		public Asn1Sequence Responses
		{
			get
			{
				return this.responses;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x00016340 File Offset: 0x00015340
		public X509Extensions ResponseExtensions
		{
			get
			{
				return this.responseExtensions;
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00016354 File Offset: 0x00015354
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.versionPresent || !this.version.Equals(ResponseData.V1))
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.version)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.responderID, this.producedAt, this.responses });
			if (this.responseExtensions != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 1, this.responseExtensions)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000382 RID: 898
		private static readonly DerInteger V1 = new DerInteger(0);

		// Token: 0x04000383 RID: 899
		private readonly bool versionPresent;

		// Token: 0x04000384 RID: 900
		private readonly DerInteger version;

		// Token: 0x04000385 RID: 901
		private readonly ResponderID responderID;

		// Token: 0x04000386 RID: 902
		private readonly DerGeneralizedTime producedAt;

		// Token: 0x04000387 RID: 903
		private readonly Asn1Sequence responses;

		// Token: 0x04000388 RID: 904
		private readonly X509Extensions responseExtensions;
	}
}
