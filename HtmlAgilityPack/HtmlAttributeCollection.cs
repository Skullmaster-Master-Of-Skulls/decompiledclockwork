using System;
using System.Collections;
using System.Collections.Generic;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents a combined list and collection of HTML nodes.
	/// </summary>
	// Token: 0x02000006 RID: 6
	public class HtmlAttributeCollection : IList<HtmlAttribute>, ICollection<HtmlAttribute>, IEnumerable<HtmlAttribute>, IEnumerable
	{
		// Token: 0x06000022 RID: 34 RVA: 0x0000243C File Offset: 0x0000063C
		internal HtmlAttributeCollection(HtmlNode ownernode)
		{
			this._ownernode = ownernode;
		}

		/// <summary>
		/// Gets a given attribute from the list using its name.
		/// </summary>
		// Token: 0x17000010 RID: 16
		public HtmlAttribute this[string name]
		{
			get
			{
				if (name == null)
				{
					throw new ArgumentNullException("name");
				}
				HtmlAttribute htmlAttribute;
				if (!this.Hashitems.TryGetValue(name, out htmlAttribute))
				{
					return null;
				}
				return htmlAttribute;
			}
			set
			{
				this.Append(value);
			}
		}

		/// <summary>
		/// Gets the number of elements actually contained in the list.
		/// </summary>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000024A0 File Offset: 0x000006A0
		public int Count
		{
			get
			{
				return this.items.Count;
			}
		}

		/// <summary>
		/// Gets readonly status of colelction
		/// </summary>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000024AD File Offset: 0x000006AD
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets the attribute at the specified index.
		/// </summary>
		// Token: 0x17000013 RID: 19
		public HtmlAttribute this[int index]
		{
			get
			{
				return this.items[index];
			}
			set
			{
				this.items[index] = value;
			}
		}

		/// <summary>
		/// Adds supplied item to collection
		/// </summary>
		/// <param name="item"></param>
		// Token: 0x06000029 RID: 41 RVA: 0x000024CD File Offset: 0x000006CD
		public void Add(HtmlAttribute item)
		{
			this.Append(item);
		}

		/// <summary>
		/// Explicit clear
		/// </summary>
		// Token: 0x0600002A RID: 42 RVA: 0x000024D7 File Offset: 0x000006D7
		void ICollection<HtmlAttribute>.Clear()
		{
			this.items.Clear();
		}

		/// <summary>
		/// Retreives existence of supplied item
		/// </summary>
		/// <param name="item"></param>
		/// <returns></returns>
		// Token: 0x0600002B RID: 43 RVA: 0x000024E4 File Offset: 0x000006E4
		public bool Contains(HtmlAttribute item)
		{
			return this.items.Contains(item);
		}

		/// <summary>
		/// Copies collection to array
		/// </summary>
		/// <param name="array"></param>
		/// <param name="arrayIndex"></param>
		// Token: 0x0600002C RID: 44 RVA: 0x000024F2 File Offset: 0x000006F2
		public void CopyTo(HtmlAttribute[] array, int arrayIndex)
		{
			this.items.CopyTo(array, arrayIndex);
		}

		/// <summary>
		/// Get Explicit enumerator
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600002D RID: 45 RVA: 0x00002501 File Offset: 0x00000701
		IEnumerator<HtmlAttribute> IEnumerable<HtmlAttribute>.GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		/// <summary>
		/// Explicit non-generic enumerator
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600002E RID: 46 RVA: 0x00002501 File Offset: 0x00000701
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		/// <summary>
		/// Retrieves the index for the supplied item, -1 if not found
		/// </summary>
		/// <param name="item"></param>
		/// <returns></returns>
		// Token: 0x0600002F RID: 47 RVA: 0x00002513 File Offset: 0x00000713
		public int IndexOf(HtmlAttribute item)
		{
			return this.items.IndexOf(item);
		}

		/// <summary>
		/// Inserts given item into collection at supplied index
		/// </summary>
		/// <param name="index"></param>
		/// <param name="item"></param>
		// Token: 0x06000030 RID: 48 RVA: 0x00002524 File Offset: 0x00000724
		public void Insert(int index, HtmlAttribute item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this.Hashitems[item.Name] = item;
			item._ownernode = this._ownernode;
			this.items.Insert(index, item);
			this._ownernode.SetChanged();
		}

		/// <summary>
		/// Explicit collection remove
		/// </summary>
		/// <param name="item"></param>
		/// <returns></returns>
		// Token: 0x06000031 RID: 49 RVA: 0x00002575 File Offset: 0x00000775
		bool ICollection<HtmlAttribute>.Remove(HtmlAttribute item)
		{
			return this.items.Remove(item);
		}

		/// <summary>
		/// Removes the attribute at the specified index.
		/// </summary>
		/// <param name="index">The index of the attribute to remove.</param>
		// Token: 0x06000032 RID: 50 RVA: 0x00002584 File Offset: 0x00000784
		public void RemoveAt(int index)
		{
			HtmlAttribute htmlAttribute = this.items[index];
			this.Hashitems.Remove(htmlAttribute.Name);
			this.items.RemoveAt(index);
			this._ownernode.SetChanged();
		}

		/// <summary>
		/// Adds a new attribute to the collection with the given values
		/// </summary>
		/// <param name="name"></param>
		/// <param name="value"></param>
		// Token: 0x06000033 RID: 51 RVA: 0x000025C7 File Offset: 0x000007C7
		public void Add(string name, string value)
		{
			this.Append(name, value);
		}

		/// <summary>
		/// Inserts the specified attribute as the last attribute in the collection.
		/// </summary>
		/// <param name="newAttribute">The attribute to insert. May not be null.</param>
		/// <returns>The appended attribute.</returns>
		// Token: 0x06000034 RID: 52 RVA: 0x000025D4 File Offset: 0x000007D4
		public HtmlAttribute Append(HtmlAttribute newAttribute)
		{
			if (newAttribute == null)
			{
				throw new ArgumentNullException("newAttribute");
			}
			this.Hashitems[newAttribute.Name] = newAttribute;
			newAttribute._ownernode = this._ownernode;
			this.items.Add(newAttribute);
			this._ownernode.SetChanged();
			return newAttribute;
		}

		/// <summary>
		/// Creates and inserts a new attribute as the last attribute in the collection.
		/// </summary>
		/// <param name="name">The name of the attribute to insert.</param>
		/// <returns>The appended attribute.</returns>
		// Token: 0x06000035 RID: 53 RVA: 0x00002628 File Offset: 0x00000828
		public HtmlAttribute Append(string name)
		{
			HtmlAttribute htmlAttribute = this._ownernode._ownerdocument.CreateAttribute(name);
			return this.Append(htmlAttribute);
		}

		/// <summary>
		/// Creates and inserts a new attribute as the last attribute in the collection.
		/// </summary>
		/// <param name="name">The name of the attribute to insert.</param>
		/// <param name="value">The value of the attribute to insert.</param>
		/// <returns>The appended attribute.</returns>
		// Token: 0x06000036 RID: 54 RVA: 0x00002650 File Offset: 0x00000850
		public HtmlAttribute Append(string name, string value)
		{
			HtmlAttribute htmlAttribute = this._ownernode._ownerdocument.CreateAttribute(name, value);
			return this.Append(htmlAttribute);
		}

		/// <summary>
		/// Checks for existance of attribute with given name
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		// Token: 0x06000037 RID: 55 RVA: 0x00002678 File Offset: 0x00000878
		public bool Contains(string name)
		{
			string text = name.ToLower();
			for (int i = 0; i < this.items.Count; i++)
			{
				if (this.items[i].Name.Equals(text))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Inserts the specified attribute as the first node in the collection.
		/// </summary>
		/// <param name="newAttribute">The attribute to insert. May not be null.</param>
		/// <returns>The prepended attribute.</returns>
		// Token: 0x06000038 RID: 56 RVA: 0x000026BE File Offset: 0x000008BE
		public HtmlAttribute Prepend(HtmlAttribute newAttribute)
		{
			this.Insert(0, newAttribute);
			return newAttribute;
		}

		/// <summary>
		/// Removes a given attribute from the list.
		/// </summary>
		/// <param name="attribute">The attribute to remove. May not be null.</param>
		// Token: 0x06000039 RID: 57 RVA: 0x000026CC File Offset: 0x000008CC
		public void Remove(HtmlAttribute attribute)
		{
			if (attribute == null)
			{
				throw new ArgumentNullException("attribute");
			}
			int attributeIndex = this.GetAttributeIndex(attribute);
			if (attributeIndex == -1)
			{
				throw new IndexOutOfRangeException();
			}
			this.RemoveAt(attributeIndex);
		}

		/// <summary>
		/// Removes an attribute from the list, using its name. If there are more than one attributes with this name, they will all be removed.
		/// </summary>
		/// <param name="name">The attribute's name. May not be null.</param>
		// Token: 0x0600003A RID: 58 RVA: 0x00002700 File Offset: 0x00000900
		public void Remove(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			string text = name.ToLower();
			for (int i = 0; i < this.items.Count; i++)
			{
				if (this.items[i].Name == text)
				{
					this.RemoveAt(i);
				}
			}
		}

		/// <summary>
		/// Remove all attributes in the list.
		/// </summary>
		// Token: 0x0600003B RID: 59 RVA: 0x00002758 File Offset: 0x00000958
		public void RemoveAll()
		{
			this.Hashitems.Clear();
			this.items.Clear();
			this._ownernode.SetChanged();
		}

		/// <summary>
		/// Returns all attributes with specified name. Handles case insentivity
		/// </summary>
		/// <param name="attributeName">Name of the attribute</param>
		/// <returns></returns>
		// Token: 0x0600003C RID: 60 RVA: 0x0000277B File Offset: 0x0000097B
		public IEnumerable<HtmlAttribute> AttributesWithName(string attributeName)
		{
			attributeName = attributeName.ToLower();
			int num;
			for (int i = 0; i < this.items.Count; i = num + 1)
			{
				if (this.items[i].Name.Equals(attributeName))
				{
					yield return this.items[i];
				}
				num = i;
			}
			yield break;
		}

		/// <summary>
		/// Removes all attributes from the collection
		/// </summary>
		// Token: 0x0600003D RID: 61 RVA: 0x000024D7 File Offset: 0x000006D7
		public void Remove()
		{
			this.items.Clear();
		}

		/// <summary>
		/// Clears the attribute collection
		/// </summary>
		// Token: 0x0600003E RID: 62 RVA: 0x00002792 File Offset: 0x00000992
		internal void Clear()
		{
			this.Hashitems.Clear();
			this.items.Clear();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000027AC File Offset: 0x000009AC
		internal int GetAttributeIndex(HtmlAttribute attribute)
		{
			if (attribute == null)
			{
				throw new ArgumentNullException("attribute");
			}
			for (int i = 0; i < this.items.Count; i++)
			{
				if (this.items[i] == attribute)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000027F0 File Offset: 0x000009F0
		internal int GetAttributeIndex(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			string text = name.ToLower();
			for (int i = 0; i < this.items.Count; i++)
			{
				if (this.items[i].Name == text)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x04000013 RID: 19
		internal Dictionary<string, HtmlAttribute> Hashitems = new Dictionary<string, HtmlAttribute>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000014 RID: 20
		private HtmlNode _ownernode;

		// Token: 0x04000015 RID: 21
		private List<HtmlAttribute> items = new List<HtmlAttribute>();
	}
}
