using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents permission set property definition.
	/// </summary>
	// Token: 0x020002D7 RID: 727
	internal class PermissionSetPropertyDefinition : ComplexPropertyDefinitionBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.PermissionSetPropertyDefinition" /> class.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <param name="uri">The URI.</param>
		/// <param name="flags">The flags.</param>
		/// <param name="version">The version.</param>
		// Token: 0x060019CA RID: 6602 RVA: 0x00045FE8 File Offset: 0x00044FE8
		internal PermissionSetPropertyDefinition(string xmlElementName, string uri, PropertyDefinitionFlags flags, ExchangeVersion version)
			: base(xmlElementName, uri, flags, version)
		{
		}

		/// <summary>
		/// Creates the property instance.
		/// </summary>
		/// <param name="owner">The owner.</param>
		/// <returns>ComplexProperty.</returns>
		// Token: 0x060019CB RID: 6603 RVA: 0x00045FF8 File Offset: 0x00044FF8
		internal override ComplexProperty CreatePropertyInstance(ServiceObject owner)
		{
			Folder folder = owner as Folder;
			EwsUtilities.Assert(folder != null, "PermissionCollectionPropertyDefinition.CreatePropertyInstance", "The owner parameter is not of type Folder or a derived class.");
			return new FolderPermissionCollection(folder);
		}

		/// <summary>
		/// Gets the property type.
		/// </summary>
		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x060019CC RID: 6604 RVA: 0x00046028 File Offset: 0x00045028
		public override Type Type
		{
			get
			{
				return typeof(FolderPermissionCollection);
			}
		}
	}
}
