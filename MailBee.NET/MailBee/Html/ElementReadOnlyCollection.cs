using System;
using System.Collections;

namespace MailBee.Html
{
	/// <summary>
	/// Provides properties and methods for examining the collection of <see cref="T:MailBee.Html.Element" /> objects.
	/// </summary>
	// Token: 0x02000007 RID: 7
	public class ElementReadOnlyCollection : CollectionBase
	{
		// Token: 0x06000067 RID: 103 RVA: 0x000051A8 File Offset: 0x000041A8
		internal ElementReadOnlyCollection(ElementCollection A_0)
		{
			foreach (object obj in A_0)
			{
				Element element = (Element)obj;
				base.InnerList.Add(element);
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00005208 File Offset: 0x00004208
		internal ElementReadOnlyCollection(ElementCollection A_0, string A_1)
		{
			string text = ((A_1 != null) ? A_1.ToLower() : null);
			foreach (object obj in A_0)
			{
				Element element = (Element)obj;
				if ((element.TagName != null && A_1 != null && element.TagName.ToLower() == text) || (element.TagName == null && A_1 == element.TagName))
				{
					base.InnerList.Add(element);
				}
			}
		}

		/// <summary>
		/// Gets <see cref="T:MailBee.Html.Element" /> object at the specified zero-based index in the collection.
		/// </summary>
		/// <param name="index">The zero-based index number of the element in the collection.</param>
		/// <value>
		/// An <see cref="T:MailBee.Html.Element" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.
		/// </exception>
		// Token: 0x17000020 RID: 32
		public Element this[int index]
		{
			get
			{
				return (Element)base.InnerList[index];
			}
		}
	}
}
