using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents a parameter of an EDM function.
	/// </summary>
	// Token: 0x02000171 RID: 369
	public interface IEdmFunctionParameter : IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
	{
		/// <summary>
		/// Gets the type of this function parameter.
		/// </summary>
		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060007FD RID: 2045
		IEdmTypeReference Type { get; }

		/// <summary>
		/// Gets the function or function import that declared this parameter.
		/// </summary>
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060007FE RID: 2046
		IEdmFunctionBase DeclaringFunction { get; }

		/// <summary>
		/// Gets the mode of this function parameter.
		/// </summary>
		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060007FF RID: 2047
		EdmFunctionParameterMode Mode { get; }
	}
}
