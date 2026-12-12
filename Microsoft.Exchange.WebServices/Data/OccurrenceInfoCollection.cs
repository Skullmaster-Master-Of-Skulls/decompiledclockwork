using System;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of OccurrenceInfo objects.
	/// </summary>
	// Token: 0x0200007E RID: 126
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class OccurrenceInfoCollection : ComplexPropertyCollection<OccurrenceInfo>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.OccurrenceInfoCollection" /> class.
		/// </summary>
		// Token: 0x060005A9 RID: 1449 RVA: 0x00013814 File Offset: 0x00012814
		internal OccurrenceInfoCollection()
		{
		}

		/// <summary>
		/// Creates the complex property.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>OccurenceInfo instance.</returns>
		// Token: 0x060005AA RID: 1450 RVA: 0x0001381C File Offset: 0x0001281C
		internal override OccurrenceInfo CreateComplexProperty(string xmlElementName)
		{
			if (xmlElementName == "Occurrence")
			{
				return new OccurrenceInfo();
			}
			return null;
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>OccurenceInfo instance.</returns>
		// Token: 0x060005AB RID: 1451 RVA: 0x00013832 File Offset: 0x00012832
		internal override OccurrenceInfo CreateDefaultComplexProperty()
		{
			return new OccurrenceInfo();
		}

		/// <summary>
		/// Gets the name of the collection item XML element.
		/// </summary>
		/// <param name="complexProperty">The complex property.</param>
		/// <returns>XML element name.</returns>
		// Token: 0x060005AC RID: 1452 RVA: 0x00013839 File Offset: 0x00012839
		internal override string GetCollectionItemXmlElementName(OccurrenceInfo complexProperty)
		{
			return "Occurrence";
		}
	}
}
