using System;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of Internet message headers.
	/// </summary>
	// Token: 0x0200006C RID: 108
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class InternetMessageHeaderCollection : ComplexPropertyCollection<InternetMessageHeader>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.InternetMessageHeaderCollection" /> class.
		/// </summary>
		// Token: 0x06000503 RID: 1283 RVA: 0x00011F48 File Offset: 0x00010F48
		internal InternetMessageHeaderCollection()
		{
		}

		/// <summary>
		/// Creates the complex property.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>InternetMessageHeader instance.</returns>
		// Token: 0x06000504 RID: 1284 RVA: 0x00011F50 File Offset: 0x00010F50
		internal override InternetMessageHeader CreateComplexProperty(string xmlElementName)
		{
			return new InternetMessageHeader();
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>InternetMessageHeader instance.</returns>
		// Token: 0x06000505 RID: 1285 RVA: 0x00011F57 File Offset: 0x00010F57
		internal override InternetMessageHeader CreateDefaultComplexProperty()
		{
			return new InternetMessageHeader();
		}

		/// <summary>
		/// Gets the name of the collection item XML element.
		/// </summary>
		/// <param name="complexProperty">The complex property.</param>
		/// <returns>XML element name.</returns>
		// Token: 0x06000506 RID: 1286 RVA: 0x00011F5E File Offset: 0x00010F5E
		internal override string GetCollectionItemXmlElementName(InternetMessageHeader complexProperty)
		{
			return "InternetMessageHeader";
		}

		/// <summary>
		/// Find a specific header in the collection.
		/// </summary>
		/// <param name="name">The name of the header to locate.</param>
		/// <returns>An InternetMessageHeader representing the header with the specified name; null if no header with the specified name was found.</returns>
		// Token: 0x06000507 RID: 1287 RVA: 0x00011F68 File Offset: 0x00010F68
		public InternetMessageHeader Find(string name)
		{
			foreach (InternetMessageHeader internetMessageHeader in this)
			{
				if (string.Compare(name, internetMessageHeader.Name, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return internetMessageHeader;
				}
			}
			return null;
		}
	}
}
