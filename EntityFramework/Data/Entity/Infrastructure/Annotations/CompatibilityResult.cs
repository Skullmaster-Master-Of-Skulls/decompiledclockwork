using System;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure.Annotations
{
	/// <summary>
	/// Returned by <see cref="M:System.Data.Entity.Infrastructure.Annotations.IMergeableAnnotation.IsCompatibleWith(System.Object)" /> and related methods to indicate whether or
	/// not one object does not conflict with another such that the two can be combined into one.
	/// </summary>
	/// <remarks>
	/// If the two objects are not compatible then information about why they are not compatible is contained
	/// in the <see cref="P:System.Data.Entity.Infrastructure.Annotations.CompatibilityResult.ErrorMessage" /> property.
	/// </remarks>
	// Token: 0x0200013E RID: 318
	public sealed class CompatibilityResult
	{
		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Annotations.CompatibilityResult" /> instance.
		/// </summary>
		/// <param name="isCompatible">Indicates whether or not the two tested objects are compatible.</param>
		/// <param name="errorMessage">
		/// An error message indicating how the objects are not compatible. Expected to be null if isCompatible is true.
		/// </param>
		// Token: 0x06000A9A RID: 2714 RVA: 0x00036093 File Offset: 0x00034293
		public CompatibilityResult(bool isCompatible, string errorMessage)
		{
			this._isCompatible = isCompatible;
			this._errorMessage = errorMessage;
			if (!isCompatible)
			{
				Check.NotEmpty(errorMessage, "errorMessage");
			}
		}

		/// <summary>
		/// True if the two tested objects are compatible; otherwise false.
		/// </summary>
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000A9B RID: 2715 RVA: 0x000360B8 File Offset: 0x000342B8
		public bool IsCompatible
		{
			get
			{
				return this._isCompatible;
			}
		}

		/// <summary>
		/// If <see cref="P:System.Data.Entity.Infrastructure.Annotations.CompatibilityResult.IsCompatible" /> is true, then returns an error message indicating how the two tested objects
		/// are incompatible.
		/// </summary>
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x000360C0 File Offset: 0x000342C0
		public string ErrorMessage
		{
			get
			{
				return this._errorMessage;
			}
		}

		/// <summary>
		/// Implicit conversion to a bool to allow the result object to be used directly in checks.
		/// </summary>
		/// <param name="result">The object to convert.</param>
		/// <returns>True if the result is compatible; false otherwise.</returns>
		// Token: 0x06000A9D RID: 2717 RVA: 0x000360C8 File Offset: 0x000342C8
		[SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates")]
		public static implicit operator bool(CompatibilityResult result)
		{
			Check.NotNull<CompatibilityResult>(result, "result");
			return result._isCompatible;
		}

		// Token: 0x040002D5 RID: 725
		private readonly bool _isCompatible;

		// Token: 0x040002D6 RID: 726
		private readonly string _errorMessage;
	}
}
