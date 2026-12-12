using System;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Implement this interface to allow custom annotations represented by <see cref="T:System.Data.Entity.Core.Metadata.Edm.MetadataProperty" /> instances to be
	/// serialized to and from the EDMX XML. Usually a serializer instance is set using the
	/// <see cref="M:System.Data.Entity.DbConfiguration.SetMetadataAnnotationSerializer(System.String,System.Func{System.Data.Entity.Infrastructure.IMetadataAnnotationSerializer})" /> method.
	/// </summary>
	// Token: 0x02000141 RID: 321
	public interface IMetadataAnnotationSerializer
	{
		/// <summary>
		/// Serializes the given annotation value into a string for storage in the EDMX XML.
		/// </summary>
		/// <param name="name">The name of the annotation that is being serialized.</param>
		/// <param name="value">The value to serialize.</param>
		/// <returns>The serialized value.</returns>
		// Token: 0x06000AA8 RID: 2728
		string Serialize(string name, object value);

		/// <summary>
		/// Deserializes the given string back into the expected annotation value.
		/// </summary>
		/// <param name="name">The name of the annotation that is being deserialized.</param>
		/// <param name="value">The string to deserialize.</param>
		/// <returns>The deserialized annotation value.</returns>
		// Token: 0x06000AA9 RID: 2729
		object Deserialize(string name, string value);
	}
}
