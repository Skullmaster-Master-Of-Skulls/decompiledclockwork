using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Specifies null value handling options for the <see cref="T:Newtonsoft.Json.JsonSerializer" />.
	/// </summary>
	/// <example>
	///   <code lang="cs" source="..\Src\Newtonsoft.Json.Tests\Documentation\SerializationTests.cs" region="ReducingSerializedJsonSizeNullValueHandlingObject" title="NullValueHandling Class" />
	///   <code lang="cs" source="..\Src\Newtonsoft.Json.Tests\Documentation\SerializationTests.cs" region="ReducingSerializedJsonSizeNullValueHandlingExample" title="NullValueHandling Ignore Example" />
	/// </example>
	// Token: 0x0200002B RID: 43
	public enum NullValueHandling
	{
		/// <summary>
		/// Include null values when serializing and deserializing objects.
		/// </summary>
		// Token: 0x04000112 RID: 274
		Include,
		/// <summary>
		/// Ignore null values when serializing and deserializing objects.
		/// </summary>
		// Token: 0x04000113 RID: 275
		Ignore
	}
}
