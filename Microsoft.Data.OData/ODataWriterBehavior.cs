using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class that captures all the information needed to make writer behave
	/// differently when used inside of WCF Data Services or outside.
	/// </summary>
	// Token: 0x020001F2 RID: 498
	internal sealed class ODataWriterBehavior
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="formatBehaviorKind">The format behavior kind of this behavior.</param>
		/// <param name="apiBehaviorKind">The API behavior kind of this behavior.</param>
		/// <param name="usesV1Provider">true if the server uses a V1 provider; otherwise false.</param>
		/// <param name="allowNullValuesForNonNullablePrimitiveTypes">
		/// true to allow null values for non-nullable primitive types; otherwise false.
		/// </param>
		/// <param name="allowDuplicatePropertyNames">
		/// If set to true, allows the writers to write duplicate properties of entries 
		/// and complex values (i.e., properties that have the same name).
		/// </param>
		/// <param name="odataNamespace">Custom data namespace.</param>
		/// <param name="typeScheme">Custom type scheme to use when resolving types.</param>
		// Token: 0x06000F49 RID: 3913 RVA: 0x00036D03 File Offset: 0x00034F03
		private ODataWriterBehavior(ODataBehaviorKind formatBehaviorKind, ODataBehaviorKind apiBehaviorKind, bool usesV1Provider, bool allowNullValuesForNonNullablePrimitiveTypes, bool allowDuplicatePropertyNames, string odataNamespace, string typeScheme)
		{
			this.formatBehaviorKind = formatBehaviorKind;
			this.apiBehaviorKind = apiBehaviorKind;
			this.usesV1Provider = usesV1Provider;
			this.allowNullValuesForNonNullablePrimitiveTypes = allowNullValuesForNonNullablePrimitiveTypes;
			this.allowDuplicatePropertyNames = allowDuplicatePropertyNames;
			this.odataNamespace = odataNamespace;
			this.typeScheme = typeScheme;
		}

		/// <summary>
		/// Get the default writer behavior.
		/// </summary>
		/// <returns>The default writer behavior.</returns>
		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000F4A RID: 3914 RVA: 0x00036D40 File Offset: 0x00034F40
		internal static ODataWriterBehavior DefaultBehavior
		{
			get
			{
				return ODataWriterBehavior.defaultWriterBehavior;
			}
		}

		/// <summary>
		/// Used to specify custom type scheme. Used for compatibility with WCF DS Client.
		/// </summary>
		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000F4B RID: 3915 RVA: 0x00036D47 File Offset: 0x00034F47
		internal string ODataTypeScheme
		{
			get
			{
				return this.typeScheme;
			}
		}

		/// <summary>
		/// Used to specify custom data namespace. Used for compatibility with WCF DS Client.
		/// </summary>
		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000F4C RID: 3916 RVA: 0x00036D4F File Offset: 0x00034F4F
		internal string ODataNamespace
		{
			get
			{
				return this.odataNamespace;
			}
		}

		/// <summary>
		/// EPM mappings are defined on entity types but not on complex types.  For entity types, the EPM mapping for each of its primitive properties stay the same.
		/// For complex types however, the EPM mappings changes depending on the entity type each complex property is declared on.
		/// For example, if the "Customer" entity type has the properties Address1 and Address2 both of the complex type "Address".  If properties in Address1
		/// are not mapped while properties in Address2 are mapped with KeepInContent=false, when we serialze the Address type in atom format, we keep properties of
		/// Address1 in content while skipping properties of Address2 from the content.  Thus the same complex type can get serialized differently for each instance
		/// of the type.
		///
		/// Astoria has a bug for V1 providers in which it creates and caches EPM information on the complex type itself the first time it serializes
		/// an instance of the complex type.  So subsequent writes will serialize the complex type the same way regardless of its EPM mapping.
		/// This creates the following 2 problems:
		/// 1. If a primitive property of a complex type is not part of a EPM mapping or has KeepInContent=true the first time it's serialized, the property will always
		///    be serialized in the content for the remaining lifetime of the service, even for instances where KeepInContent=false.
		/// 2. If a primitive property of a complex type has KeepInContent=false the first time it's serialized, the property will always be missing in the content
		///    for the remaining lifetime of the service, even for instances that do not belong to a EPM mapping or have KeepInContent=true.
		/// Unfortunately we cannot fix issue 1 because it can break existing third party clients.  We have to fix issue 2 because it is a data corruption issue.
		///
		/// The solution is to remember on the first write whether a primitive property of a complex type is serialized in content or not.  On subsequent writes
		/// to the same property, we will always keep it in content if the initial write is in content.  Otherwise we calculate whether it should be in content
		/// based on ShouldWritePropertyInContent.
		///
		/// NOTE: this assumes that the complex type in question does not change throughout the lifetime of the service.
		///
		/// See bug 174185.
		/// </summary>
		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x00036D57 File Offset: 0x00034F57
		internal bool UseV1ProviderBehavior
		{
			get
			{
				return this.usesV1Provider;
			}
		}

		/// <summary>
		/// If set to true, the writers will allow writing null values even if the metadata specifies a non-nullable primitive type.
		/// </summary>
		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000F4E RID: 3918 RVA: 0x00036D5F File Offset: 0x00034F5F
		internal bool AllowNullValuesForNonNullablePrimitiveTypes
		{
			get
			{
				return this.allowNullValuesForNonNullablePrimitiveTypes;
			}
		}

		/// <summary>
		/// If set to true, allows the writers to write duplicate properties of entries and complex values (i.e., properties that have the same name). Defaults to 'false'.
		/// </summary>
		/// <remarks>
		/// Independently of this setting duplicate property names are never allowed if one of the duplicate property names refers to
		/// a named stream property, an association link or a collection.
		/// </remarks>
		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000F4F RID: 3919 RVA: 0x00036D67 File Offset: 0x00034F67
		internal bool AllowDuplicatePropertyNames
		{
			get
			{
				return this.allowDuplicatePropertyNames;
			}
		}

		/// <summary>The format behavior kind of this behavior.</summary>
		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000F50 RID: 3920 RVA: 0x00036D6F File Offset: 0x00034F6F
		internal ODataBehaviorKind FormatBehaviorKind
		{
			get
			{
				return this.formatBehaviorKind;
			}
		}

		/// <summary>The API behavior kind of this behavior.</summary>
		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000F51 RID: 3921 RVA: 0x00036D77 File Offset: 0x00034F77
		internal ODataBehaviorKind ApiBehaviorKind
		{
			get
			{
				return this.apiBehaviorKind;
			}
		}

		/// <summary>
		/// Create the writer behavior for the WCF Data Services client.
		/// </summary>
		/// <param name="odataNamespace">Custom data namespace.</param>
		/// <param name="typeScheme">Custom type scheme to use when resolving types.</param>
		/// <returns>The created writer behavior.</returns>
		// Token: 0x06000F52 RID: 3922 RVA: 0x00036D7F File Offset: 0x00034F7F
		internal static ODataWriterBehavior CreateWcfDataServicesClientBehavior(string odataNamespace, string typeScheme)
		{
			return new ODataWriterBehavior(ODataBehaviorKind.WcfDataServicesClient, ODataBehaviorKind.WcfDataServicesClient, false, false, false, odataNamespace, typeScheme);
		}

		/// <summary>
		/// Create the writer behavior for the WCF Data Services server.
		/// </summary>
		/// <param name="usesV1Provider">true if the server uses a V1 provider; otherwise false.</param>
		/// <returns>The created writer behavior.</returns>
		// Token: 0x06000F53 RID: 3923 RVA: 0x00036D8D File Offset: 0x00034F8D
		internal static ODataWriterBehavior CreateWcfDataServicesServerBehavior(bool usesV1Provider)
		{
			return new ODataWriterBehavior(ODataBehaviorKind.WcfDataServicesServer, ODataBehaviorKind.WcfDataServicesServer, usesV1Provider, true, true, "http://schemas.microsoft.com/ado/2007/08/dataservices", "http://schemas.microsoft.com/ado/2007/08/dataservices/scheme");
		}

		/// <summary>
		/// Resets the format behavior of the current writer behavior to the default format behavior.
		/// </summary>
		// Token: 0x06000F54 RID: 3924 RVA: 0x00036DA3 File Offset: 0x00034FA3
		internal void UseDefaultFormatBehavior()
		{
			this.formatBehaviorKind = ODataBehaviorKind.Default;
			this.usesV1Provider = false;
			this.allowNullValuesForNonNullablePrimitiveTypes = false;
			this.allowDuplicatePropertyNames = false;
			this.odataNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices";
			this.typeScheme = "http://schemas.microsoft.com/ado/2007/08/dataservices/scheme";
		}

		/// <summary>The default writer behavior for the OData library.</summary>
		// Token: 0x0400055E RID: 1374
		private static readonly ODataWriterBehavior defaultWriterBehavior = new ODataWriterBehavior(ODataBehaviorKind.Default, ODataBehaviorKind.Default, false, false, false, "http://schemas.microsoft.com/ado/2007/08/dataservices", "http://schemas.microsoft.com/ado/2007/08/dataservices/scheme");

		/// <summary>The API behavior kind of this behavior.</summary>
		// Token: 0x0400055F RID: 1375
		private readonly ODataBehaviorKind apiBehaviorKind;

		/// <summary>true if the server uses a V1 provider; otherwise false.</summary>
		// Token: 0x04000560 RID: 1376
		private bool usesV1Provider;

		/// <summary>true to allow null values for non-nullable primitive types; otherwise false.</summary>
		// Token: 0x04000561 RID: 1377
		private bool allowNullValuesForNonNullablePrimitiveTypes;

		/// <summary>
		/// If set to true, allows the writers to write duplicate properties of entries and complex values 
		/// (i.e., properties that have the same name). Defaults to 'false'.
		/// </summary>
		// Token: 0x04000562 RID: 1378
		private bool allowDuplicatePropertyNames;

		/// <summary>Used to specify custom type scheme. Used for compatibility with WCF DS Client.</summary>
		// Token: 0x04000563 RID: 1379
		private string typeScheme;

		/// <summary>Used to specify custom data namespace. Used for compatibility with WCF DS Client.</summary>
		// Token: 0x04000564 RID: 1380
		private string odataNamespace;

		/// <summary>The format behavior kind of this behavior.</summary>
		// Token: 0x04000565 RID: 1381
		private ODataBehaviorKind formatBehaviorKind;
	}
}
