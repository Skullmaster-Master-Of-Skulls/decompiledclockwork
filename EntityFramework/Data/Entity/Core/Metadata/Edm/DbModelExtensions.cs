using System;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Metadata.Edm
{
	/// <summary>
	/// Extension methods for <see cref="T:System.Data.Entity.Infrastructure.DbModel" />.
	/// </summary>
	// Token: 0x02000139 RID: 313
	[Obsolete("ConceptualModel and StoreModel are now available as properties directly on DbModel.")]
	public static class DbModelExtensions
	{
		/// <summary>
		/// Gets the conceptual model from the specified DbModel.
		/// </summary>
		/// <param name="model">An instance of a class that implements IEdmModelAdapter (ex. DbModel).</param>
		/// <returns>An instance of EdmModel that represents the conceptual model.</returns>
		// Token: 0x06000A89 RID: 2697 RVA: 0x00035EFF File Offset: 0x000340FF
		[Obsolete("ConceptualModel is now available as a property directly on DbModel.")]
		public static EdmModel GetConceptualModel(this IEdmModelAdapter model)
		{
			Check.NotNull<IEdmModelAdapter>(model, "model");
			return model.ConceptualModel;
		}

		/// <summary>
		/// Gets the store model from the specified DbModel.
		/// </summary>
		/// <param name="model">An instance of a class that implements IEdmModelAdapter (ex. DbModel).</param>
		/// <returns>An instance of EdmModel that represents the store model.</returns>
		// Token: 0x06000A8A RID: 2698 RVA: 0x00035F13 File Offset: 0x00034113
		[Obsolete("StoreModel is now available as a property directly on DbModel.")]
		public static EdmModel GetStoreModel(this IEdmModelAdapter model)
		{
			Check.NotNull<IEdmModelAdapter>(model, "model");
			return model.StoreModel;
		}
	}
}
