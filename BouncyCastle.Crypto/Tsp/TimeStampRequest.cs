using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Tsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Tsp
{
	// Token: 0x02000609 RID: 1545
	public class TimeStampRequest : X509ExtensionBase
	{
		// Token: 0x060030A6 RID: 12454 RVA: 0x0010917C File Offset: 0x0010817C
		public TimeStampRequest(TimeStampReq req)
		{
			this.req = req;
			this.extensions = req.Extensions;
		}

		// Token: 0x060030A7 RID: 12455 RVA: 0x001091A4 File Offset: 0x001081A4
		public TimeStampRequest(byte[] req)
			: this(new Asn1InputStream(req))
		{
		}

		// Token: 0x060030A8 RID: 12456 RVA: 0x001091C0 File Offset: 0x001081C0
		public TimeStampRequest(Stream input)
			: this(new Asn1InputStream(input))
		{
		}

		// Token: 0x060030A9 RID: 12457 RVA: 0x001091DC File Offset: 0x001081DC
		private TimeStampRequest(Asn1InputStream str)
		{
			try
			{
				this.req = TimeStampReq.GetInstance(str.ReadObject());
			}
			catch (InvalidCastException ex)
			{
				throw new IOException("malformed request: " + ex);
			}
			catch (ArgumentException ex2)
			{
				throw new IOException("malformed request: " + ex2);
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x060030AA RID: 12458 RVA: 0x0010925C File Offset: 0x0010825C
		public int Version
		{
			get
			{
				return this.req.Version.Value.IntValue;
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x060030AB RID: 12459 RVA: 0x00109280 File Offset: 0x00108280
		public string MessageImprintAlgOid
		{
			get
			{
				return this.req.MessageImprint.HashAlgorithm.Algorithm.Id;
			}
		}

		// Token: 0x060030AC RID: 12460 RVA: 0x001092A8 File Offset: 0x001082A8
		public byte[] GetMessageImprintDigest()
		{
			return this.req.MessageImprint.GetHashedMessage();
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x060030AD RID: 12461 RVA: 0x001092C8 File Offset: 0x001082C8
		public string ReqPolicy
		{
			get
			{
				if (this.req.ReqPolicy != null)
				{
					return this.req.ReqPolicy.Id;
				}
				return null;
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x060030AE RID: 12462 RVA: 0x001092F4 File Offset: 0x001082F4
		public BigInteger Nonce
		{
			get
			{
				if (this.req.Nonce != null)
				{
					return this.req.Nonce.Value;
				}
				return null;
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x060030AF RID: 12463 RVA: 0x00109320 File Offset: 0x00108320
		public bool CertReq
		{
			get
			{
				return this.req.CertReq != null && this.req.CertReq.IsTrue;
			}
		}

		// Token: 0x060030B0 RID: 12464 RVA: 0x0010934C File Offset: 0x0010834C
		public void Validate(IList algorithms, IList policies, IList extensions)
		{
			if (!algorithms.Contains(this.MessageImprintAlgOid))
			{
				throw new TspValidationException("request contains unknown algorithm.", 128);
			}
			if (policies != null && this.ReqPolicy != null && !policies.Contains(this.ReqPolicy))
			{
				throw new TspValidationException("request contains unknown policy.", 256);
			}
			if (this.Extensions != null && extensions != null)
			{
				foreach (object obj in this.Extensions.ExtensionOids)
				{
					DerObjectIdentifier derObjectIdentifier = (DerObjectIdentifier)obj;
					if (!extensions.Contains(derObjectIdentifier.Id))
					{
						throw new TspValidationException("request contains unknown extension.", 8388608);
					}
				}
			}
			int digestLength = TspUtil.GetDigestLength(this.MessageImprintAlgOid);
			if (digestLength != this.GetMessageImprintDigest().Length)
			{
				throw new TspValidationException("imprint digest the wrong length.", 4);
			}
		}

		// Token: 0x060030B1 RID: 12465 RVA: 0x00109444 File Offset: 0x00108444
		public byte[] GetEncoded()
		{
			return this.req.GetEncoded();
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x060030B2 RID: 12466 RVA: 0x0010945C File Offset: 0x0010845C
		internal X509Extensions Extensions
		{
			get
			{
				return this.req.Extensions;
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x060030B3 RID: 12467 RVA: 0x00109474 File Offset: 0x00108474
		public virtual bool HasExtensions
		{
			get
			{
				return this.extensions != null;
			}
		}

		// Token: 0x060030B4 RID: 12468 RVA: 0x00109490 File Offset: 0x00108490
		public virtual X509Extension GetExtension(DerObjectIdentifier oid)
		{
			if (this.extensions != null)
			{
				return this.extensions.GetExtension(oid);
			}
			return null;
		}

		// Token: 0x060030B5 RID: 12469 RVA: 0x001094B4 File Offset: 0x001084B4
		public virtual IList GetExtensionOids()
		{
			return TspUtil.GetExtensionOids(this.extensions);
		}

		// Token: 0x060030B6 RID: 12470 RVA: 0x001094CC File Offset: 0x001084CC
		protected override X509Extensions GetX509Extensions()
		{
			return this.Extensions;
		}

		// Token: 0x040017F8 RID: 6136
		private TimeStampReq req;

		// Token: 0x040017F9 RID: 6137
		private X509Extensions extensions;
	}
}
