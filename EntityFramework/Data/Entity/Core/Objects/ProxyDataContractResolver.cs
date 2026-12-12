using System;
using System.Data.Entity.Utilities;
using System.Runtime.Serialization;
using System.Xml;

namespace System.Data.Entity.Core.Objects
{
	/// <summary>
	/// A DataContractResolver that knows how to resolve proxy types created for persistent
	/// ignorant classes to their base types. This is used with the DataContractSerializer.
	/// </summary>
	// Token: 0x020005B7 RID: 1463
	public class ProxyDataContractResolver : DataContractResolver
	{
		/// <summary>During deserialization, maps any xsi:type information to the actual type of the persistence-ignorant object. </summary>
		/// <returns>Returns the type that the xsi:type is mapped to. Returns null if no known type was found that matches the xsi:type.</returns>
		/// <param name="typeName">The xsi:type information to map.</param>
		/// <param name="typeNamespace">The namespace of the xsi:type.</param>
		/// <param name="declaredType">The declared type.</param>
		/// <param name="knownTypeResolver">
		/// An instance of <see cref="T:System.Data.Entity.Core.Objects.ProxyDataContractResolver" />.
		/// </param>
		// Token: 0x06003A9A RID: 15002 RVA: 0x00116B40 File Offset: 0x00114D40
		public override Type ResolveName(string typeName, string typeNamespace, Type declaredType, DataContractResolver knownTypeResolver)
		{
			Check.NotEmpty(typeName, "typeName");
			Check.NotEmpty(typeNamespace, "typeNamespace");
			Check.NotNull<Type>(declaredType, "declaredType");
			Check.NotNull<DataContractResolver>(knownTypeResolver, "knownTypeResolver");
			return knownTypeResolver.ResolveName(typeName, typeNamespace, declaredType, null);
		}

		/// <summary>During serialization, maps actual types to xsi:type information.</summary>
		/// <returns>true if the type was resolved; otherwise, false.  </returns>
		/// <param name="type">The actual type of the persistence-ignorant object.</param>
		/// <param name="declaredType">The declared type.</param>
		/// <param name="knownTypeResolver">
		/// An instance of <see cref="T:System.Data.Entity.Core.Objects.ProxyDataContractResolver" />.
		/// </param>
		/// <param name="typeName">When this method returns, contains a list of xsi:type declarations.</param>
		/// <param name="typeNamespace">When this method returns, contains a list of namespaces used.</param>
		// Token: 0x06003A9B RID: 15003 RVA: 0x00116B80 File Offset: 0x00114D80
		public override bool TryResolveType(Type type, Type declaredType, DataContractResolver knownTypeResolver, out XmlDictionaryString typeName, out XmlDictionaryString typeNamespace)
		{
			Check.NotNull<Type>(type, "type");
			Check.NotNull<Type>(declaredType, "declaredType");
			Check.NotNull<DataContractResolver>(knownTypeResolver, "knownTypeResolver");
			Type objectType = ObjectContext.GetObjectType(type);
			if (objectType != type)
			{
				XmlQualifiedName schemaTypeName = this._exporter.GetSchemaTypeName(objectType);
				XmlDictionary xmlDictionary = new XmlDictionary(2);
				typeName = new XmlDictionaryString(xmlDictionary, schemaTypeName.Name, 0);
				typeNamespace = new XmlDictionaryString(xmlDictionary, schemaTypeName.Namespace, 1);
				return true;
			}
			return knownTypeResolver.TryResolveType(type, declaredType, null, out typeName, out typeNamespace);
		}

		// Token: 0x04001634 RID: 5684
		private readonly XsdDataContractExporter _exporter = new XsdDataContractExporter();
	}
}
