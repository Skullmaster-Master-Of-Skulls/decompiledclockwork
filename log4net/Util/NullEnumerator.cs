using System;
using System.Collections;

namespace log4net.Util
{
	/// <summary>
	/// An always empty <see cref="T:System.Collections.IEnumerator" />.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A singleton implementation of the <see cref="T:System.Collections.IEnumerator" /> over a collection
	/// that is empty and not modifiable.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000109 RID: 265
	public sealed class NullEnumerator : IEnumerator
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Util.NullEnumerator" /> class. 
		/// </summary>
		/// <remarks>
		/// <para>
		/// Uses a private access modifier to enforce the singleton pattern.
		/// </para>
		/// </remarks>
		// Token: 0x060007A2 RID: 1954 RVA: 0x00017C18 File Offset: 0x00015E18
		private NullEnumerator()
		{
		}

		/// <summary>
		/// Get the singleton instance of the <see cref="T:log4net.Util.NullEnumerator" />.
		/// </summary>
		/// <returns>The singleton instance of the <see cref="T:log4net.Util.NullEnumerator" />.</returns>
		/// <remarks>
		/// <para>
		/// Gets the singleton instance of the <see cref="T:log4net.Util.NullEnumerator" />.
		/// </para>
		/// </remarks>
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x00017C20 File Offset: 0x00015E20
		public static NullEnumerator Instance
		{
			get
			{
				return NullEnumerator.s_instance;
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
		/// As the enumerator is over an empty collection its <see cref="P:log4net.Util.NullEnumerator.Current" />
		/// value cannot be moved over a valid position, therefore <see cref="P:log4net.Util.NullEnumerator.Current" />
		/// will throw an <see cref="T:System.InvalidOperationException" />.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.InvalidOperationException">The collection is empty and <see cref="P:log4net.Util.NullEnumerator.Current" /> 
		/// cannot be positioned over a valid location.</exception>
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x00017C27 File Offset: 0x00015E27
		public object Current
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		/// <summary>
		/// Test if the enumerator can advance, if so advance
		/// </summary>
		/// <returns><c>false</c> as the <see cref="T:log4net.Util.NullEnumerator" /> cannot advance.</returns>
		/// <remarks>
		/// <para>
		/// As the enumerator is over an empty collection its <see cref="P:log4net.Util.NullEnumerator.Current" />
		/// value cannot be moved over a valid position, therefore <see cref="M:log4net.Util.NullEnumerator.MoveNext" />
		/// will always return <c>false</c>.
		/// </para>
		/// </remarks>
		// Token: 0x060007A5 RID: 1957 RVA: 0x00017C2E File Offset: 0x00015E2E
		public bool MoveNext()
		{
			return false;
		}

		/// <summary>
		/// Resets the enumerator back to the start.
		/// </summary>
		/// <remarks>
		/// <para>
		/// As the enumerator is over an empty collection <see cref="M:log4net.Util.NullEnumerator.Reset" /> does nothing.
		/// </para>
		/// </remarks>
		// Token: 0x060007A6 RID: 1958 RVA: 0x00017C31 File Offset: 0x00015E31
		public void Reset()
		{
		}

		/// <summary>
		/// The singleton instance of the <see cref="T:log4net.Util.NullEnumerator" />.
		/// </summary>
		// Token: 0x040002D4 RID: 724
		private static readonly NullEnumerator s_instance = new NullEnumerator();
	}
}
