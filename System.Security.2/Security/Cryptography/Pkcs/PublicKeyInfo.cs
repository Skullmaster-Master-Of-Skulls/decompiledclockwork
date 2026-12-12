using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.PublicKeyInfo" /> class represents information associated with a public key.</summary>
	// Token: 0x02000080 RID: 128
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class PublicKeyInfo
	{
		// Token: 0x060004AA RID: 1194 RVA: 0x000044A9 File Offset: 0x000026A9
		private PublicKeyInfo()
		{
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x000177B8 File Offset: 0x000159B8
		[SecurityCritical]
		internal PublicKeyInfo(CAPI.CERT_PUBLIC_KEY_INFO keyInfo)
		{
			this.m_algorithm = new AlgorithmIdentifier(keyInfo);
			this.m_keyValue = new byte[keyInfo.PublicKey.cbData];
			if (this.m_keyValue.Length != 0)
			{
				Marshal.Copy(keyInfo.PublicKey.pbData, this.m_keyValue, 0, this.m_keyValue.Length);
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.PublicKeyInfo.Algorithm" /> property retrieves the algorithm identifier associated with the public key.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.Pkcs.AlgorithmIdentifier" /> object that represents the algorithm.</returns>
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x00017815 File Offset: 0x00015A15
		public AlgorithmIdentifier Algorithm
		{
			get
			{
				return this.m_algorithm;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.PublicKeyInfo.KeyValue" /> property retrieves the value of the encoded public component of the public key pair.</summary>
		/// <returns>An array of byte values  that represents the encoded public component of the public key pair.</returns>
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x0001781D File Offset: 0x00015A1D
		public byte[] KeyValue
		{
			get
			{
				return this.m_keyValue;
			}
		}

		// Token: 0x040004F9 RID: 1273
		private AlgorithmIdentifier m_algorithm;

		// Token: 0x040004FA RID: 1274
		private byte[] m_keyValue;
	}
}
