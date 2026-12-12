using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x0200009E RID: 158
	internal sealed class CharArrayTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x0600056A RID: 1386 RVA: 0x00015110 File Offset: 0x00013310
		internal override object Parse(string text)
		{
			return text.ToCharArray();
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x0600056B RID: 1387 RVA: 0x00015118 File Offset: 0x00013318
		internal override string ToString(object instance)
		{
			return new string((char[])instance);
		}
	}
}
