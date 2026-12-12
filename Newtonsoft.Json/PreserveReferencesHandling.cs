using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Specifies reference handling options for the <see cref="T:Newtonsoft.Json.JsonSerializer" />.
	/// Note that references cannot be preserved when a value is set via a non-default constructor such as types that implement <see cref="T:System.Runtime.Serialization.ISerializable" />.
	/// </summary>
	/// <example>
	///   <code lang="cs" source="..\Src\Newtonsoft.Json.Tests\Documentation\SerializationTests.cs" region="PreservingObjectReferencesOn" title="Preserve Object References" />       
	/// </example>
	// Token: 0x0200002D RID: 45
	[Flags]
	public enum PreserveReferencesHandling
	{
		/// <summary>
		/// Do not preserve references when serializing types.
		/// </summary>
		// Token: 0x04000119 RID: 281
		None = 0,
		/// <summary>
		/// Preserve references when serializing into a JSON object structure.
		/// </summary>
		// Token: 0x0400011A RID: 282
		Objects = 1,
		/// <summary>
		/// Preserve references when serializing into a JSON array structure.
		/// </summary>
		// Token: 0x0400011B RID: 283
		Arrays = 2,
		/// <summary>
		/// Preserve references when serializing.
		/// </summary>
		// Token: 0x0400011C RID: 284
		All = 3
	}
}
