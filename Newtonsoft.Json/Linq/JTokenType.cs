using System;

namespace Newtonsoft.Json.Linq
{
	/// <summary>
	/// Specifies the type of token.
	/// </summary>
	// Token: 0x020000BC RID: 188
	public enum JTokenType
	{
		/// <summary>
		/// No token type has been set.
		/// </summary>
		// Token: 0x04000375 RID: 885
		None,
		/// <summary>
		/// A JSON object.
		/// </summary>
		// Token: 0x04000376 RID: 886
		Object,
		/// <summary>
		/// A JSON array.
		/// </summary>
		// Token: 0x04000377 RID: 887
		Array,
		/// <summary>
		/// A JSON constructor.
		/// </summary>
		// Token: 0x04000378 RID: 888
		Constructor,
		/// <summary>
		/// A JSON object property.
		/// </summary>
		// Token: 0x04000379 RID: 889
		Property,
		/// <summary>
		/// A comment.
		/// </summary>
		// Token: 0x0400037A RID: 890
		Comment,
		/// <summary>
		/// An integer value.
		/// </summary>
		// Token: 0x0400037B RID: 891
		Integer,
		/// <summary>
		/// A float value.
		/// </summary>
		// Token: 0x0400037C RID: 892
		Float,
		/// <summary>
		/// A string value.
		/// </summary>
		// Token: 0x0400037D RID: 893
		String,
		/// <summary>
		/// A boolean value.
		/// </summary>
		// Token: 0x0400037E RID: 894
		Boolean,
		/// <summary>
		/// A null value.
		/// </summary>
		// Token: 0x0400037F RID: 895
		Null,
		/// <summary>
		/// An undefined value.
		/// </summary>
		// Token: 0x04000380 RID: 896
		Undefined,
		/// <summary>
		/// A date value.
		/// </summary>
		// Token: 0x04000381 RID: 897
		Date,
		/// <summary>
		/// A raw JSON value.
		/// </summary>
		// Token: 0x04000382 RID: 898
		Raw,
		/// <summary>
		/// A collection of bytes value.
		/// </summary>
		// Token: 0x04000383 RID: 899
		Bytes,
		/// <summary>
		/// A Guid value.
		/// </summary>
		// Token: 0x04000384 RID: 900
		Guid,
		/// <summary>
		/// A Uri value.
		/// </summary>
		// Token: 0x04000385 RID: 901
		Uri,
		/// <summary>
		/// A TimeSpan value.
		/// </summary>
		// Token: 0x04000386 RID: 902
		TimeSpan
	}
}
