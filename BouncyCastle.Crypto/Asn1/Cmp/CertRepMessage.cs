using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x0200000E RID: 14
	public class CertRepMessage : Asn1Encodable
	{
		// Token: 0x06000036 RID: 54 RVA: 0x00002B58 File Offset: 0x00001B58
		private CertRepMessage(Asn1Sequence seq)
		{
			int num = 0;
			if (seq.Count > 1)
			{
				this.caPubs = Asn1Sequence.GetInstance((Asn1TaggedObject)seq[num++], true);
			}
			this.response = Asn1Sequence.GetInstance(seq[num]);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002BA4 File Offset: 0x00001BA4
		public static CertRepMessage GetInstance(object obj)
		{
			if (obj is CertRepMessage)
			{
				return (CertRepMessage)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CertRepMessage((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002BF0 File Offset: 0x00001BF0
		public CertRepMessage(CmpCertificate[] caPubs, CertResponse[] response)
		{
			if (response == null)
			{
				throw new ArgumentNullException("response");
			}
			if (caPubs != null)
			{
				this.caPubs = new DerSequence(caPubs);
			}
			this.response = new DerSequence(response);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002C2C File Offset: 0x00001C2C
		public virtual CmpCertificate[] GetCAPubs()
		{
			if (this.caPubs == null)
			{
				return null;
			}
			CmpCertificate[] array = new CmpCertificate[this.caPubs.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = CmpCertificate.GetInstance(this.caPubs[num]);
			}
			return array;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002C78 File Offset: 0x00001C78
		public virtual CertResponse[] GetResponse()
		{
			CertResponse[] array = new CertResponse[this.response.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = CertResponse.GetInstance(this.response[num]);
			}
			return array;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002CBC File Offset: 0x00001CBC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.caPubs != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 1, this.caPubs)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.response });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000023 RID: 35
		private readonly Asn1Sequence caPubs;

		// Token: 0x04000024 RID: 36
		private readonly Asn1Sequence response;
	}
}
