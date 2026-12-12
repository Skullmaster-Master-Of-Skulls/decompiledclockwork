using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000025 RID: 37
	public class PkiHeaderBuilder
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x00004D38 File Offset: 0x00003D38
		public PkiHeaderBuilder(int pvno, GeneralName sender, GeneralName recipient)
			: this(new DerInteger(pvno), sender, recipient)
		{
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00004D54 File Offset: 0x00003D54
		private PkiHeaderBuilder(DerInteger pvno, GeneralName sender, GeneralName recipient)
		{
			this.pvno = pvno;
			this.sender = sender;
			this.recipient = recipient;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00004D7C File Offset: 0x00003D7C
		public virtual PkiHeaderBuilder SetMessageTime(DerGeneralizedTime time)
		{
			this.messageTime = time;
			return this;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00004D94 File Offset: 0x00003D94
		public virtual PkiHeaderBuilder SetProtectionAlg(AlgorithmIdentifier aid)
		{
			this.protectionAlg = aid;
			return this;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00004DAC File Offset: 0x00003DAC
		public virtual PkiHeaderBuilder SetSenderKID(byte[] kid)
		{
			return this.SetSenderKID((kid == null) ? null : new DerOctetString(kid));
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00004DCC File Offset: 0x00003DCC
		public virtual PkiHeaderBuilder SetSenderKID(Asn1OctetString kid)
		{
			this.senderKID = kid;
			return this;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00004DE4 File Offset: 0x00003DE4
		public virtual PkiHeaderBuilder SetRecipKID(byte[] kid)
		{
			return this.SetRecipKID((kid == null) ? null : new DerOctetString(kid));
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00004E04 File Offset: 0x00003E04
		public virtual PkiHeaderBuilder SetRecipKID(DerOctetString kid)
		{
			this.recipKID = kid;
			return this;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00004E1C File Offset: 0x00003E1C
		public virtual PkiHeaderBuilder SetTransactionID(byte[] tid)
		{
			return this.SetTransactionID((tid == null) ? null : new DerOctetString(tid));
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00004E3C File Offset: 0x00003E3C
		public virtual PkiHeaderBuilder SetTransactionID(Asn1OctetString tid)
		{
			this.transactionID = tid;
			return this;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00004E54 File Offset: 0x00003E54
		public virtual PkiHeaderBuilder SetSenderNonce(byte[] nonce)
		{
			return this.SetSenderNonce((nonce == null) ? null : new DerOctetString(nonce));
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00004E74 File Offset: 0x00003E74
		public virtual PkiHeaderBuilder SetSenderNonce(Asn1OctetString nonce)
		{
			this.senderNonce = nonce;
			return this;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00004E8C File Offset: 0x00003E8C
		public virtual PkiHeaderBuilder SetRecipNonce(byte[] nonce)
		{
			return this.SetRecipNonce((nonce == null) ? null : new DerOctetString(nonce));
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00004EAC File Offset: 0x00003EAC
		public virtual PkiHeaderBuilder SetRecipNonce(Asn1OctetString nonce)
		{
			this.recipNonce = nonce;
			return this;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00004EC4 File Offset: 0x00003EC4
		public virtual PkiHeaderBuilder SetFreeText(PkiFreeText text)
		{
			this.freeText = text;
			return this;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00004EDC File Offset: 0x00003EDC
		public virtual PkiHeaderBuilder SetGeneralInfo(InfoTypeAndValue genInfo)
		{
			return this.SetGeneralInfo(PkiHeaderBuilder.MakeGeneralInfoSeq(genInfo));
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00004EF8 File Offset: 0x00003EF8
		public virtual PkiHeaderBuilder SetGeneralInfo(InfoTypeAndValue[] genInfos)
		{
			return this.SetGeneralInfo(PkiHeaderBuilder.MakeGeneralInfoSeq(genInfos));
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00004F14 File Offset: 0x00003F14
		public virtual PkiHeaderBuilder SetGeneralInfo(Asn1Sequence seqOfInfoTypeAndValue)
		{
			this.generalInfo = seqOfInfoTypeAndValue;
			return this;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00004F2C File Offset: 0x00003F2C
		private static Asn1Sequence MakeGeneralInfoSeq(InfoTypeAndValue generalInfo)
		{
			return new DerSequence(generalInfo);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00004F40 File Offset: 0x00003F40
		private static Asn1Sequence MakeGeneralInfoSeq(InfoTypeAndValue[] generalInfos)
		{
			Asn1Sequence asn1Sequence = null;
			if (generalInfos != null)
			{
				Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
				for (int i = 0; i < generalInfos.Length; i++)
				{
					asn1EncodableVector.Add(new Asn1Encodable[] { generalInfos[i] });
				}
				asn1Sequence = new DerSequence(asn1EncodableVector);
			}
			return asn1Sequence;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00004F88 File Offset: 0x00003F88
		public virtual PkiHeader Build()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.pvno, this.sender, this.recipient });
			this.AddOptional(asn1EncodableVector, 0, this.messageTime);
			this.AddOptional(asn1EncodableVector, 1, this.protectionAlg);
			this.AddOptional(asn1EncodableVector, 2, this.senderKID);
			this.AddOptional(asn1EncodableVector, 3, this.recipKID);
			this.AddOptional(asn1EncodableVector, 4, this.transactionID);
			this.AddOptional(asn1EncodableVector, 5, this.senderNonce);
			this.AddOptional(asn1EncodableVector, 6, this.recipNonce);
			this.AddOptional(asn1EncodableVector, 7, this.freeText);
			this.AddOptional(asn1EncodableVector, 8, this.generalInfo);
			this.messageTime = null;
			this.protectionAlg = null;
			this.senderKID = null;
			this.recipKID = null;
			this.transactionID = null;
			this.senderNonce = null;
			this.recipNonce = null;
			this.freeText = null;
			this.generalInfo = null;
			return PkiHeader.GetInstance(new DerSequence(asn1EncodableVector));
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00005088 File Offset: 0x00004088
		private void AddOptional(Asn1EncodableVector v, int tagNo, Asn1Encodable obj)
		{
			if (obj != null)
			{
				v.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, tagNo, obj)
				});
			}
		}

		// Token: 0x040000A9 RID: 169
		private DerInteger pvno;

		// Token: 0x040000AA RID: 170
		private GeneralName sender;

		// Token: 0x040000AB RID: 171
		private GeneralName recipient;

		// Token: 0x040000AC RID: 172
		private DerGeneralizedTime messageTime;

		// Token: 0x040000AD RID: 173
		private AlgorithmIdentifier protectionAlg;

		// Token: 0x040000AE RID: 174
		private Asn1OctetString senderKID;

		// Token: 0x040000AF RID: 175
		private Asn1OctetString recipKID;

		// Token: 0x040000B0 RID: 176
		private Asn1OctetString transactionID;

		// Token: 0x040000B1 RID: 177
		private Asn1OctetString senderNonce;

		// Token: 0x040000B2 RID: 178
		private Asn1OctetString recipNonce;

		// Token: 0x040000B3 RID: 179
		private PkiFreeText freeText;

		// Token: 0x040000B4 RID: 180
		private Asn1Sequence generalInfo;
	}
}
