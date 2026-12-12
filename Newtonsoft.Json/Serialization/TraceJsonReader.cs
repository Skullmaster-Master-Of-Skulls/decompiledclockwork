using System;
using System.Globalization;
using System.IO;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000098 RID: 152
	internal class TraceJsonReader : JsonReader, IJsonLineInfo
	{
		// Token: 0x060007FD RID: 2045 RVA: 0x00023294 File Offset: 0x00021494
		public TraceJsonReader(JsonReader innerReader)
		{
			this._innerReader = innerReader;
			this._sw = new StringWriter(CultureInfo.InvariantCulture);
			this._sw.Write("Deserialized JSON: " + Environment.NewLine);
			this._textWriter = new JsonTextWriter(this._sw);
			this._textWriter.Formatting = Formatting.Indented;
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x000232F5 File Offset: 0x000214F5
		public string GetDeserializedJsonMessage()
		{
			return this._sw.ToString();
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x00023302 File Offset: 0x00021502
		public override bool Read()
		{
			bool flag = this._innerReader.Read();
			this._textWriter.WriteToken(this._innerReader, false, false, true);
			return flag;
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x00023323 File Offset: 0x00021523
		public override int? ReadAsInt32()
		{
			int? num = this._innerReader.ReadAsInt32();
			this._textWriter.WriteToken(this._innerReader, false, false, true);
			return num;
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00023344 File Offset: 0x00021544
		public override string ReadAsString()
		{
			string text = this._innerReader.ReadAsString();
			this._textWriter.WriteToken(this._innerReader, false, false, true);
			return text;
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00023365 File Offset: 0x00021565
		public override byte[] ReadAsBytes()
		{
			byte[] array = this._innerReader.ReadAsBytes();
			this._textWriter.WriteToken(this._innerReader, false, false, true);
			return array;
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00023386 File Offset: 0x00021586
		public override decimal? ReadAsDecimal()
		{
			decimal? num = this._innerReader.ReadAsDecimal();
			this._textWriter.WriteToken(this._innerReader, false, false, true);
			return num;
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x000233A7 File Offset: 0x000215A7
		public override double? ReadAsDouble()
		{
			double? num = this._innerReader.ReadAsDouble();
			this._textWriter.WriteToken(this._innerReader, false, false, true);
			return num;
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x000233C8 File Offset: 0x000215C8
		public override bool? ReadAsBoolean()
		{
			bool? flag = this._innerReader.ReadAsBoolean();
			this._textWriter.WriteToken(this._innerReader, false, false, true);
			return flag;
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x000233E9 File Offset: 0x000215E9
		public override DateTime? ReadAsDateTime()
		{
			DateTime? dateTime = this._innerReader.ReadAsDateTime();
			this._textWriter.WriteToken(this._innerReader, false, false, true);
			return dateTime;
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0002340A File Offset: 0x0002160A
		public override DateTimeOffset? ReadAsDateTimeOffset()
		{
			DateTimeOffset? dateTimeOffset = this._innerReader.ReadAsDateTimeOffset();
			this._textWriter.WriteToken(this._innerReader, false, false, true);
			return dateTimeOffset;
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x0002342B File Offset: 0x0002162B
		public override int Depth
		{
			get
			{
				return this._innerReader.Depth;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x00023438 File Offset: 0x00021638
		public override string Path
		{
			get
			{
				return this._innerReader.Path;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x00023445 File Offset: 0x00021645
		// (set) Token: 0x0600080B RID: 2059 RVA: 0x00023452 File Offset: 0x00021652
		public override char QuoteChar
		{
			get
			{
				return this._innerReader.QuoteChar;
			}
			protected internal set
			{
				this._innerReader.QuoteChar = value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x00023460 File Offset: 0x00021660
		public override JsonToken TokenType
		{
			get
			{
				return this._innerReader.TokenType;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x0002346D File Offset: 0x0002166D
		public override object Value
		{
			get
			{
				return this._innerReader.Value;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x0002347A File Offset: 0x0002167A
		public override Type ValueType
		{
			get
			{
				return this._innerReader.ValueType;
			}
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00023487 File Offset: 0x00021687
		public override void Close()
		{
			this._innerReader.Close();
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00023494 File Offset: 0x00021694
		bool IJsonLineInfo.HasLineInfo()
		{
			IJsonLineInfo jsonLineInfo = this._innerReader as IJsonLineInfo;
			return jsonLineInfo != null && jsonLineInfo.HasLineInfo();
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x000234B8 File Offset: 0x000216B8
		int IJsonLineInfo.LineNumber
		{
			get
			{
				IJsonLineInfo jsonLineInfo = this._innerReader as IJsonLineInfo;
				if (jsonLineInfo == null)
				{
					return 0;
				}
				return jsonLineInfo.LineNumber;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x000234DC File Offset: 0x000216DC
		int IJsonLineInfo.LinePosition
		{
			get
			{
				IJsonLineInfo jsonLineInfo = this._innerReader as IJsonLineInfo;
				if (jsonLineInfo == null)
				{
					return 0;
				}
				return jsonLineInfo.LinePosition;
			}
		}

		// Token: 0x040002BA RID: 698
		private readonly JsonReader _innerReader;

		// Token: 0x040002BB RID: 699
		private readonly JsonTextWriter _textWriter;

		// Token: 0x040002BC RID: 700
		private readonly StringWriter _sw;
	}
}
