using System;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000022 RID: 34
	public class PkiFailureInfo : DerBitString
	{
		// Token: 0x060000B5 RID: 181 RVA: 0x0000474C File Offset: 0x0000374C
		public PkiFailureInfo(int info)
			: base(info)
		{
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00004760 File Offset: 0x00003760
		public PkiFailureInfo(DerBitString info)
			: base(info.GetBytes(), info.PadBits)
		{
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00004780 File Offset: 0x00003780
		public override string ToString()
		{
			return "PkiFailureInfo: 0x" + this.IntValue.ToString("X");
		}

		// Token: 0x0400007E RID: 126
		public const int BadAlg = 128;

		// Token: 0x0400007F RID: 127
		public const int BadMessageCheck = 64;

		// Token: 0x04000080 RID: 128
		public const int BadRequest = 32;

		// Token: 0x04000081 RID: 129
		public const int BadTime = 16;

		// Token: 0x04000082 RID: 130
		public const int BadCertId = 8;

		// Token: 0x04000083 RID: 131
		public const int BadDataFormat = 4;

		// Token: 0x04000084 RID: 132
		public const int WrongAuthority = 2;

		// Token: 0x04000085 RID: 133
		public const int IncorrectData = 1;

		// Token: 0x04000086 RID: 134
		public const int MissingTimeStamp = 32768;

		// Token: 0x04000087 RID: 135
		public const int BadPop = 16384;

		// Token: 0x04000088 RID: 136
		public const int CertRevoked = 8192;

		// Token: 0x04000089 RID: 137
		public const int CertConfirmed = 4096;

		// Token: 0x0400008A RID: 138
		public const int WrongIntegrity = 2048;

		// Token: 0x0400008B RID: 139
		public const int BadRecipientNonce = 1024;

		// Token: 0x0400008C RID: 140
		public const int TimeNotAvailable = 512;

		// Token: 0x0400008D RID: 141
		public const int UnacceptedPolicy = 256;

		// Token: 0x0400008E RID: 142
		public const int UnacceptedExtension = 8388608;

		// Token: 0x0400008F RID: 143
		public const int AddInfoNotAvailable = 4194304;

		// Token: 0x04000090 RID: 144
		public const int BadSenderNonce = 2097152;

		// Token: 0x04000091 RID: 145
		public const int BadCertTemplate = 1048576;

		// Token: 0x04000092 RID: 146
		public const int SignerNotTrusted = 524288;

		// Token: 0x04000093 RID: 147
		public const int TransactionIdInUse = 262144;

		// Token: 0x04000094 RID: 148
		public const int UnsupportedVersion = 131072;

		// Token: 0x04000095 RID: 149
		public const int NotAuthorized = 65536;

		// Token: 0x04000096 RID: 150
		public const int SystemUnavail = -2147483648;

		// Token: 0x04000097 RID: 151
		public const int SystemFailure = 1073741824;

		// Token: 0x04000098 RID: 152
		public const int DuplicateCertReq = 536870912;
	}
}
