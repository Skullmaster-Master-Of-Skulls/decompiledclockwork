using System;
using System.Collections;

namespace log4net.Util
{
	/// <summary>
	/// An always empty <see cref="T:System.Collections.IDictionaryEnumerator" />.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A singleton implementation of the <see cref="T:System.Collections.IDictionaryEnumerator" /> over a collection
	/// that is empty and not modifiable.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000108 RID: 264
	public sealed class NullDictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Util.NullDictionaryEnumerator" /> class. 
		/// </summary>
		/// <remarks>
		/// <para>
		/// Uses a private access modifier to enforce the singleton pattern.
		/// </para>
		/// </remarks>
		// Token: 0x06000799 RID: 1945 RVA: 0x00017BDC File Offset: 0x00015DDC
		private NullDictionaryEnumerator()
		{
		}

		/// <summary>
		/// Gets the singleton instance of the <see cref="T:log4net.Util.NullDictionaryEnumerator" />.
		/// </summary>
		/// <returns>The singleton instance of the <see cref="T:log4net.Util.NullDictionaryEnumerator" />.</returns>
		/// <remarks>
		/// <para>
		/// Gets the singleton instance of the <see cref="T:log4net.Util.NullDictionaryEnumerator" />.
		/// </para>
		/// </remarks>
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x00017BE4 File Offset: 0x00015DE4
		public static NullDictionaryEnumerator Instance
		{
			get
			{
				return NullDictionaryEnumerator.s_instance;
			}
		}

		/// <summary>
		/// Gets the current object from the enumerator.
		/// </summary>
		/// <remarks>
		/// Throws an <see cref="T:System.InvalidOperationException" /> because the 
		/// <see cref="T:log4net.Util.NullDictionaryEnumerator" /> never has a current value.
		/// </remarks>
		/// <remarks>
		/// <para>
		/// As the enumerator is over an empty collection its <see cref="P:log4net.Util.NullDictionaryEnumerator.Current" />
		/// value cannot be moved over a valid position, therefore <see cref="P:log4net.Util.NullDictionaryEnumerator.Current" />
		/// will throw an <see cref="T:System.InvalidOperationException" />.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.InvalidOperationException">The collection is empty and <see cref="P:log4net.Util.NullDictionaryEnumerator.Current" /> 
		/// cannot be positioned over a valid location.</exception>
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x00017BEB File Offset: 0x00015DEB
		public object Current
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		/// <summary>
		/// Test if the enumerator can advance, if so advance.
		/// </summary>
		/// <returns><c>false</c> as the <see cref="T:log4net.Util.NullDictionaryEnumerator" /> cannot advance.</returns>
		/// <remarks>
		/// <para>
		/// As the enumerator is over an empty collection its <see cref="P:log4net.Util.NullDictionaryEnumerator.Current" />
		/// value cannot be moved over a valid position, therefore <see cref="M:log4net.Util.NullDictionaryEnumerator.MoveNext" />
		/// will always return <c>false</c>.
		/// </para>
		/// </remarks>
		// Token: 0x0600079C RID: 1948 RVA: 0x00017BF2 File Offset: 0x00015DF2
		public bool MoveNext()
		{
			return false;
		}

		/// <summary>
		/// Resets the enumerator back to the start.
		/// </summary>
		/// <remarks>
		/// <para>
		/// As the enumerator is over an empty collection <see cref="M:log4net.Util.NullDictionaryEnumerator.Reset" /> does nothing.
		/// </para>
		/// </remarks>
		// Token: 0x0600079D RID: 1949 RVA: 0x00017BF5 File Offset: 0x00015DF5
		public void Reset()
		{
		}

		/// <summary>
		/// Gets the current key from the enumerator.
		/// </summary>
		/// <remarks>
		/// Throws an exception because the <see cref="T:log4net.Util.NullDictionaryEnumerator" />
		/// never has a current value.
		/// </remarks>
		/// <remarks>
		/// <para>
		/// As the enumerator is over an empty collection its <see cref="P:log4net.Util.NullDictionaryEnumerator.Current" />
		/// value cannot be moved over a valid position, therefore <see cref="P:log4net.Util.NullDictionaryEnumerator.Key" />
		/// will throw an <see cref="T:System.InvalidOperationException" />.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.InvalidOperationException">The collection is empty and <see cref="P:log4net.Util.NullDictionaryEnumerator.Current" /> 
		/// cannot be positioned over a valid location.</exception>
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x00017BF7 File Offset: 0x00015DF7
		public object Key
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		/// <summary>
		/// Gets the current value from the enumerator.
		/// </summary>
		/// <value>The current value from the enumerator.</value>
		/// <remarks>
		/// Throws an <see cref="T:System.InvalidOperationException" /> because the 
		/// <see cref="T:log4net.Util.NullDictionaryEnumerator" /> never has a current value.
		/// </remarks>
		/// <remarks>
		/// <para>
		/// As the enumerator is over an empty collection its <see cref="P:log4net.Util.NullDictionaryEnumerator.Current" />
		/// value cannot be moved over a valid position, therefore <see cref="P:log4net.Util.NullDictionaryEnumerator.Value" />
		/// will throw an <see cref="T:System.InvalidOperationException" />.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.InvalidOperationException">The collection is empty and <see cref="P:log4net.Util.NullDictionaryEnumerator.Current" /> 
		/// cannot be positioned over a valid location.</exception>
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x00017BFE File Offset: 0x00015DFE
		public object Value
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		/// <summary>
		/// Gets the current entry from the enumerator.
		/// </summary>
		/// <remarks>
		/// Throws an <see cref="T:System.InvalidOperationException" /> because the 
		/// <see cref="T:log4net.Util.NullDictionaryEnumerator" /> never has a current entry.
		/// </remarks>
		/// <remarks>
		/// <para>
		/// As the enumerator is over an empty collection its <see cref="P:log4net.Util.NullDictionaryEnumerator.Current" />
		/// value cannot be moved over a valid position, therefore <see cref="P:log4net.Util.NullDictionaryEnumerator.Entry" />
		/// will throw an <see cref="T:System.InvalidOperationException" />.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.InvalidOperationException">The collection is empty and <see cref="P:log4net.Util.NullDictionaryEnumerator.Current" /> 
		/// cannot be positioned over a valid location.</exception>
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00017C05 File Offset: 0x00015E05
		public DictionaryEntry Entry
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		/// <summary>
		/// The singleton instance of the <see cref="T:log4net.Util.NullDictionaryEnumerator" />.
		/// </summary>
		// Token: 0x040002D3 RID: 723
		private static readonly NullDictionaryEnumerator s_instance = new NullDictionaryEnumerator();
	}
}
