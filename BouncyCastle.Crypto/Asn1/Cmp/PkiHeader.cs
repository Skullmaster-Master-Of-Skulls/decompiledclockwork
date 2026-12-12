using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000024 RID: 36
	public class PkiHeader : Asn1Encodable
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x00004920 File Offset: 0x00003920
		private PkiHeader(Asn1Sequence seq)
		{
			this.pvno = DerInteger.GetInstance(seq[0]);
			this.sender = GeneralName.GetInstance(seq[1]);
			this.recipient = GeneralName.GetInstance(seq[2]);
			for (int i = 3; i < seq.Count; i++)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)seq[i];
				switch (asn1TaggedObject.TagNo)
				{
				case 0:
					this.messageTime = DerGeneralizedTime.GetInstance(asn1TaggedObject, true);
					break;
				case 1:
					this.protectionAlg = AlgorithmIdentifier.GetInstance(asn1TaggedObject, true);
					break;
				case 2:
					this.senderKID = Asn1OctetString.GetInstance(asn1TaggedObject, true);
					break;
				case 3:
					this.recipKID = Asn1OctetString.GetInstance(asn1TaggedObject, true);
					break;
				case 4:
					this.transactionID = Asn1OctetString.GetInstance(asn1TaggedObject, true);
					break;
				case 5:
					this.senderNonce = Asn1OctetString.GetInstance(asn1TaggedObject, true);
					break;
				case 6:
					this.recipNonce = Asn1OctetString.GetInstance(asn1TaggedObject, true);
					break;
				case 7:
					this.freeText = PkiFreeText.GetInstance(asn1TaggedObject, true);
					break;
				case 8:
					this.generalInfo = Asn1Sequence.GetInstance(asn1TaggedObject, true);
					break;
				default:
					throw new ArgumentException("unknown tag number: " + asn1TaggedObject.TagNo, "seq");
				}
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004A70 File Offset: 0x00003A70
		public static PkiHeader GetInstance(object obj)
		{
			if (obj is PkiHeader)
			{
				return (PkiHeader)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PkiHeader((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00004ABC File Offset: 0x00003ABC
		public PkiHeader(int pvno, GeneralName sender, GeneralName recipient)
			: this(new DerInteger(pvno), sender, recipient)
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00004AD8 File Offset: 0x00003AD8
		private PkiHeader(DerInteger pvno, GeneralName sender, GeneralName recipient)
		{
			this.pvno = pvno;
			this.sender = sender;
			this.recipient = recipient;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00004B00 File Offset: 0x00003B00
		public virtual DerInteger Pvno
		{
			get
			{
				return this.pvno;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00004B14 File Offset: 0x00003B14
		public virtual GeneralName Sender
		{
			get
			{
				return this.sender;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00004B28 File Offset: 0x00003B28
		public virtual GeneralName Recipient
		{
			get
			{
				return this.recipient;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00004B3C File Offset: 0x00003B3C
		public virtual DerGeneralizedTime MessageTime
		{
			get
			{
				return this.messageTime;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00004B50 File Offset: 0x00003B50
		public virtual AlgorithmIdentifier ProtectionAlg
		{
			get
			{
				return this.protectionAlg;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00004B64 File Offset: 0x00003B64
		public virtual Asn1OctetString SenderKID
		{
			get
			{
				return this.senderKID;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00004B78 File Offset: 0x00003B78
		public virtual Asn1OctetString RecipKID
		{
			get
			{
				return this.recipKID;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00004B8C File Offset: 0x00003B8C
		public virtual Asn1OctetString TransactionID
		{
			get
			{
				return this.transactionID;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00004BA0 File Offset: 0x00003BA0
		public virtual Asn1OctetString SenderNonce
		{
			get
			{
				return this.senderNonce;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00004BB4 File Offset: 0x00003BB4
		public virtual Asn1OctetString RecipNonce
		{
			get
			{
				return this.recipNonce;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00004BC8 File Offset: 0x00003BC8
		public virtual PkiFreeText FreeText
		{
			get
			{
				return this.freeText;
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004BDC File Offset: 0x00003BDC
		public virtual InfoTypeAndValue[] GetGeneralInfo()
		{
			if (this.generalInfo == null)
			{
				return null;
			}
			InfoTypeAndValue[] array = new InfoTypeAndValue[this.generalInfo.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = InfoTypeAndValue.GetInstance(this.generalInfo[i]);
			}
			return array;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00004C28 File Offset: 0x00003C28
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.pvno, this.sender, this.recipient });
			PkiHeader.AddOptional(asn1EncodableVector, 0, this.messageTime);
			PkiHeader.AddOptional(asn1EncodableVector, 1, this.protectionAlg);
			PkiHeader.AddOptional(asn1EncodableVector, 2, this.senderKID);
			PkiHeader.AddOptional(asn1EncodableVector, 3, this.recipKID);
			PkiHeader.AddOptional(asn1EncodableVector, 4, this.transactionID);
			PkiHeader.AddOptional(asn1EncodableVector, 5, this.senderNonce);
			PkiHeader.AddOptional(asn1EncodableVector, 6, this.recipNonce);
			PkiHeader.AddOptional(asn1EncodableVector, 7, this.freeText);
			PkiHeader.AddOptional(asn1EncodableVector, 8, this.generalInfo);
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00004CDC File Offset: 0x00003CDC
		private static void AddOptional(Asn1EncodableVector v, int tagNo, Asn1Encodable obj)
		{
			if (obj != null)
			{
				v.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, tagNo, obj)
				});
			}
		}

		// Token: 0x0400009A RID: 154
		public static readonly GeneralName NULL_NAME = new GeneralName(X509Name.GetInstance(new DerSequence()));

		// Token: 0x0400009B RID: 155
		public static readonly int CMP_1999 = 1;

		// Token: 0x0400009C RID: 156
		public static readonly int CMP_2000 = 2;

		// Token: 0x0400009D RID: 157
		private readonly DerInteger pvno;

		// Token: 0x0400009E RID: 158
		private readonly GeneralName sender;

		// Token: 0x0400009F RID: 159
		private readonly GeneralName recipient;

		// Token: 0x040000A0 RID: 160
		private readonly DerGeneralizedTime messageTime;

		// Token: 0x040000A1 RID: 161
		private readonly AlgorithmIdentifier protectionAlg;

		// Token: 0x040000A2 RID: 162
		private readonly Asn1OctetString senderKID;

		// Token: 0x040000A3 RID: 163
		private readonly Asn1OctetString recipKID;

		// Token: 0x040000A4 RID: 164
		private readonly Asn1OctetString transactionID;

		// Token: 0x040000A5 RID: 165
		private readonly Asn1OctetString senderNonce;

		// Token: 0x040000A6 RID: 166
		private readonly Asn1OctetString recipNonce;

		// Token: 0x040000A7 RID: 167
		private readonly PkiFreeText freeText;

		// Token: 0x040000A8 RID: 168
		private readonly Asn1Sequence generalInfo;
	}
}
