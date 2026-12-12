using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Extension methods for <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPath" />. These method provide convenince functions.
	/// TODO: Implement this class and it's visitors. These are stubs.
	/// </summary>
	/// <remarks>
	/// The values that these methods compute are not cached.
	/// </remarks>
	// Token: 0x0200004C RID: 76
	internal static class ODataPathExtensions
	{
		/// <summary>
		/// Computes the <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> of the resource identified by this <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPath" />.
		/// </summary>
		/// <param name="path">Path to compute the type for.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> of the resource, or null if the path does not identify a 
		/// resource with a type.</returns>
		// Token: 0x060001FA RID: 506 RVA: 0x00007D00 File Offset: 0x00005F00
		public static IEdmTypeReference EdmType(this ODataPath path)
		{
			return path.LastSegment.EdmType.ToTypeReference();
		}

		/// <summary>
		/// Computes the <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" /> of the resource identified by this <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPath" />.
		/// </summary>
		/// <param name="path">Path to compute the set for.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" /> of the resource, or null if the path does not identify a 
		/// resource that is part of a set.</returns>
		// Token: 0x060001FB RID: 507 RVA: 0x00007D12 File Offset: 0x00005F12
		public static IEdmEntitySet EntitySet(this ODataPath path)
		{
			return path.LastSegment.Translate<IEdmEntitySet>(new DetermineEntitySetTranslator());
		}

		/// <summary>
		/// Computes whether or not the resource identified by this <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPath" /> is a collection.
		/// </summary>
		/// <param name="path">Path to perform the computation on.</param>
		/// <returns>True if the resource if a feed or collection of primitive or complex types. False otherwise.</returns>
		// Token: 0x060001FC RID: 508 RVA: 0x00007D24 File Offset: 0x00005F24
		public static bool IsCollection(this ODataPath path)
		{
			return path.LastSegment.Translate<bool>(new IsCollectionTranslator());
		}
	}
}
