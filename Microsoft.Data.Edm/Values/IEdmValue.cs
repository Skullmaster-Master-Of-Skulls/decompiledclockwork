using System;

namespace Microsoft.Data.Edm.Values
{
	/// <summary>
	/// Represents an EDM value.
	/// </summary>
	// Token: 0x02000043 RID: 67
	public interface IEdmValue : IEdmElement
	{
		/// <summary>
		/// Gets the type of this value.
		/// </summary>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060000F5 RID: 245
		IEdmTypeReference Type { get; }

		/// <summary>
		/// Gets the kind of this value.
		/// </summary>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060000F6 RID: 246
		EdmValueKind ValueKind { get; }
	}
}
