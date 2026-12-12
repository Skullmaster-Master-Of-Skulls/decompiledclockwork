using System;
using System.Collections;
using System.Globalization;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200008D RID: 141
	internal class JsonSerializerProxy : JsonSerializer
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000781 RID: 1921 RVA: 0x00022571 File Offset: 0x00020771
		// (remove) Token: 0x06000782 RID: 1922 RVA: 0x0002257F File Offset: 0x0002077F
		public override event EventHandler<ErrorEventArgs> Error
		{
			add
			{
				this._serializer.Error += value;
			}
			remove
			{
				this._serializer.Error -= value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x0002258D File Offset: 0x0002078D
		// (set) Token: 0x06000784 RID: 1924 RVA: 0x0002259A File Offset: 0x0002079A
		public override IReferenceResolver ReferenceResolver
		{
			get
			{
				return this._serializer.ReferenceResolver;
			}
			set
			{
				this._serializer.ReferenceResolver = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x000225A8 File Offset: 0x000207A8
		// (set) Token: 0x06000786 RID: 1926 RVA: 0x000225B5 File Offset: 0x000207B5
		public override ITraceWriter TraceWriter
		{
			get
			{
				return this._serializer.TraceWriter;
			}
			set
			{
				this._serializer.TraceWriter = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x000225C3 File Offset: 0x000207C3
		// (set) Token: 0x06000788 RID: 1928 RVA: 0x000225D0 File Offset: 0x000207D0
		public override IEqualityComparer EqualityComparer
		{
			get
			{
				return this._serializer.EqualityComparer;
			}
			set
			{
				this._serializer.EqualityComparer = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x000225DE File Offset: 0x000207DE
		public override JsonConverterCollection Converters
		{
			get
			{
				return this._serializer.Converters;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x000225EB File Offset: 0x000207EB
		// (set) Token: 0x0600078B RID: 1931 RVA: 0x000225F8 File Offset: 0x000207F8
		public override DefaultValueHandling DefaultValueHandling
		{
			get
			{
				return this._serializer.DefaultValueHandling;
			}
			set
			{
				this._serializer.DefaultValueHandling = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x00022606 File Offset: 0x00020806
		// (set) Token: 0x0600078D RID: 1933 RVA: 0x00022613 File Offset: 0x00020813
		public override IContractResolver ContractResolver
		{
			get
			{
				return this._serializer.ContractResolver;
			}
			set
			{
				this._serializer.ContractResolver = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x00022621 File Offset: 0x00020821
		// (set) Token: 0x0600078F RID: 1935 RVA: 0x0002262E File Offset: 0x0002082E
		public override MissingMemberHandling MissingMemberHandling
		{
			get
			{
				return this._serializer.MissingMemberHandling;
			}
			set
			{
				this._serializer.MissingMemberHandling = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0002263C File Offset: 0x0002083C
		// (set) Token: 0x06000791 RID: 1937 RVA: 0x00022649 File Offset: 0x00020849
		public override NullValueHandling NullValueHandling
		{
			get
			{
				return this._serializer.NullValueHandling;
			}
			set
			{
				this._serializer.NullValueHandling = value;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x00022657 File Offset: 0x00020857
		// (set) Token: 0x06000793 RID: 1939 RVA: 0x00022664 File Offset: 0x00020864
		public override ObjectCreationHandling ObjectCreationHandling
		{
			get
			{
				return this._serializer.ObjectCreationHandling;
			}
			set
			{
				this._serializer.ObjectCreationHandling = value;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x00022672 File Offset: 0x00020872
		// (set) Token: 0x06000795 RID: 1941 RVA: 0x0002267F File Offset: 0x0002087F
		public override ReferenceLoopHandling ReferenceLoopHandling
		{
			get
			{
				return this._serializer.ReferenceLoopHandling;
			}
			set
			{
				this._serializer.ReferenceLoopHandling = value;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x0002268D File Offset: 0x0002088D
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x0002269A File Offset: 0x0002089A
		public override PreserveReferencesHandling PreserveReferencesHandling
		{
			get
			{
				return this._serializer.PreserveReferencesHandling;
			}
			set
			{
				this._serializer.PreserveReferencesHandling = value;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x000226A8 File Offset: 0x000208A8
		// (set) Token: 0x06000799 RID: 1945 RVA: 0x000226B5 File Offset: 0x000208B5
		public override TypeNameHandling TypeNameHandling
		{
			get
			{
				return this._serializer.TypeNameHandling;
			}
			set
			{
				this._serializer.TypeNameHandling = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x000226C3 File Offset: 0x000208C3
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x000226D0 File Offset: 0x000208D0
		public override MetadataPropertyHandling MetadataPropertyHandling
		{
			get
			{
				return this._serializer.MetadataPropertyHandling;
			}
			set
			{
				this._serializer.MetadataPropertyHandling = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x000226DE File Offset: 0x000208DE
		// (set) Token: 0x0600079D RID: 1949 RVA: 0x000226EB File Offset: 0x000208EB
		[Obsolete("TypeNameAssemblyFormat is obsolete. Use TypeNameAssemblyFormatHandling instead.")]
		public override FormatterAssemblyStyle TypeNameAssemblyFormat
		{
			get
			{
				return this._serializer.TypeNameAssemblyFormat;
			}
			set
			{
				this._serializer.TypeNameAssemblyFormat = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x000226F9 File Offset: 0x000208F9
		// (set) Token: 0x0600079F RID: 1951 RVA: 0x00022706 File Offset: 0x00020906
		public override TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
		{
			get
			{
				return this._serializer.TypeNameAssemblyFormatHandling;
			}
			set
			{
				this._serializer.TypeNameAssemblyFormatHandling = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00022714 File Offset: 0x00020914
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x00022721 File Offset: 0x00020921
		public override ConstructorHandling ConstructorHandling
		{
			get
			{
				return this._serializer.ConstructorHandling;
			}
			set
			{
				this._serializer.ConstructorHandling = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x0002272F File Offset: 0x0002092F
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x0002273C File Offset: 0x0002093C
		[Obsolete("Binder is obsolete. Use SerializationBinder instead.")]
		public override SerializationBinder Binder
		{
			get
			{
				return this._serializer.Binder;
			}
			set
			{
				this._serializer.Binder = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x0002274A File Offset: 0x0002094A
		// (set) Token: 0x060007A5 RID: 1957 RVA: 0x00022757 File Offset: 0x00020957
		public override ISerializationBinder SerializationBinder
		{
			get
			{
				return this._serializer.SerializationBinder;
			}
			set
			{
				this._serializer.SerializationBinder = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x00022765 File Offset: 0x00020965
		// (set) Token: 0x060007A7 RID: 1959 RVA: 0x00022772 File Offset: 0x00020972
		public override StreamingContext Context
		{
			get
			{
				return this._serializer.Context;
			}
			set
			{
				this._serializer.Context = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x00022780 File Offset: 0x00020980
		// (set) Token: 0x060007A9 RID: 1961 RVA: 0x0002278D File Offset: 0x0002098D
		public override Formatting Formatting
		{
			get
			{
				return this._serializer.Formatting;
			}
			set
			{
				this._serializer.Formatting = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x0002279B File Offset: 0x0002099B
		// (set) Token: 0x060007AB RID: 1963 RVA: 0x000227A8 File Offset: 0x000209A8
		public override DateFormatHandling DateFormatHandling
		{
			get
			{
				return this._serializer.DateFormatHandling;
			}
			set
			{
				this._serializer.DateFormatHandling = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x000227B6 File Offset: 0x000209B6
		// (set) Token: 0x060007AD RID: 1965 RVA: 0x000227C3 File Offset: 0x000209C3
		public override DateTimeZoneHandling DateTimeZoneHandling
		{
			get
			{
				return this._serializer.DateTimeZoneHandling;
			}
			set
			{
				this._serializer.DateTimeZoneHandling = value;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060007AE RID: 1966 RVA: 0x000227D1 File Offset: 0x000209D1
		// (set) Token: 0x060007AF RID: 1967 RVA: 0x000227DE File Offset: 0x000209DE
		public override DateParseHandling DateParseHandling
		{
			get
			{
				return this._serializer.DateParseHandling;
			}
			set
			{
				this._serializer.DateParseHandling = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x000227EC File Offset: 0x000209EC
		// (set) Token: 0x060007B1 RID: 1969 RVA: 0x000227F9 File Offset: 0x000209F9
		public override FloatFormatHandling FloatFormatHandling
		{
			get
			{
				return this._serializer.FloatFormatHandling;
			}
			set
			{
				this._serializer.FloatFormatHandling = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x00022807 File Offset: 0x00020A07
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x00022814 File Offset: 0x00020A14
		public override FloatParseHandling FloatParseHandling
		{
			get
			{
				return this._serializer.FloatParseHandling;
			}
			set
			{
				this._serializer.FloatParseHandling = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x00022822 File Offset: 0x00020A22
		// (set) Token: 0x060007B5 RID: 1973 RVA: 0x0002282F File Offset: 0x00020A2F
		public override StringEscapeHandling StringEscapeHandling
		{
			get
			{
				return this._serializer.StringEscapeHandling;
			}
			set
			{
				this._serializer.StringEscapeHandling = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x0002283D File Offset: 0x00020A3D
		// (set) Token: 0x060007B7 RID: 1975 RVA: 0x0002284A File Offset: 0x00020A4A
		public override string DateFormatString
		{
			get
			{
				return this._serializer.DateFormatString;
			}
			set
			{
				this._serializer.DateFormatString = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x00022858 File Offset: 0x00020A58
		// (set) Token: 0x060007B9 RID: 1977 RVA: 0x00022865 File Offset: 0x00020A65
		public override CultureInfo Culture
		{
			get
			{
				return this._serializer.Culture;
			}
			set
			{
				this._serializer.Culture = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x00022873 File Offset: 0x00020A73
		// (set) Token: 0x060007BB RID: 1979 RVA: 0x00022880 File Offset: 0x00020A80
		public override int? MaxDepth
		{
			get
			{
				return this._serializer.MaxDepth;
			}
			set
			{
				this._serializer.MaxDepth = value;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x0002288E File Offset: 0x00020A8E
		// (set) Token: 0x060007BD RID: 1981 RVA: 0x0002289B File Offset: 0x00020A9B
		public override bool CheckAdditionalContent
		{
			get
			{
				return this._serializer.CheckAdditionalContent;
			}
			set
			{
				this._serializer.CheckAdditionalContent = value;
			}
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x000228A9 File Offset: 0x00020AA9
		internal JsonSerializerInternalBase GetInternalSerializer()
		{
			if (this._serializerReader != null)
			{
				return this._serializerReader;
			}
			return this._serializerWriter;
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x000228C0 File Offset: 0x00020AC0
		public JsonSerializerProxy(JsonSerializerInternalReader serializerReader)
		{
			ValidationUtils.ArgumentNotNull(serializerReader, "serializerReader");
			this._serializerReader = serializerReader;
			this._serializer = serializerReader.Serializer;
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x000228E6 File Offset: 0x00020AE6
		public JsonSerializerProxy(JsonSerializerInternalWriter serializerWriter)
		{
			ValidationUtils.ArgumentNotNull(serializerWriter, "serializerWriter");
			this._serializerWriter = serializerWriter;
			this._serializer = serializerWriter.Serializer;
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0002290C File Offset: 0x00020B0C
		internal override object DeserializeInternal(JsonReader reader, Type objectType)
		{
			if (this._serializerReader != null)
			{
				return this._serializerReader.Deserialize(reader, objectType, false);
			}
			return this._serializer.Deserialize(reader, objectType);
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00022932 File Offset: 0x00020B32
		internal override void PopulateInternal(JsonReader reader, object target)
		{
			if (this._serializerReader != null)
			{
				this._serializerReader.Populate(reader, target);
				return;
			}
			this._serializer.Populate(reader, target);
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x00022957 File Offset: 0x00020B57
		internal override void SerializeInternal(JsonWriter jsonWriter, object value, Type rootType)
		{
			if (this._serializerWriter != null)
			{
				this._serializerWriter.Serialize(jsonWriter, value, rootType);
				return;
			}
			this._serializer.Serialize(jsonWriter, value);
		}

		// Token: 0x040002A2 RID: 674
		private readonly JsonSerializerInternalReader _serializerReader;

		// Token: 0x040002A3 RID: 675
		private readonly JsonSerializerInternalWriter _serializerWriter;

		// Token: 0x040002A4 RID: 676
		private readonly JsonSerializer _serializer;
	}
}
