using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Data.OData.Json
{
	/// <summary>
	/// Writer for the JSON format. http://www.json.org
	/// </summary>
	// Token: 0x020002A5 RID: 677
	internal sealed class JsonWriter : IJsonWriter
	{
		/// <summary>
		/// Creates a new instance of Json writer.
		/// </summary>
		/// <param name="writer">Writer to which text needs to be written.</param>
		/// <param name="indent">If the output should be indented or not.</param>
		/// <param name="jsonFormat">The json-based format to use when writing.</param>
		// Token: 0x060016C7 RID: 5831 RVA: 0x000531AA File Offset: 0x000513AA
		internal JsonWriter(TextWriter writer, bool indent, ODataFormat jsonFormat)
		{
			this.writer = new IndentedTextWriter(writer, indent);
			this.scopes = new Stack<JsonWriter.Scope>();
			this.mustWriteDecimalPointInDoubleValues = jsonFormat == ODataFormat.Json;
		}

		/// <summary>
		/// Start the padding function scope.
		/// </summary>
		// Token: 0x060016C8 RID: 5832 RVA: 0x000531D8 File Offset: 0x000513D8
		public void StartPaddingFunctionScope()
		{
			this.StartScope(JsonWriter.ScopeType.Padding);
		}

		/// <summary>
		/// End the padding function scope.
		/// </summary>
		// Token: 0x060016C9 RID: 5833 RVA: 0x000531E4 File Offset: 0x000513E4
		public void EndPaddingFunctionScope()
		{
			this.writer.WriteLine();
			this.writer.DecreaseIndentation();
			JsonWriter.Scope scope = this.scopes.Pop();
			this.writer.Write(scope.EndString);
		}

		/// <summary>
		/// Start the object scope.
		/// </summary>
		// Token: 0x060016CA RID: 5834 RVA: 0x00053224 File Offset: 0x00051424
		public void StartObjectScope()
		{
			this.StartScope(JsonWriter.ScopeType.Object);
		}

		/// <summary>
		/// End the current object scope.
		/// </summary>
		// Token: 0x060016CB RID: 5835 RVA: 0x00053230 File Offset: 0x00051430
		public void EndObjectScope()
		{
			this.writer.WriteLine();
			this.writer.DecreaseIndentation();
			JsonWriter.Scope scope = this.scopes.Pop();
			this.writer.Write(scope.EndString);
		}

		/// <summary>
		/// Start the array scope.
		/// </summary>
		// Token: 0x060016CC RID: 5836 RVA: 0x00053270 File Offset: 0x00051470
		public void StartArrayScope()
		{
			this.StartScope(JsonWriter.ScopeType.Array);
		}

		/// <summary>
		/// End the current array scope.
		/// </summary>
		// Token: 0x060016CD RID: 5837 RVA: 0x0005327C File Offset: 0x0005147C
		public void EndArrayScope()
		{
			this.writer.WriteLine();
			this.writer.DecreaseIndentation();
			JsonWriter.Scope scope = this.scopes.Pop();
			this.writer.Write(scope.EndString);
		}

		/// <summary>
		/// Write the "d" wrapper text.
		/// </summary>
		// Token: 0x060016CE RID: 5838 RVA: 0x000532BC File Offset: 0x000514BC
		public void WriteDataWrapper()
		{
			this.writer.Write("\"d\":");
		}

		/// <summary>
		/// Write the "results" header for the data array.
		/// </summary>
		// Token: 0x060016CF RID: 5839 RVA: 0x000532CE File Offset: 0x000514CE
		public void WriteDataArrayName()
		{
			this.WriteName("results");
		}

		/// <summary>
		/// Write the name for the object property.
		/// </summary>
		/// <param name="name">Name of the object property.</param>
		// Token: 0x060016D0 RID: 5840 RVA: 0x000532DC File Offset: 0x000514DC
		public void WriteName(string name)
		{
			JsonWriter.Scope scope = this.scopes.Peek();
			if (scope.ObjectCount != 0)
			{
				this.writer.Write(",");
			}
			scope.ObjectCount++;
			JsonValueUtils.WriteEscapedJsonString(this.writer, name);
			this.writer.Write(":");
		}

		/// <summary>
		/// Writes a function name for JSON padding.
		/// </summary>
		/// <param name="functionName">Name of the padding function to write.</param>
		// Token: 0x060016D1 RID: 5841 RVA: 0x00053337 File Offset: 0x00051537
		public void WritePaddingFunctionName(string functionName)
		{
			this.writer.Write(functionName);
		}

		/// <summary>
		/// Write a boolean value.
		/// </summary>
		/// <param name="value">Boolean value to be written.</param>
		// Token: 0x060016D2 RID: 5842 RVA: 0x00053345 File Offset: 0x00051545
		public void WriteValue(bool value)
		{
			this.WriteValueSeparator();
			JsonValueUtils.WriteValue(this.writer, value);
		}

		/// <summary>
		/// Write an integer value.
		/// </summary>
		/// <param name="value">Integer value to be written.</param>
		// Token: 0x060016D3 RID: 5843 RVA: 0x00053359 File Offset: 0x00051559
		public void WriteValue(int value)
		{
			this.WriteValueSeparator();
			JsonValueUtils.WriteValue(this.writer, value);
		}

		/// <summary>
		/// Write a float value.
		/// </summary>
		/// <param name="value">Float value to be written.</param>
		// Token: 0x060016D4 RID: 5844 RVA: 0x0005336D File Offset: 0x0005156D
		public void WriteValue(float value)
		{
			this.WriteValueSeparator();
			JsonValueUtils.WriteValue(this.writer, value);
		}

		/// <summary>
		/// Write a short value.
		/// </summary>
		/// <param name="value">Short value to be written.</param>
		// Token: 0x060016D5 RID: 5845 RVA: 0x00053381 File Offset: 0x00051581
		public void WriteValue(short value)
		{
			this.WriteValueSeparator();
			JsonValueUtils.WriteValue(this.writer, value);
		}

		/// <summary>
		/// Write a long value.
		/// </summary>
		/// <param name="value">Long value to be written.</param>
		// Token: 0x060016D6 RID: 5846 RVA: 0x00053395 File Offset: 0x00051595
		public void WriteValue(long value)
		{
			this.WriteValueSeparator();
			JsonValueUtils.WriteValue(this.writer, value);
		}

		/// <summary>
		/// Write a double value.
		/// </summary>
		/// <param name="value">Double value to be written.</param>
		// Token: 0x060016D7 RID: 5847 RVA: 0x000533A9 File Offset: 0x000515A9
		public void WriteValue(double value)
		{
			this.WriteValueSeparator();
			JsonValueUtils.WriteValue(this.writer, value, this.mustWriteDecimalPointInDoubleValues);
		}

		/// <summary>
		/// Write a Guid value.
		/// </summary>
		/// <param name="value">Guid value to be written.</param>
		// Token: 0x060016D8 RID: 5848 RVA: 0x000533C3 File Offset: 0x000515C3
		public void WriteValue(Guid value)
		{
			this.WriteValueSeparator();
			JsonValueUtils.WriteValue(this.writer, value);
		}

		/// <summary>
		/// Write a decimal value
		/// </summary>
		/// <param name="value">Decimal value to be written.</param>
		// Token: 0x060016D9 RID: 5849 RVA: 0x000533D7 File Offset: 0x000515D7
		public void WriteValue(decimal value)
		{
			this.WriteValueSeparator();
			JsonValueUtils.WriteValue(this.writer, value);
		}

		/// <summary>
		/// Write a DateTime value
		/// </summary>
		/// <param name="value">DateTime value to be written.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x060016DA RID: 5850 RVA: 0x000533EB File Offset: 0x000515EB
		public void WriteValue(DateTime value, ODataVersion odataVersion)
		{
			this.WriteValueSeparator();
			if (odataVersion < ODataVersion.V3)
			{
				JsonValueUtils.WriteValue(this.writer, value, ODataJsonDateTimeFormat.ODataDateTime);
				return;
			}
			JsonValueUtils.WriteValue(this.writer, value, ODataJsonDateTimeFormat.ISO8601DateTime);
		}

		/// <summary>
		/// Writes a DateTimeOffset value
		/// </summary>
		/// <param name="value">DateTimeOffset value to be written.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x060016DB RID: 5851 RVA: 0x00053412 File Offset: 0x00051612
		public void WriteValue(DateTimeOffset value, ODataVersion odataVersion)
		{
			this.WriteValueSeparator();
			if (odataVersion < ODataVersion.V3)
			{
				JsonValueUtils.WriteValue(this.writer, value, ODataJsonDateTimeFormat.ODataDateTime);
				return;
			}
			JsonValueUtils.WriteValue(this.writer, value, ODataJsonDateTimeFormat.ISO8601DateTime);
		}

		/// <summary>
		/// Writes a TimeSpan value
		/// </summary>
		/// <param name="value">TimeSpan value to be written.</param>
		// Token: 0x060016DC RID: 5852 RVA: 0x00053439 File Offset: 0x00051639
		public void WriteValue(TimeSpan value)
		{
			this.WriteValueSeparator();
			JsonValueUtils.WriteValue(this.writer, value);
		}

		/// <summary>
		/// Write a byte value.
		/// </summary>
		/// <param name="value">Byte value to be written.</param>
		// Token: 0x060016DD RID: 5853 RVA: 0x0005344D File Offset: 0x0005164D
		public void WriteValue(byte value)
		{
			this.WriteValueSeparator();
			JsonValueUtils.WriteValue(this.writer, value);
		}

		/// <summary>
		/// Write an sbyte value.
		/// </summary>
		/// <param name="value">SByte value to be written.</param>
		// Token: 0x060016DE RID: 5854 RVA: 0x00053461 File Offset: 0x00051661
		public void WriteValue(sbyte value)
		{
			this.WriteValueSeparator();
			JsonValueUtils.WriteValue(this.writer, value);
		}

		/// <summary>
		/// Write a string value.
		/// </summary>
		/// <param name="value">String value to be written.</param>
		// Token: 0x060016DF RID: 5855 RVA: 0x00053475 File Offset: 0x00051675
		public void WriteValue(string value)
		{
			this.WriteValueSeparator();
			JsonValueUtils.WriteValue(this.writer, value);
		}

		/// <summary>
		/// Write a raw string value without any escaping or encoding.
		/// </summary>
		/// <param name="value">String value to be written.</param>
		// Token: 0x060016E0 RID: 5856 RVA: 0x00053489 File Offset: 0x00051689
		public void WriteRawString(string value)
		{
			this.writer.Write(value);
		}

		/// <summary>
		/// Clears all buffers for the current writer.
		/// </summary>
		// Token: 0x060016E1 RID: 5857 RVA: 0x00053497 File Offset: 0x00051697
		public void Flush()
		{
			this.writer.Flush();
		}

		/// <summary>
		/// Writes a separator of a value if it's needed for the next value to be written.
		/// </summary>
		// Token: 0x060016E2 RID: 5858 RVA: 0x000534A4 File Offset: 0x000516A4
		public void WriteValueSeparator()
		{
			if (this.scopes.Count == 0)
			{
				return;
			}
			JsonWriter.Scope scope = this.scopes.Peek();
			if (scope.Type == JsonWriter.ScopeType.Array)
			{
				if (scope.ObjectCount != 0)
				{
					this.writer.Write(",");
				}
				scope.ObjectCount++;
			}
		}

		/// <summary>
		/// Start the scope given the scope type.
		/// </summary>
		/// <param name="type">The scope type to start.</param>
		// Token: 0x060016E3 RID: 5859 RVA: 0x000534FC File Offset: 0x000516FC
		public void StartScope(JsonWriter.ScopeType type)
		{
			if (this.scopes.Count != 0 && this.scopes.Peek().Type != JsonWriter.ScopeType.Padding)
			{
				JsonWriter.Scope scope = this.scopes.Peek();
				if (scope.Type == JsonWriter.ScopeType.Array && scope.ObjectCount != 0)
				{
					this.writer.Write(",");
				}
				scope.ObjectCount++;
			}
			JsonWriter.Scope scope2 = new JsonWriter.Scope(type);
			this.scopes.Push(scope2);
			this.writer.Write(scope2.StartString);
			this.writer.IncreaseIndentation();
			this.writer.WriteLine();
		}

		/// <summary>
		/// Writer to write text into.
		/// </summary>
		// Token: 0x0400096F RID: 2415
		private readonly IndentedTextWriter writer;

		/// <summary>
		/// Scope of the json text - object, array.
		/// </summary>
		// Token: 0x04000970 RID: 2416
		private readonly Stack<JsonWriter.Scope> scopes;

		/// <summary>
		/// If true, all double values will be written so that they either have an 'E' for scientific notation or contain a decimal point.
		/// </summary>
		// Token: 0x04000971 RID: 2417
		private readonly bool mustWriteDecimalPointInDoubleValues;

		/// <summary>
		/// Various scope types for Json writer.
		/// </summary>
		// Token: 0x020002A6 RID: 678
		internal enum ScopeType
		{
			/// <summary>
			/// Array scope.
			/// </summary>
			// Token: 0x04000973 RID: 2419
			Array,
			/// <summary>
			/// Object scope.
			/// </summary>
			// Token: 0x04000974 RID: 2420
			Object,
			/// <summary>
			/// JSON padding function scope.
			/// </summary>
			// Token: 0x04000975 RID: 2421
			Padding
		}

		/// <summary>
		/// Class representing scope information.
		/// </summary>
		// Token: 0x020002A7 RID: 679
		private sealed class Scope
		{
			/// <summary>
			/// Constructor.
			/// </summary>
			/// <param name="type">The type of the scope.</param>
			// Token: 0x060016E4 RID: 5860 RVA: 0x000535A0 File Offset: 0x000517A0
			public Scope(JsonWriter.ScopeType type)
			{
				this.type = type;
				switch (type)
				{
				case JsonWriter.ScopeType.Array:
					this.StartString = "[";
					this.EndString = "]";
					return;
				case JsonWriter.ScopeType.Object:
					this.StartString = "{";
					this.EndString = "}";
					return;
				case JsonWriter.ScopeType.Padding:
					this.StartString = "(";
					this.EndString = ")";
					return;
				default:
					return;
				}
			}

			/// <summary>
			/// What to write at the beginning of this scope.
			/// </summary>
			// Token: 0x17000493 RID: 1171
			// (get) Token: 0x060016E5 RID: 5861 RVA: 0x00053613 File Offset: 0x00051813
			// (set) Token: 0x060016E6 RID: 5862 RVA: 0x0005361B File Offset: 0x0005181B
			public string StartString { get; private set; }

			/// <summary>
			/// What to write at teh end of this scope.
			/// </summary>
			// Token: 0x17000494 RID: 1172
			// (get) Token: 0x060016E7 RID: 5863 RVA: 0x00053624 File Offset: 0x00051824
			// (set) Token: 0x060016E8 RID: 5864 RVA: 0x0005362C File Offset: 0x0005182C
			public string EndString { get; private set; }

			/// <summary>
			/// Get/Set the object count for this scope.
			/// </summary>
			// Token: 0x17000495 RID: 1173
			// (get) Token: 0x060016E9 RID: 5865 RVA: 0x00053635 File Offset: 0x00051835
			// (set) Token: 0x060016EA RID: 5866 RVA: 0x0005363D File Offset: 0x0005183D
			public int ObjectCount { get; set; }

			/// <summary>
			/// Gets the scope type for this scope.
			/// </summary>
			// Token: 0x17000496 RID: 1174
			// (get) Token: 0x060016EB RID: 5867 RVA: 0x00053646 File Offset: 0x00051846
			public JsonWriter.ScopeType Type
			{
				get
				{
					return this.type;
				}
			}

			/// <summary>
			/// The type of the scope.
			/// </summary>
			// Token: 0x04000976 RID: 2422
			private readonly JsonWriter.ScopeType type;
		}
	}
}
