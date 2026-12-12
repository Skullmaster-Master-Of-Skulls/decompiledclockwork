using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x02000096 RID: 150
	internal sealed class GuidTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x06000552 RID: 1362 RVA: 0x00015014 File Offset: 0x00013214
		internal override object Parse(string text)
		{
			return new Guid(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x06000553 RID: 1363 RVA: 0x00015021 File Offset: 0x00013221
		internal override string ToString(object instance)
		{
			return instance.ToString();
		}
	}
}
