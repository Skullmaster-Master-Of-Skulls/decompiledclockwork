using System;
using System.Xml;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x02000098 RID: 152
	internal sealed class Int32TypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x06000558 RID: 1368 RVA: 0x00015053 File Offset: 0x00013253
		internal override object Parse(string text)
		{
			return XmlConvert.ToInt32(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x06000559 RID: 1369 RVA: 0x00015060 File Offset: 0x00013260
		internal override string ToString(object instance)
		{
			return XmlConvert.ToString((int)instance);
		}
	}
}
