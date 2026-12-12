using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.SessionState
{
	/// <summary>Defines the contract for the collection used by ASP.NET session state to manage session.</summary>
	// Token: 0x0200012F RID: 303
	public interface ISessionStateItemCollection : ICollection, IEnumerable
	{
		/// <summary>Gets or sets a value in the collection by name.</summary>
		/// <param name="name">The key name of the value in the collection.</param>
		/// <returns>The value in the collection with the specified name.</returns>
		// Token: 0x170005B8 RID: 1464
		object this[string name] { get; set; }

		/// <summary>Gets or sets a value in the collection by numerical index.</summary>
		/// <param name="index">The numerical index of the value in the collection.</param>
		/// <returns>The value in the collection stored at the specified index.</returns>
		// Token: 0x170005B9 RID: 1465
		object this[int index] { get; set; }

		/// <summary>Deletes an item from the collection.</summary>
		/// <param name="name">The name of the item to delete from the collection.</param>
		// Token: 0x06001230 RID: 4656
		void Remove(string name);

		/// <summary>Deletes an item at a specified index from the collection.</summary>
		/// <param name="index">The index of the item to remove from the collection.</param>
		// Token: 0x06001231 RID: 4657
		void RemoveAt(int index);

		/// <summary>Removes all values and keys from the session-state collection.</summary>
		// Token: 0x06001232 RID: 4658
		void Clear();

		/// <summary>Gets a collection of the variable names for all values stored in the collection.</summary>
		/// <returns>The <see cref="T:System.Collections.Specialized.NameObjectCollectionBase.KeysCollection" /> that contains all the collection keys.</returns>
		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06001233 RID: 4659
		NameObjectCollectionBase.KeysCollection Keys { get; }

		/// <summary>Gets or sets a value indicating whether the collection has been marked as changed.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.SessionState.SessionStateItemCollection" /> contents have been changed; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001234 RID: 4660
		// (set) Token: 0x06001235 RID: 4661
		bool Dirty { get; set; }
	}
}
