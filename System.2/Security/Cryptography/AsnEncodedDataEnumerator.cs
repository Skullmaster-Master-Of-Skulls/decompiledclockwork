using System;
using System.Collections;

namespace System.Security.Cryptography
{
	/// <summary>Provides the ability to navigate through an <see cref="T:System.Security.Cryptography.AsnEncodedDataCollection" /> object. This class cannot be inherited.</summary>
	// Token: 0x0200044E RID: 1102
	public sealed class AsnEncodedDataEnumerator : IEnumerator
	{
		// Token: 0x060028C4 RID: 10436 RVA: 0x000BAA26 File Offset: 0x000B8C26
		private AsnEncodedDataEnumerator()
		{
		}

		// Token: 0x060028C5 RID: 10437 RVA: 0x000BAA2E File Offset: 0x000B8C2E
		internal AsnEncodedDataEnumerator(AsnEncodedDataCollection asnEncodedDatas)
		{
			this.m_asnEncodedDatas = asnEncodedDatas;
			this.m_current = -1;
		}

		/// <summary>Gets the current <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object in an <see cref="T:System.Security.Cryptography.AsnEncodedDataCollection" /> object.</summary>
		/// <returns>The current <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object in the collection.</returns>
		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x060028C6 RID: 10438 RVA: 0x000BAA44 File Offset: 0x000B8C44
		public AsnEncodedData Current
		{
			get
			{
				return this.m_asnEncodedDatas[this.m_current];
			}
		}

		/// <summary>Gets the current <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object in an <see cref="T:System.Security.Cryptography.AsnEncodedDataCollection" /> object.</summary>
		/// <returns>The current <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object.</returns>
		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x060028C7 RID: 10439 RVA: 0x000BAA57 File Offset: 0x000B8C57
		object IEnumerator.Current
		{
			get
			{
				return this.m_asnEncodedDatas[this.m_current];
			}
		}

		/// <summary>Advances to the next <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object in an <see cref="T:System.Security.Cryptography.AsnEncodedDataCollection" /> object.</summary>
		/// <returns>
		///   <see langword="true" />, if the enumerator was successfully advanced to the next element; <see langword="false" />, if the enumerator has passed the end of the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x060028C8 RID: 10440 RVA: 0x000BAA6A File Offset: 0x000B8C6A
		public bool MoveNext()
		{
			if (this.m_current == this.m_asnEncodedDatas.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		/// <summary>Sets an enumerator to its initial position.</summary>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x060028C9 RID: 10441 RVA: 0x000BAA92 File Offset: 0x000B8C92
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x04002268 RID: 8808
		private AsnEncodedDataCollection m_asnEncodedDatas;

		// Token: 0x04002269 RID: 8809
		private int m_current;
	}
}
