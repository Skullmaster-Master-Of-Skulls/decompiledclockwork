using System;
using System.Data.Entity.Internal;
using System.Data.Entity.ModelConfiguration.Edm.Serialization;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Xml;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Contains methods used to access the Entity Data Model created by Code First in the EDMX form.
	/// These methods are typically used for debugging when there is a need to look at the model that
	/// Code First creates internally.
	/// </summary>
	// Token: 0x02000758 RID: 1880
	public static class EdmxWriter
	{
		/// <summary>
		/// Uses Code First with the given context and writes the resulting Entity Data Model to the given
		/// writer in EDMX form.  This method can only be used with context instances that use Code First
		/// and create the model internally.  The method cannot be used for contexts created using Database
		/// First or Model First, for contexts created using a pre-existing <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />, or
		/// for contexts created using a pre-existing <see cref="T:System.Data.Entity.Infrastructure.DbCompiledModel" />.
		/// </summary>
		/// <param name="context"> The context. </param>
		/// <param name="writer"> The writer. </param>
		// Token: 0x06005529 RID: 21801 RVA: 0x001729C8 File Offset: 0x00170BC8
		public static void WriteEdmx(DbContext context, XmlWriter writer)
		{
			Check.NotNull<DbContext>(context, "context");
			Check.NotNull<XmlWriter>(writer, "writer");
			InternalContext internalContext = context.InternalContext;
			if (internalContext is EagerInternalContext)
			{
				throw Error.EdmxWriter_EdmxFromObjectContextNotSupported();
			}
			DbModel modelBeingInitialized = internalContext.ModelBeingInitialized;
			if (modelBeingInitialized != null)
			{
				EdmxWriter.WriteEdmx(modelBeingInitialized, writer);
				return;
			}
			DbCompiledModel codeFirstModel = internalContext.CodeFirstModel;
			if (codeFirstModel == null)
			{
				throw Error.EdmxWriter_EdmxFromModelFirstNotSupported();
			}
			DbModelBuilder dbModelBuilder = codeFirstModel.CachedModelBuilder.Clone();
			EdmxWriter.WriteEdmx((internalContext.ModelProviderInfo == null) ? dbModelBuilder.Build(internalContext.Connection) : dbModelBuilder.Build(internalContext.ModelProviderInfo), writer);
		}

		/// <summary>
		/// Writes the Entity Data Model represented by the given <see cref="T:System.Data.Entity.Infrastructure.DbModel" /> to the
		/// given writer in EDMX form.
		/// </summary>
		/// <param name="model"> An object representing the EDM. </param>
		/// <param name="writer"> The writer. </param>
		// Token: 0x0600552A RID: 21802 RVA: 0x00172A58 File Offset: 0x00170C58
		public static void WriteEdmx(DbModel model, XmlWriter writer)
		{
			Check.NotNull<DbModel>(model, "model");
			Check.NotNull<XmlWriter>(writer, "writer");
			new EdmxSerializer().Serialize(model.DatabaseMapping, writer);
		}
	}
}
