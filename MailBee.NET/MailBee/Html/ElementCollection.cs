using System;
using System.Collections;

namespace MailBee.Html
{
	/// <summary>
	/// Provides properties and methods for managing and examining the collection of <see cref="T:MailBee.Html.Element" /> objects.
	/// </summary>
	// Token: 0x02000006 RID: 6
	public class ElementCollection : CollectionBase
	{
		/// <summary>
		/// Gets or sets the <see cref="T:MailBee.Html.Element" /> object at the specified zero-based index in the collection.
		/// </summary>
		/// <param name="index">The zero-based index number of the element in the collection.</param>
		/// <value>
		/// An <see cref="T:MailBee.Html.Element" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x1700001C RID: 28
		public Element this[int index]
		{
			get
			{
				return (Element)base.List[index];
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				base.List[index] = value;
				this.ParentElement.IsRebuildNeeded = true;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00004E98 File Offset: 0x00003E98
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00004EA0 File Offset: 0x00003EA0
		internal Element ParentElement
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00004EA9 File Offset: 0x00003EA9
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00004EB1 File Offset: 0x00003EB1
		internal bool IsInnerTreeProcessLocked
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00004EBA File Offset: 0x00003EBA
		internal bool IsRebuildNeeded
		{
			set
			{
				if (this.ParentElement != null)
				{
					this.ParentElement.IsRebuildNeeded = true;
				}
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00004ED0 File Offset: 0x00003ED0
		public ElementCollection()
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00004EDF File Offset: 0x00003EDF
		internal ElementCollection(Element A_0)
		{
			this.ParentElement = A_0;
		}

		/// <summary>
		/// Adds the specified <see cref="T:MailBee.Html.Element" /> object to the collection.
		/// </summary>
		/// <param name="elem">The <see cref="T:MailBee.Html.Element" /> object to be added to the collection.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="elem" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x0600005F RID: 95 RVA: 0x00004EF8 File Offset: 0x00003EF8
		public void Add(Element elem)
		{
			if (elem == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (!this.IsInnerTreeProcessLocked)
			{
				Element element = this[base.List.Count - 1].ParentElement;
				for (int i = 0; i < element.InnerElements.Count; i++)
				{
					if (element.InnerElements[i] == this[base.List.Count - 1])
					{
						element.InnerElements.Add(elem, i + 1);
						break;
					}
				}
			}
			base.List.Add(elem);
			this.IsRebuildNeeded = true;
		}

		/// <summary>
		/// Adds the specified <see cref="T:MailBee.Html.Element" /> object to the collection at the specified index.
		/// </summary>
		/// <param name="elem">The <see cref="T:MailBee.Html.Element" /> object to be added to the collection.</param>
		/// <param name="index">The zero-based index where to insert the specified <see cref="T:MailBee.Html.Element" /> object in the collection.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="elem" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index is not valid.</exception>
		// Token: 0x06000060 RID: 96 RVA: 0x00004F8D File Offset: 0x00003F8D
		public void Add(Element elem, int index)
		{
			if (elem == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			base.List.Insert(index, elem);
			this.IsRebuildNeeded = true;
		}

		/// <overloads> Adds multiple elements to the collection.</overloads>
		/// <summary>
		/// Adds all elements of another collection to the current collection.
		/// </summary>
		/// <param name="elems">The elements from <see cref="T:MailBee.Html.ElementCollection" /> object to be added.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="elems" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x06000061 RID: 97 RVA: 0x00004FB0 File Offset: 0x00003FB0
		public void AddRange(ElementCollection elems)
		{
			if (elems == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			foreach (object obj in elems)
			{
				Element element = (Element)obj;
				if (!this.IsInnerTreeProcessLocked)
				{
					Element element2 = this[base.List.Count - 1].ParentElement;
					for (int i = 0; i < element2.InnerElements.Count; i++)
					{
						if (element2.InnerElements[i] == this[base.List.Count - 1])
						{
							element2.InnerElements.Add(element, i + 1);
							break;
						}
					}
				}
				base.List.Add(element);
				this.IsRebuildNeeded = true;
			}
		}

		/// <summary>
		/// Adds elements from another <see cref="T:MailBee.Html.ElementCollection" /> object within the specified range.
		/// </summary>
		/// <param name="elems">The source <see cref="T:MailBee.Html.ElementCollection" /> to add elements from.</param>
		/// <param name="srcIndex">The zero-based index in <paramref name="elems" /> collection from which to
		/// copy the elements.</param>
		/// <param name="count">Number of elements to be added from <paramref name="elems" /> collection.</param>
		/// <param name="destIndex">The zero-based index in the current collection where to insert the first element
		/// from the copied range.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="elems" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index is not valid.</exception>
		// Token: 0x06000062 RID: 98 RVA: 0x00005090 File Offset: 0x00004090
		public void AddRange(ElementCollection elems, int srcIndex, int count, int destIndex)
		{
			if (elems == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			for (int i = 0; i < count; i++)
			{
				base.List.Insert(destIndex + i, elems[srcIndex + i]);
				this.IsRebuildNeeded = true;
			}
		}

		/// <summary>
		/// Removes the specified <see cref="T:MailBee.Html.Element" /> object from the collection.
		/// <seealso cref="M:MailBee.Html.ElementCollection.RemoveAt(System.Int32)" />
		/// <seealso cref="M:MailBee.Html.ElementCollection.RemoveByName(System.String)" />
		/// </summary>
		/// <param name="elem">The <see cref="T:MailBee.Html.Element" /> object to be removed from the collection.</param>
		/// <returns><b>true</b> if the specified <see cref="T:MailBee.Html.Element" /> was found and removed; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="elem" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x06000063 RID: 99 RVA: 0x000050D3 File Offset: 0x000040D3
		public bool Remove(Element elem)
		{
			if (elem == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (!this.IsInnerTreeProcessLocked)
			{
				elem.Remove();
			}
			if (base.List.Contains(elem))
			{
				base.List.Remove(elem);
				this.IsRebuildNeeded = true;
				return true;
			}
			return false;
		}

		/// <summary>
		/// Removes <see cref="T:MailBee.Html.Element" /> object having the the specified zero-based index from the collection.
		/// <seealso cref="M:MailBee.Html.ElementCollection.Remove(MailBee.Html.Element)" />
		/// <seealso cref="M:MailBee.Html.ElementCollection.RemoveByName(System.String)" />
		/// </summary>
		/// <param name="index">The zero-based index of <see cref="T:MailBee.Html.Element" /> to be removed from the collection.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		// Token: 0x06000064 RID: 100 RVA: 0x00005112 File Offset: 0x00004112
		public new void RemoveAt(int index)
		{
			base.List.RemoveAt(index);
			this.IsRebuildNeeded = true;
		}

		/// <summary>
		/// Removes all elements having the specified tag name from the collection.
		/// <seealso cref="P:MailBee.Html.Element.TagName" />
		/// </summary>
		/// <param name="tagName">The HTML tag name (case-insensitive) or
		/// a null reference (<b>Nothing</b> in Visual Basic) if plain-text elements should be removed.</param>
		// Token: 0x06000065 RID: 101 RVA: 0x00005128 File Offset: 0x00004128
		public void RemoveByName(string tagName)
		{
			bool flag = false;
			string text = tagName.ToLower();
			for (int i = base.List.Count - 1; i >= 0; i--)
			{
				Element element = this[i];
				if ((element.TagName == null && tagName == null) || element.TagName.ToLower() == text)
				{
					base.List.Remove(element);
					flag = true;
				}
			}
			if (flag)
			{
				this.IsRebuildNeeded = true;
			}
		}

		/// <summary>
		/// Removes all elements from the collection.
		/// </summary>
		// Token: 0x06000066 RID: 102 RVA: 0x00005194 File Offset: 0x00004194
		public void RemoveAll()
		{
			base.List.Clear();
			this.IsRebuildNeeded = true;
		}

		// Token: 0x04000031 RID: 49
		private Element a;

		// Token: 0x04000032 RID: 50
		private bool b = true;
	}
}
