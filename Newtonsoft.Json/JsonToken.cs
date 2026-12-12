using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Specifies the type of JSON token.
	/// </summary>
	// Token: 0x02000024 RID: 36
	public enum JsonToken
	{
		/// <summary>
		/// This is returned by the <see cref="T:Newtonsoft.Json.JsonReader" /> if a read method has not been called.
		/// </summary>
		// Token: 0x040000DE RID: 222
		None,
		/// <summary>
		/// An object start token.
		/// </summary>
		// Token: 0x040000DF RID: 223
		StartObject,
		/// <summary>
		/// An array start token.
		/// </summary>
		// Token: 0x040000E0 RID: 224
		StartArray,
		/// <summary>
		/// A constructor start token.
		/// </summary>
		// Token: 0x040000E1 RID: 225
		StartConstructor,
		/// <summary>
		/// An object property name.
		/// </summary>
		// Token: 0x040000E2 RID: 226
		PropertyName,
		/// <summary>
		/// A comment.
		/// </summary>
		// Token: 0x040000E3 RID: 227
		Comment,
		/// <summary>
		/// Raw JSON.
		/// </summary>
		// Token: 0x040000E4 RID: 228
		Raw,
		/// <summary>
		/// An integer.
		/// </summary>
		// Token: 0x040000E5 RID: 229
		Integer,
		/// <summary>
		/// A float.
		/// </summary>
		// Token: 0x040000E6 RID: 230
		Float,
		/// <summary>
		/// A string.
		/// </summary>
		// Token: 0x040000E7 RID: 231
		String,
		/// <summary>
		/// A boolean.
		/// </summary>
		// Token: 0x040000E8 RID: 232
		Boolean,
		/// <summary>
		/// A null token.
		/// </summary>
		// Token: 0x040000E9 RID: 233
		Null,
		/// <summary>
		/// An undefined token.
		/// </summary>
		// Token: 0x040000EA RID: 234
		Undefined,
		/// <summary>
		/// An object end token.
		/// </summary>
		// Token: 0x040000EB RID: 235
		EndObject,
		/// <summary>
		/// An array end token.
		/// </summary>
		// Token: 0x040000EC RID: 236
		EndArray,
		/// <summary>
		/// A constructor end token.
		/// </summary>
		// Token: 0x040000ED RID: 237
		EndConstructor,
		/// <summary>
		/// A Date.
		/// </summary>
		// Token: 0x040000EE RID: 238
		Date,
		/// <summary>
		/// Byte data.
		/// </summary>
		// Token: 0x040000EF RID: 239
		Bytes
	}
}
