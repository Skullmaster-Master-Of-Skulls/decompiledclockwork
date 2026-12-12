using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Specifies the settings on a <see cref="T:Newtonsoft.Json.JsonSerializer" /> object.
	/// </summary>
	// Token: 0x02000020 RID: 32
	public class JsonSerializerSettings
	{
		/// <summary>
		/// Gets or sets how reference loops (e.g. a class referencing itself) are handled.
		/// </summary>
		/// <value>Reference loop handling.</value>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00005994 File Offset: 0x00003B94
		// (set) Token: 0x06000172 RID: 370 RVA: 0x000059BA File Offset: 0x00003BBA
		public ReferenceLoopHandling ReferenceLoopHandling
		{
			get
			{
				ReferenceLoopHandling? referenceLoopHandling = this._referenceLoopHandling;
				if (referenceLoopHandling == null)
				{
					return ReferenceLoopHandling.Error;
				}
				return referenceLoopHandling.GetValueOrDefault();
			}
			set
			{
				this._referenceLoopHandling = new ReferenceLoopHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets how missing members (e.g. JSON contains a property that isn't a member on the object) are handled during deserialization.
		/// </summary>
		/// <value>Missing member handling.</value>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000173 RID: 371 RVA: 0x000059C8 File Offset: 0x00003BC8
		// (set) Token: 0x06000174 RID: 372 RVA: 0x000059EE File Offset: 0x00003BEE
		public MissingMemberHandling MissingMemberHandling
		{
			get
			{
				MissingMemberHandling? missingMemberHandling = this._missingMemberHandling;
				if (missingMemberHandling == null)
				{
					return MissingMemberHandling.Ignore;
				}
				return missingMemberHandling.GetValueOrDefault();
			}
			set
			{
				this._missingMemberHandling = new MissingMemberHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets how objects are created during deserialization.
		/// </summary>
		/// <value>The object creation handling.</value>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000175 RID: 373 RVA: 0x000059FC File Offset: 0x00003BFC
		// (set) Token: 0x06000176 RID: 374 RVA: 0x00005A22 File Offset: 0x00003C22
		public ObjectCreationHandling ObjectCreationHandling
		{
			get
			{
				ObjectCreationHandling? objectCreationHandling = this._objectCreationHandling;
				if (objectCreationHandling == null)
				{
					return ObjectCreationHandling.Auto;
				}
				return objectCreationHandling.GetValueOrDefault();
			}
			set
			{
				this._objectCreationHandling = new ObjectCreationHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets how null values are handled during serialization and deserialization.
		/// </summary>
		/// <value>Null value handling.</value>
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00005A30 File Offset: 0x00003C30
		// (set) Token: 0x06000178 RID: 376 RVA: 0x00005A56 File Offset: 0x00003C56
		public NullValueHandling NullValueHandling
		{
			get
			{
				NullValueHandling? nullValueHandling = this._nullValueHandling;
				if (nullValueHandling == null)
				{
					return NullValueHandling.Include;
				}
				return nullValueHandling.GetValueOrDefault();
			}
			set
			{
				this._nullValueHandling = new NullValueHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets how default values are handled during serialization and deserialization.
		/// </summary>
		/// <value>The default value handling.</value>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00005A64 File Offset: 0x00003C64
		// (set) Token: 0x0600017A RID: 378 RVA: 0x00005A8A File Offset: 0x00003C8A
		public DefaultValueHandling DefaultValueHandling
		{
			get
			{
				DefaultValueHandling? defaultValueHandling = this._defaultValueHandling;
				if (defaultValueHandling == null)
				{
					return DefaultValueHandling.Include;
				}
				return defaultValueHandling.GetValueOrDefault();
			}
			set
			{
				this._defaultValueHandling = new DefaultValueHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets a <see cref="T:Newtonsoft.Json.JsonConverter" /> collection that will be used during serialization.
		/// </summary>
		/// <value>The converters.</value>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00005A98 File Offset: 0x00003C98
		// (set) Token: 0x0600017C RID: 380 RVA: 0x00005AA0 File Offset: 0x00003CA0
		public IList<JsonConverter> Converters { get; set; }

		/// <summary>
		/// Gets or sets how object references are preserved by the serializer.
		/// </summary>
		/// <value>The preserve references handling.</value>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00005AAC File Offset: 0x00003CAC
		// (set) Token: 0x0600017E RID: 382 RVA: 0x00005AD2 File Offset: 0x00003CD2
		public PreserveReferencesHandling PreserveReferencesHandling
		{
			get
			{
				PreserveReferencesHandling? preserveReferencesHandling = this._preserveReferencesHandling;
				if (preserveReferencesHandling == null)
				{
					return PreserveReferencesHandling.None;
				}
				return preserveReferencesHandling.GetValueOrDefault();
			}
			set
			{
				this._preserveReferencesHandling = new PreserveReferencesHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets how type name writing and reading is handled by the serializer.
		/// </summary>
		/// <remarks>
		/// <see cref="P:Newtonsoft.Json.JsonSerializerSettings.TypeNameHandling" /> should be used with caution when your application deserializes JSON from an external source.
		/// Incoming types should be validated with a custom <see cref="P:Newtonsoft.Json.JsonSerializerSettings.SerializationBinder" />
		/// when deserializing with a value other than <see cref="F:Newtonsoft.Json.TypeNameHandling.None" />.
		/// </remarks>
		/// <value>The type name handling.</value>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00005AE0 File Offset: 0x00003CE0
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00005B06 File Offset: 0x00003D06
		public TypeNameHandling TypeNameHandling
		{
			get
			{
				TypeNameHandling? typeNameHandling = this._typeNameHandling;
				if (typeNameHandling == null)
				{
					return TypeNameHandling.None;
				}
				return typeNameHandling.GetValueOrDefault();
			}
			set
			{
				this._typeNameHandling = new TypeNameHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets how metadata properties are used during deserialization.
		/// </summary>
		/// <value>The metadata properties handling.</value>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00005B14 File Offset: 0x00003D14
		// (set) Token: 0x06000182 RID: 386 RVA: 0x00005B3A File Offset: 0x00003D3A
		public MetadataPropertyHandling MetadataPropertyHandling
		{
			get
			{
				MetadataPropertyHandling? metadataPropertyHandling = this._metadataPropertyHandling;
				if (metadataPropertyHandling == null)
				{
					return MetadataPropertyHandling.Default;
				}
				return metadataPropertyHandling.GetValueOrDefault();
			}
			set
			{
				this._metadataPropertyHandling = new MetadataPropertyHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets how a type name assembly is written and resolved by the serializer.
		/// </summary>
		/// <value>The type name assembly format.</value>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00005B48 File Offset: 0x00003D48
		// (set) Token: 0x06000184 RID: 388 RVA: 0x00005B50 File Offset: 0x00003D50
		[Obsolete("TypeNameAssemblyFormat is obsolete. Use TypeNameAssemblyFormatHandling instead.")]
		public FormatterAssemblyStyle TypeNameAssemblyFormat
		{
			get
			{
				return (FormatterAssemblyStyle)this.TypeNameAssemblyFormatHandling;
			}
			set
			{
				this.TypeNameAssemblyFormatHandling = (TypeNameAssemblyFormatHandling)value;
			}
		}

		/// <summary>
		/// Gets or sets how a type name assembly is written and resolved by the serializer.
		/// </summary>
		/// <value>The type name assembly format.</value>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00005B5C File Offset: 0x00003D5C
		// (set) Token: 0x06000186 RID: 390 RVA: 0x00005B82 File Offset: 0x00003D82
		public TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
		{
			get
			{
				TypeNameAssemblyFormatHandling? typeNameAssemblyFormatHandling = this._typeNameAssemblyFormatHandling;
				if (typeNameAssemblyFormatHandling == null)
				{
					return TypeNameAssemblyFormatHandling.Simple;
				}
				return typeNameAssemblyFormatHandling.GetValueOrDefault();
			}
			set
			{
				this._typeNameAssemblyFormatHandling = new TypeNameAssemblyFormatHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets how constructors are used during deserialization.
		/// </summary>
		/// <value>The constructor handling.</value>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00005B90 File Offset: 0x00003D90
		// (set) Token: 0x06000188 RID: 392 RVA: 0x00005BB6 File Offset: 0x00003DB6
		public ConstructorHandling ConstructorHandling
		{
			get
			{
				ConstructorHandling? constructorHandling = this._constructorHandling;
				if (constructorHandling == null)
				{
					return ConstructorHandling.Default;
				}
				return constructorHandling.GetValueOrDefault();
			}
			set
			{
				this._constructorHandling = new ConstructorHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets the contract resolver used by the serializer when
		/// serializing .NET objects to JSON and vice versa.
		/// </summary>
		/// <value>The contract resolver.</value>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00005BC4 File Offset: 0x00003DC4
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00005BCC File Offset: 0x00003DCC
		public IContractResolver ContractResolver { get; set; }

		/// <summary>
		/// Gets or sets the equality comparer used by the serializer when comparing references.
		/// </summary>
		/// <value>The equality comparer.</value>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00005BD5 File Offset: 0x00003DD5
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00005BDD File Offset: 0x00003DDD
		public IEqualityComparer EqualityComparer { get; set; }

		/// <summary>
		/// Gets or sets the <see cref="T:Newtonsoft.Json.Serialization.IReferenceResolver" /> used by the serializer when resolving references.
		/// </summary>
		/// <value>The reference resolver.</value>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00005BE6 File Offset: 0x00003DE6
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00005BFC File Offset: 0x00003DFC
		[Obsolete("ReferenceResolver property is obsolete. Use the ReferenceResolverProvider property to set the IReferenceResolver: settings.ReferenceResolverProvider = () => resolver")]
		public IReferenceResolver ReferenceResolver
		{
			get
			{
				Func<IReferenceResolver> referenceResolverProvider = this.ReferenceResolverProvider;
				if (referenceResolverProvider == null)
				{
					return null;
				}
				return referenceResolverProvider();
			}
			set
			{
				this.ReferenceResolverProvider = ((value != null) ? (() => value) : null);
			}
		}

		/// <summary>
		/// Gets or sets a function that creates the <see cref="T:Newtonsoft.Json.Serialization.IReferenceResolver" /> used by the serializer when resolving references.
		/// </summary>
		/// <value>A function that creates the <see cref="T:Newtonsoft.Json.Serialization.IReferenceResolver" /> used by the serializer when resolving references.</value>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00005C33 File Offset: 0x00003E33
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00005C3B File Offset: 0x00003E3B
		public Func<IReferenceResolver> ReferenceResolverProvider { get; set; }

		/// <summary>
		/// Gets or sets the <see cref="T:Newtonsoft.Json.Serialization.ITraceWriter" /> used by the serializer when writing trace messages.
		/// </summary>
		/// <value>The trace writer.</value>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00005C44 File Offset: 0x00003E44
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00005C4C File Offset: 0x00003E4C
		public ITraceWriter TraceWriter { get; set; }

		/// <summary>
		/// Gets or sets the <see cref="P:Newtonsoft.Json.JsonSerializerSettings.SerializationBinder" /> used by the serializer when resolving type names.
		/// </summary>
		/// <value>The binder.</value>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00005C58 File Offset: 0x00003E58
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00005C8F File Offset: 0x00003E8F
		[Obsolete("Binder is obsolete. Use SerializationBinder instead.")]
		public SerializationBinder Binder
		{
			get
			{
				if (this.SerializationBinder == null)
				{
					return null;
				}
				SerializationBinderAdapter serializationBinderAdapter = this.SerializationBinder as SerializationBinderAdapter;
				if (serializationBinderAdapter != null)
				{
					return serializationBinderAdapter.SerializationBinder;
				}
				throw new InvalidOperationException("Cannot get SerializationBinder because an ISerializationBinder was previously set.");
			}
			set
			{
				this.SerializationBinder = ((value == null) ? null : new SerializationBinderAdapter(value));
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="T:Newtonsoft.Json.Serialization.ISerializationBinder" /> used by the serializer when resolving type names.
		/// </summary>
		/// <value>The binder.</value>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00005CA3 File Offset: 0x00003EA3
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00005CAB File Offset: 0x00003EAB
		public ISerializationBinder SerializationBinder { get; set; }

		/// <summary>
		/// Gets or sets the error handler called during serialization and deserialization.
		/// </summary>
		/// <value>The error handler called during serialization and deserialization.</value>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00005CB4 File Offset: 0x00003EB4
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00005CBC File Offset: 0x00003EBC
		public EventHandler<ErrorEventArgs> Error { get; set; }

		/// <summary>
		/// Gets or sets the <see cref="T:System.Runtime.Serialization.StreamingContext" /> used by the serializer when invoking serialization callback methods.
		/// </summary>
		/// <value>The context.</value>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00005CC8 File Offset: 0x00003EC8
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00005CF2 File Offset: 0x00003EF2
		public StreamingContext Context
		{
			get
			{
				StreamingContext? context = this._context;
				if (context == null)
				{
					return JsonSerializerSettings.DefaultContext;
				}
				return context.GetValueOrDefault();
			}
			set
			{
				this._context = new StreamingContext?(value);
			}
		}

		/// <summary>
		/// Gets or sets how <see cref="T:System.DateTime" /> and <see cref="T:System.DateTimeOffset" /> values are formatted when writing JSON text,
		/// and the expected date format when reading JSON text.
		/// </summary>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00005D00 File Offset: 0x00003F00
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00005D11 File Offset: 0x00003F11
		public string DateFormatString
		{
			get
			{
				return this._dateFormatString ?? "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK";
			}
			set
			{
				this._dateFormatString = value;
				this._dateFormatStringSet = true;
			}
		}

		/// <summary>
		/// Gets or sets the maximum depth allowed when reading JSON. Reading past this depth will throw a <see cref="T:Newtonsoft.Json.JsonReaderException" />.
		/// </summary>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00005D21 File Offset: 0x00003F21
		// (set) Token: 0x0600019E RID: 414 RVA: 0x00005D2C File Offset: 0x00003F2C
		public int? MaxDepth
		{
			get
			{
				return this._maxDepth;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentException("Value must be positive.", "value");
				}
				this._maxDepth = value;
				this._maxDepthSet = true;
			}
		}

		/// <summary>
		/// Indicates how JSON text output is formatted.
		/// </summary>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00005D74 File Offset: 0x00003F74
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00005D9A File Offset: 0x00003F9A
		public Formatting Formatting
		{
			get
			{
				Formatting? formatting = this._formatting;
				if (formatting == null)
				{
					return Formatting.None;
				}
				return formatting.GetValueOrDefault();
			}
			set
			{
				this._formatting = new Formatting?(value);
			}
		}

		/// <summary>
		/// Gets or sets how dates are written to JSON text.
		/// </summary>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00005DA8 File Offset: 0x00003FA8
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00005DCE File Offset: 0x00003FCE
		public DateFormatHandling DateFormatHandling
		{
			get
			{
				DateFormatHandling? dateFormatHandling = this._dateFormatHandling;
				if (dateFormatHandling == null)
				{
					return DateFormatHandling.IsoDateFormat;
				}
				return dateFormatHandling.GetValueOrDefault();
			}
			set
			{
				this._dateFormatHandling = new DateFormatHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets how <see cref="T:System.DateTime" /> time zones are handled during serialization and deserialization.
		/// </summary>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00005DDC File Offset: 0x00003FDC
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00005E02 File Offset: 0x00004002
		public DateTimeZoneHandling DateTimeZoneHandling
		{
			get
			{
				DateTimeZoneHandling? dateTimeZoneHandling = this._dateTimeZoneHandling;
				if (dateTimeZoneHandling == null)
				{
					return DateTimeZoneHandling.RoundtripKind;
				}
				return dateTimeZoneHandling.GetValueOrDefault();
			}
			set
			{
				this._dateTimeZoneHandling = new DateTimeZoneHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets how date formatted strings, e.g. "\/Date(1198908717056)\/" and "2012-03-21T05:40Z", are parsed when reading JSON.
		/// </summary>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00005E10 File Offset: 0x00004010
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00005E36 File Offset: 0x00004036
		public DateParseHandling DateParseHandling
		{
			get
			{
				DateParseHandling? dateParseHandling = this._dateParseHandling;
				if (dateParseHandling == null)
				{
					return DateParseHandling.DateTime;
				}
				return dateParseHandling.GetValueOrDefault();
			}
			set
			{
				this._dateParseHandling = new DateParseHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets how special floating point numbers, e.g. <see cref="F:System.Double.NaN" />,
		/// <see cref="F:System.Double.PositiveInfinity" /> and <see cref="F:System.Double.NegativeInfinity" />,
		/// are written as JSON.
		/// </summary>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00005E44 File Offset: 0x00004044
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00005E6A File Offset: 0x0000406A
		public FloatFormatHandling FloatFormatHandling
		{
			get
			{
				FloatFormatHandling? floatFormatHandling = this._floatFormatHandling;
				if (floatFormatHandling == null)
				{
					return FloatFormatHandling.String;
				}
				return floatFormatHandling.GetValueOrDefault();
			}
			set
			{
				this._floatFormatHandling = new FloatFormatHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets how floating point numbers, e.g. 1.0 and 9.9, are parsed when reading JSON text.
		/// </summary>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00005E78 File Offset: 0x00004078
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00005E9E File Offset: 0x0000409E
		public FloatParseHandling FloatParseHandling
		{
			get
			{
				FloatParseHandling? floatParseHandling = this._floatParseHandling;
				if (floatParseHandling == null)
				{
					return FloatParseHandling.Double;
				}
				return floatParseHandling.GetValueOrDefault();
			}
			set
			{
				this._floatParseHandling = new FloatParseHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets how strings are escaped when writing JSON text.
		/// </summary>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00005EAC File Offset: 0x000040AC
		// (set) Token: 0x060001AC RID: 428 RVA: 0x00005ED2 File Offset: 0x000040D2
		public StringEscapeHandling StringEscapeHandling
		{
			get
			{
				StringEscapeHandling? stringEscapeHandling = this._stringEscapeHandling;
				if (stringEscapeHandling == null)
				{
					return StringEscapeHandling.Default;
				}
				return stringEscapeHandling.GetValueOrDefault();
			}
			set
			{
				this._stringEscapeHandling = new StringEscapeHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets the culture used when reading JSON. Defaults to <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />.
		/// </summary>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00005EE0 File Offset: 0x000040E0
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00005EF1 File Offset: 0x000040F1
		public CultureInfo Culture
		{
			get
			{
				return this._culture ?? JsonSerializerSettings.DefaultCulture;
			}
			set
			{
				this._culture = value;
			}
		}

		/// <summary>
		/// Gets a value indicating whether there will be a check for additional content after deserializing an object.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if there will be a check for additional content after deserializing an object; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00005EFC File Offset: 0x000040FC
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00005F22 File Offset: 0x00004122
		public bool CheckAdditionalContent
		{
			get
			{
				return this._checkAdditionalContent ?? false;
			}
			set
			{
				this._checkAdditionalContent = new bool?(value);
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonSerializerSettings" /> class.
		/// </summary>
		// Token: 0x060001B2 RID: 434 RVA: 0x00005F47 File Offset: 0x00004147
		public JsonSerializerSettings()
		{
			this.Converters = new List<JsonConverter>();
		}

		// Token: 0x04000085 RID: 133
		internal const ReferenceLoopHandling DefaultReferenceLoopHandling = ReferenceLoopHandling.Error;

		// Token: 0x04000086 RID: 134
		internal const MissingMemberHandling DefaultMissingMemberHandling = MissingMemberHandling.Ignore;

		// Token: 0x04000087 RID: 135
		internal const NullValueHandling DefaultNullValueHandling = NullValueHandling.Include;

		// Token: 0x04000088 RID: 136
		internal const DefaultValueHandling DefaultDefaultValueHandling = DefaultValueHandling.Include;

		// Token: 0x04000089 RID: 137
		internal const ObjectCreationHandling DefaultObjectCreationHandling = ObjectCreationHandling.Auto;

		// Token: 0x0400008A RID: 138
		internal const PreserveReferencesHandling DefaultPreserveReferencesHandling = PreserveReferencesHandling.None;

		// Token: 0x0400008B RID: 139
		internal const ConstructorHandling DefaultConstructorHandling = ConstructorHandling.Default;

		// Token: 0x0400008C RID: 140
		internal const TypeNameHandling DefaultTypeNameHandling = TypeNameHandling.None;

		// Token: 0x0400008D RID: 141
		internal const MetadataPropertyHandling DefaultMetadataPropertyHandling = MetadataPropertyHandling.Default;

		// Token: 0x0400008E RID: 142
		internal static readonly StreamingContext DefaultContext = default(StreamingContext);

		// Token: 0x0400008F RID: 143
		internal const Formatting DefaultFormatting = Formatting.None;

		// Token: 0x04000090 RID: 144
		internal const DateFormatHandling DefaultDateFormatHandling = DateFormatHandling.IsoDateFormat;

		// Token: 0x04000091 RID: 145
		internal const DateTimeZoneHandling DefaultDateTimeZoneHandling = DateTimeZoneHandling.RoundtripKind;

		// Token: 0x04000092 RID: 146
		internal const DateParseHandling DefaultDateParseHandling = DateParseHandling.DateTime;

		// Token: 0x04000093 RID: 147
		internal const FloatParseHandling DefaultFloatParseHandling = FloatParseHandling.Double;

		// Token: 0x04000094 RID: 148
		internal const FloatFormatHandling DefaultFloatFormatHandling = FloatFormatHandling.String;

		// Token: 0x04000095 RID: 149
		internal const StringEscapeHandling DefaultStringEscapeHandling = StringEscapeHandling.Default;

		// Token: 0x04000096 RID: 150
		internal const TypeNameAssemblyFormatHandling DefaultTypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Simple;

		// Token: 0x04000097 RID: 151
		internal static readonly CultureInfo DefaultCulture = CultureInfo.InvariantCulture;

		// Token: 0x04000098 RID: 152
		internal const bool DefaultCheckAdditionalContent = false;

		// Token: 0x04000099 RID: 153
		internal const string DefaultDateFormatString = "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK";

		// Token: 0x0400009A RID: 154
		internal Formatting? _formatting;

		// Token: 0x0400009B RID: 155
		internal DateFormatHandling? _dateFormatHandling;

		// Token: 0x0400009C RID: 156
		internal DateTimeZoneHandling? _dateTimeZoneHandling;

		// Token: 0x0400009D RID: 157
		internal DateParseHandling? _dateParseHandling;

		// Token: 0x0400009E RID: 158
		internal FloatFormatHandling? _floatFormatHandling;

		// Token: 0x0400009F RID: 159
		internal FloatParseHandling? _floatParseHandling;

		// Token: 0x040000A0 RID: 160
		internal StringEscapeHandling? _stringEscapeHandling;

		// Token: 0x040000A1 RID: 161
		internal CultureInfo _culture;

		// Token: 0x040000A2 RID: 162
		internal bool? _checkAdditionalContent;

		// Token: 0x040000A3 RID: 163
		internal int? _maxDepth;

		// Token: 0x040000A4 RID: 164
		internal bool _maxDepthSet;

		// Token: 0x040000A5 RID: 165
		internal string _dateFormatString;

		// Token: 0x040000A6 RID: 166
		internal bool _dateFormatStringSet;

		// Token: 0x040000A7 RID: 167
		internal TypeNameAssemblyFormatHandling? _typeNameAssemblyFormatHandling;

		// Token: 0x040000A8 RID: 168
		internal DefaultValueHandling? _defaultValueHandling;

		// Token: 0x040000A9 RID: 169
		internal PreserveReferencesHandling? _preserveReferencesHandling;

		// Token: 0x040000AA RID: 170
		internal NullValueHandling? _nullValueHandling;

		// Token: 0x040000AB RID: 171
		internal ObjectCreationHandling? _objectCreationHandling;

		// Token: 0x040000AC RID: 172
		internal MissingMemberHandling? _missingMemberHandling;

		// Token: 0x040000AD RID: 173
		internal ReferenceLoopHandling? _referenceLoopHandling;

		// Token: 0x040000AE RID: 174
		internal StreamingContext? _context;

		// Token: 0x040000AF RID: 175
		internal ConstructorHandling? _constructorHandling;

		// Token: 0x040000B0 RID: 176
		internal TypeNameHandling? _typeNameHandling;

		// Token: 0x040000B1 RID: 177
		internal MetadataPropertyHandling? _metadataPropertyHandling;
	}
}
