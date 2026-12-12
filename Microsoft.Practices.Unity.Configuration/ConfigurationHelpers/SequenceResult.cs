using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Practices.Unity.Configuration.ConfigurationHelpers
{
	/// <summary>
	/// Helper methods to make it easier to pull the data
	/// out of the result of a sequence expression.
	/// </summary>
	// Token: 0x02000010 RID: 16
	internal class SequenceResult : IList<ParseResult>, ICollection<ParseResult>, IEnumerable<ParseResult>, IEnumerable
	{
		// Token: 0x06000054 RID: 84 RVA: 0x00002E61 File Offset: 0x00001061
		public SequenceResult(ParseResult result)
		{
			this.resultData = (IList<ParseResult>)result.ResultData;
		}

		/// <summary>
		/// Returns an enumerator that iterates through a collection.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.
		/// </returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06000055 RID: 85 RVA: 0x00002E7A File Offset: 0x0000107A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.resultData.GetEnumerator();
		}

		/// <summary>
		/// Returns an enumerator that iterates through the collection.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Collections.Generic.IEnumerator`1" /> that can be used to iterate through the collection.
		/// </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000056 RID: 86 RVA: 0x00002E87 File Offset: 0x00001087
		public IEnumerator<ParseResult> GetEnumerator()
		{
			return this.resultData.GetEnumerator();
		}

		/// <summary>
		/// Adds an item to the <see cref="T:System.Collections.Generic.ICollection`1" />.
		/// </summary>
		/// <param name="item">The object to add to the <see cref="T:System.Collections.Generic.ICollection`1" />.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.ICollection`1" /> is read-only.</exception>
		// Token: 0x06000057 RID: 87 RVA: 0x00002E94 File Offset: 0x00001094
		public void Add(ParseResult item)
		{
			this.resultData.Add(item);
		}

		/// <summary>
		/// Removes all items from the <see cref="T:System.Collections.Generic.ICollection`1" />.
		/// </summary>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.ICollection`1" /> is read-only. </exception>
		// Token: 0x06000058 RID: 88 RVA: 0x00002EA2 File Offset: 0x000010A2
		public void Clear()
		{
			this.resultData.Clear();
		}

		/// <summary>
		/// Determines whether the <see cref="T:System.Collections.Generic.ICollection`1" /> contains a specific value.
		/// </summary>
		/// <returns>
		/// true if <paramref name="item" /> is found in the <see cref="T:System.Collections.Generic.ICollection`1" />; otherwise, false.
		/// </returns>
		/// <param name="item">The object to locate in the <see cref="T:System.Collections.Generic.ICollection`1" />.</param>
		// Token: 0x06000059 RID: 89 RVA: 0x00002EAF File Offset: 0x000010AF
		public bool Contains(ParseResult item)
		{
			return this.resultData.Contains(item);
		}

		/// <summary>
		/// Copies the elements of the sequence to an <see cref="T:System.Array" />, starting at a particular <see cref="T:System.Array" /> index.
		/// </summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from this sequence. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="array" /> is null.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="arrayIndex" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="array" /> is multidimensional.
		/// -or-
		/// <paramref name="arrayIndex" /> is equal to or greater than the length of <paramref name="array" />.
		/// -or-
		/// The number of elements in the source is greater than the available space from <paramref name="arrayIndex" /> to the end of the destination <paramref name="array" />.
		/// </exception>
		// Token: 0x0600005A RID: 90 RVA: 0x00002EBD File Offset: 0x000010BD
		public void CopyTo(ParseResult[] array, int arrayIndex)
		{
			this.resultData.CopyTo(array, arrayIndex);
		}

		/// <summary>
		/// Removes the first occurrence of a specific object from the <see cref="T:System.Collections.Generic.ICollection`1" />.
		/// </summary>
		/// <returns>
		/// true if <paramref name="item" /> was successfully removed from the <see cref="T:System.Collections.Generic.ICollection`1" />; otherwise, false. This method also returns false if <paramref name="item" /> is not found in the original <see cref="T:System.Collections.Generic.ICollection`1" />.
		/// </returns>
		/// <param name="item">The object to remove from the <see cref="T:System.Collections.Generic.ICollection`1" />.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.ICollection`1" /> is read-only.</exception>
		// Token: 0x0600005B RID: 91 RVA: 0x00002ECC File Offset: 0x000010CC
		public bool Remove(ParseResult item)
		{
			return this.resultData.Remove(item);
		}

		/// <summary>
		/// Gets the number of elements contained in the <see cref="T:System.Collections.Generic.ICollection`1" />.
		/// </summary>
		/// <returns>
		/// The number of elements contained in the <see cref="T:System.Collections.Generic.ICollection`1" />.
		/// </returns>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002EDA File Offset: 0x000010DA
		public int Count
		{
			get
			{
				return this.resultData.Count;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the <see cref="T:System.Collections.Generic.ICollection`1" /> is read-only.
		/// </summary>
		/// <returns>
		/// true if the <see cref="T:System.Collections.Generic.ICollection`1" /> is read-only; otherwise, false.
		/// </returns>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00002EE7 File Offset: 0x000010E7
		public bool IsReadOnly
		{
			get
			{
				return this.resultData.IsReadOnly;
			}
		}

		/// <summary>
		/// Determines the index of a specific item in the <see cref="T:System.Collections.Generic.IList`1" />.
		/// </summary>
		/// <returns>
		/// The index of <paramref name="item" /> if found in the list; otherwise, -1.
		/// </returns>
		/// <param name="item">The object to locate in the <see cref="T:System.Collections.Generic.IList`1" />.</param>
		// Token: 0x0600005E RID: 94 RVA: 0x00002EF4 File Offset: 0x000010F4
		public int IndexOf(ParseResult item)
		{
			return this.resultData.IndexOf(item);
		}

		/// <summary>
		/// Inserts an item to the <see cref="T:System.Collections.Generic.IList`1" /> at the specified index.
		/// </summary>
		/// <param name="index">The zero-based index at which <paramref name="item" /> should be inserted.</param>
		/// <param name="item">The object to insert into the <see cref="T:System.Collections.Generic.IList`1" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="index" /> is not a valid index in the <see cref="T:System.Collections.Generic.IList`1" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.IList`1" /> is read-only.</exception>
		// Token: 0x0600005F RID: 95 RVA: 0x00002F02 File Offset: 0x00001102
		public void Insert(int index, ParseResult item)
		{
			this.resultData.Insert(index, item);
		}

		/// <summary>
		/// Removes the <see cref="T:System.Collections.Generic.IList`1" /> item at the specified index.
		/// </summary>
		/// <param name="index">The zero-based index of the item to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="index" /> is not a valid index in the <see cref="T:System.Collections.Generic.IList`1" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.IList`1" /> is read-only.</exception>
		// Token: 0x06000060 RID: 96 RVA: 0x00002F11 File Offset: 0x00001111
		public void RemoveAt(int index)
		{
			this.resultData.RemoveAt(index);
		}

		/// <summary>
		/// Gets or sets the element at the specified index.
		/// </summary>
		/// <returns>
		/// The element at the specified index.
		/// </returns>
		/// <param name="index">The zero-based index of the element to get or set.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="index" /> is not a valid index in the <see cref="T:System.Collections.Generic.IList`1" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The property is set and the <see cref="T:System.Collections.Generic.IList`1" /> is read-only.</exception>
		// Token: 0x17000011 RID: 17
		public ParseResult this[int index]
		{
			get
			{
				return this.resultData[index];
			}
			set
			{
				this.resultData[index] = value;
			}
		}

		// Token: 0x04000010 RID: 16
		private readonly IList<ParseResult> resultData;
	}
}
