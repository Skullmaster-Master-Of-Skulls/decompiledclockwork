using System;

namespace System.Collections.Specialized
{
	/// <summary>Supports a simple iteration over a <see cref="T:System.Collections.Specialized.StringCollection" />.</summary>
	// Token: 0x020003B5 RID: 949
	public class StringEnumerator
	{
		// Token: 0x060023B8 RID: 9144 RVA: 0x000A8658 File Offset: 0x000A6858
		internal StringEnumerator(StringCollection mappings)
		{
			this.temp = mappings;
			this.baseEnumerator = this.temp.GetEnumerator();
		}

		/// <summary>Gets the current element in the collection.</summary>
		/// <returns>The current element in the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x060023B9 RID: 9145 RVA: 0x000A8678 File Offset: 0x000A6878
		public string Current
		{
			get
			{
				return (string)this.baseEnumerator.Current;
			}
		}

		/// <summary>Advances the enumerator to the next element of the collection.</summary>
		/// <returns>
		///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x060023BA RID: 9146 RVA: 0x000A868A File Offset: 0x000A688A
		public bool MoveNext()
		{
			return this.baseEnumerator.MoveNext();
		}

		/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection.</summary>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x060023BB RID: 9147 RVA: 0x000A8697 File Offset: 0x000A6897
		public void Reset()
		{
			this.baseEnumerator.Reset();
		}

		// Token: 0x04001FD8 RID: 8152
		private IEnumerator baseEnumerator;

		// Token: 0x04001FD9 RID: 8153
		private IEnumerable temp;
	}
}
