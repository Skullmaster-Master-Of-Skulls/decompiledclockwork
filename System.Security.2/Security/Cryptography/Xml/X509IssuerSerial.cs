using System;
using System.Security.Permissions;

namespace System.Security.Cryptography.Xml
{
	/// <summary>Represents the &lt;<see langword="X509IssuerSerial" />&gt; element of an XML digital signature.</summary>
	// Token: 0x0200004B RID: 75
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public struct X509IssuerSerial
	{
		// Token: 0x06000256 RID: 598 RVA: 0x0000A49C File Offset: 0x0000869C
		internal X509IssuerSerial(string issuerName, string serialNumber)
		{
			if (issuerName == null || issuerName.Length == 0)
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Arg_EmptyOrNullString"), "issuerName");
			}
			if (serialNumber == null || serialNumber.Length == 0)
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Arg_EmptyOrNullString"), "serialNumber");
			}
			this.issuerName = issuerName;
			this.serialNumber = serialNumber;
		}

		/// <summary>Gets or sets an X.509 certificate issuer's distinguished name.</summary>
		/// <returns>An X.509 certificate issuer's distinguished name.</returns>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000A4F7 File Offset: 0x000086F7
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0000A4FF File Offset: 0x000086FF
		public string IssuerName
		{
			get
			{
				return this.issuerName;
			}
			set
			{
				this.issuerName = value;
			}
		}

		/// <summary>Gets or sets an X.509 certificate issuer's serial number.</summary>
		/// <returns>An X.509 certificate issuer's serial number.</returns>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000A508 File Offset: 0x00008708
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0000A510 File Offset: 0x00008710
		public string SerialNumber
		{
			get
			{
				return this.serialNumber;
			}
			set
			{
				this.serialNumber = value;
			}
		}

		// Token: 0x040003EE RID: 1006
		private string issuerName;

		// Token: 0x040003EF RID: 1007
		private string serialNumber;
	}
}
