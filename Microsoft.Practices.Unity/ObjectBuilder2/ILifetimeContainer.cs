using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Represents a lifetime container.
	/// </summary>
	/// <remarks>
	/// A lifetime container tracks the lifetime of an object, and implements
	/// IDisposable. When the container is disposed, any objects in the
	/// container which implement IDisposable are also disposed.
	/// </remarks>
	// Token: 0x0200003D RID: 61
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Using Container suffix instead of Collection. Aligns with existing Unity nomenclature.")]
	public interface ILifetimeContainer : IEnumerable<object>, IEnumerable, IDisposable
	{
		/// <summary>
		/// Gets the number of references in the lifetime container
		/// </summary>
		/// <value>
		/// The number of references in the lifetime container
		/// </value>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000F8 RID: 248
		int Count { get; }

		/// <summary>
		/// Adds an object to the lifetime container.
		/// </summary>
		/// <param name="item">The item to be added to the lifetime container.</param>
		// Token: 0x060000F9 RID: 249
		void Add(object item);

		/// <summary>
		/// Determine if a given object is in the lifetime container.
		/// </summary>
		/// <param name="item">
		/// The item to locate in the lifetime container.
		/// </param>
		/// <returns>
		/// Returns true if the object is contained in the lifetime
		/// container; returns false otherwise.
		/// </returns>
		// Token: 0x060000FA RID: 250
		bool Contains(object item);

		/// <summary>
		/// Removes an item from the lifetime container. The item is
		/// not disposed.
		/// </summary>
		/// <param name="item">The item to be removed.</param>
		// Token: 0x060000FB RID: 251
		void Remove(object item);
	}
}
