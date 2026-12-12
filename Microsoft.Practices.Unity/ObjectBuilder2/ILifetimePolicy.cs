using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// A <see cref="T:Microsoft.Practices.ObjectBuilder2.IBuilderPolicy" /> that controls how instances are
	/// persisted and recovered from an external store. Used to implement
	/// things like singletons and per-http-request lifetime.
	/// </summary>
	// Token: 0x0200001D RID: 29
	public interface ILifetimePolicy : IBuilderPolicy
	{
		/// <summary>
		/// Retrieve a value from the backing store associated with this Lifetime policy.
		/// </summary>
		/// <returns>the object desired, or null if no such object is currently stored.</returns>
		// Token: 0x06000064 RID: 100
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This operation could be slow, we want a method.")]
		object GetValue();

		/// <summary>
		/// Stores the given value into backing store for retrieval later.
		/// </summary>
		/// <param name="newValue">The object to store.</param>
		// Token: 0x06000065 RID: 101
		void SetValue(object newValue);

		/// <summary>
		/// Remove the value this lifetime policy is managing from backing store.
		/// </summary>
		// Token: 0x06000066 RID: 102
		void RemoveValue();
	}
}
