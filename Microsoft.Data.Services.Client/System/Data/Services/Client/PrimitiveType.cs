using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Spatial;
using System.Xml.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Represent a Primitive Type on the client
	/// </summary>
	/// <remarks>
	/// 1) Performance
	/// For performance reasons we use several dictionaries here:
	/// - clrMapping contains well known primitive types. Initialized in the static constructor and never changed
	///   after initialization. Therefore it is safe to read without locks. Also see comment about Binary type below
	/// - derivedPrimitiveTypeMapping - a map for custom primitive types derived from well known primitive types -  
	///   especially spatial types. New items may be added at runtime so reads and writes must be locked
	/// - knownNonPrimitiveTypes - a HashSet of types we have seen and determined they are not primitive. Used
	///   to shortcircuit logic for finding derived primitive types for types we know are not primitive.
	/// To get a primitive type one *MUST NOT* clrMapping since clrMapping will not contain custom primitive types
	/// but call TryGetPrimitiveType method that knows how to handle multiple dictionaries. 
	/// 2) System.Data.Linq.Binary
	/// We want to avoid static dependency on System.Data.Linq.dll. On the other hand System.Data.Linq.Binary is 
	/// a well known primitive type. For performance reasons and to avoid locking the clrMapping is only initialized
	/// in the static ctor when we don't have System.Data.Linq.Binary type handy. Therefore we use the dummy BinaryTypeSub 
	/// type during initialization. As a result to get a well known primitive type one *MUST NOT* use the clrMapping 
	/// dictionary directly but call TryGetWellKnownPrimitiveType() method which knows how to handle BinaryType.
	/// </remarks>
	// Token: 0x020000AB RID: 171
	internal sealed class PrimitiveType
	{
		/// <summary>
		/// Static Constructor
		/// </summary>
		// Token: 0x0600058F RID: 1423 RVA: 0x000152C8 File Offset: 0x000134C8
		static PrimitiveType()
		{
			PrimitiveType.InitializeTypes();
		}

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="clrType">The Clr Type</param>
		/// <param name="edmTypeName">The Edm Type Name</param>
		/// <param name="primitiveKind">The Edm Primitive Type Kind</param>
		/// <param name="typeConverter">A PrimitiveXmlConverter that provides convertion between  instances of this type to its Xml representation and back</param>
		/// <param name="hasReverseMapping">Whether this primitive type can be mapped from the Edm type name</param>
		// Token: 0x06000590 RID: 1424 RVA: 0x00015316 File Offset: 0x00013516
		private PrimitiveType(Type clrType, string edmTypeName, EdmPrimitiveTypeKind primitiveKind, PrimitiveTypeConverter typeConverter, bool hasReverseMapping)
		{
			this.ClrType = clrType;
			this.EdmTypeName = edmTypeName;
			this.PrimitiveKind = primitiveKind;
			this.TypeConverter = typeConverter;
			this.HasReverseMapping = hasReverseMapping;
		}

		/// <summary>
		/// The Clr Type
		/// </summary>
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x00015343 File Offset: 0x00013543
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x0001534B File Offset: 0x0001354B
		internal Type ClrType { get; private set; }

		/// <summary>
		/// The Edm Type Name
		/// </summary>
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00015354 File Offset: 0x00013554
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x0001535C File Offset: 0x0001355C
		internal string EdmTypeName { get; private set; }

		/// <summary>
		/// A PrimitiveXmlConverter that provides convertion between 
		/// instances of this type to its Xml representation and back
		/// </summary>
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x00015365 File Offset: 0x00013565
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x0001536D File Offset: 0x0001356D
		internal PrimitiveTypeConverter TypeConverter { get; private set; }

		/// <summary>
		/// This type has a reverse edm type mapping
		/// </summary>
		/// <remarks>
		/// Some known primitive types have shared edm type mapping
		/// Only one of these shared type can contain a reverse mapping
		/// </remarks>
		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x00015376 File Offset: 0x00013576
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x0001537E File Offset: 0x0001357E
		internal bool HasReverseMapping { get; private set; }

		/// <summary>
		/// Gets the types EDM primitive type kind
		/// </summary>
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x00015387 File Offset: 0x00013587
		// (set) Token: 0x0600059A RID: 1434 RVA: 0x0001538F File Offset: 0x0001358F
		internal EdmPrimitiveTypeKind PrimitiveKind { get; private set; }

		/// <summary>
		/// Try retrieve a primitive type metadata from a clr type
		/// </summary>
		/// <param name="clrType">The Clr Type</param>
		/// <param name="ptype">The returning primitive type</param>
		/// <returns>True if the type is found</returns>
		/// <remarks>
		/// See remarks for the class. 
		/// </remarks>
		// Token: 0x0600059B RID: 1435 RVA: 0x000153BC File Offset: 0x000135BC
		internal static bool TryGetPrimitiveType(Type clrType, out PrimitiveType ptype)
		{
			Type type = Nullable.GetUnderlyingType(clrType) ?? clrType;
			if (!PrimitiveType.TryGetWellKnownPrimitiveType(type, out ptype))
			{
				lock (PrimitiveType.knownNonPrimitiveTypes)
				{
					if (PrimitiveType.knownNonPrimitiveTypes.Contains(clrType))
					{
						ptype = null;
						return false;
					}
				}
				KeyValuePair<Type, PrimitiveType>[] array;
				lock (PrimitiveType.derivedPrimitiveTypeMapping)
				{
					if (PrimitiveType.derivedPrimitiveTypeMapping.TryGetValue(clrType, out ptype))
					{
						return true;
					}
					array = PrimitiveType.clrMapping.Where<KeyValuePair<Type, PrimitiveType>>((KeyValuePair<Type, PrimitiveType> m) => !m.Key.IsPrimitive() && !m.Key.IsSealed()).Concat<KeyValuePair<Type, PrimitiveType>>(PrimitiveType.derivedPrimitiveTypeMapping).ToArray<KeyValuePair<Type, PrimitiveType>>();
				}
				KeyValuePair<Type, PrimitiveType> keyValuePair = new KeyValuePair<Type, PrimitiveType>(typeof(object), null);
				foreach (KeyValuePair<Type, PrimitiveType> keyValuePair2 in array)
				{
					if (type.IsSubclassOf(keyValuePair2.Key) && keyValuePair2.Key.IsSubclassOf(keyValuePair.Key))
					{
						keyValuePair = keyValuePair2;
					}
				}
				if (keyValuePair.Value == null)
				{
					lock (PrimitiveType.knownNonPrimitiveTypes)
					{
						PrimitiveType.knownNonPrimitiveTypes.Add(clrType);
					}
					return false;
				}
				ptype = keyValuePair.Value;
				lock (PrimitiveType.derivedPrimitiveTypeMapping)
				{
					PrimitiveType.derivedPrimitiveTypeMapping[type] = ptype;
				}
				return true;
			}
			return true;
		}

		/// <summary>
		/// Try retrieve a primitive type metadata from a Edm Type Name
		/// </summary>
		/// <param name="edmTypeName">Edm Type Name</param>
		/// <param name="ptype">The returning primitive type</param>
		/// <returns>True if the type is found</returns>
		// Token: 0x0600059C RID: 1436 RVA: 0x00015588 File Offset: 0x00013788
		internal static bool TryGetPrimitiveType(string edmTypeName, out PrimitiveType ptype)
		{
			return PrimitiveType.edmMapping.TryGetValue(edmTypeName, out ptype);
		}

		/// <summary>
		/// Is this a known primitive type (including string,byte[],uri)
		/// </summary>
		/// <param name="type">type to analyze</param>
		/// <returns>true if known primitive type</returns>
		// Token: 0x0600059D RID: 1437 RVA: 0x00015598 File Offset: 0x00013798
		internal static bool IsKnownType(Type type)
		{
			PrimitiveType primitiveType;
			return PrimitiveType.TryGetPrimitiveType(type, out primitiveType);
		}

		/// <summary>
		/// Is this a known primitive type or a nullable based on a primitive type (including string,byte[],uri)
		/// </summary>
		/// <param name="type">type to analyze, possibly nullable</param>
		/// <returns>true if known primitive type or a nullable based on a primitive type</returns>
		// Token: 0x0600059E RID: 1438 RVA: 0x000155AD File Offset: 0x000137AD
		internal static bool IsKnownNullableType(Type type)
		{
			return PrimitiveType.IsKnownType(Nullable.GetUnderlyingType(type) ?? type);
		}

		/// <summary>
		/// Delete the type from known type table
		/// </summary>
		/// <param name="clrType">The clr type</param>
		/// <param name="edmTypeName">The edm type name to remove, or null</param>
		/// <remarks>This is a test clean up hook. MUST NOT BE CALLED FROM PRODUCT CODE.</remarks>
		// Token: 0x0600059F RID: 1439 RVA: 0x000155BF File Offset: 0x000137BF
		internal static void DeleteKnownType(Type clrType, string edmTypeName)
		{
			PrimitiveType.clrMapping.Remove(clrType);
			if (edmTypeName != null)
			{
				PrimitiveType.edmMapping.Remove(edmTypeName);
			}
		}

		/// <summary>
		/// Register a known type as primitive type
		/// </summary>
		/// <param name="clrType">The Clr Type</param>
		/// <param name="edmTypeName">The Edm Type Name</param>
		/// <param name="primitiveKind">The Edm Primitive Type Kind</param>
		/// <param name="converter">The Type Converter</param>
		/// <param name="twoWay">Whether this mapping should have a reverse mapping from Edm</param>
		/// <remarks>
		/// This method is internal only for testing purposes. 
		/// IN PRODUCT MUST BE CALLED ONLY FROM THE STATIC CTOR OF THE PrimitiveType CLASS.
		/// </remarks>
		// Token: 0x060005A0 RID: 1440 RVA: 0x000155DC File Offset: 0x000137DC
		internal static void RegisterKnownType(Type clrType, string edmTypeName, EdmPrimitiveTypeKind primitiveKind, PrimitiveTypeConverter converter, bool twoWay)
		{
			PrimitiveType primitiveType = new PrimitiveType(clrType, edmTypeName, primitiveKind, converter, twoWay);
			PrimitiveType.clrMapping.Add(clrType, primitiveType);
			if (twoWay)
			{
				PrimitiveType.edmMapping.Add(edmTypeName, primitiveType);
			}
		}

		/// <summary>
		/// Creates a new instance of the corresponding IEdmPrimitiveType
		/// </summary>
		/// <returns>Returns a new instance of the corresponding IEdmPrimitiveType</returns>
		// Token: 0x060005A1 RID: 1441 RVA: 0x00015611 File Offset: 0x00013811
		internal IEdmPrimitiveType CreateEdmPrimitiveType()
		{
			return PrimitiveType.ClientEdmPrimitiveType.CreateType(this.PrimitiveKind);
		}

		/// <summary>
		/// Populate the mapping table
		/// </summary>
		/// <remarks>
		/// MUST NOT BE CALLED FROM PRODUCT CODE OTHER THAN STATIC CTOR OF PrimitiveType class. 
		/// </remarks>
		// Token: 0x060005A2 RID: 1442 RVA: 0x00015620 File Offset: 0x00013820
		private static void InitializeTypes()
		{
			PrimitiveType.RegisterKnownType(typeof(bool), "Edm.Boolean", EdmPrimitiveTypeKind.Boolean, new BooleanTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(byte), "Edm.Byte", EdmPrimitiveTypeKind.Byte, new ByteTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(byte[]), "Edm.Binary", EdmPrimitiveTypeKind.Binary, new ByteArrayTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(DateTime), "Edm.DateTime", EdmPrimitiveTypeKind.DateTime, new DateTimeTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(DateTimeOffset), "Edm.DateTimeOffset", EdmPrimitiveTypeKind.DateTimeOffset, new DateTimeOffsetTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(decimal), "Edm.Decimal", EdmPrimitiveTypeKind.Decimal, new DecimalTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(double), "Edm.Double", EdmPrimitiveTypeKind.Double, new DoubleTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(Guid), "Edm.Guid", EdmPrimitiveTypeKind.Guid, new GuidTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(short), "Edm.Int16", EdmPrimitiveTypeKind.Int16, new Int16TypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(int), "Edm.Int32", EdmPrimitiveTypeKind.Int32, new Int32TypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(long), "Edm.Int64", EdmPrimitiveTypeKind.Int64, new Int64TypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(float), "Edm.Single", EdmPrimitiveTypeKind.Single, new SingleTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(string), "Edm.String", EdmPrimitiveTypeKind.String, new StringTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(sbyte), "Edm.SByte", EdmPrimitiveTypeKind.SByte, new SByteTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(TimeSpan), "Edm.Time", EdmPrimitiveTypeKind.Time, new TimeSpanTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(Geography), "Edm.Geography", EdmPrimitiveTypeKind.Geography, new GeographyTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(GeographyPoint), "Edm.GeographyPoint", EdmPrimitiveTypeKind.GeographyPoint, new GeographyTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(GeographyLineString), "Edm.GeographyLineString", EdmPrimitiveTypeKind.GeographyLineString, new GeographyTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(GeographyPolygon), "Edm.GeographyPolygon", EdmPrimitiveTypeKind.GeographyPolygon, new GeographyTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(GeographyCollection), "Edm.GeographyCollection", EdmPrimitiveTypeKind.GeographyCollection, new GeographyTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(GeographyMultiPoint), "Edm.GeographyMultiPoint", EdmPrimitiveTypeKind.GeographyMultiPoint, new GeographyTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(GeographyMultiLineString), "Edm.GeographyMultiLineString", EdmPrimitiveTypeKind.GeographyMultiLineString, new GeographyTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(GeographyMultiPolygon), "Edm.GeographyMultiPolygon", EdmPrimitiveTypeKind.GeographyMultiPolygon, new GeographyTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(Geometry), "Edm.Geometry", EdmPrimitiveTypeKind.Geometry, new GeometryTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(GeometryPoint), "Edm.GeometryPoint", EdmPrimitiveTypeKind.GeometryPoint, new GeometryTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(GeometryLineString), "Edm.GeometryLineString", EdmPrimitiveTypeKind.GeometryLineString, new GeometryTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(GeometryPolygon), "Edm.GeometryPolygon", EdmPrimitiveTypeKind.GeometryPolygon, new GeometryTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(GeometryCollection), "Edm.GeometryCollection", EdmPrimitiveTypeKind.GeometryCollection, new GeometryTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(GeometryMultiPoint), "Edm.GeometryMultiPoint", EdmPrimitiveTypeKind.GeometryMultiPoint, new GeometryTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(GeometryMultiLineString), "Edm.GeometryMultiLineString", EdmPrimitiveTypeKind.GeometryMultiLineString, new GeometryTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(GeometryMultiPolygon), "Edm.GeometryMultiPolygon", EdmPrimitiveTypeKind.GeometryMultiPolygon, new GeometryTypeConverter(), true);
			PrimitiveType.RegisterKnownType(typeof(DataServiceStreamLink), "Edm.Stream", EdmPrimitiveTypeKind.Stream, new NamedStreamTypeConverter(), false);
			PrimitiveType.RegisterKnownType(typeof(char), "Edm.String", EdmPrimitiveTypeKind.String, new CharTypeConverter(), false);
			PrimitiveType.RegisterKnownType(typeof(char[]), "Edm.String", EdmPrimitiveTypeKind.String, new CharArrayTypeConverter(), false);
			PrimitiveType.RegisterKnownType(typeof(Type), "Edm.String", EdmPrimitiveTypeKind.String, new ClrTypeConverter(), false);
			PrimitiveType.RegisterKnownType(typeof(Uri), "Edm.String", EdmPrimitiveTypeKind.String, new UriTypeConverter(), false);
			PrimitiveType.RegisterKnownType(typeof(XDocument), "Edm.String", EdmPrimitiveTypeKind.String, new XDocumentTypeConverter(), false);
			PrimitiveType.RegisterKnownType(typeof(XElement), "Edm.String", EdmPrimitiveTypeKind.String, new XElementTypeConverter(), false);
			PrimitiveType.RegisterKnownType(typeof(ushort), null, EdmPrimitiveTypeKind.String, new UInt16TypeConverter(), false);
			PrimitiveType.RegisterKnownType(typeof(uint), null, EdmPrimitiveTypeKind.String, new UInt32TypeConverter(), false);
			PrimitiveType.RegisterKnownType(typeof(ulong), null, EdmPrimitiveTypeKind.String, new UInt64TypeConverter(), false);
			PrimitiveType.RegisterKnownType(typeof(PrimitiveType.BinaryTypeSub), "Edm.Binary", EdmPrimitiveTypeKind.Binary, new BinaryTypeConverter(), false);
		}

		/// <summary>
		/// Tries to get a well known PrimitiveType for a clr type. Contains logic to handle Binary type.
		/// </summary>
		/// <param name="clrType">The clr type to get well known PrimitiveType for.</param>
		/// <param name="ptype">PrimitiveType for the <paramref name="clrType" /> if exists. Otherwise null.</param>
		/// <returns><c>true</c> if a PrimitiveType for the <paramref name="clrType" /> was found. Otherwise <c>false</c>.</returns>
		// Token: 0x060005A3 RID: 1443 RVA: 0x00015AB0 File Offset: 0x00013CB0
		private static bool TryGetWellKnownPrimitiveType(Type clrType, out PrimitiveType ptype)
		{
			ptype = null;
			if (!PrimitiveType.clrMapping.TryGetValue(clrType, out ptype) && PrimitiveType.IsBinaryType(clrType))
			{
				ptype = PrimitiveType.clrMapping[typeof(PrimitiveType.BinaryTypeSub)];
			}
			return ptype != null;
		}

		/// <summary>
		/// Whether the <paramref name="type" /> is System.Data.Linq.Binary. 
		/// </summary>
		/// <param name="type">Type to check.</param>
		/// <returns><c>true</c> if <paramref name="type" /> is System.Data.Linq.Binary. Otherwise <c>false</c>.</returns>
		// Token: 0x060005A4 RID: 1444 RVA: 0x00015AEC File Offset: 0x00013CEC
		private static bool IsBinaryType(Type type)
		{
			if (BinaryTypeConverter.BinaryType == null && type.Name == "Binary" && type.Namespace == "System.Data.Linq" && AssemblyName.ReferenceMatchesDefinition(type.Assembly.GetName(), new AssemblyName("System.Data.Linq")))
			{
				BinaryTypeConverter.BinaryType = type;
			}
			return type == BinaryTypeConverter.BinaryType;
		}

		/// <summary>
		/// Clr Type - Primitive Type mapping for well known primitive types
		/// </summary>
		/// <remarks>
		/// It is being initialized in the static constructor and must not change
		/// later. This way we can avoid locking it. 
		/// </remarks>
		// Token: 0x04000308 RID: 776
		private static readonly Dictionary<Type, PrimitiveType> clrMapping = new Dictionary<Type, PrimitiveType>(EqualityComparer<Type>.Default);

		/// <summary>
		/// Clr Type - Primitive Type mapping for custom derived primitive type (e.g. spatial types)
		/// </summary>
		/// <remarks>
		/// This dictionary contains type mapping for custom derived primitive types (e.g. spatial) that
		/// are types discovered at runtime and added as we go. Any access to this dictionary requires locking.
		/// </remarks>
		// Token: 0x04000309 RID: 777
		private static readonly Dictionary<Type, PrimitiveType> derivedPrimitiveTypeMapping = new Dictionary<Type, PrimitiveType>(EqualityComparer<Type>.Default);

		/// <summary>
		/// Edm Type - Primitive Type mapping
		/// </summary>
		// Token: 0x0400030A RID: 778
		private static readonly Dictionary<string, PrimitiveType> edmMapping = new Dictionary<string, PrimitiveType>(StringComparer.Ordinal);

		/// <summary>
		/// Cache containing known non-primitive types. Any access to this hashset requires locking.
		/// </summary>
		// Token: 0x0400030B RID: 779
		private static readonly HashSet<Type> knownNonPrimitiveTypes = new HashSet<Type>(EqualityComparer<Type>.Default);

		/// <summary>
		/// There is no static dependency on System.Data.Linq where Binary type lives. We 
		/// will use this type to Substitute for the missing Binary type.
		/// </summary>
		// Token: 0x020000AC RID: 172
		private sealed class BinaryTypeSub
		{
		}

		/// <summary>
		/// Represents a definition of an EDM primitive type.
		/// </summary>
		// Token: 0x020000AD RID: 173
		private class ClientEdmPrimitiveType : EdmType, IEdmPrimitiveType, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
		{
			/// <summary>
			/// Creates an instance of the client EDM primitive type.
			/// </summary>
			/// <param name="namespaceName">Namespace of the type.</param>
			/// <param name="name">Name of the type.</param>
			/// <param name="primitiveKind">Kind fo the primitive type.</param>
			// Token: 0x060005A7 RID: 1447 RVA: 0x00015B5F File Offset: 0x00013D5F
			private ClientEdmPrimitiveType(string namespaceName, string name, EdmPrimitiveTypeKind primitiveKind)
			{
				this.namespaceName = namespaceName;
				this.name = name;
				this.primitiveKind = primitiveKind;
			}

			/// <summary>
			/// Name of the type.
			/// </summary>
			// Token: 0x17000164 RID: 356
			// (get) Token: 0x060005A8 RID: 1448 RVA: 0x00015B7C File Offset: 0x00013D7C
			public string Name
			{
				get
				{
					return this.name;
				}
			}

			/// <summary>
			/// Namespace of the type.
			/// </summary>
			// Token: 0x17000165 RID: 357
			// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00015B84 File Offset: 0x00013D84
			public string Namespace
			{
				get
				{
					return this.namespaceName;
				}
			}

			/// <summary>
			/// Kind of the primitive type.
			/// </summary>
			// Token: 0x17000166 RID: 358
			// (get) Token: 0x060005AA RID: 1450 RVA: 0x00015B8C File Offset: 0x00013D8C
			public EdmPrimitiveTypeKind PrimitiveKind
			{
				get
				{
					return this.primitiveKind;
				}
			}

			/// <summary>
			/// The kind of this schema element.
			/// </summary>
			// Token: 0x17000167 RID: 359
			// (get) Token: 0x060005AB RID: 1451 RVA: 0x00015B94 File Offset: 0x00013D94
			public EdmSchemaElementKind SchemaElementKind
			{
				get
				{
					return EdmSchemaElementKind.TypeDefinition;
				}
			}

			/// <summary>
			/// Kind of this type.
			/// </summary>
			// Token: 0x17000168 RID: 360
			// (get) Token: 0x060005AC RID: 1452 RVA: 0x00015B97 File Offset: 0x00013D97
			public override EdmTypeKind TypeKind
			{
				get
				{
					return EdmTypeKind.Primitive;
				}
			}

			/// <summary>
			/// Creates a new instance of the IEdmPrimitiveType
			/// </summary>
			/// <param name="primitiveKind">Kind of primitive type.</param>
			/// <returns>Returns a new instance of the IEdmPrimitiveType</returns>
			// Token: 0x060005AD RID: 1453 RVA: 0x00015B9A File Offset: 0x00013D9A
			public static IEdmPrimitiveType CreateType(EdmPrimitiveTypeKind primitiveKind)
			{
				return new PrimitiveType.ClientEdmPrimitiveType("Edm", primitiveKind.ToString(), primitiveKind);
			}

			/// <summary>
			/// Namespace of the type.
			/// </summary>
			// Token: 0x04000312 RID: 786
			private readonly string namespaceName;

			/// <summary>
			/// Name of the type.
			/// </summary>
			// Token: 0x04000313 RID: 787
			private readonly string name;

			/// <summary>
			/// The kind of primitive.
			/// </summary>
			// Token: 0x04000314 RID: 788
			private readonly EdmPrimitiveTypeKind primitiveKind;
		}
	}
}
