using System;
using System.Xml;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x02000090 RID: 144
	internal sealed class ByteTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x0600053D RID: 1341 RVA: 0x00014EEC File Offset: 0x000130EC
		internal override object Parse(string text)
		{
			return XmlConvert.ToByte(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x0600053E RID: 1342 RVA: 0x00014EF9 File Offset: 0x000130F9
		internal override string ToString(object instance)
		{
			return XmlConvert.ToString((byte)instance);
		}
	}
}
