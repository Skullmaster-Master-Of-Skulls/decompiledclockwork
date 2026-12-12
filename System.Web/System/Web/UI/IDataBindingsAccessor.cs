using System;

namespace System.Web.UI
{
	/// <summary>Allows access to the collection of data-binding expressions on a control at design time.</summary>
	// Token: 0x0200029D RID: 669
	public interface IDataBindingsAccessor
	{
		/// <summary>Gets a collection of all data bindings on the control. This property is read-only.</summary>
		/// <returns>The collection of data bindings.</returns>
		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06001F78 RID: 8056
		DataBindingCollection DataBindings { get; }

		/// <summary>Gets a value indicating whether the control contains any data-binding logic.</summary>
		/// <returns>
		///     <see langword="true" /> if the control contains data binding logic.</returns>
		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06001F79 RID: 8057
		bool HasDataBindings { get; }
	}
}
