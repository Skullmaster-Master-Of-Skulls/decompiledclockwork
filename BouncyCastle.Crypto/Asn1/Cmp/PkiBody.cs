using System;
using Org.BouncyCastle.Asn1.Crmf;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x0200001C RID: 28
	public class PkiBody : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x0600008D RID: 141 RVA: 0x00003EF0 File Offset: 0x00002EF0
		public static PkiBody GetInstance(object obj)
		{
			if (obj is PkiBody)
			{
				return (PkiBody)obj;
			}
			if (obj is Asn1TaggedObject)
			{
				return new PkiBody((Asn1TaggedObject)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00003F3C File Offset: 0x00002F3C
		private PkiBody(Asn1TaggedObject tagged)
		{
			this.tagNo = tagged.TagNo;
			this.body = PkiBody.GetBodyForType(this.tagNo, tagged.GetObject());
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00003F74 File Offset: 0x00002F74
		public PkiBody(int type, Asn1Encodable content)
		{
			this.tagNo = type;
			this.body = PkiBody.GetBodyForType(type, content);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00003F9C File Offset: 0x00002F9C
		private static Asn1Encodable GetBodyForType(int type, Asn1Encodable o)
		{
			switch (type)
			{
			case 0:
				return CertReqMessages.GetInstance(o);
			case 1:
				return CertRepMessage.GetInstance(o);
			case 2:
				return CertReqMessages.GetInstance(o);
			case 3:
				return CertRepMessage.GetInstance(o);
			case 4:
				return CertificationRequest.GetInstance(o);
			case 5:
				return PopoDecKeyChallContent.GetInstance(o);
			case 6:
				return PopoDecKeyRespContent.GetInstance(o);
			case 7:
				return CertReqMessages.GetInstance(o);
			case 8:
				return CertRepMessage.GetInstance(o);
			case 9:
				return CertReqMessages.GetInstance(o);
			case 10:
				return KeyRecRepContent.GetInstance(o);
			case 11:
				return RevReqContent.GetInstance(o);
			case 12:
				return RevRepContent.GetInstance(o);
			case 13:
				return CertReqMessages.GetInstance(o);
			case 14:
				return CertRepMessage.GetInstance(o);
			case 15:
				return CAKeyUpdAnnContent.GetInstance(o);
			case 16:
				return CmpCertificate.GetInstance(o);
			case 17:
				return RevAnnContent.GetInstance(o);
			case 18:
				return CrlAnnContent.GetInstance(o);
			case 19:
				return PkiConfirmContent.GetInstance(o);
			case 20:
				return PkiMessages.GetInstance(o);
			case 21:
				return GenMsgContent.GetInstance(o);
			case 22:
				return GenRepContent.GetInstance(o);
			case 23:
				return ErrorMsgContent.GetInstance(o);
			case 24:
				return CertConfirmContent.GetInstance(o);
			case 25:
				return PollReqContent.GetInstance(o);
			case 26:
				return PollRepContent.GetInstance(o);
			default:
				throw new ArgumentException("unknown tag number: " + type, "type");
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000091 RID: 145 RVA: 0x000040FC File Offset: 0x000030FC
		public virtual int Type
		{
			get
			{
				return this.tagNo;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00004110 File Offset: 0x00003110
		public virtual Asn1Encodable Content
		{
			get
			{
				return this.body;
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004124 File Offset: 0x00003124
		public override Asn1Object ToAsn1Object()
		{
			return new DerTaggedObject(true, this.tagNo, this.body);
		}

		// Token: 0x0400005E RID: 94
		public const int TYPE_INIT_REQ = 0;

		// Token: 0x0400005F RID: 95
		public const int TYPE_INIT_REP = 1;

		// Token: 0x04000060 RID: 96
		public const int TYPE_CERT_REQ = 2;

		// Token: 0x04000061 RID: 97
		public const int TYPE_CERT_REP = 3;

		// Token: 0x04000062 RID: 98
		public const int TYPE_P10_CERT_REQ = 4;

		// Token: 0x04000063 RID: 99
		public const int TYPE_POPO_CHALL = 5;

		// Token: 0x04000064 RID: 100
		public const int TYPE_POPO_REP = 6;

		// Token: 0x04000065 RID: 101
		public const int TYPE_KEY_UPDATE_REQ = 7;

		// Token: 0x04000066 RID: 102
		public const int TYPE_KEY_UPDATE_REP = 8;

		// Token: 0x04000067 RID: 103
		public const int TYPE_KEY_RECOVERY_REQ = 9;

		// Token: 0x04000068 RID: 104
		public const int TYPE_KEY_RECOVERY_REP = 10;

		// Token: 0x04000069 RID: 105
		public const int TYPE_REVOCATION_REQ = 11;

		// Token: 0x0400006A RID: 106
		public const int TYPE_REVOCATION_REP = 12;

		// Token: 0x0400006B RID: 107
		public const int TYPE_CROSS_CERT_REQ = 13;

		// Token: 0x0400006C RID: 108
		public const int TYPE_CROSS_CERT_REP = 14;

		// Token: 0x0400006D RID: 109
		public const int TYPE_CA_KEY_UPDATE_ANN = 15;

		// Token: 0x0400006E RID: 110
		public const int TYPE_CERT_ANN = 16;

		// Token: 0x0400006F RID: 111
		public const int TYPE_REVOCATION_ANN = 17;

		// Token: 0x04000070 RID: 112
		public const int TYPE_CRL_ANN = 18;

		// Token: 0x04000071 RID: 113
		public const int TYPE_CONFIRM = 19;

		// Token: 0x04000072 RID: 114
		public const int TYPE_NESTED = 20;

		// Token: 0x04000073 RID: 115
		public const int TYPE_GEN_MSG = 21;

		// Token: 0x04000074 RID: 116
		public const int TYPE_GEN_REP = 22;

		// Token: 0x04000075 RID: 117
		public const int TYPE_ERROR = 23;

		// Token: 0x04000076 RID: 118
		public const int TYPE_CERT_CONFIRM = 24;

		// Token: 0x04000077 RID: 119
		public const int TYPE_POLL_REQ = 25;

		// Token: 0x04000078 RID: 120
		public const int TYPE_POLL_REP = 26;

		// Token: 0x04000079 RID: 121
		private int tagNo;

		// Token: 0x0400007A RID: 122
		private Asn1Encodable body;
	}
}
