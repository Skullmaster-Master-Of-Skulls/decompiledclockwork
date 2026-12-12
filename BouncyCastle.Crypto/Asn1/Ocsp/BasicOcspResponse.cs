using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000C8 RID: 200
	public class BasicOcspResponse : Asn1Encodable
	{
		// Token: 0x06000520 RID: 1312 RVA: 0x0001510C File Offset: 0x0001410C
		public static BasicOcspResponse GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return BasicOcspResponse.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00015128 File Offset: 0x00014128
		public static BasicOcspResponse GetInstance(object obj)
		{
			if (obj == null || obj is BasicOcspResponse)
			{
				return (BasicOcspResponse)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new BasicOcspResponse((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00015178 File Offset: 0x00014178
		public BasicOcspResponse(ResponseData tbsResponseData, AlgorithmIdentifier signatureAlgorithm, DerBitString signature, Asn1Sequence certs)
		{
			this.tbsResponseData = tbsResponseData;
			this.signatureAlgorithm = signatureAlgorithm;
			this.signature = signature;
			this.certs = certs;
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x000151A8 File Offset: 0x000141A8
		private BasicOcspResponse(Asn1Sequence seq)
		{
			this.tbsResponseData = ResponseData.GetInstance(seq[0]);
			this.signatureAlgorithm = AlgorithmIdentifier.GetInstance(seq[1]);
			this.signature = (DerBitString)seq[2];
			if (seq.Count > 3)
			{
				this.certs = Asn1Sequence.GetInstance((Asn1TaggedObject)seq[3], true);
			}
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00015214 File Offset: 0x00014214
		[Obsolete("Use TbsResponseData property instead")]
		public ResponseData GetTbsResponseData()
		{
			return this.tbsResponseData;
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x00015228 File Offset: 0x00014228
		public ResponseData TbsResponseData
		{
			get
			{
				return this.tbsResponseData;
			}
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0001523C File Offset: 0x0001423C
		[Obsolete("Use SignatureAlgorithm property instead")]
		public AlgorithmIdentifier GetSignatureAlgorithm()
		{
			return this.signatureAlgorithm;
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x00015250 File Offset: 0x00014250
		public AlgorithmIdentifier SignatureAlgorithm
		{
			get
			{
				return this.signatureAlgorithm;
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00015264 File Offset: 0x00014264
		[Obsolete("Use Signature property instead")]
		public DerBitString GetSignature()
		{
			return this.signature;
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x00015278 File Offset: 0x00014278
		public DerBitString Signature
		{
			get
			{
				return this.signature;
			}
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0001528C File Offset: 0x0001428C
		public byte[] GetSignatureOctets()
		{
			return this.signature.GetOctets();
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x000152A4 File Offset: 0x000142A4
		[Obsolete("Use Certs property instead")]
		public Asn1Sequence GetCerts()
		{
			return this.certs;
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x000152B8 File Offset: 0x000142B8
		public Asn1Sequence Certs
		{
			get
			{
				return this.certs;
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x000152CC File Offset: 0x000142CC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.tbsResponseData, this.signatureAlgorithm, this.signature });
			if (this.certs != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.certs)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400035B RID: 859
		private readonly ResponseData tbsResponseData;

		// Token: 0x0400035C RID: 860
		private readonly AlgorithmIdentifier signatureAlgorithm;

		// Token: 0x0400035D RID: 861
		private readonly DerBitString signature;

		// Token: 0x0400035E RID: 862
		private readonly Asn1Sequence certs;
	}
}
