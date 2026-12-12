using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Web.Routing;

namespace System.Web.Mvc
{
	/// <summary>Note: This API is now obsolete.Represents a dictionary of value providers for the application.</summary>
	// Token: 0x02000184 RID: 388
	[Obsolete("The recommended alternative is to use one of the specific ValueProvider types, such as FormValueProvider.")]
	public class ValueProviderDictionary : IDictionary<string, ValueProviderResult>, ICollection<KeyValuePair<string, ValueProviderResult>>, IEnumerable<KeyValuePair<string, ValueProviderResult>>, IEnumerable, IValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ValueProviderDictionary" /> class.</summary>
		/// <param name="controllerContext">The controller context.</param>
		// Token: 0x06000AA4 RID: 2724 RVA: 0x0001D0AD File Offset: 0x0001B2AD
		public ValueProviderDictionary(ControllerContext controllerContext)
		{
			this.ControllerContext = controllerContext;
			if (controllerContext != null)
			{
				this.PopulateDictionary();
			}
		}

		/// <summary>Gets or sets the controller context.</summary>
		/// <returns>The controller context.</returns>
		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x0001D0D5 File Offset: 0x0001B2D5
		// (set) Token: 0x06000AA6 RID: 2726 RVA: 0x0001D0DD File Offset: 0x0001B2DD
		public ControllerContext ControllerContext { get; private set; }

		/// <summary>Gets the number of elements in the collection.</summary>
		/// <returns>The number of elements in the collection.</returns>
		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x0001D0E6 File Offset: 0x0001B2E6
		public int Count
		{
			get
			{
				return ((ICollection<KeyValuePair<string, ValueProviderResult>>)this.Dictionary).Count;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x0001D0F3 File Offset: 0x0001B2F3
		internal Dictionary<string, ValueProviderResult> Dictionary
		{
			get
			{
				return this._dictionary;
			}
		}

		/// <summary>Gets a value that indicates whether the collection is read-only.</summary>
		/// <returns>true if the collection is read-only; otherwise, false.</returns>
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x0001D0FB File Offset: 0x0001B2FB
		public bool IsReadOnly
		{
			get
			{
				return ((ICollection<KeyValuePair<string, ValueProviderResult>>)this.Dictionary).IsReadOnly;
			}
		}

		/// <summary>Gets a collection that contains the keys of the <see cref="T:System.Collections.Generic.IDictionary`2" /> instance.</summary>
		/// <returns>A collection that contains the keys of the object that implements the <see cref="T:System.Collections.Generic.IDictionary`2" /> interface.</returns>
		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x0001D108 File Offset: 0x0001B308
		public ICollection<string> Keys
		{
			get
			{
				return this.Dictionary.Keys;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Mvc.ValueProviderResult" /> object that has the specified key.</summary>
		/// <returns>The <see cref="T:System.Web.Mvc.ValueProviderResult" /> object.</returns>
		// Token: 0x17000274 RID: 628
		public ValueProviderResult this[string key]
		{
			get
			{
				ValueProviderResult valueProviderResult;
				this.Dictionary.TryGetValue(key, out valueProviderResult);
				return valueProviderResult;
			}
			set
			{
				this.Dictionary[key] = value;
			}
		}

		/// <summary>Gets a collection that contains the values in the <see cref="T:System.Collections.Generic.IDictionary`2" /> object.</summary>
		/// <returns>A collection of the values in the object that implements the <see cref="T:System.Collections.Generic.IDictionary`2" /> interface.</returns>
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000AAD RID: 2733 RVA: 0x0001D144 File Offset: 0x0001B344
		public ICollection<ValueProviderResult> Values
		{
			get
			{
				return this.Dictionary.Values;
			}
		}

		/// <summary>Adds the specified item to the collection of value providers.</summary>
		/// <param name="item">The object to add to the <see cref="T:System.Collections.Generic.ICollection`1" /> object.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.ICollection`1" /> object is read-only.</exception>
		// Token: 0x06000AAE RID: 2734 RVA: 0x0001D151 File Offset: 0x0001B351
		public void Add(KeyValuePair<string, ValueProviderResult> item)
		{
			((ICollection<KeyValuePair<string, ValueProviderResult>>)this.Dictionary).Add(item);
		}

		/// <summary>Adds an element that has the specified key and value to the collection of value providers.</summary>
		/// <param name="key">The key of the element to add.</param>
		/// <param name="value">The value of the element to add.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.IDictionary`2" /> object is read-only.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">An element that has the specified key already exists in the <see cref="T:System.Collections.Generic.IDictionary`2" /> object.</exception>
		// Token: 0x06000AAF RID: 2735 RVA: 0x0001D160 File Offset: 0x0001B360
		public void Add(string key, object value)
		{
			string text = Convert.ToString(value, CultureInfo.InvariantCulture);
			ValueProviderResult valueProviderResult = new ValueProviderResult(value, text, CultureInfo.InvariantCulture);
			this.Add(key, valueProviderResult);
		}

		/// <summary>Adds an element that has the specified key and value to the collection of value providers.</summary>
		/// <param name="key">The key of the element to add.</param>
		/// <param name="value">The value of the element to add.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.IDictionary`2" /> object is read-only.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">An element that has the specified key already exists in the <see cref="T:System.Collections.Generic.IDictionary`2" /> object.</exception>
		// Token: 0x06000AB0 RID: 2736 RVA: 0x0001D18E File Offset: 0x0001B38E
		public void Add(string key, ValueProviderResult value)
		{
			this.Dictionary.Add(key, value);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0001D19D File Offset: 0x0001B39D
		private void AddToDictionaryIfNotPresent(string key, ValueProviderResult result)
		{
			if (!string.IsNullOrEmpty(key) && !this.Dictionary.ContainsKey(key))
			{
				this.Dictionary.Add(key, result);
			}
		}

		/// <summary>Removes all items from the collection of value providers.</summary>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.ICollection`1" /> object is read-only.</exception>
		// Token: 0x06000AB2 RID: 2738 RVA: 0x0001D1C2 File Offset: 0x0001B3C2
		public void Clear()
		{
			((ICollection<KeyValuePair<string, ValueProviderResult>>)this.Dictionary).Clear();
		}

		/// <summary>Determines whether the collection of value providers contains the specified item.</summary>
		/// <returns>true if <paramref name="item" /> is found in the collection of value providers; otherwise, false.</returns>
		/// <param name="item">The object to locate in the <see cref="T:System.Collections.Generic.ICollection`1" /> instance.</param>
		// Token: 0x06000AB3 RID: 2739 RVA: 0x0001D1CF File Offset: 0x0001B3CF
		public bool Contains(KeyValuePair<string, ValueProviderResult> item)
		{
			return ((ICollection<KeyValuePair<string, ValueProviderResult>>)this.Dictionary).Contains(item);
		}

		/// <summary>Determines whether the collection of value providers contains an element that has the specified key.</summary>
		/// <returns>true if the collection of value providers contains an element that has the key; otherwise, false.</returns>
		/// <param name="key">The key of the element to find in the <see cref="T:System.Collections.Generic.IDictionary`2" /> instance.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is null.</exception>
		// Token: 0x06000AB4 RID: 2740 RVA: 0x0001D1DD File Offset: 0x0001B3DD
		public bool ContainsKey(string key)
		{
			return this.Dictionary.ContainsKey(key);
		}

		/// <summary>Copies the elements of the collection to an array, starting at the specified index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the <see cref="T:System.Collections.Generic.ICollection`1" /> object. The array must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying starts.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is null.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="arrayIndex" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.-or-<paramref name="arrayIndex" /> is equal to or greater than the length of <paramref name="array" />.-or-The number of elements in the source collection is greater than the available space from <paramref name="arrayIndex" /> to the end of the destination <paramref name="array" />.-or-Type <paramref name="T" /> cannot be cast automatically to the type of the destination array.</exception>
		// Token: 0x06000AB5 RID: 2741 RVA: 0x0001D1EB File Offset: 0x0001B3EB
		public void CopyTo(KeyValuePair<string, ValueProviderResult>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<string, ValueProviderResult>>)this.Dictionary).CopyTo(array, arrayIndex);
		}

		/// <summary>Returns an enumerator that can be used to iterate through the collection.</summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x06000AB6 RID: 2742 RVA: 0x0001D1FA File Offset: 0x0001B3FA
		public IEnumerator<KeyValuePair<string, ValueProviderResult>> GetEnumerator()
		{
			return ((IEnumerable<KeyValuePair<string, ValueProviderResult>>)this.Dictionary).GetEnumerator();
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0001D208 File Offset: 0x0001B408
		private void PopulateDictionary()
		{
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			NameValueCollection form = this.ControllerContext.HttpContext.Request.Form;
			if (form != null)
			{
				string[] allKeys = form.AllKeys;
				foreach (string text in allKeys)
				{
					string[] values = form.GetValues(text);
					string text2 = form[text];
					ValueProviderResult valueProviderResult = new ValueProviderResult(values, text2, currentCulture);
					this.AddToDictionaryIfNotPresent(text, valueProviderResult);
				}
			}
			RouteValueDictionary values2 = this.ControllerContext.RouteData.Values;
			if (values2 != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in values2)
				{
					string key = keyValuePair.Key;
					object value = keyValuePair.Value;
					string text3 = Convert.ToString(value, invariantCulture);
					ValueProviderResult valueProviderResult2 = new ValueProviderResult(value, text3, invariantCulture);
					this.AddToDictionaryIfNotPresent(key, valueProviderResult2);
				}
			}
			NameValueCollection queryString = this.ControllerContext.HttpContext.Request.QueryString;
			if (queryString != null)
			{
				string[] allKeys2 = queryString.AllKeys;
				foreach (string text4 in allKeys2)
				{
					string[] values3 = queryString.GetValues(text4);
					string text5 = queryString[text4];
					ValueProviderResult valueProviderResult3 = new ValueProviderResult(values3, text5, invariantCulture);
					this.AddToDictionaryIfNotPresent(text4, valueProviderResult3);
				}
			}
		}

		/// <summary>Removes the first occurrence of the specified item from the collection of value providers.</summary>
		/// <returns>true if <paramref name="item" /> was successfully removed from the collection; otherwise, false. This method also returns false if <paramref name="item" /> is not found in the collection.</returns>
		/// <param name="item">The object to remove from the <see cref="T:System.Collections.Generic.ICollection`1" /> instance.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.ICollection`1" /> object is read-only.</exception>
		// Token: 0x06000AB8 RID: 2744 RVA: 0x0001D37C File Offset: 0x0001B57C
		public bool Remove(KeyValuePair<string, ValueProviderResult> item)
		{
			return ((ICollection<KeyValuePair<string, ValueProviderResult>>)this.Dictionary).Remove(item);
		}

		/// <summary>Removes the element that has the specified key from the collection of value providers.</summary>
		/// <returns>true if the element was successfully removed; otherwise, false. This method also returns false if <paramref name="key" /> was not found in the collection.</returns>
		/// <param name="key">The key of the element to remove.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.IDictionary`2" /> object is read-only.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is null.</exception>
		// Token: 0x06000AB9 RID: 2745 RVA: 0x0001D38A File Offset: 0x0001B58A
		public bool Remove(string key)
		{
			return this.Dictionary.Remove(key);
		}

		/// <summary>Gets the value of the element that has the specified key.</summary>
		/// <returns>true if the object that implements <see cref="T:System.Collections.Generic.IDictionary`2" /> contains an element that has the specified key; otherwise, false.</returns>
		/// <param name="key">The key of the element to get.</param>
		/// <param name="value">When this method returns, the value that is associated with the specified key, if the key is found; otherwise, the default value for the type of the <paramref name="value" /> parameter. This parameter is passed uninitialized.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is null.</exception>
		// Token: 0x06000ABA RID: 2746 RVA: 0x0001D398 File Offset: 0x0001B598
		public bool TryGetValue(string key, out ValueProviderResult value)
		{
			return this.Dictionary.TryGetValue(key, out value);
		}

		/// <summary>Returns an enumerator that can be used to iterate through a collection.</summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x06000ABB RID: 2747 RVA: 0x0001D3A7 File Offset: 0x0001B5A7
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this.Dictionary).GetEnumerator();
		}

		/// <summary>Determines whether the collection contains the specified prefix.</summary>
		/// <returns>true if the collection contains the specified prefix; otherwise, false.</returns>
		/// <param name="prefix">The prefix to search for.</param>
		// Token: 0x06000ABC RID: 2748 RVA: 0x0001D3B4 File Offset: 0x0001B5B4
		bool IValueProvider.ContainsPrefix(string prefix)
		{
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			return ValueProviderUtil.CollectionContainsPrefix(this.Keys, prefix);
		}

		/// <summary>Returns a value object using the specified key.</summary>
		/// <returns>The value object for the specified key.</returns>
		/// <param name="key">The key of the value object to return.</param>
		// Token: 0x06000ABD RID: 2749 RVA: 0x0001D3D0 File Offset: 0x0001B5D0
		ValueProviderResult IValueProvider.GetValue(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			ValueProviderResult valueProviderResult;
			this.TryGetValue(key, out valueProviderResult);
			return valueProviderResult;
		}

		// Token: 0x040002D7 RID: 727
		private readonly Dictionary<string, ValueProviderResult> _dictionary = new Dictionary<string, ValueProviderResult>(StringComparer.OrdinalIgnoreCase);
	}
}
