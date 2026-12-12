using System;
using System.Xml;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x020000A7 RID: 167
	internal sealed class UInt64TypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x06000585 RID: 1413 RVA: 0x0001522F File Offset: 0x0001342F
		internal override object Parse(string text)
		{
			return XmlConvert.ToUInt64(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x06000586 RID: 1414 RVA: 0x0001523C File Offset: 0x0001343C
		internal override string ToString(object instance)
		{
			return XmlConvert.ToString((ulong)instance);
		}
	}
}
