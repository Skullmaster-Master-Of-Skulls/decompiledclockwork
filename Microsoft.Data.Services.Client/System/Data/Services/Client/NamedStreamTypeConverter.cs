using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between an instance of DataServiceStreamLink and its xml representation.
	/// There is never a scenario in client which requires to do this, but since a converter
	/// is required, adding one which does nothing for namedstream.
	/// </summary>
	// Token: 0x020000AA RID: 170
	internal sealed class NamedStreamTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x0600058C RID: 1420 RVA: 0x000152B1 File Offset: 0x000134B1
		internal override object Parse(string text)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x0600058D RID: 1421 RVA: 0x000152B8 File Offset: 0x000134B8
		internal override string ToString(object instance)
		{
			throw new NotImplementedException();
		}
	}
}
