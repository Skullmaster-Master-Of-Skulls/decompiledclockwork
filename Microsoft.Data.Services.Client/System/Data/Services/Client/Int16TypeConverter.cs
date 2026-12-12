using System;
using System.Xml;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x02000097 RID: 151
	internal sealed class Int16TypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x06000555 RID: 1365 RVA: 0x00015031 File Offset: 0x00013231
		internal override object Parse(string text)
		{
			return XmlConvert.ToInt16(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x06000556 RID: 1366 RVA: 0x0001503E File Offset: 0x0001323E
		internal override string ToString(object instance)
		{
			return XmlConvert.ToString((short)instance);
		}
	}
}
