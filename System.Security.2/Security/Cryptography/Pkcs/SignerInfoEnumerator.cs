using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoEnumerator" /> class provides enumeration functionality for the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection. <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoEnumerator" /> implements the <see cref="T:System.Collections.IEnumerator" /> interface.</summary>
	// Token: 0x02000088 RID: 136
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class SignerInfoEnumerator : IEnumerator
	{
		// Token: 0x0600052D RID: 1325 RVA: 0x000044A9 File Offset: 0x000026A9
		private SignerInfoEnumerator()
		{
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001B45A File Offset: 0x0001965A
		internal SignerInfoEnumerator(SignerInfoCollection signerInfos)
		{
			this.m_signerInfos = signerInfos;
			this.m_current = -1;
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.SignerInfoEnumerator.Current" /> property retrieves the current <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> object from the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> object that represents the current signer information structure in the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection.</returns>
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x0001B470 File Offset: 0x00019670
		public SignerInfo Current
		{
			get
			{
				return this.m_signerInfos[this.m_current];
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.SignerInfoEnumerator.System#Collections#IEnumerator#Current" /> property retrieves the current <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> object from the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> object that represents the current signer information structure in the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection.</returns>
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0001B470 File Offset: 0x00019670
		object IEnumerator.Current
		{
			get
			{
				return this.m_signerInfos[this.m_current];
			}
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.SignerInfoEnumerator.MoveNext" /> method advances the enumeration to the next   <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> object in the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection.</summary>
		/// <returns>This method returns a bool value that specifies whether the enumeration successfully advanced. If the enumeration successfully moved to the next <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> object, the method returns <see langword="true" />. If the enumeration moved past the last item in the enumeration, it returns <see langword="false" />.</returns>
		// Token: 0x06000531 RID: 1329 RVA: 0x0001B483 File Offset: 0x00019683
		public bool MoveNext()
		{
			if (this.m_current == this.m_signerInfos.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.SignerInfoEnumerator.Reset" /> method resets the enumeration to the first <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> object in the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection.</summary>
		// Token: 0x06000532 RID: 1330 RVA: 0x0001B4AB File Offset: 0x000196AB
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x04000514 RID: 1300
		private SignerInfoCollection m_signerInfos;

		// Token: 0x04000515 RID: 1301
		private int m_current;
	}
}
