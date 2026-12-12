using System;

namespace Telerik.Web.UI
{
	/// <summary>This enumeration determines the direction in which child items will open.</summary>
	/// <remarks>
	/// 	<para>When set to <strong>Auto</strong> the direction is determined by the
	///     following rules</para>
	/// 	<list type="bullet">
	/// 		<item>If the item is top level and the parent item flow is
	///         <strong>Horizontal</strong> the direction will be <strong>Down</strong>.</item>
	/// 		<item>If the item is top level and the parent item flow is
	///         <strong>Vertical</strong> the direction will be <strong>Right</strong>.</item>
	/// 		<item>If the item is subitem (a child of another menu item rather than the
	///         <strong>RadMenu</strong> itself) the direction is
	///         <strong>Right</strong>.</item>
	/// 	</list>
	/// 	<para class="xmldocbulletlist">Note:</para>
	/// 	<para class="xmldocbulletlist">If there is not enough room for the child items to
	///     open the expand direction is inverted. For example <strong>Right</strong> becomes
	///     <strong>Left</strong>, <strong>Down</strong> becomes <strong>Up</strong> and vice
	///     versa.</para>
	/// </remarks>
	// Token: 0x020011B6 RID: 4534
	public enum ExpandDirection
	{
		/// <summary>
		///     The direction is determined by parent's <see cref="T:Telerik.Web.UI.ItemFlow">ItemFlow</see> and
		///     level.
		/// </summary>
		// Token: 0x0400313B RID: 12603
		Auto,
		/// <summary>Child items open above their parent.</summary>
		// Token: 0x0400313C RID: 12604
		Up,
		/// <summary>Child items open below their parent.</summary>
		// Token: 0x0400313D RID: 12605
		Down,
		/// <summary>Child items open from the left side of their parent.</summary>
		// Token: 0x0400313E RID: 12606
		Left,
		/// <summary>Child items open from the right side of their parent.</summary>
		// Token: 0x0400313F RID: 12607
		Right
	}
}
