using System;
using System.Xml.Linq;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x020000A2 RID: 162
	internal sealed class XElementTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x06000576 RID: 1398 RVA: 0x0001518F File Offset: 0x0001338F
		internal override object Parse(string text)
		{
			return XElement.Parse(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x06000577 RID: 1399 RVA: 0x00015197 File Offset: 0x00013397
		internal override string ToString(object instance)
		{
			return instance.ToString();
		}
	}
}
