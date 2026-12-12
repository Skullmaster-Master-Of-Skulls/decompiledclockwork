using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipientEnumerator" /> class provides enumeration functionality for the <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipientCollection" /> collection. <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipientEnumerator" /> implements the <see cref="T:System.Collections.IEnumerator" /> interface.</summary>
	// Token: 0x0200006D RID: 109
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class CmsRecipientEnumerator : IEnumerator
	{
		// Token: 0x06000435 RID: 1077 RVA: 0x000044A9 File Offset: 0x000026A9
		private CmsRecipientEnumerator()
		{
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x000162E2 File Offset: 0x000144E2
		internal CmsRecipientEnumerator(CmsRecipientCollection recipients)
		{
			this.m_recipients = recipients;
			this.m_current = -1;
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.CmsRecipientEnumerator.Current" /> property retrieves the current <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipient" /> object from the <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipientCollection" /> collection.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipient" /> object that represents the current recipient in the <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipientCollection" /> collection.</returns>
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x000162F8 File Offset: 0x000144F8
		public CmsRecipient Current
		{
			get
			{
				return this.m_recipients[this.m_current];
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.CmsRecipientEnumerator.System#Collections#IEnumerator#Current" /> property retrieves the current <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipient" /> object from the <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipientCollection" /> collection.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipient" /> object that represents the current recipient in the <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipientCollection" /> collection.</returns>
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x000162F8 File Offset: 0x000144F8
		object IEnumerator.Current
		{
			get
			{
				return this.m_recipients[this.m_current];
			}
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.CmsRecipientEnumerator.MoveNext" /> method advances the enumeration to the next <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipient" /> object in the <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipientCollection" /> collection.</summary>
		/// <returns>
		///   <see langword="true" /> if the enumeration successfully moved to the next <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipient" /> object; <see langword="false" /> if the enumeration moved past the last item in the enumeration.</returns>
		// Token: 0x06000439 RID: 1081 RVA: 0x0001630B File Offset: 0x0001450B
		public bool MoveNext()
		{
			if (this.m_current == this.m_recipients.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.CmsRecipientEnumerator.Reset" /> method resets the enumeration to the first <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipient" /> object in the <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipientCollection" /> collection.</summary>
		// Token: 0x0600043A RID: 1082 RVA: 0x00016333 File Offset: 0x00014533
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x040004B2 RID: 1202
		private CmsRecipientCollection m_recipients;

		// Token: 0x040004B3 RID: 1203
		private int m_current;
	}
}
