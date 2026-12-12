using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cmp;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.Tsp;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities.Date;

namespace Org.BouncyCastle.Tsp
{
	// Token: 0x0200060C RID: 1548
	public class TimeStampResponseGenerator
	{
		// Token: 0x060030CC RID: 12492 RVA: 0x001099B0 File Offset: 0x001089B0
		public TimeStampResponseGenerator(TimeStampTokenGenerator tokenGenerator, IList acceptedAlgorithms)
			: this(tokenGenerator, acceptedAlgorithms, null, null)
		{
		}

		// Token: 0x060030CD RID: 12493 RVA: 0x001099C8 File Offset: 0x001089C8
		public TimeStampResponseGenerator(TimeStampTokenGenerator tokenGenerator, IList acceptedAlgorithms, IList acceptedPolicy)
			: this(tokenGenerator, acceptedAlgorithms, acceptedPolicy, null)
		{
		}

		// Token: 0x060030CE RID: 12494 RVA: 0x001099E0 File Offset: 0x001089E0
		public TimeStampResponseGenerator(TimeStampTokenGenerator tokenGenerator, IList acceptedAlgorithms, IList acceptedPolicies, IList acceptedExtensions)
		{
			this.tokenGenerator = tokenGenerator;
			this.acceptedAlgorithms = acceptedAlgorithms;
			this.acceptedPolicies = acceptedPolicies;
			this.acceptedExtensions = acceptedExtensions;
			this.statusStrings = new Asn1EncodableVector(new Asn1Encodable[0]);
		}

		// Token: 0x060030CF RID: 12495 RVA: 0x00109A24 File Offset: 0x00108A24
		private void AddStatusString(string statusString)
		{
			this.statusStrings.Add(new Asn1Encodable[]
			{
				new DerUtf8String(statusString)
			});
		}

		// Token: 0x060030D0 RID: 12496 RVA: 0x00109A50 File Offset: 0x00108A50
		private void SetFailInfoField(int field)
		{
			this.failInfo |= field;
		}

		// Token: 0x060030D1 RID: 12497 RVA: 0x00109A6C File Offset: 0x00108A6C
		private PkiStatusInfo GetPkiStatusInfo()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				new DerInteger((int)this.status)
			});
			if (this.statusStrings.Count > 0)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new PkiFreeText(new DerSequence(this.statusStrings))
				});
			}
			if (this.failInfo != 0)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new TimeStampResponseGenerator.FailInfo(this.failInfo)
				});
			}
			return new PkiStatusInfo(new DerSequence(asn1EncodableVector));
		}

		// Token: 0x060030D2 RID: 12498 RVA: 0x00109AF4 File Offset: 0x00108AF4
		public TimeStampResponse Generate(TimeStampRequest request, BigInteger serialNumber, DateTime genTime)
		{
			return this.Generate(request, serialNumber, new DateTimeObject(genTime));
		}

		// Token: 0x060030D3 RID: 12499 RVA: 0x00109B10 File Offset: 0x00108B10
		public TimeStampResponse Generate(TimeStampRequest request, BigInteger serialNumber, DateTimeObject genTime)
		{
			TimeStampResp timeStampResp;
			try
			{
				if (genTime == null)
				{
					throw new TspValidationException("The time source is not available.", 512);
				}
				request.Validate(this.acceptedAlgorithms, this.acceptedPolicies, this.acceptedExtensions);
				this.status = PkiStatus.Granted;
				this.AddStatusString("Operation Okay");
				PkiStatusInfo pkiStatusInfo = this.GetPkiStatusInfo();
				ContentInfo instance;
				try
				{
					TimeStampToken timeStampToken = this.tokenGenerator.Generate(request, serialNumber, genTime.Value);
					byte[] encoded = timeStampToken.ToCmsSignedData().GetEncoded();
					instance = ContentInfo.GetInstance(Asn1Object.FromByteArray(encoded));
				}
				catch (IOException ex)
				{
					throw new TspException("Timestamp token received cannot be converted to ContentInfo", ex);
				}
				timeStampResp = new TimeStampResp(pkiStatusInfo, instance);
			}
			catch (TspValidationException ex2)
			{
				this.status = PkiStatus.Rejection;
				this.SetFailInfoField(ex2.FailureCode);
				this.AddStatusString(ex2.Message);
				PkiStatusInfo pkiStatusInfo2 = this.GetPkiStatusInfo();
				timeStampResp = new TimeStampResp(pkiStatusInfo2, null);
			}
			TimeStampResponse timeStampResponse;
			try
			{
				timeStampResponse = new TimeStampResponse(timeStampResp);
			}
			catch (IOException ex3)
			{
				throw new TspException("created badly formatted response!", ex3);
			}
			return timeStampResponse;
		}

		// Token: 0x060030D4 RID: 12500 RVA: 0x00109C48 File Offset: 0x00108C48
		public TimeStampResponse GenerateFailResponse(PkiStatus status, int failInfoField, string statusString)
		{
			this.status = status;
			this.SetFailInfoField(failInfoField);
			if (statusString != null)
			{
				this.AddStatusString(statusString);
			}
			PkiStatusInfo pkiStatusInfo = this.GetPkiStatusInfo();
			TimeStampResp timeStampResp = new TimeStampResp(pkiStatusInfo, null);
			TimeStampResponse timeStampResponse;
			try
			{
				timeStampResponse = new TimeStampResponse(timeStampResp);
			}
			catch (IOException ex)
			{
				throw new TspException("created badly formatted response!", ex);
			}
			return timeStampResponse;
		}

		// Token: 0x04001800 RID: 6144
		private PkiStatus status;

		// Token: 0x04001801 RID: 6145
		private Asn1EncodableVector statusStrings;

		// Token: 0x04001802 RID: 6146
		private int failInfo;

		// Token: 0x04001803 RID: 6147
		private TimeStampTokenGenerator tokenGenerator;

		// Token: 0x04001804 RID: 6148
		private IList acceptedAlgorithms;

		// Token: 0x04001805 RID: 6149
		private IList acceptedPolicies;

		// Token: 0x04001806 RID: 6150
		private IList acceptedExtensions;

		// Token: 0x0200060D RID: 1549
		private class FailInfo : DerBitString
		{
			// Token: 0x060030D5 RID: 12501 RVA: 0x00109CB0 File Offset: 0x00108CB0
			internal FailInfo(int failInfoValue)
				: base(failInfoValue)
			{
			}
		}
	}
}
