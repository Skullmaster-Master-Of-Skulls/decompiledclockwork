using System;

namespace System.Web.UI
{
	/// <summary>Defines the behavior for populating a templated ASP.NET server control with child controls. The child controls represent the inline templates defined on the page.</summary>
	// Token: 0x020002B7 RID: 695
	public interface ITemplate
	{
		/// <summary>When implemented by a class, defines the <see cref="T:System.Web.UI.Control" /> object that child controls and templates belong to. These child controls are in turn defined within an inline template.</summary>
		/// <param name="container">The <see cref="T:System.Web.UI.Control" /> object to contain the instances of controls from the inline template. </param>
		// Token: 0x06001FC6 RID: 8134
		void InstantiateIn(Control container);
	}
}
