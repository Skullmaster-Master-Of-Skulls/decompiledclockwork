using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Services.Client.Metadata;
using System.Xml.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.OData;
using Microsoft.Data.OData.Json;
using Microsoft.Data.OData.Metadata;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Component for converting properties on client types into instance of <see cref="T:Microsoft.Data.OData.ODataProperty" /> in order to serialize insert/update payloads.
	/// </summary>
	// Token: 0x0200008D RID: 141
	internal class ODataPropertyConverter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.ODataPropertyConverter" /> class.
		/// </summary>
		/// <param name="requestInfo">The request info.</param>
		// Token: 0x06000529 RID: 1321 RVA: 0x000148B2 File Offset: 0x00012AB2
		internal ODataPropertyConverter(RequestInfo requestInfo)
		{
			this.requestInfo = requestInfo;
		}

		/// <summary>
		/// Creates a list of ODataProperty instances for the given set of properties.
		/// </summary>
		/// <param name="resource">Instance of the resource which is getting serialized.</param>
		/// <param name="serverTypeName">The server type name of the entity whose properties are being populated.</param>
		/// <param name="properties">The properties to populate into instance of ODataProperty.</param>
		/// <returns>Populated ODataProperty instances for the given properties.</returns>
		// Token: 0x0600052A RID: 1322 RVA: 0x000148C4 File Offset: 0x00012AC4
		internal IEnumerable<ODataProperty> PopulateProperties(object resource, string serverTypeName, IEnumerable<ClientPropertyAnnotation> properties)
		{
			List<ODataProperty> list = new List<ODataProperty>();
			foreach (ClientPropertyAnnotation clientPropertyAnnotation in properties)
			{
				object value = clientPropertyAnnotation.GetValue(resource);
				ODataValue odataValue;
				if (this.TryConvertPropertyValue(clientPropertyAnnotation, value, null, out odataValue))
				{
					list.Add(new ODataProperty
					{
						Name = clientPropertyAnnotation.EdmProperty.Name,
						Value = odataValue
					});
					this.AddTypeAnnotationNotDeclaredOnServer(serverTypeName, clientPropertyAnnotation, odataValue);
				}
			}
			return list;
		}

		/// <summary>
		/// Creates and returns an ODataComplexValue from the given value.
		/// </summary>
		/// <param name="complexType">The value type.</param>
		/// <param name="value">The complex value.</param>
		/// <param name="propertyName">If the value is a property, then it represents the name of the property. Can be null, for non-property.</param>
		/// <param name="isCollectionItem">True, if the value is an item in a collection, false otherwise.</param>
		/// <param name="visitedComplexTypeObjects">Set of instances of complex types encountered in the hierarchy. Used to detect cycles.</param>
		/// <returns>An ODataComplexValue representing the given value.</returns>
		// Token: 0x0600052B RID: 1323 RVA: 0x00014958 File Offset: 0x00012B58
		internal ODataComplexValue CreateODataComplexValue(Type complexType, object value, string propertyName, bool isCollectionItem, HashSet<object> visitedComplexTypeObjects)
		{
			ClientEdmModel model = this.requestInfo.Model;
			ClientTypeAnnotation clientTypeAnnotation = model.GetClientTypeAnnotation(complexType);
			if (value == null)
			{
				return null;
			}
			if (visitedComplexTypeObjects == null)
			{
				visitedComplexTypeObjects = new HashSet<object>(ReferenceEqualityComparer<object>.Instance);
			}
			else if (visitedComplexTypeObjects.Contains(value))
			{
				if (propertyName != null)
				{
					throw Error.InvalidOperation(Strings.Serializer_LoopsNotAllowedInComplexTypes(propertyName));
				}
				throw Error.InvalidOperation(Strings.Serializer_LoopsNotAllowedInNonPropertyComplexTypes(clientTypeAnnotation.ElementTypeName));
			}
			visitedComplexTypeObjects.Add(value);
			ODataComplexValue odataComplexValue = new ODataComplexValue();
			if (!this.requestInfo.Format.UsingAtom)
			{
				odataComplexValue.TypeName = clientTypeAnnotation.ElementTypeName;
			}
			if (!isCollectionItem)
			{
				odataComplexValue.SetAnnotation<SerializationTypeNameAnnotation>(new SerializationTypeNameAnnotation
				{
					TypeName = this.requestInfo.GetServerTypeName(clientTypeAnnotation)
				});
			}
			odataComplexValue.Properties = this.PopulateProperties(value, clientTypeAnnotation.PropertiesToSerialize(), visitedComplexTypeObjects);
			visitedComplexTypeObjects.Remove(value);
			return odataComplexValue;
		}

		/// <summary>
		/// Creates and returns an ODataCollectionValue from the given value.
		/// </summary>
		/// <param name="collectionItemType">The type of the value.</param>
		/// <param name="propertyName">If the value is a property, then it represents the name of the property. Can be null, for non-property.</param>
		/// <param name="value">The value.</param>
		/// <param name="visitedComplexTypeObjects">Set of instances of complex types encountered in the hierarchy. Used to detect cycles.</param>
		/// <returns>An ODataCollectionValue representing the given value.</returns>
		// Token: 0x0600052C RID: 1324 RVA: 0x00014A90 File Offset: 0x00012C90
		internal ODataCollectionValue CreateODataCollection(Type collectionItemType, string propertyName, object value, HashSet<object> visitedComplexTypeObjects)
		{
			WebUtil.ValidateCollection(collectionItemType, value, propertyName);
			PrimitiveType primitiveType;
			bool flag = PrimitiveType.TryGetPrimitiveType(collectionItemType, out primitiveType);
			ODataCollectionValue odataCollectionValue = new ODataCollectionValue();
			IEnumerable enumerable = (IEnumerable)value;
			string text;
			string text2;
			if (flag)
			{
				text = ClientConvert.GetEdmType(Nullable.GetUnderlyingType(collectionItemType) ?? collectionItemType);
				odataCollectionValue.Items = Util.GetEnumerable<object>(enumerable, delegate(object val)
				{
					WebUtil.ValidateCollectionItem(val);
					WebUtil.ValidatePrimitiveCollectionItem(val, propertyName, collectionItemType);
					return ODataPropertyConverter.ConvertPrimitiveValueToRecognizedODataType(val, collectionItemType);
				});
				text2 = text;
			}
			else
			{
				text = this.requestInfo.ResolveNameFromType(collectionItemType);
				odataCollectionValue.Items = Util.GetEnumerable<ODataComplexValue>(enumerable, delegate(object val)
				{
					WebUtil.ValidateCollectionItem(val);
					WebUtil.ValidateComplexCollectionItem(val, propertyName, collectionItemType);
					return this.CreateODataComplexValue(collectionItemType, val, propertyName, true, visitedComplexTypeObjects);
				});
				text2 = collectionItemType.FullName;
			}
			if (!this.requestInfo.Format.UsingAtom)
			{
				odataCollectionValue.TypeName = ODataPropertyConverter.GetCollectionName(text2);
			}
			string collectionName = ODataPropertyConverter.GetCollectionName(text);
			odataCollectionValue.SetAnnotation<SerializationTypeNameAnnotation>(new SerializationTypeNameAnnotation
			{
				TypeName = collectionName
			});
			return odataCollectionValue;
		}

		/// <summary>
		/// Returns the primitive property value.
		/// </summary>
		/// <param name="propertyValue">Value of the property.</param>
		/// <param name="propertyType">Type of the property.</param>
		/// <returns>Returns the value of the primitive property.</returns>
		// Token: 0x0600052D RID: 1325 RVA: 0x00014BC8 File Offset: 0x00012DC8
		private static object ConvertPrimitiveValueToRecognizedODataType(object propertyValue, Type propertyType)
		{
			if (propertyValue == null)
			{
				return null;
			}
			PrimitiveType primitiveType;
			PrimitiveType.TryGetPrimitiveType(propertyType, out primitiveType);
			if (propertyType == typeof(char) || propertyType == typeof(char[]) || propertyType == typeof(Type) || propertyType == typeof(Uri) || propertyType == typeof(XDocument) || propertyType == typeof(XElement))
			{
				return primitiveType.TypeConverter.ToString(propertyValue);
			}
			if (propertyType.FullName == "System.Data.Linq.Binary")
			{
				return ((BinaryTypeConverter)primitiveType.TypeConverter).ToArray(propertyValue);
			}
			if (primitiveType.EdmTypeName == null)
			{
				throw new NotSupportedException(Strings.ALinq_CantCastToUnsupportedPrimitive(propertyType.Name));
			}
			return propertyValue;
		}

		/// <summary>
		/// Gets the specified type name as an EDM Collection type, e.g. Collection(Edm.String)
		/// </summary>
		/// <param name="itemTypeName">Type name of the items in the collection.</param>
		/// <returns>Collection type name for the specified item type name.</returns>
		// Token: 0x0600052E RID: 1326 RVA: 0x00014C9A File Offset: 0x00012E9A
		private static string GetCollectionName(string itemTypeName)
		{
			if (itemTypeName != null)
			{
				return EdmLibraryExtensions.GetCollectionTypeName(itemTypeName);
			}
			return null;
		}

		/// <summary>
		/// Creates and returns an <see cref="T:Microsoft.Data.OData.ODataValue" /> for the given primitive value.
		/// </summary>
		/// <param name="property">The property being converted.</param>
		/// <param name="propertyValue">The property value to convert..</param>
		/// <returns>An ODataValue representing the given value.</returns>
		// Token: 0x0600052F RID: 1327 RVA: 0x00014CA7 File Offset: 0x00012EA7
		private static ODataValue CreateODataPrimitivePropertyValue(ClientPropertyAnnotation property, object propertyValue)
		{
			if (propertyValue == null)
			{
				return new ODataNullValue();
			}
			propertyValue = ODataPropertyConverter.ConvertPrimitiveValueToRecognizedODataType(propertyValue, property.PropertyType);
			return new ODataPrimitiveValue(propertyValue);
		}

		/// <summary>
		/// Creates a list of ODataProperty instances for the given set of properties.
		/// </summary>
		/// <param name="resource">Instance of the resource which is getting serialized.</param>
		/// <param name="properties">The properties to populate into instance of ODataProperty.</param>
		/// <param name="visitedComplexTypeObjects">Set of instances of complex types encountered in the hierarchy. Used to detect cycles.</param>
		/// <returns>Populated ODataProperty instances for the given properties.</returns>
		// Token: 0x06000530 RID: 1328 RVA: 0x00014CC8 File Offset: 0x00012EC8
		private IEnumerable<ODataProperty> PopulateProperties(object resource, IEnumerable<ClientPropertyAnnotation> properties, HashSet<object> visitedComplexTypeObjects)
		{
			List<ODataProperty> list = new List<ODataProperty>();
			foreach (ClientPropertyAnnotation clientPropertyAnnotation in properties)
			{
				object value = clientPropertyAnnotation.GetValue(resource);
				ODataValue odataValue;
				if (this.TryConvertPropertyValue(clientPropertyAnnotation, value, visitedComplexTypeObjects, out odataValue))
				{
					list.Add(new ODataProperty
					{
						Name = clientPropertyAnnotation.EdmProperty.Name,
						Value = odataValue
					});
				}
			}
			return list;
		}

		/// <summary>
		/// Tries to convert the given value into an instance of <see cref="T:Microsoft.Data.OData.ODataValue" />.
		/// </summary>
		/// <param name="property">The property being converted.</param>
		/// <param name="propertyValue">The property value to convert..</param>
		/// <param name="visitedComplexTypeObjects">Set of instances of complex types encountered in the hierarchy. Used to detect cycles.</param>
		/// <param name="odataValue">The odata value if one was created.</param>
		/// <returns>Whether or not the value was converted.</returns>
		// Token: 0x06000531 RID: 1329 RVA: 0x00014D54 File Offset: 0x00012F54
		private bool TryConvertPropertyValue(ClientPropertyAnnotation property, object propertyValue, HashSet<object> visitedComplexTypeObjects, out ODataValue odataValue)
		{
			if (property.IsKnownType)
			{
				odataValue = ODataPropertyConverter.CreateODataPrimitivePropertyValue(property, propertyValue);
				return true;
			}
			if (property.IsPrimitiveOrComplexCollection)
			{
				odataValue = this.CreateODataCollectionPropertyValue(property, propertyValue, visitedComplexTypeObjects);
				return true;
			}
			if (!property.IsEntityCollection && !ClientTypeUtil.TypeIsEntity(property.PropertyType, this.requestInfo.Model))
			{
				odataValue = this.CreateODataComplexPropertyValue(property, propertyValue, visitedComplexTypeObjects);
				return true;
			}
			odataValue = null;
			return false;
		}

		/// <summary>
		/// Returns the value of the complex property.
		/// </summary>
		/// <param name="property">Property which contains name, type, is key (if false and null value, will throw).</param>
		/// <param name="propertyValue">property value</param>
		/// <param name="visitedComplexTypeObjects">List of instances of complex types encountered in the hierarchy. Used to detect cycles.</param>
		/// <returns>An instance of ODataComplexValue containing the value of the properties of the given complex type.</returns>
		// Token: 0x06000532 RID: 1330 RVA: 0x00014DC0 File Offset: 0x00012FC0
		private ODataComplexValue CreateODataComplexPropertyValue(ClientPropertyAnnotation property, object propertyValue, HashSet<object> visitedComplexTypeObjects)
		{
			Type type = (property.IsPrimitiveOrComplexCollection ? property.PrimitiveOrComplexCollectionItemType : property.PropertyType);
			return this.CreateODataComplexValue(type, propertyValue, property.PropertyName, property.IsPrimitiveOrComplexCollection, visitedComplexTypeObjects);
		}

		/// <summary>
		/// Returns the value of the collection property.
		/// </summary>
		/// <param name="property">Collection property details. Must not be null.</param>
		/// <param name="propertyValue">Collection instance.</param>
		/// <param name="visitedComplexTypeObjects">List of instances of complex types encountered in the hierarchy. Used to detect cycles.</param>
		/// <returns>An instance of ODataCollectionValue representing the value of the property.</returns>
		// Token: 0x06000533 RID: 1331 RVA: 0x00014DF9 File Offset: 0x00012FF9
		private ODataCollectionValue CreateODataCollectionPropertyValue(ClientPropertyAnnotation property, object propertyValue, HashSet<object> visitedComplexTypeObjects)
		{
			return this.CreateODataCollection(property.PrimitiveOrComplexCollectionItemType, property.PropertyName, propertyValue, visitedComplexTypeObjects);
		}

		/// <summary>
		/// Adds a type annotation to the value if it is primitive and not defined on the server.
		/// </summary>
		/// <param name="serverTypeName">The server type name of the entity whose properties are being populated.</param>
		/// <param name="property">The current property.</param>
		/// <param name="odataValue">The already converted value of the property.</param>
		// Token: 0x06000534 RID: 1332 RVA: 0x00014E10 File Offset: 0x00013010
		private void AddTypeAnnotationNotDeclaredOnServer(string serverTypeName, ClientPropertyAnnotation property, ODataValue odataValue)
		{
			ODataPrimitiveValue odataPrimitiveValue = odataValue as ODataPrimitiveValue;
			if (odataPrimitiveValue == null)
			{
				return;
			}
			if (!this.requestInfo.Format.UsingAtom && this.requestInfo.TypeResolver.ShouldWriteClientTypeForOpenServerProperty(property.EdmProperty, serverTypeName) && !JsonSharedUtils.ValueTypeMatchesJsonType(odataPrimitiveValue, property.EdmProperty.Type.AsPrimitive()))
			{
				odataPrimitiveValue.SetAnnotation<SerializationTypeNameAnnotation>(new SerializationTypeNameAnnotation
				{
					TypeName = property.EdmProperty.Type.FullName()
				});
			}
		}

		/// <summary>
		/// The request info.
		/// </summary>
		// Token: 0x04000305 RID: 773
		private readonly RequestInfo requestInfo;
	}
}
