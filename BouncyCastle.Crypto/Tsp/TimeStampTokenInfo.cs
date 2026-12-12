using System;
using Org.BouncyCastle.Asn1.Tsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Tsp
{
	// Token: 0x02000611 RID: 1553
	public class TimeStampTokenInfo
	{
		// Token: 0x060030F2 RID: 12530 RVA: 0x0010A610 File Offset: 0x00109610
		public TimeStampTokenInfo(TstInfo tstInfo)
		{
			this.tstInfo = tstInfo;
			try
			{
				this.genTime = tstInfo.GenTime.ToDateTime();
			}
			catch (Exception ex)
			{
				throw new TspException("unable to parse genTime field: " + ex.Message);
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x060030F3 RID: 12531 RVA: 0x0010A670 File Offset: 0x00109670
		public bool IsOrdered
		{
			get
			{
				return this.tstInfo.Ordering.IsTrue;
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x060030F4 RID: 12532 RVA: 0x0010A690 File Offset: 0x00109690
		public Accuracy Accuracy
		{
			get
			{
				return this.tstInfo.Accuracy;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x060030F5 RID: 12533 RVA: 0x0010A6A8 File Offset: 0x001096A8
		public DateTime GenTime
		{
			get
			{
				return this.genTime;
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x060030F6 RID: 12534 RVA: 0x0010A6BC File Offset: 0x001096BC
		public GenTimeAccuracy GenTimeAccuracy
		{
			get
			{
				if (this.Accuracy != null)
				{
					return new GenTimeAccuracy(this.Accuracy);
				}
				return null;
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x060030F7 RID: 12535 RVA: 0x0010A6E0 File Offset: 0x001096E0
		public string Policy
		{
			get
			{
				return this.tstInfo.Policy.Id;
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x060030F8 RID: 12536 RVA: 0x0010A700 File Offset: 0x00109700
		public BigInteger SerialNumber
		{
			get
			{
				return this.tstInfo.SerialNumber.Value;
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x060030F9 RID: 12537 RVA: 0x0010A720 File Offset: 0x00109720
		public GeneralName Tsa
		{
			get
			{
				return this.tstInfo.Tsa;
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x060030FA RID: 12538 RVA: 0x0010A738 File Offset: 0x00109738
		public BigInteger Nonce
		{
			get
			{
				if (this.tstInfo.Nonce != null)
				{
					return this.tstInfo.Nonce.Value;
				}
				return null;
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x060030FB RID: 12539 RVA: 0x0010A764 File Offset: 0x00109764
		public AlgorithmIdentifier HashAlgorithm
		{
			get
			{
				return this.tstInfo.MessageImprint.HashAlgorithm;
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x060030FC RID: 12540 RVA: 0x0010A784 File Offset: 0x00109784
		public string MessageImprintAlgOid
		{
			get
			{
				return this.tstInfo.MessageImprint.HashAlgorithm.Algorithm.Id;
			}
		}

		// Token: 0x060030FD RID: 12541 RVA: 0x0010A7AC File Offset: 0x001097AC
		public byte[] GetMessageImprintDigest()
		{
			return this.tstInfo.MessageImprint.GetHashedMessage();
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x0010A7CC File Offset: 0x001097CC
		public byte[] GetEncoded()
		{
			return this.tstInfo.GetEncoded();
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x060030FF RID: 12543 RVA: 0x0010A7E4 File Offset: 0x001097E4
		public TstInfo TstInfo
		{
			get
			{
				return this.tstInfo;
			}
		}

		// Token: 0x0400181A RID: 6170
		private TstInfo tstInfo;

		// Token: 0x0400181B RID: 6171
		private DateTime genTime;
	}
}
