using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000D1 RID: 209
	public class Request : Asn1Encodable
	{
		// Token: 0x06000561 RID: 1377 RVA: 0x00015D50 File Offset: 0x00014D50
		public static Request GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return Request.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00015D6C File Offset: 0x00014D6C
		public static Request GetInstance(object obj)
		{
			if (obj == null || obj is Request)
			{
				return (Request)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new Request((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00015DBC File Offset: 0x00014DBC
		public Request(CertID reqCert, X509Extensions singleRequestExtensions)
		{
			if (reqCert == null)
			{
				throw new ArgumentNullException("reqCert");
			}
			this.reqCert = reqCert;
			this.singleRequestExtensions = singleRequestExtensions;
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00015DEC File Offset: 0x00014DEC
		private Request(Asn1Sequence seq)
		{
			this.reqCert = CertID.GetInstance(seq[0]);
			if (seq.Count == 2)
			{
				this.singleRequestExtensions = X509Extensions.GetInstance((Asn1TaggedObject)seq[1], true);
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00015E34 File Offset: 0x00014E34
		public CertID ReqCert
		{
			get
			{
				return this.reqCert;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x00015E48 File Offset: 0x00014E48
		public X509Extensions SingleRequestExtensions
		{
			get
			{
				return this.singleRequestExtensions;
			}
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00015E5C File Offset: 0x00014E5C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.reqCert });
			if (this.singleRequestExtensions != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.singleRequestExtensions)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400037D RID: 893
		private readonly CertID reqCert;

		// Token: 0x0400037E RID: 894
		private readonly X509Extensions singleRequestExtensions;
	}
}
