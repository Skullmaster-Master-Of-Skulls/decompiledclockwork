using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides the base class for a custom component editor.</summary>
	// Token: 0x02000516 RID: 1302
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class ComponentEditor
	{
		/// <summary>Edits the component and returns a value indicating whether the component was modified.</summary>
		/// <param name="component">The component to be edited.</param>
		/// <returns>
		///   <see langword="true" /> if the component was modified; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003154 RID: 12628 RVA: 0x000DEEF4 File Offset: 0x000DD0F4
		public bool EditComponent(object component)
		{
			return this.EditComponent(null, component);
		}

		/// <summary>Edits the component and returns a value indicating whether the component was modified based upon a given context.</summary>
		/// <param name="context">An optional context object that can be used to obtain further information about the edit.</param>
		/// <param name="component">The component to be edited.</param>
		/// <returns>
		///   <see langword="true" /> if the component was modified; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003155 RID: 12629
		public abstract bool EditComponent(ITypeDescriptorContext context, object component);
	}
}
