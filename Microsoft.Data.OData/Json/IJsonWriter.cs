using System;

namespace Microsoft.Data.OData.Json
{
	/// <summary>
	/// Interface for a class that can write arbitrary JSON.
	/// Internally we want the interface for mocks.
	/// </summary>
	// Token: 0x02000143 RID: 323
	internal interface IJsonWriter
	{
		/// <summary>
		/// Start the padding function scope.
		/// </summary>
		// Token: 0x06000897 RID: 2199
		void StartPaddingFunctionScope();

		/// <summary>
		/// End the padding function scope.
		/// </summary>
		// Token: 0x06000898 RID: 2200
		void EndPaddingFunctionScope();

		/// <summary>
		/// Start the object scope.
		/// </summary>
		// Token: 0x06000899 RID: 2201
		void StartObjectScope();

		/// <summary>
		/// End the current object scope.
		/// </summary>
		// Token: 0x0600089A RID: 2202
		void EndObjectScope();

		/// <summary>
		/// Start the array scope.
		/// </summary>
		// Token: 0x0600089B RID: 2203
		void StartArrayScope();

		/// <summary>
		/// End the current array scope.
		/// </summary>
		// Token: 0x0600089C RID: 2204
		void EndArrayScope();

		/// <summary>
		/// Write the "d" wrapper text.
		/// </summary>
		// Token: 0x0600089D RID: 2205
		void WriteDataWrapper();

		/// <summary>
		/// Write the "results" header for the data array.
		/// </summary>
		// Token: 0x0600089E RID: 2206
		void WriteDataArrayName();

		/// <summary>
		/// Write the name for the object property.
		/// </summary>
		/// <param name="name">Name of the object property.</param>
		// Token: 0x0600089F RID: 2207
		void WriteName(string name);

		/// <summary>
		/// Writes a function name for JSON padding.
		/// </summary>
		/// <param name="functionName">Name of the padding function to write.</param>
		// Token: 0x060008A0 RID: 2208
		void WritePaddingFunctionName(string functionName);

		/// <summary>
		/// Write a boolean value.
		/// </summary>
		/// <param name="value">Boolean value to be written.</param>
		// Token: 0x060008A1 RID: 2209
		void WriteValue(bool value);

		/// <summary>
		/// Write an integer value.
		/// </summary>
		/// <param name="value">Integer value to be written.</param>
		// Token: 0x060008A2 RID: 2210
		void WriteValue(int value);

		/// <summary>
		/// Write a float value.
		/// </summary>
		/// <param name="value">Float value to be written.</param>
		// Token: 0x060008A3 RID: 2211
		void WriteValue(float value);

		/// <summary>
		/// Write a short value.
		/// </summary>
		/// <param name="value">Short value to be written.</param>
		// Token: 0x060008A4 RID: 2212
		void WriteValue(short value);

		/// <summary>
		/// Write a long value.
		/// </summary>
		/// <param name="value">Long value to be written.</param>
		// Token: 0x060008A5 RID: 2213
		void WriteValue(long value);

		/// <summary>
		/// Write a double value.
		/// </summary>
		/// <param name="value">Double value to be written.</param>
		// Token: 0x060008A6 RID: 2214
		void WriteValue(double value);

		/// <summary>
		/// Write a Guid value.
		/// </summary>
		/// <param name="value">Guid value to be written.</param>
		// Token: 0x060008A7 RID: 2215
		void WriteValue(Guid value);

		/// <summary>
		/// Write a decimal value
		/// </summary>
		/// <param name="value">Decimal value to be written.</param>
		// Token: 0x060008A8 RID: 2216
		void WriteValue(decimal value);

		/// <summary>
		/// Write a DateTime value
		/// </summary>
		/// <param name="value">DateTime value to be written.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x060008A9 RID: 2217
		void WriteValue(DateTime value, ODataVersion odataVersion);

		/// <summary>
		/// Writes a DateTimeOffset value
		/// </summary>
		/// <param name="value">DateTimeOffset value to be written.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x060008AA RID: 2218
		void WriteValue(DateTimeOffset value, ODataVersion odataVersion);

		/// <summary>
		/// Writes a TimeSpan value
		/// </summary>
		/// <param name="value">TimeSpan value to be written.</param>
		// Token: 0x060008AB RID: 2219
		void WriteValue(TimeSpan value);

		/// <summary>
		/// Write a byte value.
		/// </summary>
		/// <param name="value">Byte value to be written.</param>
		// Token: 0x060008AC RID: 2220
		void WriteValue(byte value);

		/// <summary>
		/// Write an sbyte value.
		/// </summary>
		/// <param name="value">SByte value to be written.</param>
		// Token: 0x060008AD RID: 2221
		void WriteValue(sbyte value);

		/// <summary>
		/// Write a string value.
		/// </summary>
		/// <param name="value">String value to be written.</param>
		// Token: 0x060008AE RID: 2222
		void WriteValue(string value);

		/// <summary>
		/// Write a raw string value without any escaping or encoding.
		/// </summary>
		/// <param name="value">String value to be written.</param>
		// Token: 0x060008AF RID: 2223
		void WriteRawString(string value);

		/// <summary>
		/// Clears all buffers for the current writer.
		/// </summary>
		// Token: 0x060008B0 RID: 2224
		void Flush();

		/// <summary>
		/// Writes a separator of a value if it's needed for the next value to be written.
		/// </summary>
		// Token: 0x060008B1 RID: 2225
		void WriteValueSeparator();

		/// <summary>
		/// Start the scope given the scope type.
		/// </summary>
		/// <param name="type">The scope type to start.</param>
		// Token: 0x060008B2 RID: 2226
		void StartScope(JsonWriter.ScopeType type);
	}
}
