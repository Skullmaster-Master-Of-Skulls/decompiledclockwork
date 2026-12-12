using System;
using System.Xml;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x02000099 RID: 153
	internal sealed class Int64TypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x0600055B RID: 1371 RVA: 0x00015075 File Offset: 0x00013275
		internal override object Parse(string text)
		{
			return XmlConvert.ToInt64(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x0600055C RID: 1372 RVA: 0x00015082 File Offset: 0x00013282
		internal override string ToString(object instance)
		{
			return XmlConvert.ToString((long)instance);
		}
	}
}
