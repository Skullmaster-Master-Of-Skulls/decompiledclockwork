using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;

namespace System.Data.Entity.ModelConfiguration.Conventions
{
	/// <summary>
	/// A convention that operates on the database section of the model after the model is created.
	/// </summary>
	/// <typeparam name="T">The type of metadata item that this convention operates on.</typeparam>
	// Token: 0x020001D0 RID: 464
	public interface IStoreModelConvention<T> : IConvention where T : MetadataItem
	{
		/// <summary>
		/// Applies this convention to an item in the model.
		/// </summary>
		/// <param name="item">The item to apply the convention to.</param>
		/// <param name="model">The model.</param>
		// Token: 0x06000F63 RID: 3939
		void Apply(T item, DbModel model);
	}
}
