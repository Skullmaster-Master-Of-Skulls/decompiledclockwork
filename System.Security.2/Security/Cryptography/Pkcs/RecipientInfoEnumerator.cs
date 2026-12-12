using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoEnumerator" /> class provides enumeration functionality for the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection. <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoEnumerator" /> implements the <see cref="T:System.Collections.IEnumerator" /> interface.</summary>
	// Token: 0x0200007B RID: 123
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class RecipientInfoEnumerator : IEnumerator
	{
		// Token: 0x0600049B RID: 1179 RVA: 0x000044A9 File Offset: 0x000026A9
		private RecipientInfoEnumerator()
		{
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0001735A File Offset: 0x0001555A
		internal RecipientInfoEnumerator(RecipientInfoCollection RecipientInfos)
		{
			this.m_recipientInfos = RecipientInfos;
			this.m_current = -1;
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.RecipientInfoEnumerator.Current" /> property retrieves the current <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> object from the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> object that represents the current recipient information structure in the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection.</returns>
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x00017370 File Offset: 0x00015570
		public RecipientInfo Current
		{
			get
			{
				return this.m_recipientInfos[this.m_current];
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.RecipientInfoEnumerator.System#Collections#IEnumerator#Current" /> property retrieves the current <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> object from the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> object that represents the current recipient information structure in the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection.</returns>
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x00017370 File Offset: 0x00015570
		object IEnumerator.Current
		{
			get
			{
				return this.m_recipientInfos[this.m_current];
			}
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.RecipientInfoEnumerator.MoveNext" /> method advances the enumeration to the next <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> object in the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection.</summary>
		/// <returns>This method returns a bool that specifies whether the enumeration successfully advanced. If the enumeration successfully moved to the next <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> object, the method returns <see langword="true" />. If the enumeration moved past the last item in the enumeration, it returns <see langword="false" />.</returns>
		// Token: 0x0600049F RID: 1183 RVA: 0x00017383 File Offset: 0x00015583
		public bool MoveNext()
		{
			if (this.m_current == this.m_recipientInfos.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.RecipientInfoEnumerator.Reset" /> method resets the enumeration to the first <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> object in the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection.</summary>
		// Token: 0x060004A0 RID: 1184 RVA: 0x000173AB File Offset: 0x000155AB
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x040004E7 RID: 1255
		private RecipientInfoCollection m_recipientInfos;

		// Token: 0x040004E8 RID: 1256
		private int m_current;
	}
}
