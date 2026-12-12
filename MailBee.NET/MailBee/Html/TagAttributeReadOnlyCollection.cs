using System;
using System.Collections;

namespace MailBee.Html
{
	/// <summary>
	/// Provides properties and methods for examining the collection of <see cref="T:MailBee.Html.TagAttribute" /> objects.
	/// </summary>
	// Token: 0x02000012 RID: 18
	public class TagAttributeReadOnlyCollection : CollectionBase
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x00006608 File Offset: 0x00005608
		internal TagAttributeReadOnlyCollection(TagAttributeCollection A_0, string A_1)
		{
			if (A_1 == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			string text = A_1.ToLower();
			foreach (object obj in A_0)
			{
				TagAttribute tagAttribute = (TagAttribute)obj;
				if (tagAttribute.Name.ToLower() == text)
				{
					base.InnerList.Add(tagAttribute);
				}
			}
		}

		/// <summary>
		/// Gets the <see cref="T:MailBee.Html.TagAttribute" /> object at the specified zero-based index in the collection.
		/// </summary>
		/// <param name="index">The zero-based index number of the attribute in the collection.</param>
		/// <value>
		/// A <see cref="T:MailBee.Html.TagAttribute" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// The specified index does not exist.
		/// </exception>
		// Token: 0x1700003A RID: 58
		public TagAttribute this[int index]
		{
			get
			{
				return (TagAttribute)base.InnerList[index];
			}
		}
	}
}
