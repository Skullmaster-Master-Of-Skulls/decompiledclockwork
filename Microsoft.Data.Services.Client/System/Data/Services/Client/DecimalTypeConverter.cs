using System;
using System.Xml;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x02000094 RID: 148
	internal sealed class DecimalTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x0600054C RID: 1356 RVA: 0x00014FD0 File Offset: 0x000131D0
		internal override object Parse(string text)
		{
			return XmlConvert.ToDecimal(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x0600054D RID: 1357 RVA: 0x00014FDD File Offset: 0x000131DD
		internal override string ToString(object instance)
		{
			return XmlConvert.ToString((decimal)instance);
		}
	}
}
