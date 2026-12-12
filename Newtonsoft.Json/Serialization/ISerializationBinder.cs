using System;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Allows users to control class loading and mandate what class to load.
	/// </summary>
	// Token: 0x02000076 RID: 118
	public interface ISerializationBinder
	{
		/// <summary>
		/// When implemented, controls the binding of a serialized object to a type.
		/// </summary>
		/// <param name="assemblyName">Specifies the <see cref="T:System.Reflection.Assembly" /> name of the serialized object.</param>
		/// <param name="typeName">Specifies the <see cref="T:System.Type" /> name of the serialized object</param>
		/// <returns>The type of the object the formatter creates a new instance of.</returns>
		// Token: 0x0600064C RID: 1612
		Type BindToType(string assemblyName, string typeName);

		/// <summary>
		/// When implemented, controls the binding of a serialized object to a type.
		/// </summary>
		/// <param name="serializedType">The type of the object the formatter creates a new instance of.</param>
		/// <param name="assemblyName">Specifies the <see cref="T:System.Reflection.Assembly" /> name of the serialized object.</param>
		/// <param name="typeName">Specifies the <see cref="T:System.Type" /> name of the serialized object.</param>
		// Token: 0x0600064D RID: 1613
		void BindToName(Type serializedType, out string assemblyName, out string typeName);
	}
}
