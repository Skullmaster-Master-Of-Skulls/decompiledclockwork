using System;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of deleted occurrence objects.
	/// </summary>
	// Token: 0x02000050 RID: 80
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class DeletedOccurrenceInfoCollection : ComplexPropertyCollection<DeletedOccurrenceInfo>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.OccurrenceInfoCollection" /> class.
		/// </summary>
		// Token: 0x06000390 RID: 912 RVA: 0x0000D325 File Offset: 0x0000C325
		internal DeletedOccurrenceInfoCollection()
		{
		}

		/// <summary>
		/// Creates the complex property.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>OccurenceInfo instance.</returns>
		// Token: 0x06000391 RID: 913 RVA: 0x0000D32D File Offset: 0x0000C32D
		internal override DeletedOccurrenceInfo CreateComplexProperty(string xmlElementName)
		{
			if (xmlElementName == "DeletedOccurrence")
			{
				return new DeletedOccurrenceInfo();
			}
			return null;
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000392 RID: 914 RVA: 0x0000D343 File Offset: 0x0000C343
		internal override DeletedOccurrenceInfo CreateDefaultComplexProperty()
		{
			return new DeletedOccurrenceInfo();
		}

		/// <summary>
		/// Gets the name of the collection item XML element.
		/// </summary>
		/// <param name="complexProperty">The complex property.</param>
		/// <returns>XML element name.</returns>
		// Token: 0x06000393 RID: 915 RVA: 0x0000D34A File Offset: 0x0000C34A
		internal override string GetCollectionItemXmlElementName(DeletedOccurrenceInfo complexProperty)
		{
			return "Occurrence";
		}
	}
}
