using System;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Provides a simple structure for storing X509 chain status and error information.</summary>
	// Token: 0x0200046A RID: 1130
	public struct X509ChainStatus
	{
		/// <summary>Specifies the status of the X509 chain.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainStatusFlags" /> value.</returns>
		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06002A09 RID: 10761 RVA: 0x000BFFA3 File Offset: 0x000BE1A3
		// (set) Token: 0x06002A0A RID: 10762 RVA: 0x000BFFAB File Offset: 0x000BE1AB
		public X509ChainStatusFlags Status
		{
			get
			{
				return this.m_status;
			}
			set
			{
				this.m_status = value;
			}
		}

		/// <summary>Specifies a description of the <see cref="P:System.Security.Cryptography.X509Certificates.X509Chain.ChainStatus" /> value.</summary>
		/// <returns>A localizable string.</returns>
		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x06002A0B RID: 10763 RVA: 0x000BFFB4 File Offset: 0x000BE1B4
		// (set) Token: 0x06002A0C RID: 10764 RVA: 0x000BFFCA File Offset: 0x000BE1CA
		public string StatusInformation
		{
			get
			{
				if (this.m_statusInformation == null)
				{
					return string.Empty;
				}
				return this.m_statusInformation;
			}
			set
			{
				this.m_statusInformation = value;
			}
		}

		// Token: 0x040025DE RID: 9694
		private X509ChainStatusFlags m_status;

		// Token: 0x040025DF RID: 9695
		private string m_statusInformation;
	}
}
