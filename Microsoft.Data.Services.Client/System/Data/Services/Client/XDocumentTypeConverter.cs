using System;
using System.Xml.Linq;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x020000A1 RID: 161
	internal sealed class XDocumentTypeConverter : PrimitiveTypeConverter
	{
		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x06000573 RID: 1395 RVA: 0x00015168 File Offset: 0x00013368
		internal override object Parse(string text)
		{
			if (text.Length <= 0)
			{
				return new XDocument();
			}
			return XDocument.Parse(text);
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x06000574 RID: 1396 RVA: 0x0001517F File Offset: 0x0001337F
		internal override string ToString(object instance)
		{
			return instance.ToString();
		}
	}
}
