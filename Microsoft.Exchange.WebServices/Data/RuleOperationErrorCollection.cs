using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of rule operation errors.
	/// </summary>
	// Token: 0x0200009F RID: 159
	public sealed class RuleOperationErrorCollection : ComplexPropertyCollection<RuleOperationError>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.RuleOperationErrorCollection" /> class.
		/// </summary>
		// Token: 0x06000750 RID: 1872 RVA: 0x00018FAD File Offset: 0x00017FAD
		internal RuleOperationErrorCollection()
		{
		}

		/// <summary>
		/// Creates an RuleOperationError object from an XML element name.
		/// </summary>
		/// <param name="xmlElementName">The XML element name from which to create the RuleOperationError object.</param>
		/// <returns>A RuleOperationError object.</returns>
		// Token: 0x06000751 RID: 1873 RVA: 0x00018FB5 File Offset: 0x00017FB5
		internal override RuleOperationError CreateComplexProperty(string xmlElementName)
		{
			if (xmlElementName == "RuleOperationError")
			{
				return new RuleOperationError();
			}
			return null;
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>A RuleOperationError object.</returns>
		// Token: 0x06000752 RID: 1874 RVA: 0x00018FCB File Offset: 0x00017FCB
		internal override RuleOperationError CreateDefaultComplexProperty()
		{
			return new RuleOperationError();
		}

		/// <summary>
		/// Retrieves the XML element name corresponding to the provided RuleOperationError object.
		/// </summary>
		/// <param name="operationError">The RuleOperationError object from which to determine the XML element name.</param>
		/// <returns>The XML element name corresponding to the provided RuleOperationError object.</returns>
		// Token: 0x06000753 RID: 1875 RVA: 0x00018FD2 File Offset: 0x00017FD2
		internal override string GetCollectionItemXmlElementName(RuleOperationError operationError)
		{
			return "RuleOperationError";
		}
	}
}
