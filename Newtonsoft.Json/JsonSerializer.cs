using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Serializes and deserializes objects into and from the JSON format.
	/// The <see cref="T:Newtonsoft.Json.JsonSerializer" /> enables you to control how objects are encoded into JSON.
	/// </summary>
	// Token: 0x0200001F RID: 31
	public class JsonSerializer
	{
		/// <summary>
		/// Occurs when the <see cref="T:Newtonsoft.Json.JsonSerializer" /> errors during serialization and deserialization.
		/// </summary>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600011A RID: 282 RVA: 0x00004888 File Offset: 0x00002A88
		// (remove) Token: 0x0600011B RID: 283 RVA: 0x000048C0 File Offset: 0x00002AC0
		public virtual event EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> Error;

		/// <summary>
		/// Gets or sets the <see cref="T:Newtonsoft.Json.Serialization.IReferenceResolver" /> used by the serializer when resolving references.
		/// </summary>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600011C RID: 284 RVA: 0x000048F5 File Offset: 0x00002AF5
		// (set) Token: 0x0600011D RID: 285 RVA: 0x000048FD File Offset: 0x00002AFD
		public virtual IReferenceResolver ReferenceResolver
		{
			get
			{
				return this.GetReferenceResolver();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value", "Reference resolver cannot be null.");
				}
				this._referenceResolver = value;
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="P:Newtonsoft.Json.JsonSerializer.SerializationBinder" /> used by the serializer when resolving type names.
		/// </summary>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600011E RID: 286 RVA: 0x0000491C File Offset: 0x00002B1C
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00004964 File Offset: 0x00002B64
		[Obsolete("Binder is obsolete. Use SerializationBinder instead.")]
		public virtual SerializationBinder Binder
		{
			get
			{
				if (this._serializationBinder == null)
				{
					return null;
				}
				SerializationBinder serializationBinder;
				if ((serializationBinder = this._serializationBinder as SerializationBinder) != null)
				{
					return serializationBinder;
				}
				SerializationBinderAdapter serializationBinderAdapter = this._serializationBinder as SerializationBinderAdapter;
				if (serializationBinderAdapter != null)
				{
					return serializationBinderAdapter.SerializationBinder;
				}
				throw new InvalidOperationException("Cannot get SerializationBinder because an ISerializationBinder was previously set.");
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value", "Serialization binder cannot be null.");
				}
				this._serializationBinder = (value as ISerializationBinder) ?? new SerializationBinderAdapter(value);
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="T:Newtonsoft.Json.Serialization.ISerializationBinder" /> used by the serializer when resolving type names.
		/// </summary>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000120 RID: 288 RVA: 0x0000498F File Offset: 0x00002B8F
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00004997 File Offset: 0x00002B97
		public virtual ISerializationBinder SerializationBinder
		{
			get
			{
				return this._serializationBinder;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value", "Serialization binder cannot be null.");
				}
				this._serializationBinder = value;
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="T:Newtonsoft.Json.Serialization.ITraceWriter" /> used by the serializer when writing trace messages.
		/// </summary>
		/// <value>The trace writer.</value>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000122 RID: 290 RVA: 0x000049B3 File Offset: 0x00002BB3
		// (set) Token: 0x06000123 RID: 291 RVA: 0x000049BB File Offset: 0x00002BBB
		public virtual ITraceWriter TraceWriter
		{
			get
			{
				return this._traceWriter;
			}
			set
			{
				this._traceWriter = value;
			}
		}

		/// <summary>
		/// Gets or sets the equality comparer used by the serializer when comparing references.
		/// </summary>
		/// <value>The equality comparer.</value>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000124 RID: 292 RVA: 0x000049C4 File Offset: 0x00002BC4
		// (set) Token: 0x06000125 RID: 293 RVA: 0x000049CC File Offset: 0x00002BCC
		public virtual IEqualityComparer EqualityComparer
		{
			get
			{
				return this._equalityComparer;
			}
			set
			{
				this._equalityComparer = value;
			}
		}

		/// <summary>
		/// Gets or sets how type name writing and reading is handled by the serializer.
		/// </summary>
		/// <remarks>
		/// <see cref="P:Newtonsoft.Json.JsonSerializer.TypeNameHandling" /> should be used with caution when your application deserializes JSON from an external source.
		/// Incoming types should be validated with a custom <see cref="P:Newtonsoft.Json.JsonSerializer.SerializationBinder" />
		/// when deserializing with a value other than <see cref="F:Newtonsoft.Json.TypeNameHandling.None" />.
		/// </remarks>
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000126 RID: 294 RVA: 0x000049D5 File Offset: 0x00002BD5
		// (set) Token: 0x06000127 RID: 295 RVA: 0x000049DD File Offset: 0x00002BDD
		public virtual TypeNameHandling TypeNameHandling
		{
			get
			{
				return this._typeNameHandling;
			}
			set
			{
				if (value < TypeNameHandling.None || value > TypeNameHandling.Auto)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._typeNameHandling = value;
			}
		}

		/// <summary>
		/// Gets or sets how a type name assembly is written and resolved by the serializer.
		/// </summary>
		/// <value>The type name assembly format.</value>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000128 RID: 296 RVA: 0x000049F9 File Offset: 0x00002BF9
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00004A01 File Offset: 0x00002C01
		[Obsolete("TypeNameAssemblyFormat is obsolete. Use TypeNameAssemblyFormatHandling instead.")]
		public virtual FormatterAssemblyStyle TypeNameAssemblyFormat
		{
			get
			{
				return (FormatterAssemblyStyle)this._typeNameAssemblyFormatHandling;
			}
			set
			{
				if (value < FormatterAssemblyStyle.Simple || value > FormatterAssemblyStyle.Full)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._typeNameAssemblyFormatHandling = (TypeNameAssemblyFormatHandling)value;
			}
		}

		/// <summary>
		/// Gets or sets how a type name assembly is written and resolved by the serializer.
		/// </summary>
		/// <value>The type name assembly format.</value>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00004A1D File Offset: 0x00002C1D
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00004A25 File Offset: 0x00002C25
		public virtual TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
		{
			get
			{
				return this._typeNameAssemblyFormatHandling;
			}
			set
			{
				if (value < TypeNameAssemblyFormatHandling.Simple || value > TypeNameAssemblyFormatHandling.Full)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._typeNameAssemblyFormatHandling = value;
			}
		}

		/// <summary>
		/// Gets or sets how object references are preserved by the serializer.
		/// </summary>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00004A41 File Offset: 0x00002C41
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00004A49 File Offset: 0x00002C49
		public virtual PreserveReferencesHandling PreserveReferencesHandling
		{
			get
			{
				return this._preserveReferencesHandling;
			}
			set
			{
				if (value < PreserveReferencesHandling.None || value > PreserveReferencesHandling.All)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._preserveReferencesHandling = value;
			}
		}

		/// <summary>
		/// Gets or sets how reference loops (e.g. a class referencing itself) is handled.
		/// </summary>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00004A65 File Offset: 0x00002C65
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00004A6D File Offset: 0x00002C6D
		public virtual ReferenceLoopHandling ReferenceLoopHandling
		{
			get
			{
				return this._referenceLoopHandling;
			}
			set
			{
				if (value < ReferenceLoopHandling.Error || value > ReferenceLoopHandling.Serialize)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._referenceLoopHandling = value;
			}
		}

		/// <summary>
		/// Gets or sets how missing members (e.g. JSON contains a property that isn't a member on the object) are handled during deserialization.
		/// </summary>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00004A89 File Offset: 0x00002C89
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00004A91 File Offset: 0x00002C91
		public virtual MissingMemberHandling MissingMemberHandling
		{
			get
			{
				return this._missingMemberHandling;
			}
			set
			{
				if (value < MissingMemberHandling.Ignore || value > MissingMemberHandling.Error)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._missingMemberHandling = value;
			}
		}

		/// <summary>
		/// Gets or sets how null values are handled during serialization and deserialization.
		/// </summary>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00004AAD File Offset: 0x00002CAD
		// (set) Token: 0x06000133 RID: 307 RVA: 0x00004AB5 File Offset: 0x00002CB5
		public virtual NullValueHandling NullValueHandling
		{
			get
			{
				return this._nullValueHandling;
			}
			set
			{
				if (value < NullValueHandling.Include || value > NullValueHandling.Ignore)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._nullValueHandling = value;
			}
		}

		/// <summary>
		/// Gets or sets how default values are handled during serialization and deserialization.
		/// </summary>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00004AD1 File Offset: 0x00002CD1
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00004AD9 File Offset: 0x00002CD9
		public virtual DefaultValueHandling DefaultValueHandling
		{
			get
			{
				return this._defaultValueHandling;
			}
			set
			{
				if (value < DefaultValueHandling.Include || value > DefaultValueHandling.IgnoreAndPopulate)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._defaultValueHandling = value;
			}
		}

		/// <summary>
		/// Gets or sets how objects are created during deserialization.
		/// </summary>
		/// <value>The object creation handling.</value>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00004AF5 File Offset: 0x00002CF5
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00004AFD File Offset: 0x00002CFD
		public virtual ObjectCreationHandling ObjectCreationHandling
		{
			get
			{
				return this._objectCreationHandling;
			}
			set
			{
				if (value < ObjectCreationHandling.Auto || value > ObjectCreationHandling.Replace)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._objectCreationHandling = value;
			}
		}

		/// <summary>
		/// Gets or sets how constructors are used during deserialization.
		/// </summary>
		/// <value>The constructor handling.</value>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00004B19 File Offset: 0x00002D19
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00004B21 File Offset: 0x00002D21
		public virtual ConstructorHandling ConstructorHandling
		{
			get
			{
				return this._constructorHandling;
			}
			set
			{
				if (value < ConstructorHandling.Default || value > ConstructorHandling.AllowNonPublicDefaultConstructor)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._constructorHandling = value;
			}
		}

		/// <summary>
		/// Gets or sets how metadata properties are used during deserialization.
		/// </summary>
		/// <value>The metadata properties handling.</value>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00004B3D File Offset: 0x00002D3D
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00004B45 File Offset: 0x00002D45
		public virtual MetadataPropertyHandling MetadataPropertyHandling
		{
			get
			{
				return this._metadataPropertyHandling;
			}
			set
			{
				if (value < MetadataPropertyHandling.Default || value > MetadataPropertyHandling.Ignore)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._metadataPropertyHandling = value;
			}
		}

		/// <summary>
		/// Gets a collection <see cref="T:Newtonsoft.Json.JsonConverter" /> that will be used during serialization.
		/// </summary>
		/// <value>Collection <see cref="T:Newtonsoft.Json.JsonConverter" /> that will be used during serialization.</value>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00004B61 File Offset: 0x00002D61
		public virtual JsonConverterCollection Converters
		{
			get
			{
				if (this._converters == null)
				{
					this._converters = new JsonConverterCollection();
				}
				return this._converters;
			}
		}

		/// <summary>
		/// Gets or sets the contract resolver used by the serializer when
		/// serializing .NET objects to JSON and vice versa.
		/// </summary>
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00004B7C File Offset: 0x00002D7C
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00004B84 File Offset: 0x00002D84
		public virtual IContractResolver ContractResolver
		{
			get
			{
				return this._contractResolver;
			}
			set
			{
				this._contractResolver = value ?? DefaultContractResolver.Instance;
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="T:System.Runtime.Serialization.StreamingContext" /> used by the serializer when invoking serialization callback methods.
		/// </summary>
		/// <value>The context.</value>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00004B96 File Offset: 0x00002D96
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00004B9E File Offset: 0x00002D9E
		public virtual StreamingContext Context
		{
			get
			{
				return this._context;
			}
			set
			{
				this._context = value;
			}
		}

		/// <summary>
		/// Indicates how JSON text output is formatted.
		/// </summary>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00004BA8 File Offset: 0x00002DA8
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00004BCE File Offset: 0x00002DCE
		public virtual Formatting Formatting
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
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00004BDC File Offset: 0x00002DDC
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00004C02 File Offset: 0x00002E02
		public virtual DateFormatHandling DateFormatHandling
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
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00004C10 File Offset: 0x00002E10
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00004C36 File Offset: 0x00002E36
		public virtual DateTimeZoneHandling DateTimeZoneHandling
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
		/// Gets or sets how date formatted strings, e.g. <c>"\/Date(1198908717056)\/"</c> and <c>"2012-03-21T05:40Z"</c>, are parsed when reading JSON.
		/// </summary>
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00004C44 File Offset: 0x00002E44
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00004C6A File Offset: 0x00002E6A
		public virtual DateParseHandling DateParseHandling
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
		/// Gets or sets how floating point numbers, e.g. 1.0 and 9.9, are parsed when reading JSON text.
		/// </summary>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00004C78 File Offset: 0x00002E78
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00004C9E File Offset: 0x00002E9E
		public virtual FloatParseHandling FloatParseHandling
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
		/// Gets or sets how special floating point numbers, e.g. <see cref="F:System.Double.NaN" />,
		/// <see cref="F:System.Double.PositiveInfinity" /> and <see cref="F:System.Double.NegativeInfinity" />,
		/// are written as JSON text.
		/// </summary>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00004CAC File Offset: 0x00002EAC
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00004CD2 File Offset: 0x00002ED2
		public virtual FloatFormatHandling FloatFormatHandling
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
		/// Gets or sets how strings are escaped when writing JSON text.
		/// </summary>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00004CE0 File Offset: 0x00002EE0
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00004D06 File Offset: 0x00002F06
		public virtual StringEscapeHandling StringEscapeHandling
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
		/// Gets or sets how <see cref="T:System.DateTime" /> and <see cref="T:System.DateTimeOffset" /> values are formatted when writing JSON text,
		/// and the expected date format when reading JSON text.
		/// </summary>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00004D14 File Offset: 0x00002F14
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00004D25 File Offset: 0x00002F25
		public virtual string DateFormatString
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
		/// Gets or sets the culture used when reading JSON. Defaults to <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />.
		/// </summary>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00004D35 File Offset: 0x00002F35
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00004D46 File Offset: 0x00002F46
		public virtual CultureInfo Culture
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
		/// Gets or sets the maximum depth allowed when reading JSON. Reading past this depth will throw a <see cref="T:Newtonsoft.Json.JsonReaderException" />.
		/// </summary>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00004D4F File Offset: 0x00002F4F
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00004D58 File Offset: 0x00002F58
		public virtual int? MaxDepth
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
		/// Gets a value indicating whether there will be a check for additional JSON content after deserializing an object.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if there will be a check for additional JSON content after deserializing an object; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00004DA0 File Offset: 0x00002FA0
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00004DC6 File Offset: 0x00002FC6
		public virtual bool CheckAdditionalContent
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

		// Token: 0x06000157 RID: 343 RVA: 0x00004DD4 File Offset: 0x00002FD4
		internal bool IsCheckAdditionalContentSet()
		{
			return this._checkAdditionalContent != null;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonSerializer" /> class.
		/// </summary>
		// Token: 0x06000158 RID: 344 RVA: 0x00004DE4 File Offset: 0x00002FE4
		public JsonSerializer()
		{
			this._referenceLoopHandling = ReferenceLoopHandling.Error;
			this._missingMemberHandling = MissingMemberHandling.Ignore;
			this._nullValueHandling = NullValueHandling.Include;
			this._defaultValueHandling = DefaultValueHandling.Include;
			this._objectCreationHandling = ObjectCreationHandling.Auto;
			this._preserveReferencesHandling = PreserveReferencesHandling.None;
			this._constructorHandling = ConstructorHandling.Default;
			this._typeNameHandling = TypeNameHandling.None;
			this._metadataPropertyHandling = MetadataPropertyHandling.Default;
			this._context = JsonSerializerSettings.DefaultContext;
			this._serializationBinder = DefaultSerializationBinder.Instance;
			this._culture = JsonSerializerSettings.DefaultCulture;
			this._contractResolver = DefaultContractResolver.Instance;
		}

		/// <summary>
		/// Creates a new <see cref="T:Newtonsoft.Json.JsonSerializer" /> instance.
		/// The <see cref="T:Newtonsoft.Json.JsonSerializer" /> will not use default settings 
		/// from <see cref="P:Newtonsoft.Json.JsonConvert.DefaultSettings" />.
		/// </summary>
		/// <returns>
		/// A new <see cref="T:Newtonsoft.Json.JsonSerializer" /> instance.
		/// The <see cref="T:Newtonsoft.Json.JsonSerializer" /> will not use default settings 
		/// from <see cref="P:Newtonsoft.Json.JsonConvert.DefaultSettings" />.
		/// </returns>
		// Token: 0x06000159 RID: 345 RVA: 0x00004E62 File Offset: 0x00003062
		public static JsonSerializer Create()
		{
			return new JsonSerializer();
		}

		/// <summary>
		/// Creates a new <see cref="T:Newtonsoft.Json.JsonSerializer" /> instance using the specified <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// The <see cref="T:Newtonsoft.Json.JsonSerializer" /> will not use default settings 
		/// from <see cref="P:Newtonsoft.Json.JsonConvert.DefaultSettings" />.
		/// </summary>
		/// <param name="settings">The settings to be applied to the <see cref="T:Newtonsoft.Json.JsonSerializer" />.</param>
		/// <returns>
		/// A new <see cref="T:Newtonsoft.Json.JsonSerializer" /> instance using the specified <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// The <see cref="T:Newtonsoft.Json.JsonSerializer" /> will not use default settings 
		/// from <see cref="P:Newtonsoft.Json.JsonConvert.DefaultSettings" />.
		/// </returns>
		// Token: 0x0600015A RID: 346 RVA: 0x00004E6C File Offset: 0x0000306C
		public static JsonSerializer Create(JsonSerializerSettings settings)
		{
			JsonSerializer jsonSerializer = JsonSerializer.Create();
			if (settings != null)
			{
				JsonSerializer.ApplySerializerSettings(jsonSerializer, settings);
			}
			return jsonSerializer;
		}

		/// <summary>
		/// Creates a new <see cref="T:Newtonsoft.Json.JsonSerializer" /> instance.
		/// The <see cref="T:Newtonsoft.Json.JsonSerializer" /> will use default settings 
		/// from <see cref="P:Newtonsoft.Json.JsonConvert.DefaultSettings" />.
		/// </summary>
		/// <returns>
		/// A new <see cref="T:Newtonsoft.Json.JsonSerializer" /> instance.
		/// The <see cref="T:Newtonsoft.Json.JsonSerializer" /> will use default settings 
		/// from <see cref="P:Newtonsoft.Json.JsonConvert.DefaultSettings" />.
		/// </returns>
		// Token: 0x0600015B RID: 347 RVA: 0x00004E8A File Offset: 0x0000308A
		public static JsonSerializer CreateDefault()
		{
			Func<JsonSerializerSettings> defaultSettings = JsonConvert.DefaultSettings;
			return JsonSerializer.Create((defaultSettings != null) ? defaultSettings() : null);
		}

		/// <summary>
		/// Creates a new <see cref="T:Newtonsoft.Json.JsonSerializer" /> instance using the specified <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// The <see cref="T:Newtonsoft.Json.JsonSerializer" /> will use default settings 
		/// from <see cref="P:Newtonsoft.Json.JsonConvert.DefaultSettings" /> as well as the specified <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// </summary>
		/// <param name="settings">The settings to be applied to the <see cref="T:Newtonsoft.Json.JsonSerializer" />.</param>
		/// <returns>
		/// A new <see cref="T:Newtonsoft.Json.JsonSerializer" /> instance using the specified <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// The <see cref="T:Newtonsoft.Json.JsonSerializer" /> will use default settings 
		/// from <see cref="P:Newtonsoft.Json.JsonConvert.DefaultSettings" /> as well as the specified <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// </returns>
		// Token: 0x0600015C RID: 348 RVA: 0x00004EA4 File Offset: 0x000030A4
		public static JsonSerializer CreateDefault(JsonSerializerSettings settings)
		{
			JsonSerializer jsonSerializer = JsonSerializer.CreateDefault();
			if (settings != null)
			{
				JsonSerializer.ApplySerializerSettings(jsonSerializer, settings);
			}
			return jsonSerializer;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00004EC4 File Offset: 0x000030C4
		private static void ApplySerializerSettings(JsonSerializer serializer, JsonSerializerSettings settings)
		{
			if (!CollectionUtils.IsNullOrEmpty<JsonConverter>(settings.Converters))
			{
				for (int i = 0; i < settings.Converters.Count; i++)
				{
					serializer.Converters.Insert(i, settings.Converters[i]);
				}
			}
			if (settings._typeNameHandling != null)
			{
				serializer.TypeNameHandling = settings.TypeNameHandling;
			}
			if (settings._metadataPropertyHandling != null)
			{
				serializer.MetadataPropertyHandling = settings.MetadataPropertyHandling;
			}
			if (settings._typeNameAssemblyFormatHandling != null)
			{
				serializer.TypeNameAssemblyFormatHandling = settings.TypeNameAssemblyFormatHandling;
			}
			if (settings._preserveReferencesHandling != null)
			{
				serializer.PreserveReferencesHandling = settings.PreserveReferencesHandling;
			}
			if (settings._referenceLoopHandling != null)
			{
				serializer.ReferenceLoopHandling = settings.ReferenceLoopHandling;
			}
			if (settings._missingMemberHandling != null)
			{
				serializer.MissingMemberHandling = settings.MissingMemberHandling;
			}
			if (settings._objectCreationHandling != null)
			{
				serializer.ObjectCreationHandling = settings.ObjectCreationHandling;
			}
			if (settings._nullValueHandling != null)
			{
				serializer.NullValueHandling = settings.NullValueHandling;
			}
			if (settings._defaultValueHandling != null)
			{
				serializer.DefaultValueHandling = settings.DefaultValueHandling;
			}
			if (settings._constructorHandling != null)
			{
				serializer.ConstructorHandling = settings.ConstructorHandling;
			}
			if (settings._context != null)
			{
				serializer.Context = settings.Context;
			}
			if (settings._checkAdditionalContent != null)
			{
				serializer._checkAdditionalContent = settings._checkAdditionalContent;
			}
			if (settings.Error != null)
			{
				serializer.Error += settings.Error;
			}
			if (settings.ContractResolver != null)
			{
				serializer.ContractResolver = settings.ContractResolver;
			}
			if (settings.ReferenceResolverProvider != null)
			{
				serializer.ReferenceResolver = settings.ReferenceResolverProvider();
			}
			if (settings.TraceWriter != null)
			{
				serializer.TraceWriter = settings.TraceWriter;
			}
			if (settings.EqualityComparer != null)
			{
				serializer.EqualityComparer = settings.EqualityComparer;
			}
			if (settings.SerializationBinder != null)
			{
				serializer.SerializationBinder = settings.SerializationBinder;
			}
			if (settings._formatting != null)
			{
				serializer._formatting = settings._formatting;
			}
			if (settings._dateFormatHandling != null)
			{
				serializer._dateFormatHandling = settings._dateFormatHandling;
			}
			if (settings._dateTimeZoneHandling != null)
			{
				serializer._dateTimeZoneHandling = settings._dateTimeZoneHandling;
			}
			if (settings._dateParseHandling != null)
			{
				serializer._dateParseHandling = settings._dateParseHandling;
			}
			if (settings._dateFormatStringSet)
			{
				serializer._dateFormatString = settings._dateFormatString;
				serializer._dateFormatStringSet = settings._dateFormatStringSet;
			}
			if (settings._floatFormatHandling != null)
			{
				serializer._floatFormatHandling = settings._floatFormatHandling;
			}
			if (settings._floatParseHandling != null)
			{
				serializer._floatParseHandling = settings._floatParseHandling;
			}
			if (settings._stringEscapeHandling != null)
			{
				serializer._stringEscapeHandling = settings._stringEscapeHandling;
			}
			if (settings._culture != null)
			{
				serializer._culture = settings._culture;
			}
			if (settings._maxDepthSet)
			{
				serializer._maxDepth = settings._maxDepth;
				serializer._maxDepthSet = settings._maxDepthSet;
			}
		}

		/// <summary>
		/// Populates the JSON values onto the target object.
		/// </summary>
		/// <param name="reader">The <see cref="T:System.IO.TextReader" /> that contains the JSON structure to reader values from.</param>
		/// <param name="target">The target object to populate values onto.</param>
		// Token: 0x0600015E RID: 350 RVA: 0x000051B8 File Offset: 0x000033B8
		public void Populate(TextReader reader, object target)
		{
			this.Populate(new JsonTextReader(reader), target);
		}

		/// <summary>
		/// Populates the JSON values onto the target object.
		/// </summary>
		/// <param name="reader">The <see cref="T:Newtonsoft.Json.JsonReader" /> that contains the JSON structure to reader values from.</param>
		/// <param name="target">The target object to populate values onto.</param>
		// Token: 0x0600015F RID: 351 RVA: 0x000051C7 File Offset: 0x000033C7
		public void Populate(JsonReader reader, object target)
		{
			this.PopulateInternal(reader, target);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000051D4 File Offset: 0x000033D4
		internal virtual void PopulateInternal(JsonReader reader, object target)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			ValidationUtils.ArgumentNotNull(target, "target");
			CultureInfo cultureInfo;
			DateTimeZoneHandling? dateTimeZoneHandling;
			DateParseHandling? dateParseHandling;
			FloatParseHandling? floatParseHandling;
			int? num;
			string text;
			this.SetupReader(reader, out cultureInfo, out dateTimeZoneHandling, out dateParseHandling, out floatParseHandling, out num, out text);
			TraceJsonReader traceJsonReader = ((this.TraceWriter != null && this.TraceWriter.LevelFilter >= TraceLevel.Verbose) ? new TraceJsonReader(reader) : null);
			new JsonSerializerInternalReader(this).Populate(traceJsonReader ?? reader, target);
			if (traceJsonReader != null)
			{
				this.TraceWriter.Trace(TraceLevel.Verbose, traceJsonReader.GetDeserializedJsonMessage(), null);
			}
			this.ResetReader(reader, cultureInfo, dateTimeZoneHandling, dateParseHandling, floatParseHandling, num, text);
		}

		/// <summary>
		/// Deserializes the JSON structure contained by the specified <see cref="T:Newtonsoft.Json.JsonReader" />.
		/// </summary>
		/// <param name="reader">The <see cref="T:Newtonsoft.Json.JsonReader" /> that contains the JSON structure to deserialize.</param>
		/// <returns>The <see cref="T:System.Object" /> being deserialized.</returns>
		// Token: 0x06000161 RID: 353 RVA: 0x00005265 File Offset: 0x00003465
		public object Deserialize(JsonReader reader)
		{
			return this.Deserialize(reader, null);
		}

		/// <summary>
		/// Deserializes the JSON structure contained by the specified <see cref="T:System.IO.StringReader" />
		/// into an instance of the specified type.
		/// </summary>
		/// <param name="reader">The <see cref="T:System.IO.TextReader" /> containing the object.</param>
		/// <param name="objectType">The <see cref="T:System.Type" /> of object being deserialized.</param>
		/// <returns>The instance of <paramref name="objectType" /> being deserialized.</returns>
		// Token: 0x06000162 RID: 354 RVA: 0x0000526F File Offset: 0x0000346F
		public object Deserialize(TextReader reader, Type objectType)
		{
			return this.Deserialize(new JsonTextReader(reader), objectType);
		}

		/// <summary>
		/// Deserializes the JSON structure contained by the specified <see cref="T:Newtonsoft.Json.JsonReader" />
		/// into an instance of the specified type.
		/// </summary>
		/// <param name="reader">The <see cref="T:Newtonsoft.Json.JsonReader" /> containing the object.</param>
		/// <typeparam name="T">The type of the object to deserialize.</typeparam>
		/// <returns>The instance of <typeparamref name="T" /> being deserialized.</returns>
		// Token: 0x06000163 RID: 355 RVA: 0x0000527E File Offset: 0x0000347E
		public T Deserialize<T>(JsonReader reader)
		{
			return (T)((object)this.Deserialize(reader, typeof(T)));
		}

		/// <summary>
		/// Deserializes the JSON structure contained by the specified <see cref="T:Newtonsoft.Json.JsonReader" />
		/// into an instance of the specified type.
		/// </summary>
		/// <param name="reader">The <see cref="T:Newtonsoft.Json.JsonReader" /> containing the object.</param>
		/// <param name="objectType">The <see cref="T:System.Type" /> of object being deserialized.</param>
		/// <returns>The instance of <paramref name="objectType" /> being deserialized.</returns>
		// Token: 0x06000164 RID: 356 RVA: 0x00005296 File Offset: 0x00003496
		public object Deserialize(JsonReader reader, Type objectType)
		{
			return this.DeserializeInternal(reader, objectType);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000052A0 File Offset: 0x000034A0
		internal virtual object DeserializeInternal(JsonReader reader, Type objectType)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			CultureInfo cultureInfo;
			DateTimeZoneHandling? dateTimeZoneHandling;
			DateParseHandling? dateParseHandling;
			FloatParseHandling? floatParseHandling;
			int? num;
			string text;
			this.SetupReader(reader, out cultureInfo, out dateTimeZoneHandling, out dateParseHandling, out floatParseHandling, out num, out text);
			TraceJsonReader traceJsonReader = ((this.TraceWriter != null && this.TraceWriter.LevelFilter >= TraceLevel.Verbose) ? new TraceJsonReader(reader) : null);
			object obj = new JsonSerializerInternalReader(this).Deserialize(traceJsonReader ?? reader, objectType, this.CheckAdditionalContent);
			if (traceJsonReader != null)
			{
				this.TraceWriter.Trace(TraceLevel.Verbose, traceJsonReader.GetDeserializedJsonMessage(), null);
			}
			this.ResetReader(reader, cultureInfo, dateTimeZoneHandling, dateParseHandling, floatParseHandling, num, text);
			return obj;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000532C File Offset: 0x0000352C
		private void SetupReader(JsonReader reader, out CultureInfo previousCulture, out DateTimeZoneHandling? previousDateTimeZoneHandling, out DateParseHandling? previousDateParseHandling, out FloatParseHandling? previousFloatParseHandling, out int? previousMaxDepth, out string previousDateFormatString)
		{
			if (this._culture != null && !this._culture.Equals(reader.Culture))
			{
				previousCulture = reader.Culture;
				reader.Culture = this._culture;
			}
			else
			{
				previousCulture = null;
			}
			if (this._dateTimeZoneHandling != null && reader.DateTimeZoneHandling != this._dateTimeZoneHandling)
			{
				previousDateTimeZoneHandling = new DateTimeZoneHandling?(reader.DateTimeZoneHandling);
				reader.DateTimeZoneHandling = this._dateTimeZoneHandling.GetValueOrDefault();
			}
			else
			{
				previousDateTimeZoneHandling = null;
			}
			if (this._dateParseHandling != null && reader.DateParseHandling != this._dateParseHandling)
			{
				previousDateParseHandling = new DateParseHandling?(reader.DateParseHandling);
				reader.DateParseHandling = this._dateParseHandling.GetValueOrDefault();
			}
			else
			{
				previousDateParseHandling = null;
			}
			if (this._floatParseHandling != null && reader.FloatParseHandling != this._floatParseHandling)
			{
				previousFloatParseHandling = new FloatParseHandling?(reader.FloatParseHandling);
				reader.FloatParseHandling = this._floatParseHandling.GetValueOrDefault();
			}
			else
			{
				previousFloatParseHandling = null;
			}
			if (this._maxDepthSet && reader.MaxDepth != this._maxDepth)
			{
				previousMaxDepth = reader.MaxDepth;
				reader.MaxDepth = this._maxDepth;
			}
			else
			{
				previousMaxDepth = null;
			}
			if (this._dateFormatStringSet && reader.DateFormatString != this._dateFormatString)
			{
				previousDateFormatString = reader.DateFormatString;
				reader.DateFormatString = this._dateFormatString;
			}
			else
			{
				previousDateFormatString = null;
			}
			JsonTextReader jsonTextReader = reader as JsonTextReader;
			if (jsonTextReader != null)
			{
				DefaultContractResolver defaultContractResolver = this._contractResolver as DefaultContractResolver;
				if (defaultContractResolver != null)
				{
					jsonTextReader.NameTable = defaultContractResolver.GetNameTable();
				}
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000554C File Offset: 0x0000374C
		private void ResetReader(JsonReader reader, CultureInfo previousCulture, DateTimeZoneHandling? previousDateTimeZoneHandling, DateParseHandling? previousDateParseHandling, FloatParseHandling? previousFloatParseHandling, int? previousMaxDepth, string previousDateFormatString)
		{
			if (previousCulture != null)
			{
				reader.Culture = previousCulture;
			}
			if (previousDateTimeZoneHandling != null)
			{
				reader.DateTimeZoneHandling = previousDateTimeZoneHandling.GetValueOrDefault();
			}
			if (previousDateParseHandling != null)
			{
				reader.DateParseHandling = previousDateParseHandling.GetValueOrDefault();
			}
			if (previousFloatParseHandling != null)
			{
				reader.FloatParseHandling = previousFloatParseHandling.GetValueOrDefault();
			}
			if (this._maxDepthSet)
			{
				reader.MaxDepth = previousMaxDepth;
			}
			if (this._dateFormatStringSet)
			{
				reader.DateFormatString = previousDateFormatString;
			}
			JsonTextReader jsonTextReader = reader as JsonTextReader;
			if (jsonTextReader != null)
			{
				jsonTextReader.NameTable = null;
			}
		}

		/// <summary>
		/// Serializes the specified <see cref="T:System.Object" /> and writes the JSON structure
		/// using the specified <see cref="T:System.IO.TextWriter" />.
		/// </summary>
		/// <param name="textWriter">The <see cref="T:System.IO.TextWriter" /> used to write the JSON structure.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to serialize.</param>
		// Token: 0x06000168 RID: 360 RVA: 0x000055D6 File Offset: 0x000037D6
		public void Serialize(TextWriter textWriter, object value)
		{
			this.Serialize(new JsonTextWriter(textWriter), value);
		}

		/// <summary>
		/// Serializes the specified <see cref="T:System.Object" /> and writes the JSON structure
		/// using the specified <see cref="T:Newtonsoft.Json.JsonWriter" />.
		/// </summary>
		/// <param name="jsonWriter">The <see cref="T:Newtonsoft.Json.JsonWriter" /> used to write the JSON structure.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to serialize.</param>
		/// <param name="objectType">
		/// The type of the value being serialized.
		/// This parameter is used when <see cref="P:Newtonsoft.Json.JsonSerializer.TypeNameHandling" /> is <see cref="F:Newtonsoft.Json.TypeNameHandling.Auto" /> to write out the type name if the type of the value does not match.
		/// Specifying the type is optional.
		/// </param>
		// Token: 0x06000169 RID: 361 RVA: 0x000055E5 File Offset: 0x000037E5
		public void Serialize(JsonWriter jsonWriter, object value, Type objectType)
		{
			this.SerializeInternal(jsonWriter, value, objectType);
		}

		/// <summary>
		/// Serializes the specified <see cref="T:System.Object" /> and writes the JSON structure
		/// using the specified <see cref="T:System.IO.TextWriter" />.
		/// </summary>
		/// <param name="textWriter">The <see cref="T:System.IO.TextWriter" /> used to write the JSON structure.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to serialize.</param>
		/// <param name="objectType">
		/// The type of the value being serialized.
		/// This parameter is used when <see cref="P:Newtonsoft.Json.JsonSerializer.TypeNameHandling" /> is Auto to write out the type name if the type of the value does not match.
		/// Specifying the type is optional.
		/// </param>
		// Token: 0x0600016A RID: 362 RVA: 0x000055F0 File Offset: 0x000037F0
		public void Serialize(TextWriter textWriter, object value, Type objectType)
		{
			this.Serialize(new JsonTextWriter(textWriter), value, objectType);
		}

		/// <summary>
		/// Serializes the specified <see cref="T:System.Object" /> and writes the JSON structure
		/// using the specified <see cref="T:Newtonsoft.Json.JsonWriter" />.
		/// </summary>
		/// <param name="jsonWriter">The <see cref="T:Newtonsoft.Json.JsonWriter" /> used to write the JSON structure.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to serialize.</param>
		// Token: 0x0600016B RID: 363 RVA: 0x00005600 File Offset: 0x00003800
		public void Serialize(JsonWriter jsonWriter, object value)
		{
			this.SerializeInternal(jsonWriter, value, null);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000560C File Offset: 0x0000380C
		internal virtual void SerializeInternal(JsonWriter jsonWriter, object value, Type objectType)
		{
			ValidationUtils.ArgumentNotNull(jsonWriter, "jsonWriter");
			Formatting? formatting = null;
			if (this._formatting != null && jsonWriter.Formatting != this._formatting)
			{
				formatting = new Formatting?(jsonWriter.Formatting);
				jsonWriter.Formatting = this._formatting.GetValueOrDefault();
			}
			DateFormatHandling? dateFormatHandling = null;
			if (this._dateFormatHandling != null && jsonWriter.DateFormatHandling != this._dateFormatHandling)
			{
				dateFormatHandling = new DateFormatHandling?(jsonWriter.DateFormatHandling);
				jsonWriter.DateFormatHandling = this._dateFormatHandling.GetValueOrDefault();
			}
			DateTimeZoneHandling? dateTimeZoneHandling = null;
			if (this._dateTimeZoneHandling != null && jsonWriter.DateTimeZoneHandling != this._dateTimeZoneHandling)
			{
				dateTimeZoneHandling = new DateTimeZoneHandling?(jsonWriter.DateTimeZoneHandling);
				jsonWriter.DateTimeZoneHandling = this._dateTimeZoneHandling.GetValueOrDefault();
			}
			FloatFormatHandling? floatFormatHandling = null;
			if (this._floatFormatHandling != null && jsonWriter.FloatFormatHandling != this._floatFormatHandling)
			{
				floatFormatHandling = new FloatFormatHandling?(jsonWriter.FloatFormatHandling);
				jsonWriter.FloatFormatHandling = this._floatFormatHandling.GetValueOrDefault();
			}
			StringEscapeHandling? stringEscapeHandling = null;
			if (this._stringEscapeHandling != null && jsonWriter.StringEscapeHandling != this._stringEscapeHandling)
			{
				stringEscapeHandling = new StringEscapeHandling?(jsonWriter.StringEscapeHandling);
				jsonWriter.StringEscapeHandling = this._stringEscapeHandling.GetValueOrDefault();
			}
			CultureInfo cultureInfo = null;
			if (this._culture != null && !this._culture.Equals(jsonWriter.Culture))
			{
				cultureInfo = jsonWriter.Culture;
				jsonWriter.Culture = this._culture;
			}
			string text = null;
			if (this._dateFormatStringSet && jsonWriter.DateFormatString != this._dateFormatString)
			{
				text = jsonWriter.DateFormatString;
				jsonWriter.DateFormatString = this._dateFormatString;
			}
			TraceJsonWriter traceJsonWriter = ((this.TraceWriter != null && this.TraceWriter.LevelFilter >= TraceLevel.Verbose) ? new TraceJsonWriter(jsonWriter) : null);
			new JsonSerializerInternalWriter(this).Serialize(traceJsonWriter ?? jsonWriter, value, objectType);
			if (traceJsonWriter != null)
			{
				this.TraceWriter.Trace(TraceLevel.Verbose, traceJsonWriter.GetSerializedJsonMessage(), null);
			}
			if (formatting != null)
			{
				jsonWriter.Formatting = formatting.GetValueOrDefault();
			}
			if (dateFormatHandling != null)
			{
				jsonWriter.DateFormatHandling = dateFormatHandling.GetValueOrDefault();
			}
			if (dateTimeZoneHandling != null)
			{
				jsonWriter.DateTimeZoneHandling = dateTimeZoneHandling.GetValueOrDefault();
			}
			if (floatFormatHandling != null)
			{
				jsonWriter.FloatFormatHandling = floatFormatHandling.GetValueOrDefault();
			}
			if (stringEscapeHandling != null)
			{
				jsonWriter.StringEscapeHandling = stringEscapeHandling.GetValueOrDefault();
			}
			if (this._dateFormatStringSet)
			{
				jsonWriter.DateFormatString = text;
			}
			if (cultureInfo != null)
			{
				jsonWriter.Culture = cultureInfo;
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000591C File Offset: 0x00003B1C
		internal IReferenceResolver GetReferenceResolver()
		{
			if (this._referenceResolver == null)
			{
				this._referenceResolver = new DefaultReferenceResolver();
			}
			return this._referenceResolver;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00005937 File Offset: 0x00003B37
		internal JsonConverter GetMatchingConverter(Type type)
		{
			return JsonSerializer.GetMatchingConverter(this._converters, type);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00005948 File Offset: 0x00003B48
		internal static JsonConverter GetMatchingConverter(IList<JsonConverter> converters, Type objectType)
		{
			if (converters != null)
			{
				for (int i = 0; i < converters.Count; i++)
				{
					JsonConverter jsonConverter = converters[i];
					if (jsonConverter.CanConvert(objectType))
					{
						return jsonConverter;
					}
				}
			}
			return null;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000597D File Offset: 0x00003B7D
		internal void OnError(Newtonsoft.Json.Serialization.ErrorEventArgs e)
		{
			EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> error = this.Error;
			if (error == null)
			{
				return;
			}
			error(this, e);
		}

		// Token: 0x04000066 RID: 102
		internal TypeNameHandling _typeNameHandling;

		// Token: 0x04000067 RID: 103
		internal TypeNameAssemblyFormatHandling _typeNameAssemblyFormatHandling;

		// Token: 0x04000068 RID: 104
		internal PreserveReferencesHandling _preserveReferencesHandling;

		// Token: 0x04000069 RID: 105
		internal ReferenceLoopHandling _referenceLoopHandling;

		// Token: 0x0400006A RID: 106
		internal MissingMemberHandling _missingMemberHandling;

		// Token: 0x0400006B RID: 107
		internal ObjectCreationHandling _objectCreationHandling;

		// Token: 0x0400006C RID: 108
		internal NullValueHandling _nullValueHandling;

		// Token: 0x0400006D RID: 109
		internal DefaultValueHandling _defaultValueHandling;

		// Token: 0x0400006E RID: 110
		internal ConstructorHandling _constructorHandling;

		// Token: 0x0400006F RID: 111
		internal MetadataPropertyHandling _metadataPropertyHandling;

		// Token: 0x04000070 RID: 112
		internal JsonConverterCollection _converters;

		// Token: 0x04000071 RID: 113
		internal IContractResolver _contractResolver;

		// Token: 0x04000072 RID: 114
		internal ITraceWriter _traceWriter;

		// Token: 0x04000073 RID: 115
		internal IEqualityComparer _equalityComparer;

		// Token: 0x04000074 RID: 116
		internal ISerializationBinder _serializationBinder;

		// Token: 0x04000075 RID: 117
		internal StreamingContext _context;

		// Token: 0x04000076 RID: 118
		private IReferenceResolver _referenceResolver;

		// Token: 0x04000077 RID: 119
		private Formatting? _formatting;

		// Token: 0x04000078 RID: 120
		private DateFormatHandling? _dateFormatHandling;

		// Token: 0x04000079 RID: 121
		private DateTimeZoneHandling? _dateTimeZoneHandling;

		// Token: 0x0400007A RID: 122
		private DateParseHandling? _dateParseHandling;

		// Token: 0x0400007B RID: 123
		private FloatFormatHandling? _floatFormatHandling;

		// Token: 0x0400007C RID: 124
		private FloatParseHandling? _floatParseHandling;

		// Token: 0x0400007D RID: 125
		private StringEscapeHandling? _stringEscapeHandling;

		// Token: 0x0400007E RID: 126
		private CultureInfo _culture;

		// Token: 0x0400007F RID: 127
		private int? _maxDepth;

		// Token: 0x04000080 RID: 128
		private bool _maxDepthSet;

		// Token: 0x04000081 RID: 129
		private bool? _checkAdditionalContent;

		// Token: 0x04000082 RID: 130
		private string _dateFormatString;

		// Token: 0x04000083 RID: 131
		private bool _dateFormatStringSet;
	}
}
