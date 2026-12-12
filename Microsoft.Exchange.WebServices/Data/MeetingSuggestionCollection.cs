using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of MeetingSuggestion objects.
	/// </summary>
	// Token: 0x02000078 RID: 120
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class MeetingSuggestionCollection : ComplexPropertyCollection<MeetingSuggestion>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.MeetingSuggestionCollection" /> class.
		/// </summary>
		// Token: 0x0600055F RID: 1375 RVA: 0x00012CDC File Offset: 0x00011CDC
		internal MeetingSuggestionCollection()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.MeetingSuggestionCollection" /> class.
		/// </summary>
		/// <param name="collection">The collection of objects to include.</param>
		// Token: 0x06000560 RID: 1376 RVA: 0x00012CE4 File Offset: 0x00011CE4
		internal MeetingSuggestionCollection(IEnumerable<MeetingSuggestion> collection)
		{
			if (collection != null)
			{
				collection.ForEach<MeetingSuggestion>(new Action<MeetingSuggestion>(base.InternalAdd));
			}
		}

		/// <summary>
		/// Creates the complex property.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>MeetingSuggestion.</returns>
		// Token: 0x06000561 RID: 1377 RVA: 0x00012D01 File Offset: 0x00011D01
		internal override MeetingSuggestion CreateComplexProperty(string xmlElementName)
		{
			return new MeetingSuggestion();
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>MeetingSuggestion.</returns>
		// Token: 0x06000562 RID: 1378 RVA: 0x00012D08 File Offset: 0x00011D08
		internal override MeetingSuggestion CreateDefaultComplexProperty()
		{
			return new MeetingSuggestion();
		}

		/// <summary>
		/// Gets the name of the collection item XML element.
		/// </summary>
		/// <param name="complexProperty">The complex property.</param>
		/// <returns>XML element name.</returns>
		// Token: 0x06000563 RID: 1379 RVA: 0x00012D0F File Offset: 0x00011D0F
		internal override string GetCollectionItemXmlElementName(MeetingSuggestion complexProperty)
		{
			return "MeetingSuggestion";
		}
	}
}
