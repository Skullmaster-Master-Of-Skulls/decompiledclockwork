using System;
using System.IO;

namespace Google.Apis
{
	/// <summary>Serialization interface that supports serialize and deserialize methods.</summary>
	// Token: 0x02000004 RID: 4
	public interface ISerializer
	{
		/// <summary>Gets the application format this serializer supports (e.g. "json", "xml", etc.).</summary>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11
		string Format { get; }

		/// <summary>Serializes the specified object into a Stream.</summary>
		// Token: 0x0600000C RID: 12
		void Serialize(object obj, Stream target);

		/// <summary>Serializes the specified object into a string.</summary>
		// Token: 0x0600000D RID: 13
		string Serialize(object obj);

		/// <summary>Deserializes the string into an object.</summary>
		// Token: 0x0600000E RID: 14
		T Deserialize<T>(string input);

		/// <summary>Deserializes the string into an object.</summary>
		// Token: 0x0600000F RID: 15
		object Deserialize(string input, Type type);

		/// <summary>Deserializes the stream into an object.</summary>
		// Token: 0x06000010 RID: 16
		T Deserialize<T>(Stream input);
	}
}
