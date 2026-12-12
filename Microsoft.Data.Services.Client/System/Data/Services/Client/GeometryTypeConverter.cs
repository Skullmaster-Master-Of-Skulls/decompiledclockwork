using System;
using System.Spatial;
using System.Xml;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between an instance of geometry and its Xml representation
	/// </summary>
	// Token: 0x020000A9 RID: 169
	internal sealed class GeometryTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from the xml reader
		/// </summary>
		/// <param name="reader">The xml reader</param>
		/// <remarks>The reader is expected to be placed at the beginning of the element, and after this method call, the reader will be placed
		/// at the EndElement, such that the next Element will be read in the next Read call.</remarks>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x0600058A RID: 1418 RVA: 0x00015284 File Offset: 0x00013484
		internal override PrimitiveParserToken TokenizeFromXml(XmlReader reader)
		{
			reader.ReadStartElement();
			return new InstancePrimitiveParserToken<Geometry>(GmlFormatter.Create().Read<Geometry>(reader));
		}
	}
}
