using System;
using System.Xml;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x020000A3 RID: 163
	internal sealed class DateTimeOffsetTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x06000579 RID: 1401 RVA: 0x000151A7 File Offset: 0x000133A7
		internal override object Parse(string text)
		{
			return PlatformHelper.ConvertStringToDateTimeOffset(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x0600057A RID: 1402 RVA: 0x000151B4 File Offset: 0x000133B4
		internal override string ToString(object instance)
		{
			return XmlConvert.ToString((DateTimeOffset)instance);
		}
	}
}
