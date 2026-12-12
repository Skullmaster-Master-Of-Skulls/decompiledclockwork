using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000D3 RID: 211
	public class ResponseBytes : Asn1Encodable
	{
		// Token: 0x0600056F RID: 1391 RVA: 0x00016010 File Offset: 0x00015010
		public static ResponseBytes GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return ResponseBytes.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0001602C File Offset: 0x0001502C
		public static ResponseBytes GetInstance(object obj)
		{
			if (obj == null || obj is ResponseBytes)
			{
				return (ResponseBytes)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new ResponseBytes((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001607C File Offset: 0x0001507C
		public ResponseBytes(DerObjectIdentifier responseType, Asn1OctetString response)
		{
			if (responseType == null)
			{
				throw new ArgumentNullException("responseType");
			}
			if (response == null)
			{
				throw new ArgumentNullException("response");
			}
			this.responseType = responseType;
			this.response = response;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x000160BC File Offset: 0x000150BC
		private ResponseBytes(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.responseType = DerObjectIdentifier.GetInstance(seq[0]);
			this.response = Asn1OctetString.GetInstance(seq[1]);
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x0001610C File Offset: 0x0001510C
		public DerObjectIdentifier ResponseType
		{
			get
			{
				return this.responseType;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x00016120 File Offset: 0x00015120
		public Asn1OctetString Response
		{
			get
			{
				return this.response;
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00016134 File Offset: 0x00015134
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.responseType, this.response });
		}

		// Token: 0x04000380 RID: 896
		private readonly DerObjectIdentifier responseType;

		// Token: 0x04000381 RID: 897
		private readonly Asn1OctetString response;
	}
}
