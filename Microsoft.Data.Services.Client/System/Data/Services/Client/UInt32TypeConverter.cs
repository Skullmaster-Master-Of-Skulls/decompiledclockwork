using System;
using System.Xml;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x020000A6 RID: 166
	internal sealed class UInt32TypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x06000582 RID: 1410 RVA: 0x0001520D File Offset: 0x0001340D
		internal override object Parse(string text)
		{
			return XmlConvert.ToUInt32(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x06000583 RID: 1411 RVA: 0x0001521A File Offset: 0x0001341A
		internal override string ToString(object instance)
		{
			return XmlConvert.ToString((uint)instance);
		}
	}
}
