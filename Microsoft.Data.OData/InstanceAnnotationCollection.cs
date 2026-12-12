using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Annotation to capture all of the custom instance annotations on an ODataAnnotatable.
	/// </summary>
	/// <remarks>
	/// Currently only <see cref="T:Microsoft.Data.OData.ODataError" />, <see cref="T:Microsoft.Data.OData.ODataEntry" />, and <see cref="T:Microsoft.Data.OData.ODataFeed" /> supports instance annotations.
	/// Additionally, instance annotations will only be serialized in Json.
	/// </remarks>
	// Token: 0x0200013B RID: 315
	[Obsolete("The InstanceAnnotationCollection class is deprecated, use the InstanceAnnotations property on objects that support instance annotations instead.")]
	public sealed class InstanceAnnotationCollection : IEnumerable<KeyValuePair<string, ODataValue>>, IEnumerable
	{
		/// <summary>
		/// Creates a new <see cref="T:Microsoft.Data.OData.InstanceAnnotationCollection" /> to hold instance annotations for an <see cref="T:Microsoft.Data.OData.ODataAnnotatable" />.
		/// </summary>
		// Token: 0x06000865 RID: 2149 RVA: 0x0001B6A5 File Offset: 0x000198A5
		public InstanceAnnotationCollection()
		{
			this.inner = new Dictionary<string, ODataValue>(StringComparer.Ordinal);
		}

		/// <summary>
		/// Gets the number of elements contained in the <see cref="T:Microsoft.Data.OData.InstanceAnnotationCollection" />.
		/// </summary>
		/// <returns>
		/// The number of elements contained in the <see cref="T:Microsoft.Data.OData.InstanceAnnotationCollection" />.
		/// </returns>
		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x0001B6BD File Offset: 0x000198BD
		public int Count
		{
			get
			{
				return this.inner.Count;
			}
		}

		/// <summary>
		/// Gets or sets the element with the specified key.
		/// </summary>
		/// <returns>
		/// The element with the specified key.
		/// </returns>
		/// <param name="key">The key of the element to get or set.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="key" /> is null.</exception>
		/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">The property is retrieved and <paramref name="key" /> is not found.</exception>
		/// <exception cref="T:System.NotSupportedException">The property is set and the <see cref="T:System.Collections.Generic.ICollection`1" /> is read-only.</exception>
		// Token: 0x1700020F RID: 527
		public ODataValue this[string key]
		{
			get
			{
				return this.inner[key];
			}
			set
			{
				this.inner[key] = value;
			}
		}

		/// <summary>
		/// Determines whether the <see cref="T:System.Collections.Generic.ICollection`1" /> contains an element with the specified key.
		/// </summary>
		/// <returns>
		/// true if the ICollection&gt; contains an element with the key; otherwise, false.
		/// </returns>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.Generic.ICollection`1" />.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="key" /> is null.</exception>
		// Token: 0x06000869 RID: 2153 RVA: 0x0001B6E7 File Offset: 0x000198E7
		public bool ContainsKey(string key)
		{
			return this.inner.ContainsKey(key);
		}

		/// <summary>
		/// Returns an enumerator that iterates through the collection.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Collections.Generic.IEnumerator`1" /> that can be used to iterate through the collection.
		/// </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600086A RID: 2154 RVA: 0x0001B6F5 File Offset: 0x000198F5
		public IEnumerator<KeyValuePair<string, ODataValue>> GetEnumerator()
		{
			return this.inner.GetEnumerator();
		}

		/// <summary>
		/// Removes all items from the <see cref="T:Microsoft.Data.OData.InstanceAnnotationCollection" />.
		/// </summary>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:Microsoft.Data.OData.InstanceAnnotationCollection" /> is read-only. </exception>
		// Token: 0x0600086B RID: 2155 RVA: 0x0001B707 File Offset: 0x00019907
		public void Clear()
		{
			this.inner.Clear();
		}

		/// <summary>
		/// Adds an element with the provided key and value to the <see cref="T:System.Collections.Generic.ICollection`1" />.
		/// </summary>
		/// <param name="key">The object to use as the key of the element to add.</param><param name="value">The object to use as the value of the element to add.</param><exception cref="T:System.ArgumentNullException"><paramref name="key" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">An element with the same key already exists in the <see cref="T:System.Collections.Generic.ICollection`1" />.</exception><exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.ICollection`1" /> is read-only.</exception>
		// Token: 0x0600086C RID: 2156 RVA: 0x0001B714 File Offset: 0x00019914
		public void Add(string key, ODataValue value)
		{
			ODataInstanceAnnotation.ValidateName(key);
			ODataInstanceAnnotation.ValidateValue(value);
			this.inner.Add(key, value);
		}

		/// <summary>
		/// Removes the element with the specified key from the <see cref="T:System.Collections.Generic.ICollection`1" />.
		/// </summary>
		/// <returns>
		/// true if the element is successfully removed; otherwise, false.  This method also returns false if <paramref name="key" /> was not found in the original <see cref="T:System.Collections.Generic.ICollection`1" />.
		/// </returns>
		/// <param name="key">The key of the element to remove.</param><exception cref="T:System.ArgumentNullException"><paramref name="key" /> is null.</exception><exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.ICollection`1" /> is read-only.</exception>
		// Token: 0x0600086D RID: 2157 RVA: 0x0001B72F File Offset: 0x0001992F
		public bool Remove(string key)
		{
			return this.inner.Remove(key);
		}

		/// <summary>
		/// Gets the value associated with the specified key.
		/// </summary>
		/// <returns>
		/// true if the object that implements <see cref="T:System.Collections.Generic.ICollection`1" /> contains an element with the specified key; otherwise, false.
		/// </returns>
		/// <param name="key">The key whose value to get.</param><param name="value">When this method returns, the value associated with the specified key, if the key is found; otherwise, the default value for the type of the <paramref name="value" /> parameter. This parameter is passed uninitialized.</param><exception cref="T:System.ArgumentNullException"><paramref name="key" /> is null.</exception>
		// Token: 0x0600086E RID: 2158 RVA: 0x0001B73D File Offset: 0x0001993D
		public bool TryGetValue(string key, out ODataValue value)
		{
			return this.inner.TryGetValue(key, out value);
		}

		/// <summary>
		/// Gets an enumerator for this object.
		/// </summary>
		/// <returns>An enumerator for this object.</returns>
		// Token: 0x0600086F RID: 2159 RVA: 0x0001B74C File Offset: 0x0001994C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>
		/// Backing dictionary of instance annotation term name/object pairs.
		/// </summary>
		// Token: 0x04000332 RID: 818
		private readonly Dictionary<string, ODataValue> inner;
	}
}
