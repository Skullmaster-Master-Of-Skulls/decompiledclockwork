using System;
using System.Data.Services.Client.Metadata;
using Microsoft.Data.Edm;

namespace System.Data.Services.Client.Materialization
{
	/// <summary>
	/// Context for materialization of OData values
	/// </summary>
	// Token: 0x02000053 RID: 83
	internal interface IODataMaterializerContext
	{
		/// <summary>
		/// Gets a value indicating whether Ignore missing properties is set or not
		/// </summary>
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002AD RID: 685
		bool IgnoreMissingProperties { get; }

		/// <summary>
		/// Gets a value indicated the Client Edm Model
		/// </summary>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002AE RID: 686
		ClientEdmModel Model { get; }

		/// <summary>
		/// Gets the materialization Events
		/// </summary>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002AF RID: 687
		DataServiceClientResponsePipelineConfiguration ResponsePipeline { get; }

		/// <summary>
		/// Gets the value which indicates whether auto nulls check in expand paths in enabled.
		/// </summary>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002B0 RID: 688
		bool AutoNullPropagation { get; }

		/// <summary>
		/// Resolves the client type that should be used for materialization.
		/// </summary>
		/// <param name="expectedType">Expected client clr type based on the API called.</param>
		/// <param name="readerTypeName">
		/// The name surfaced by the ODataLib reader. 
		/// If we have a server model, this will be a server type name that needs to be resolved. 
		/// If not, then this will already be a client type name.</param>
		/// <returns>The resolved annotation for the client type to materialize into.</returns>
		// Token: 0x060002B1 RID: 689
		ClientTypeAnnotation ResolveTypeForMaterialization(Type expectedType, string readerTypeName);

		/// <summary>
		/// Resolves the expected EDM type to give to the ODataLib reader based on a client CLR type.
		/// </summary>
		/// <param name="clientClrType">The client side CLR type.</param>
		/// <returns>The resolved EDM type to provide to ODataLib.</returns>
		// Token: 0x060002B2 RID: 690
		IEdmType ResolveExpectedTypeForReading(Type clientClrType);
	}
}
