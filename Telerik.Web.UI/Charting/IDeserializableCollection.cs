using System;
using System.Xml;

namespace Telerik.Charting
{
	/// <summary>
	/// Describes the elements collection which can be de-serialized using StyleSerializer
	/// </summary>
	// Token: 0x02001707 RID: 5895
	internal interface IDeserializableCollection
	{
		/// <summary>
		/// Populates collection with items from imported Xml code
		/// </summary>
		/// <param name="rootElement">XmlElement to import from</param>
		// Token: 0x0600E506 RID: 58630
		void PopulateFromXml(XmlElement rootElement);
	}
}
