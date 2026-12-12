using System;
using System.Xml;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x0200008F RID: 143
	internal sealed class BooleanTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x0600053A RID: 1338 RVA: 0x00014ECA File Offset: 0x000130CA
		internal override object Parse(string text)
		{
			return XmlConvert.ToBoolean(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x0600053B RID: 1339 RVA: 0x00014ED7 File Offset: 0x000130D7
		internal override string ToString(object instance)
		{
			return XmlConvert.ToString((bool)instance);
		}
	}
}
