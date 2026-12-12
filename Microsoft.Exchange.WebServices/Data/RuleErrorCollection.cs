using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of rule validation errors.
	/// </summary>
	// Token: 0x020000A1 RID: 161
	internal sealed class RuleErrorCollection : ComplexPropertyCollection<RuleError>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.RuleErrorCollection" /> class.
		/// </summary>
		// Token: 0x0600075B RID: 1883 RVA: 0x00019111 File Offset: 0x00018111
		internal RuleErrorCollection()
		{
		}

		/// <summary>
		/// Creates an RuleError object from an XML element name.
		/// </summary>
		/// <param name="xmlElementName">The XML element name from which to create the RuleError object.</param>
		/// <returns>A RuleError object.</returns>
		// Token: 0x0600075C RID: 1884 RVA: 0x00019119 File Offset: 0x00018119
		internal override RuleError CreateComplexProperty(string xmlElementName)
		{
			if (xmlElementName == "Error")
			{
				return new RuleError();
			}
			return null;
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>A RuleError object.</returns>
		// Token: 0x0600075D RID: 1885 RVA: 0x0001912F File Offset: 0x0001812F
		internal override RuleError CreateDefaultComplexProperty()
		{
			return new RuleError();
		}

		/// <summary>
		/// Retrieves the XML element name corresponding to the provided RuleError object.
		/// </summary>
		/// <param name="ruleValidationError">The RuleError object from which to determine the XML element name.</param>
		/// <returns>The XML element name corresponding to the provided RuleError object.</returns>
		// Token: 0x0600075E RID: 1886 RVA: 0x00019136 File Offset: 0x00018136
		internal override string GetCollectionItemXmlElementName(RuleError ruleValidationError)
		{
			return "Error";
		}
	}
}
