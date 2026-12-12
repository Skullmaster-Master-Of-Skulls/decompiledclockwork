using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x0200009F RID: 159
	internal sealed class ClrTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x0600056D RID: 1389 RVA: 0x0001512D File Offset: 0x0001332D
		internal override object Parse(string text)
		{
			return PlatformHelper.GetTypeOrThrow(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x0600056E RID: 1390 RVA: 0x00015135 File Offset: 0x00013335
		internal override string ToString(object instance)
		{
			return ((Type)instance).AssemblyQualifiedName;
		}
	}
}
