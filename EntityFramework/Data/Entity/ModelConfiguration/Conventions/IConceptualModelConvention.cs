using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;

namespace System.Data.Entity.ModelConfiguration.Conventions
{
	/// <summary>
	/// A convention that operates on the conceptual section of the model after the model is created.
	/// </summary>
	/// <typeparam name="T">The type of metadata item that this convention operates on.</typeparam>
	// Token: 0x020001D2 RID: 466
	public interface IConceptualModelConvention<T> : IConvention where T : MetadataItem
	{
		/// <summary>
		/// Applies this convention to an item in the model.
		/// </summary>
		/// <param name="item">The item to apply the convention to.</param>
		/// <param name="model">The model.</param>
		// Token: 0x06000F68 RID: 3944
		void Apply(T item, DbModel model);
	}
}
