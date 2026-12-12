using System;
using System.Xml;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x0200009C RID: 156
	internal sealed class SByteTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x06000564 RID: 1380 RVA: 0x000150CC File Offset: 0x000132CC
		internal override object Parse(string text)
		{
			return XmlConvert.ToSByte(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x06000565 RID: 1381 RVA: 0x000150D9 File Offset: 0x000132D9
		internal override string ToString(object instance)
		{
			return XmlConvert.ToString((sbyte)instance);
		}
	}
}
