using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002FC RID: 764
	internal class SystemMulticastIPAddressInformation : MulticastIPAddressInformation
	{
		// Token: 0x06001AF9 RID: 6905 RVA: 0x0008116D File Offset: 0x0007F36D
		private SystemMulticastIPAddressInformation()
		{
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x00081175 File Offset: 0x0007F375
		public SystemMulticastIPAddressInformation(SystemIPAddressInformation addressInfo)
		{
			this.innerInfo = addressInfo;
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001AFB RID: 6907 RVA: 0x00081184 File Offset: 0x0007F384
		public override IPAddress Address
		{
			get
			{
				return this.innerInfo.Address;
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001AFC RID: 6908 RVA: 0x00081191 File Offset: 0x0007F391
		public override bool IsTransient
		{
			get
			{
				return this.innerInfo.IsTransient;
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001AFD RID: 6909 RVA: 0x0008119E File Offset: 0x0007F39E
		public override bool IsDnsEligible
		{
			get
			{
				return this.innerInfo.IsDnsEligible;
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001AFE RID: 6910 RVA: 0x000811AB File Offset: 0x0007F3AB
		public override PrefixOrigin PrefixOrigin
		{
			get
			{
				return PrefixOrigin.Other;
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001AFF RID: 6911 RVA: 0x000811AE File Offset: 0x0007F3AE
		public override SuffixOrigin SuffixOrigin
		{
			get
			{
				return SuffixOrigin.Other;
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001B00 RID: 6912 RVA: 0x000811B1 File Offset: 0x0007F3B1
		public override DuplicateAddressDetectionState DuplicateAddressDetectionState
		{
			get
			{
				return DuplicateAddressDetectionState.Invalid;
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001B01 RID: 6913 RVA: 0x000811B4 File Offset: 0x0007F3B4
		public override long AddressValidLifetime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001B02 RID: 6914 RVA: 0x000811B8 File Offset: 0x0007F3B8
		public override long AddressPreferredLifetime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06001B03 RID: 6915 RVA: 0x000811BC File Offset: 0x0007F3BC
		public override long DhcpLeaseLifetime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x06001B04 RID: 6916 RVA: 0x000811C0 File Offset: 0x0007F3C0
		internal static MulticastIPAddressInformationCollection ToMulticastIpAddressInformationCollection(IPAddressInformationCollection addresses)
		{
			MulticastIPAddressInformationCollection multicastIPAddressInformationCollection = new MulticastIPAddressInformationCollection();
			foreach (IPAddressInformation ipaddressInformation in addresses)
			{
				multicastIPAddressInformationCollection.InternalAdd(new SystemMulticastIPAddressInformation((SystemIPAddressInformation)ipaddressInformation));
			}
			return multicastIPAddressInformationCollection;
		}

		// Token: 0x04001AAD RID: 6829
		private SystemIPAddressInformation innerInfo;
	}
}
