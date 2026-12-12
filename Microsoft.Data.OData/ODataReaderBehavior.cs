using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class that captures all the information needed to make readers behave
	/// differently when used inside of WCF Data Services or outside.
	/// </summary>
	// Token: 0x020001F1 RID: 497
	internal sealed class ODataReaderBehavior
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="formatBehaviorKind">The format behavior kind of this behavior.</param>
		/// <param name="apiBehaviorKind">The API behavior kind of this behavior.</param>
		/// <param name="allowDuplicatePropertyNames">
		/// If set to true, allows the writers to write duplicate properties of entries and 
		/// complex values (i.e., properties that have the same name). Defaults to 'false'.
		/// </param>
		/// <param name="usesV1Provider">true if the server uses a V1 provider; otherwise false.</param>
		/// <param name="typeResolver">Custom type resolver which takes both expected type and type name.
		/// This function is used instead of the IEdmModel.FindType is it's specified.
		/// The first parameter to the function is the expected type (the type infered from the parent property or specified by the external caller).
		/// The second parameter is the type name from the payload.
		/// The function should return the resolved type, or null if no such type was found.</param>
		/// <param name="odataNamespace">Custom data namespace.</param>
		/// <param name="typeScheme">Custom type scheme to use when resolving types.</param>
		// Token: 0x06000F3A RID: 3898 RVA: 0x00036C03 File Offset: 0x00034E03
		private ODataReaderBehavior(ODataBehaviorKind formatBehaviorKind, ODataBehaviorKind apiBehaviorKind, bool allowDuplicatePropertyNames, bool usesV1Provider, Func<IEdmType, string, IEdmType> typeResolver, string odataNamespace, string typeScheme)
		{
			this.formatBehaviorKind = formatBehaviorKind;
			this.apiBehaviorKind = apiBehaviorKind;
			this.allowDuplicatePropertyNames = allowDuplicatePropertyNames;
			this.usesV1Provider = usesV1Provider;
			this.typeResolver = typeResolver;
			this.odataNamespace = odataNamespace;
			this.typeScheme = typeScheme;
		}

		/// <summary>
		/// Get the default reader behavior for the OData library.
		/// </summary>
		/// <returns>The default reader behavior.</returns>
		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000F3B RID: 3899 RVA: 0x00036C40 File Offset: 0x00034E40
		internal static ODataReaderBehavior DefaultBehavior
		{
			get
			{
				return ODataReaderBehavior.defaultReaderBehavior;
			}
		}

		/// <summary>
		/// Used to specify custom type scheme. Used for compatibility with WCF DS Client.
		/// </summary>
		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000F3C RID: 3900 RVA: 0x00036C47 File Offset: 0x00034E47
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
		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000F3D RID: 3901 RVA: 0x00036C4F File Offset: 0x00034E4F
		internal string ODataNamespace
		{
			get
			{
				return this.odataNamespace;
			}
		}

		/// <summary>
		/// If set to true, allows the writers to write duplicate properties of entries and 
		/// complex values (i.e., properties that have the same name). Defaults to 'false'.
		/// </summary>
		/// <remarks>
		/// Independently of this setting duplicate property names are never allowed if one 
		/// of the duplicate property names refers to a named stream property, 
		/// an association link or a collection.
		/// </remarks>
		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000F3E RID: 3902 RVA: 0x00036C57 File Offset: 0x00034E57
		internal bool AllowDuplicatePropertyNames
		{
			get
			{
				return this.allowDuplicatePropertyNames;
			}
		}

		/// <summary>
		/// true if the server is using V1 provider; false otherwise.
		/// </summary>
		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000F3F RID: 3903 RVA: 0x00036C5F File Offset: 0x00034E5F
		internal bool UseV1ProviderBehavior
		{
			get
			{
				return this.usesV1Provider;
			}
		}

		/// <summary>
		/// Custom type resolver used by the WCF DS Client.
		/// </summary>
		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000F40 RID: 3904 RVA: 0x00036C67 File Offset: 0x00034E67
		internal Func<IEdmType, string, IEdmType> TypeResolver
		{
			get
			{
				return this.typeResolver;
			}
		}

		/// <summary>The format behavior kind of this behavior.</summary>
		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000F41 RID: 3905 RVA: 0x00036C6F File Offset: 0x00034E6F
		internal ODataBehaviorKind FormatBehaviorKind
		{
			get
			{
				return this.formatBehaviorKind;
			}
		}

		/// <summary>The API behavior kind of this behavior.</summary>
		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000F42 RID: 3906 RVA: 0x00036C77 File Offset: 0x00034E77
		internal ODataBehaviorKind ApiBehaviorKind
		{
			get
			{
				return this.apiBehaviorKind;
			}
		}

		/// <summary>Determines whether operations bound to the given entity type must be container qualified.</summary>
		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000F43 RID: 3907 RVA: 0x00036C7F File Offset: 0x00034E7F
		// (set) Token: 0x06000F44 RID: 3908 RVA: 0x00036C87 File Offset: 0x00034E87
		internal Func<IEdmEntityType, bool> OperationsBoundToEntityTypeMustBeContainerQualified
		{
			get
			{
				return this.operationsBoundToEntityTypeMustBeContainerQualified;
			}
			set
			{
				this.operationsBoundToEntityTypeMustBeContainerQualified = value;
			}
		}

		/// <summary>
		/// Create the reader behavior for the WCF Data Services client.
		/// </summary>
		/// <param name="typeResolver">Custom type resolver which takes both expected type and type name.
		/// This function is used instead of the IEdmModel.FindType is it's specified.
		/// The first parameter to the function is the expected type (the type infered from the parent property or specified by the external caller).
		/// The second parameter is the type name from the payload.
		/// The function should return the resolved type, or null if no such type was found.</param>
		/// <param name="odataNamespace">Custom data namespace.</param>
		/// <param name="typeScheme">Custom type scheme to use when resolving types.</param>
		/// <returns>The created reader behavior.</returns>
		// Token: 0x06000F45 RID: 3909 RVA: 0x00036C90 File Offset: 0x00034E90
		internal static ODataReaderBehavior CreateWcfDataServicesClientBehavior(Func<IEdmType, string, IEdmType> typeResolver, string odataNamespace, string typeScheme)
		{
			return new ODataReaderBehavior(ODataBehaviorKind.WcfDataServicesClient, ODataBehaviorKind.WcfDataServicesClient, true, false, typeResolver, odataNamespace, typeScheme);
		}

		/// <summary>
		/// Create the reader behavior for the WCF Data Services server.
		/// </summary>
		/// <param name="usesV1Provider">true if the server uses a V1 provider; otherwise false.</param>
		/// <returns>The created reader behavior.</returns>
		// Token: 0x06000F46 RID: 3910 RVA: 0x00036C9E File Offset: 0x00034E9E
		internal static ODataReaderBehavior CreateWcfDataServicesServerBehavior(bool usesV1Provider)
		{
			return new ODataReaderBehavior(ODataBehaviorKind.WcfDataServicesServer, ODataBehaviorKind.WcfDataServicesServer, true, usesV1Provider, null, "http://schemas.microsoft.com/ado/2007/08/dataservices", "http://schemas.microsoft.com/ado/2007/08/dataservices/scheme");
		}

		/// <summary>
		/// Resets the format behavior of the current reader behavior to the default format behavior.
		/// </summary>
		// Token: 0x06000F47 RID: 3911 RVA: 0x00036CB4 File Offset: 0x00034EB4
		internal void ResetFormatBehavior()
		{
			this.formatBehaviorKind = ODataBehaviorKind.Default;
			this.allowDuplicatePropertyNames = false;
			this.usesV1Provider = false;
			this.odataNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices";
			this.typeScheme = "http://schemas.microsoft.com/ado/2007/08/dataservices/scheme";
			this.operationsBoundToEntityTypeMustBeContainerQualified = null;
		}

		/// <summary>The default reader behavior for the OData library.</summary>
		// Token: 0x04000555 RID: 1365
		private static readonly ODataReaderBehavior defaultReaderBehavior = new ODataReaderBehavior(ODataBehaviorKind.Default, ODataBehaviorKind.Default, false, false, null, "http://schemas.microsoft.com/ado/2007/08/dataservices", "http://schemas.microsoft.com/ado/2007/08/dataservices/scheme");

		/// <summary>The API behavior kind of this behavior.</summary>
		// Token: 0x04000556 RID: 1366
		private readonly ODataBehaviorKind apiBehaviorKind;

		/// <summary>Custom type resolver used by the WCF DS Client.</summary>
		/// <remarks>
		/// This function is used instead of calling the IEdmModel.FindType.
		/// The first parameter to the function is the expected type (the type infered from the parent property or specified by the external caller).
		/// The second parameter is the type name from the payload.
		/// The function should return the resolved type, or null if no such type was found.
		/// </remarks>
		// Token: 0x04000557 RID: 1367
		private readonly Func<IEdmType, string, IEdmType> typeResolver;

		/// <summary>
		/// If set to true, allows the writers to write duplicate properties of entries and 
		/// complex values (i.e., properties that have the same name). Defaults to 'false'.
		/// </summary>
		// Token: 0x04000558 RID: 1368
		private bool allowDuplicatePropertyNames;

		/// <summary>true if the server uses a V1 provider; otherwise false.</summary>
		// Token: 0x04000559 RID: 1369
		private bool usesV1Provider;

		/// <summary>Used to specify custom type scheme. Used for compatibility with WCF DS Client.</summary>
		// Token: 0x0400055A RID: 1370
		private string typeScheme;

		/// <summary>Used to specify custom data namespace. Used for compatibility with WCF DS Client.</summary>
		// Token: 0x0400055B RID: 1371
		private string odataNamespace;

		/// <summary>The format behavior kind of this behavior.</summary>
		// Token: 0x0400055C RID: 1372
		private ODataBehaviorKind formatBehaviorKind;

		/// <summary>Determines whether operations bound to the given type must be container qualified.</summary>
		// Token: 0x0400055D RID: 1373
		private Func<IEdmEntityType, bool> operationsBoundToEntityTypeMustBeContainerQualified;
	}
}
