using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Class to represent the selection of all the actions and functions in a specified container.
	/// </summary>
	// Token: 0x02000067 RID: 103
	public sealed class ContainerQualifiedWildcardSelectItem : SelectItem
	{
		/// <summary>
		/// Creates an instance of this class with the specified <paramref name="container" />.
		/// </summary>
		/// <param name="container">The <see cref="T:Microsoft.Data.Edm.IEdmEntityContainer" /> whose actions and functions should be selected.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input container is null.</exception>
		// Token: 0x0600027F RID: 639 RVA: 0x0000A149 File Offset: 0x00008349
		public ContainerQualifiedWildcardSelectItem(IEdmEntityContainer container)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityContainer>(container, "container");
			this.container = container;
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.IEdmEntityContainer" /> whose actions and functions should be selected.
		/// </summary>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000A163 File Offset: 0x00008363
		public IEdmEntityContainer Container
		{
			get
			{
				return this.container;
			}
		}

		/// <summary>
		/// The <see cref="T:Microsoft.Data.Edm.IEdmEntityContainer" /> whose actions and functions should be selected.
		/// </summary>
		// Token: 0x040000A8 RID: 168
		private readonly IEdmEntityContainer container;
	}
}
