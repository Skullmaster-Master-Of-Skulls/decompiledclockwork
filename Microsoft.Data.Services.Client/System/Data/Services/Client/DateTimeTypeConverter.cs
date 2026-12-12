using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x02000093 RID: 147
	internal sealed class DateTimeTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x06000549 RID: 1353 RVA: 0x00014FAE File Offset: 0x000131AE
		internal override object Parse(string text)
		{
			return PlatformHelper.ConvertStringToDateTime(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x0600054A RID: 1354 RVA: 0x00014FBB File Offset: 0x000131BB
		internal override string ToString(object instance)
		{
			return PlatformHelper.ConvertDateTimeToString((DateTime)instance);
		}
	}
}
