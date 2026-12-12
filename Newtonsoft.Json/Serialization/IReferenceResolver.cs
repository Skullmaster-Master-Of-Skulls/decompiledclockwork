using System;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Used to resolve references when serializing and deserializing JSON by the <see cref="T:Newtonsoft.Json.JsonSerializer" />.
	/// </summary>
	// Token: 0x02000075 RID: 117
	public interface IReferenceResolver
	{
		/// <summary>
		/// Resolves a reference to its object.
		/// </summary>
		/// <param name="context">The serialization context.</param>
		/// <param name="reference">The reference to resolve.</param>
		/// <returns>The object that was resolved from the reference.</returns>
		// Token: 0x06000648 RID: 1608
		object ResolveReference(object context, string reference);

		/// <summary>
		/// Gets the reference for the specified object.
		/// </summary>
		/// <param name="context">The serialization context.</param>
		/// <param name="value">The object to get a reference for.</param>
		/// <returns>The reference to the object.</returns>
		// Token: 0x06000649 RID: 1609
		string GetReference(object context, object value);

		/// <summary>
		/// Determines whether the specified object is referenced.
		/// </summary>
		/// <param name="context">The serialization context.</param>
		/// <param name="value">The object to test for a reference.</param>
		/// <returns>
		/// 	<c>true</c> if the specified object is referenced; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600064A RID: 1610
		bool IsReferenced(object context, object value);

		/// <summary>
		/// Adds a reference to the specified object.
		/// </summary>
		/// <param name="context">The serialization context.</param>
		/// <param name="reference">The reference.</param>
		/// <param name="value">The object to reference.</param>
		// Token: 0x0600064B RID: 1611
		void AddReference(object context, string reference, object value);
	}
}
