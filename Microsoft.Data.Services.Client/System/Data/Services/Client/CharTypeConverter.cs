using System;
using System.Xml;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x0200009D RID: 157
	internal sealed class CharTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x06000567 RID: 1383 RVA: 0x000150EE File Offset: 0x000132EE
		internal override object Parse(string text)
		{
			return XmlConvert.ToChar(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x06000568 RID: 1384 RVA: 0x000150FB File Offset: 0x000132FB
		internal override string ToString(object instance)
		{
			return XmlConvert.ToString((char)instance);
		}
	}
}
