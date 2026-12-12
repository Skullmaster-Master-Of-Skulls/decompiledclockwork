using System;
using System.IO;
using System.Text;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cmp;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.Tsp;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Tsp
{
	// Token: 0x0200060B RID: 1547
	public class TimeStampResponse
	{
		// Token: 0x060030C2 RID: 12482 RVA: 0x001096BC File Offset: 0x001086BC
		public TimeStampResponse(TimeStampResp resp)
		{
			this.resp = resp;
			if (resp.TimeStampToken != null)
			{
				this.timeStampToken = new TimeStampToken(resp.TimeStampToken);
			}
		}

		// Token: 0x060030C3 RID: 12483 RVA: 0x001096F0 File Offset: 0x001086F0
		public TimeStampResponse(byte[] resp)
			: this(TimeStampResponse.readTimeStampResp(new Asn1InputStream(resp)))
		{
		}

		// Token: 0x060030C4 RID: 12484 RVA: 0x00109710 File Offset: 0x00108710
		public TimeStampResponse(Stream input)
			: this(TimeStampResponse.readTimeStampResp(new Asn1InputStream(input)))
		{
		}

		// Token: 0x060030C5 RID: 12485 RVA: 0x00109730 File Offset: 0x00108730
		private static TimeStampResp readTimeStampResp(Asn1InputStream input)
		{
			TimeStampResp instance;
			try
			{
				instance = TimeStampResp.GetInstance(input.ReadObject());
			}
			catch (ArgumentException ex)
			{
				throw new TspException("malformed timestamp response: " + ex, ex);
			}
			catch (InvalidCastException ex2)
			{
				throw new TspException("malformed timestamp response: " + ex2, ex2);
			}
			return instance;
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x060030C6 RID: 12486 RVA: 0x001097A8 File Offset: 0x001087A8
		public int Status
		{
			get
			{
				return this.resp.Status.Status.IntValue;
			}
		}

		// Token: 0x060030C7 RID: 12487 RVA: 0x001097CC File Offset: 0x001087CC
		public string GetStatusString()
		{
			if (this.resp.Status.StatusString == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			PkiFreeText statusString = this.resp.Status.StatusString;
			for (int num = 0; num != statusString.Count; num++)
			{
				stringBuilder.Append(statusString[num].GetString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060030C8 RID: 12488 RVA: 0x00109830 File Offset: 0x00108830
		public PkiFailureInfo GetFailInfo()
		{
			if (this.resp.Status.FailInfo == null)
			{
				return null;
			}
			return new PkiFailureInfo(this.resp.Status.FailInfo);
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x060030C9 RID: 12489 RVA: 0x00109868 File Offset: 0x00108868
		public TimeStampToken TimeStampToken
		{
			get
			{
				return this.timeStampToken;
			}
		}

		// Token: 0x060030CA RID: 12490 RVA: 0x0010987C File Offset: 0x0010887C
		public void Validate(TimeStampRequest request)
		{
			TimeStampToken timeStampToken = this.TimeStampToken;
			if (timeStampToken != null)
			{
				TimeStampTokenInfo timeStampInfo = timeStampToken.TimeStampInfo;
				if (request.Nonce != null && !request.Nonce.Equals(timeStampInfo.Nonce))
				{
					throw new TspValidationException("response contains wrong nonce value.");
				}
				if (this.Status != 0 && this.Status != 1)
				{
					throw new TspValidationException("time stamp token found in failed request.");
				}
				if (!Arrays.ConstantTimeAreEqual(request.GetMessageImprintDigest(), timeStampInfo.GetMessageImprintDigest()))
				{
					throw new TspValidationException("response for different message imprint digest.");
				}
				if (!timeStampInfo.MessageImprintAlgOid.Equals(request.MessageImprintAlgOid))
				{
					throw new TspValidationException("response for different message imprint algorithm.");
				}
				Org.BouncyCastle.Asn1.Cms.Attribute attribute = timeStampToken.SignedAttributes[PkcsObjectIdentifiers.IdAASigningCertificate];
				Org.BouncyCastle.Asn1.Cms.Attribute attribute2 = timeStampToken.SignedAttributes[PkcsObjectIdentifiers.IdAASigningCertificateV2];
				if (attribute == null && attribute2 == null)
				{
					throw new TspValidationException("no signing certificate attribute present.");
				}
				if (attribute != null)
				{
				}
				if (request.ReqPolicy != null && !request.ReqPolicy.Equals(timeStampInfo.Policy))
				{
					throw new TspValidationException("TSA policy wrong for request.");
				}
			}
			else if (this.Status == 0 || this.Status == 1)
			{
				throw new TspValidationException("no time stamp token found and one expected.");
			}
		}

		// Token: 0x060030CB RID: 12491 RVA: 0x00109998 File Offset: 0x00108998
		public byte[] GetEncoded()
		{
			return this.resp.GetEncoded();
		}

		// Token: 0x040017FE RID: 6142
		private TimeStampResp resp;

		// Token: 0x040017FF RID: 6143
		private TimeStampToken timeStampToken;
	}
}
