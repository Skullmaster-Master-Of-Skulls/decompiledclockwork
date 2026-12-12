using System;
using System.Collections;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Supports a simple iteration over an <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElementCollection" />. This class cannot be inherited.</summary>
	// Token: 0x0200046E RID: 1134
	public sealed class X509ChainElementEnumerator : IEnumerator
	{
		// Token: 0x06002A2E RID: 10798 RVA: 0x000C0B86 File Offset: 0x000BED86
		private X509ChainElementEnumerator()
		{
		}

		// Token: 0x06002A2F RID: 10799 RVA: 0x000C0B8E File Offset: 0x000BED8E
		internal X509ChainElementEnumerator(X509ChainElementCollection chainElements)
		{
			this.m_chainElements = chainElements;
			this.m_current = -1;
		}

		/// <summary>Gets the current element in the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElementCollection" />.</summary>
		/// <returns>The current element in the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElementCollection" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06002A30 RID: 10800 RVA: 0x000C0BA4 File Offset: 0x000BEDA4
		public X509ChainElement Current
		{
			get
			{
				return this.m_chainElements[this.m_current];
			}
		}

		/// <summary>Gets the current element in the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElementCollection" />.</summary>
		/// <returns>The current element in the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElementCollection" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06002A31 RID: 10801 RVA: 0x000C0BB7 File Offset: 0x000BEDB7
		object IEnumerator.Current
		{
			get
			{
				return this.m_chainElements[this.m_current];
			}
		}

		/// <summary>Advances the enumerator to the next element in the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElementCollection" />.</summary>
		/// <returns>
		///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x06002A32 RID: 10802 RVA: 0x000C0BCA File Offset: 0x000BEDCA
		public bool MoveNext()
		{
			if (this.m_current == this.m_chainElements.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		/// <summary>Sets the enumerator to its initial position, which is before the first element in the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElementCollection" />.</summary>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x06002A33 RID: 10803 RVA: 0x000C0BF2 File Offset: 0x000BEDF2
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x040025EC RID: 9708
		private X509ChainElementCollection m_chainElements;

		// Token: 0x040025ED RID: 9709
		private int m_current;
	}
}
