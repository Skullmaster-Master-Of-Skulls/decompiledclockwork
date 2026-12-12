using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x020000A0 RID: 160
	internal sealed class UriTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x06000570 RID: 1392 RVA: 0x0001514A File Offset: 0x0001334A
		internal override object Parse(string text)
		{
			return UriUtil.CreateUri(text, UriKind.RelativeOrAbsolute);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x06000571 RID: 1393 RVA: 0x00015153 File Offset: 0x00013353
		internal override string ToString(object instance)
		{
			return UriUtil.UriToString((Uri)instance);
		}
	}
}
