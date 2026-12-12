using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Represents an element of an X.509 chain.</summary>
	// Token: 0x0200046C RID: 1132
	public class X509ChainElement
	{
		// Token: 0x06002A1F RID: 10783 RVA: 0x000C08D6 File Offset: 0x000BEAD6
		private X509ChainElement()
		{
		}

		// Token: 0x06002A20 RID: 10784 RVA: 0x000C08E0 File Offset: 0x000BEAE0
		internal unsafe X509ChainElement(IntPtr pChainElement)
		{
			CAPIBase.CERT_CHAIN_ELEMENT cert_CHAIN_ELEMENT = new CAPIBase.CERT_CHAIN_ELEMENT(Marshal.SizeOf(typeof(CAPIBase.CERT_CHAIN_ELEMENT)));
			uint num = (uint)Marshal.ReadInt32(pChainElement);
			if ((ulong)num > (ulong)((long)Marshal.SizeOf(cert_CHAIN_ELEMENT)))
			{
				num = (uint)Marshal.SizeOf(cert_CHAIN_ELEMENT);
			}
			X509Utils.memcpy(pChainElement, new IntPtr((void*)(&cert_CHAIN_ELEMENT)), num);
			this.m_certificate = new X509Certificate2(cert_CHAIN_ELEMENT.pCertContext);
			if (cert_CHAIN_ELEMENT.pwszExtendedErrorInfo == IntPtr.Zero)
			{
				this.m_description = string.Empty;
			}
			else
			{
				this.m_description = Marshal.PtrToStringUni(cert_CHAIN_ELEMENT.pwszExtendedErrorInfo);
			}
			if (cert_CHAIN_ELEMENT.dwErrorStatus == 0U)
			{
				this.m_chainStatus = new X509ChainStatus[0];
				return;
			}
			this.m_chainStatus = X509Chain.GetChainStatusInformation(cert_CHAIN_ELEMENT.dwErrorStatus);
		}

		/// <summary>Gets the X.509 certificate at a particular chain element.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> object.</returns>
		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06002A21 RID: 10785 RVA: 0x000C09A2 File Offset: 0x000BEBA2
		public X509Certificate2 Certificate
		{
			get
			{
				return this.m_certificate;
			}
		}

		/// <summary>Gets the error status of the current X.509 certificate in a chain.</summary>
		/// <returns>An array of <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainStatus" /> objects.</returns>
		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06002A22 RID: 10786 RVA: 0x000C09AA File Offset: 0x000BEBAA
		public X509ChainStatus[] ChainElementStatus
		{
			get
			{
				return this.m_chainStatus;
			}
		}

		/// <summary>Gets additional error information from an unmanaged certificate chain structure.</summary>
		/// <returns>A string representing the <see langword="pwszExtendedErrorInfo" /> member of the unmanaged <see langword="CERT_CHAIN_ELEMENT" /> structure in the Crypto API.</returns>
		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06002A23 RID: 10787 RVA: 0x000C09B2 File Offset: 0x000BEBB2
		public string Information
		{
			get
			{
				return this.m_description;
			}
		}

		// Token: 0x040025E8 RID: 9704
		private X509Certificate2 m_certificate;

		// Token: 0x040025E9 RID: 9705
		private X509ChainStatus[] m_chainStatus;

		// Token: 0x040025EA RID: 9706
		private string m_description;
	}
}
