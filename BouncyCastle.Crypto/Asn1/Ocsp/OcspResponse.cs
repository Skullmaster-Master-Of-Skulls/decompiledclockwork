using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000CE RID: 206
	public class OcspResponse : Asn1Encodable
	{
		// Token: 0x0600054D RID: 1357 RVA: 0x000159F4 File Offset: 0x000149F4
		public static OcspResponse GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return OcspResponse.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00015A10 File Offset: 0x00014A10
		public static OcspResponse GetInstance(object obj)
		{
			if (obj == null || obj is OcspResponse)
			{
				return (OcspResponse)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new OcspResponse((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00015A60 File Offset: 0x00014A60
		public OcspResponse(OcspResponseStatus responseStatus, ResponseBytes responseBytes)
		{
			if (responseStatus == null)
			{
				throw new ArgumentNullException("responseStatus");
			}
			this.responseStatus = responseStatus;
			this.responseBytes = responseBytes;
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00015A90 File Offset: 0x00014A90
		private OcspResponse(Asn1Sequence seq)
		{
			this.responseStatus = new OcspResponseStatus(DerEnumerated.GetInstance(seq[0]));
			if (seq.Count == 2)
			{
				this.responseBytes = ResponseBytes.GetInstance((Asn1TaggedObject)seq[1], true);
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x00015ADC File Offset: 0x00014ADC
		public OcspResponseStatus ResponseStatus
		{
			get
			{
				return this.responseStatus;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x00015AF0 File Offset: 0x00014AF0
		public ResponseBytes ResponseBytes
		{
			get
			{
				return this.responseBytes;
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00015B04 File Offset: 0x00014B04
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.responseStatus });
			if (this.responseBytes != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.responseBytes)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000373 RID: 883
		private readonly OcspResponseStatus responseStatus;

		// Token: 0x04000374 RID: 884
		private readonly ResponseBytes responseBytes;
	}
}
