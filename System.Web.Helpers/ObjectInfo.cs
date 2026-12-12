using System;
using System.Globalization;
using System.IO;
using System.Web.WebPages;
using Microsoft.Internal.Web.Utils;

namespace System.Web.Helpers
{
	/// <summary>Renders the property names and values of the specified object and of any subobjects that it references.</summary>
	// Token: 0x02000015 RID: 21
	public static class ObjectInfo
	{
		/// <summary>Renders the property names and values of the specified object and of any subobjects.</summary>
		/// <returns>For a simple variable, returns the type and the value. For an object that contains multiple items, returns the property name or key and the value for each property.</returns>
		/// <param name="value">The object to render information for.</param>
		/// <param name="depth">Optional. Specifies the depth of nested subobjects to render information for. The default is 10.</param>
		/// <param name="enumerationLength">Optional. Specifies the maximum number of characters that the method displays for object values. The default is 1000.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="depth" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="enumerationLength" /> is less than or equal to zero.</exception>
		// Token: 0x060000F3 RID: 243 RVA: 0x000053C4 File Offset: 0x000035C4
		public static HelperResult Print(object value, int depth = 10, int enumerationLength = 1000)
		{
			if (depth < 0)
			{
				throw new ArgumentOutOfRangeException("depth", string.Format(CultureInfo.InvariantCulture, CommonResources.Argument_Must_Be_GreaterThanOrEqualTo, new object[] { 0 }));
			}
			if (enumerationLength <= 0)
			{
				throw new ArgumentOutOfRangeException("enumerationLength", string.Format(CultureInfo.InvariantCulture, CommonResources.Argument_Must_Be_GreaterThan, new object[] { 0 }));
			}
			HtmlObjectPrinter printer = new HtmlObjectPrinter(depth, enumerationLength);
			return new HelperResult(delegate(TextWriter writer)
			{
				printer.WriteTo(value, writer);
			});
		}

		// Token: 0x04000045 RID: 69
		private const int DefaultRecursionLimit = 10;

		// Token: 0x04000046 RID: 70
		private const int DefaultEnumerationLimit = 1000;
	}
}
