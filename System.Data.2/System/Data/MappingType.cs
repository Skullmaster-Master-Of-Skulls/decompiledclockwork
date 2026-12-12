using System;

namespace System.Data
{
	/// <summary>Specifies how a <see cref="T:System.Data.DataColumn" /> is mapped.</summary>
	// Token: 0x0200010E RID: 270
	[Serializable]
	public enum MappingType
	{
		/// <summary>The column is mapped to an XML element.</summary>
		// Token: 0x04000581 RID: 1409
		Element = 1,
		/// <summary>The column is mapped to an XML attribute.</summary>
		// Token: 0x04000582 RID: 1410
		Attribute,
		/// <summary>The column is mapped to an <see cref="T:System.Xml.XmlText" /> node.</summary>
		// Token: 0x04000583 RID: 1411
		SimpleContent,
		/// <summary>The column is mapped to an internal structure.</summary>
		// Token: 0x04000584 RID: 1412
		Hidden
	}
}
