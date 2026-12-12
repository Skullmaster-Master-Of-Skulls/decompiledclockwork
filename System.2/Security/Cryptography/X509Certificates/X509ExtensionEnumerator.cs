using System;
using System.Collections;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Supports a simple iteration over a <see cref="T:System.Security.Cryptography.X509Certificates.X509ExtensionCollection" />. This class cannot be inherited.</summary>
	// Token: 0x0200047B RID: 1147
	public sealed class X509ExtensionEnumerator : IEnumerator
	{
		// Token: 0x06002A7C RID: 10876 RVA: 0x000C1BFA File Offset: 0x000BFDFA
		private X509ExtensionEnumerator()
		{
		}

		// Token: 0x06002A7D RID: 10877 RVA: 0x000C1C02 File Offset: 0x000BFE02
		internal X509ExtensionEnumerator(X509ExtensionCollection extensions)
		{
			this.m_extensions = extensions;
			this.m_current = -1;
		}

		/// <summary>Gets the current element in the <see cref="T:System.Security.Cryptography.X509Certificates.X509ExtensionCollection" />.</summary>
		/// <returns>The current element in the <see cref="T:System.Security.Cryptography.X509Certificates.X509ExtensionCollection" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06002A7E RID: 10878 RVA: 0x000C1C18 File Offset: 0x000BFE18
		public X509Extension Current
		{
			get
			{
				return this.m_extensions[this.m_current];
			}
		}

		/// <summary>Gets an object from a collection.</summary>
		/// <returns>The current element in the <see cref="T:System.Security.Cryptography.X509Certificates.X509ExtensionCollection" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06002A7F RID: 10879 RVA: 0x000C1C2B File Offset: 0x000BFE2B
		object IEnumerator.Current
		{
			get
			{
				return this.m_extensions[this.m_current];
			}
		}

		/// <summary>Advances the enumerator to the next element in the <see cref="T:System.Security.Cryptography.X509Certificates.X509ExtensionCollection" />.</summary>
		/// <returns>
		///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x06002A80 RID: 10880 RVA: 0x000C1C3E File Offset: 0x000BFE3E
		public bool MoveNext()
		{
			if (this.m_current == this.m_extensions.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		/// <summary>Sets the enumerator to its initial position, which is before the first element in the <see cref="T:System.Security.Cryptography.X509Certificates.X509ExtensionCollection" />.</summary>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x06002A81 RID: 10881 RVA: 0x000C1C66 File Offset: 0x000BFE66
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x04002628 RID: 9768
		private X509ExtensionCollection m_extensions;

		// Token: 0x04002629 RID: 9769
		private int m_current;
	}
}
