using System;
using System.Collections;

namespace log4net.Util
{
	/// <summary>
	/// An always empty <see cref="T:System.Collections.ICollection" />.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A singleton implementation of the <see cref="T:System.Collections.ICollection" />
	/// interface that always represents an empty collection.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000F7 RID: 247
	[Serializable]
	public sealed class EmptyCollection : ICollection, IEnumerable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Util.EmptyCollection" /> class. 
		/// </summary>
		/// <remarks>
		/// <para>
		/// Uses a private access modifier to enforce the singleton pattern.
		/// </para>
		/// </remarks>
		// Token: 0x060006EF RID: 1775 RVA: 0x000161E4 File Offset: 0x000143E4
		private EmptyCollection()
		{
		}

		/// <summary>
		/// Gets the singleton instance of the empty collection.
		/// </summary>
		/// <returns>The singleton instance of the empty collection.</returns>
		/// <remarks>
		/// <para>
		/// Gets the singleton instance of the empty collection.
		/// </para>
		/// </remarks>
		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x000161EC File Offset: 0x000143EC
		public static EmptyCollection Instance
		{
			get
			{
				return EmptyCollection.s_instance;
			}
		}

		/// <summary>
		/// Copies the elements of the <see cref="T:System.Collections.ICollection" /> to an 
		/// <see cref="T:System.Array" />, starting at a particular Array index.
		/// </summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> 
		/// that is the destination of the elements copied from 
		/// <see cref="T:System.Collections.ICollection" />. The Array must have zero-based 
		/// indexing.</param>
		/// <param name="index">The zero-based index in array at which 
		/// copying begins.</param>
		/// <remarks>
		/// <para>
		/// As the collection is empty no values are copied into the array.
		/// </para>
		/// </remarks>
		// Token: 0x060006F1 RID: 1777 RVA: 0x000161F3 File Offset: 0x000143F3
		public void CopyTo(Array array, int index)
		{
		}

		/// <summary>
		/// Gets a value indicating if access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread-safe).
		/// </summary>
		/// <value>
		/// <b>true</b> if access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread-safe); otherwise, <b>false</b>.
		/// </value>
		/// <remarks>
		/// <para>
		/// For the <see cref="T:log4net.Util.EmptyCollection" /> this property is always <c>true</c>.
		/// </para>
		/// </remarks>
		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x000161F5 File Offset: 0x000143F5
		public bool IsSynchronized
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Gets the number of elements contained in the <see cref="T:System.Collections.ICollection" />.
		/// </summary>
		/// <value>
		/// The number of elements contained in the <see cref="T:System.Collections.ICollection" />.
		/// </value>
		/// <remarks>
		/// <para>
		/// As the collection is empty the <see cref="P:log4net.Util.EmptyCollection.Count" /> is always <c>0</c>.
		/// </para>
		/// </remarks>
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x000161F8 File Offset: 0x000143F8
		public int Count
		{
			get
			{
				return 0;
			}
		}

		/// <summary>
		/// Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.
		/// </summary>
		/// <value>
		/// An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.
		/// </value>
		/// <remarks>
		/// <para>
		/// As the collection is empty and thread safe and synchronized this instance is also
		/// the <see cref="P:log4net.Util.EmptyCollection.SyncRoot" /> object.
		/// </para>
		/// </remarks>
		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x000161FB File Offset: 0x000143FB
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>
		/// Returns an enumerator that can iterate through a collection.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> that can be used to 
		/// iterate through the collection.
		/// </returns>
		/// <remarks>
		/// <para>
		/// As the collection is empty a <see cref="T:log4net.Util.NullEnumerator" /> is returned.
		/// </para>
		/// </remarks>
		// Token: 0x060006F5 RID: 1781 RVA: 0x000161FE File Offset: 0x000143FE
		public IEnumerator GetEnumerator()
		{
			return NullEnumerator.Instance;
		}

		/// <summary>
		/// The singleton instance of the empty collection.
		/// </summary>
		// Token: 0x040002AB RID: 683
		private static readonly EmptyCollection s_instance = new EmptyCollection();
	}
}
