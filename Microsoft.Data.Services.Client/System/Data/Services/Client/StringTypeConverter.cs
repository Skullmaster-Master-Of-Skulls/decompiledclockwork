using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x0200009B RID: 155
	internal sealed class StringTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x06000561 RID: 1377 RVA: 0x000150B9 File Offset: 0x000132B9
		internal override object Parse(string text)
		{
			return text;
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x06000562 RID: 1378 RVA: 0x000150BC File Offset: 0x000132BC
		internal override string ToString(object instance)
		{
			return (string)instance;
		}
	}
}
