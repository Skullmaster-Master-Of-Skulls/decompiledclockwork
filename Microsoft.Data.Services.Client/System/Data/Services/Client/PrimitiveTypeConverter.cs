using System;
using System.Xml;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Convert between primitive types to string and xml representation
	/// </summary>
	// Token: 0x0200008E RID: 142
	internal class PrimitiveTypeConverter
	{
		/// <summary>
		/// Constructor
		/// </summary>
		// Token: 0x06000535 RID: 1333 RVA: 0x00014E8E File Offset: 0x0001308E
		protected PrimitiveTypeConverter()
		{
		}

		/// <summary>
		/// Create a parser token from xml feed
		/// </summary>
		/// <param name="reader">The xml reader</param>
		/// <remarks>The reader is expected to be placed at the beginning of the element, and after this method call, the reader will be placed
		/// at the EndElement, such that the next Element will be read in the next Read call.</remarks>
		/// <returns>token</returns>
		// Token: 0x06000536 RID: 1334 RVA: 0x00014E98 File Offset: 0x00013098
		internal virtual PrimitiveParserToken TokenizeFromXml(XmlReader reader)
		{
			string text = MaterializeAtom.ReadElementString(reader, true);
			if (text != null)
			{
				return new TextPrimitiveParserToken(text);
			}
			return null;
		}

		/// <summary>
		/// Create a parser token from text representation ($value end points)
		/// </summary>
		/// <param name="text">The text form reprensentation</param>
		/// <returns>token</returns>
		// Token: 0x06000537 RID: 1335 RVA: 0x00014EB8 File Offset: 0x000130B8
		internal virtual PrimitiveParserToken TokenizeFromText(string text)
		{
			return new TextPrimitiveParserToken(text);
		}

		/// <summary>
		/// Create an instance of primitive type from a string representation
		/// </summary>
		/// <param name="text">The string representation</param>
		/// <returns>An instance of primitive type</returns>
		// Token: 0x06000538 RID: 1336 RVA: 0x00014EC0 File Offset: 0x000130C0
		internal virtual object Parse(string text)
		{
			return text;
		}

		/// <summary>
		/// Convert an instance of primitive type to string
		/// </summary>
		/// <param name="instance">The instance</param>
		/// <returns>The string representation of the instance</returns>
		// Token: 0x06000539 RID: 1337 RVA: 0x00014EC3 File Offset: 0x000130C3
		internal virtual string ToString(object instance)
		{
			throw new NotImplementedException();
		}
	}
}
