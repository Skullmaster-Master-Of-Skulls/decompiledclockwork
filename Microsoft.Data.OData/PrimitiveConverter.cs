using System;
using System.Collections.Generic;
using System.Spatial;
using System.Xml;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Handles serialization and deserialization for a specified set of primitive types.
	/// </summary>
	// Token: 0x02000241 RID: 577
	internal sealed class PrimitiveConverter
	{
		/// <summary>
		/// Create a new instance of the converter.
		/// </summary>
		/// <param name="spatialPrimitiveTypeConverters">Set of type converters to register for the ISpatial based values.</param>
		// Token: 0x0600126F RID: 4719 RVA: 0x00045534 File Offset: 0x00043734
		internal PrimitiveConverter(KeyValuePair<Type, IPrimitiveTypeConverter>[] spatialPrimitiveTypeConverters)
		{
			this.spatialPrimitiveTypeConverters = new Dictionary<Type, IPrimitiveTypeConverter>(EqualityComparer<Type>.Default);
			foreach (KeyValuePair<Type, IPrimitiveTypeConverter> keyValuePair in spatialPrimitiveTypeConverters)
			{
				this.spatialPrimitiveTypeConverters.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}

		/// <summary>PrimitiveConverter instance for use by the Atom and Json readers and writers.</summary>
		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x0004558D File Offset: 0x0004378D
		internal static PrimitiveConverter Instance
		{
			get
			{
				return PrimitiveConverter.primitiveConverter;
			}
		}

		/// <summary>
		/// Try to create an object of type <paramref name="targetType" /> from the value in <paramref name="reader" />.
		/// </summary>
		/// <param name="reader">XmlReader to use to read the value.</param>
		/// <param name="targetType">Expected type of the value in the reader.</param>
		/// <param name="tokenizedPropertyValue">Object of type <paramref name="targetType" />, null if no object could be created.</param>
		/// <returns>True if the value was converted to the specified type, otherwise false.</returns>
		// Token: 0x06001271 RID: 4721 RVA: 0x00045594 File Offset: 0x00043794
		internal bool TryTokenizeFromXml(XmlReader reader, Type targetType, out object tokenizedPropertyValue)
		{
			tokenizedPropertyValue = null;
			IPrimitiveTypeConverter primitiveTypeConverter;
			if (this.TryGetConverter(targetType, out primitiveTypeConverter))
			{
				tokenizedPropertyValue = primitiveTypeConverter.TokenizeFromXml(reader);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Try to write the XML representation of <paramref name="instance" /> to the specified <paramref name="writer" />
		/// </summary>
		/// <param name="instance">Object to convert to XML representation.</param>
		/// <param name="writer">XmlWriter to use to write the converted value.</param>
		/// <returns>True if the value was written, otherwise false.</returns>
		// Token: 0x06001272 RID: 4722 RVA: 0x000455D8 File Offset: 0x000437D8
		internal bool TryWriteAtom(object instance, XmlWriter writer)
		{
			return this.TryWriteValue(instance, delegate(IPrimitiveTypeConverter ptc)
			{
				ptc.WriteAtom(instance, writer);
			});
		}

		/// <summary>
		/// Try to write the Verbose JSON representation of <paramref name="instance" /> using a registered primitive type converter
		/// </summary>
		/// <param name="instance">Object to convert to JSON representation.</param>
		/// <param name="jsonWriter">JsonWriter instance to write to.</param>
		/// <param name="typeName">Type name of the instance. If the type name is null, the type name is not written.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x06001273 RID: 4723 RVA: 0x00045614 File Offset: 0x00043814
		internal void WriteVerboseJson(object instance, IJsonWriter jsonWriter, string typeName, ODataVersion odataVersion)
		{
			Type type = instance.GetType();
			IPrimitiveTypeConverter primitiveTypeConverter;
			this.TryGetConverter(type, out primitiveTypeConverter);
			primitiveTypeConverter.WriteVerboseJson(instance, jsonWriter, typeName, odataVersion);
		}

		/// <summary>
		/// Try to write the JSON Lite representation of <paramref name="instance" /> using a registered primitive type converter
		/// </summary>
		/// <param name="instance">Object to convert to JSON representation.</param>
		/// <param name="jsonWriter">JsonWriter instance to write to.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x06001274 RID: 4724 RVA: 0x00045640 File Offset: 0x00043840
		internal void WriteJsonLight(object instance, IJsonWriter jsonWriter, ODataVersion odataVersion)
		{
			Type type = instance.GetType();
			IPrimitiveTypeConverter primitiveTypeConverter;
			this.TryGetConverter(type, out primitiveTypeConverter);
			primitiveTypeConverter.WriteJsonLight(instance, jsonWriter, odataVersion);
		}

		/// <summary>
		/// Tries to write the value of object instance using a registered primitive type converter.
		/// </summary>
		/// <param name="instance">Object to write.</param>
		/// <param name="writeMethod">Method to use when writing the value, if a registered converter is found for the type.</param>
		/// <returns>True if the value was written using a registered primitive type converter, otherwise false.</returns>
		// Token: 0x06001275 RID: 4725 RVA: 0x00045668 File Offset: 0x00043868
		private bool TryWriteValue(object instance, Action<IPrimitiveTypeConverter> writeMethod)
		{
			Type type = instance.GetType();
			IPrimitiveTypeConverter primitiveTypeConverter;
			if (this.TryGetConverter(type, out primitiveTypeConverter))
			{
				writeMethod(primitiveTypeConverter);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Get the primitive type converter for the given type.
		/// </summary>
		/// <param name="type">Clr type whose primitive type converter needs to be returned.</param>
		/// <param name="primitiveTypeConverter">Converter for the given clr type.</param>
		/// <returns>True if a converter was found for the given type, otherwise returns false.</returns>
		// Token: 0x06001276 RID: 4726 RVA: 0x00045694 File Offset: 0x00043894
		private bool TryGetConverter(Type type, out IPrimitiveTypeConverter primitiveTypeConverter)
		{
			if (typeof(ISpatial).IsAssignableFrom(type))
			{
				KeyValuePair<Type, IPrimitiveTypeConverter> keyValuePair = new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(object), null);
				foreach (KeyValuePair<Type, IPrimitiveTypeConverter> keyValuePair2 in this.spatialPrimitiveTypeConverters)
				{
					if (keyValuePair2.Key.IsAssignableFrom(type) && keyValuePair.Key.IsAssignableFrom(keyValuePair2.Key))
					{
						keyValuePair = keyValuePair2;
					}
				}
				primitiveTypeConverter = keyValuePair.Value;
				return keyValuePair.Value != null;
			}
			primitiveTypeConverter = null;
			return false;
		}

		/// <summary>Instance of GeographyTypeConverter to register for all Geography types.</summary>
		// Token: 0x040006AA RID: 1706
		private static readonly IPrimitiveTypeConverter geographyTypeConverter = new GeographyTypeConverter();

		/// <summary>Instance of GeographyTypeConverter to register for all Geography types.</summary>
		// Token: 0x040006AB RID: 1707
		private static readonly IPrimitiveTypeConverter geometryTypeConverter = new GeometryTypeConverter();

		/// <summary>Set of type converters that implement their own conversion using IPrimitiveTypeConverter.</summary>
		// Token: 0x040006AC RID: 1708
		private static readonly PrimitiveConverter primitiveConverter = new PrimitiveConverter(new KeyValuePair<Type, IPrimitiveTypeConverter>[]
		{
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeographyPoint), PrimitiveConverter.geographyTypeConverter),
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeographyLineString), PrimitiveConverter.geographyTypeConverter),
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeographyPolygon), PrimitiveConverter.geographyTypeConverter),
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeographyCollection), PrimitiveConverter.geographyTypeConverter),
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeographyMultiPoint), PrimitiveConverter.geographyTypeConverter),
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeographyMultiLineString), PrimitiveConverter.geographyTypeConverter),
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeographyMultiPolygon), PrimitiveConverter.geographyTypeConverter),
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(Geography), PrimitiveConverter.geographyTypeConverter),
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeometryPoint), PrimitiveConverter.geometryTypeConverter),
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeometryLineString), PrimitiveConverter.geometryTypeConverter),
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeometryPolygon), PrimitiveConverter.geometryTypeConverter),
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeometryCollection), PrimitiveConverter.geometryTypeConverter),
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeometryMultiPoint), PrimitiveConverter.geometryTypeConverter),
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeometryMultiLineString), PrimitiveConverter.geometryTypeConverter),
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeometryMultiPolygon), PrimitiveConverter.geometryTypeConverter),
			new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(Geometry), PrimitiveConverter.geometryTypeConverter)
		});

		/// <summary>Set of type converters that are known to this instance which convert values based on the ISpatial type.</summary>
		// Token: 0x040006AD RID: 1709
		private readonly Dictionary<Type, IPrimitiveTypeConverter> spatialPrimitiveTypeConverters;
	}
}
