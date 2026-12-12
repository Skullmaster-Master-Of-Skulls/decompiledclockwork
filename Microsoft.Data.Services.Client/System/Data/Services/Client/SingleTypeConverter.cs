using System;
using System.Xml;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x0200009A RID: 154
	internal sealed class SingleTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x0600055E RID: 1374 RVA: 0x00015097 File Offset: 0x00013297
		internal override object Parse(string text)
		{
			return XmlConvert.ToSingle(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x0600055F RID: 1375 RVA: 0x000150A4 File Offset: 0x000132A4
		internal override string ToString(object instance)
		{
			return XmlConvert.ToString((float)instance);
		}
	}
}
