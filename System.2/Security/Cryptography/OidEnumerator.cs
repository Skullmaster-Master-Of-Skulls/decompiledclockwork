using System;
using System.Collections;

namespace System.Security.Cryptography
{
	/// <summary>Provides the ability to navigate through an <see cref="T:System.Security.Cryptography.OidCollection" /> object. This class cannot be inherited.</summary>
	// Token: 0x0200045F RID: 1119
	public sealed class OidEnumerator : IEnumerator
	{
		// Token: 0x06002988 RID: 10632 RVA: 0x000BC70E File Offset: 0x000BA90E
		private OidEnumerator()
		{
		}

		// Token: 0x06002989 RID: 10633 RVA: 0x000BC716 File Offset: 0x000BA916
		internal OidEnumerator(OidCollection oids)
		{
			this.m_oids = oids;
			this.m_current = -1;
		}

		/// <summary>Gets the current <see cref="T:System.Security.Cryptography.Oid" /> object in an <see cref="T:System.Security.Cryptography.OidCollection" /> object.</summary>
		/// <returns>The current <see cref="T:System.Security.Cryptography.Oid" /> object in the collection.</returns>
		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x0600298A RID: 10634 RVA: 0x000BC72C File Offset: 0x000BA92C
		public Oid Current
		{
			get
			{
				return this.m_oids[this.m_current];
			}
		}

		/// <summary>Gets the current <see cref="T:System.Security.Cryptography.Oid" /> object in an <see cref="T:System.Security.Cryptography.OidCollection" /> object.</summary>
		/// <returns>The current <see cref="T:System.Security.Cryptography.Oid" /> object.</returns>
		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x0600298B RID: 10635 RVA: 0x000BC73F File Offset: 0x000BA93F
		object IEnumerator.Current
		{
			get
			{
				return this.m_oids[this.m_current];
			}
		}

		/// <summary>Advances to the next <see cref="T:System.Security.Cryptography.Oid" /> object in an <see cref="T:System.Security.Cryptography.OidCollection" /> object.</summary>
		/// <returns>
		///   <see langword="true" />, if the enumerator was successfully advanced to the next element; <see langword="false" />, if the enumerator has passed the end of the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x0600298C RID: 10636 RVA: 0x000BC752 File Offset: 0x000BA952
		public bool MoveNext()
		{
			if (this.m_current == this.m_oids.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		/// <summary>Sets an enumerator to its initial position.</summary>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x0600298D RID: 10637 RVA: 0x000BC77A File Offset: 0x000BA97A
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x04002584 RID: 9604
		private OidCollection m_oids;

		// Token: 0x04002585 RID: 9605
		private int m_current;
	}
}
