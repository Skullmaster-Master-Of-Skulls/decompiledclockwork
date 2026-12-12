using System;

namespace System.Web.UI.Design
{
	/// <summary>Defines an interface that enables the extension of specific behaviors of an HTML control designer.</summary>
	// Token: 0x02000055 RID: 85
	[Obsolete("The recommended alternative is System.Web.UI.Design.IControlDesignerTag and System.Web.UI.Design.IControlDesignerView. http://go.microsoft.com/fwlink/?linkid=14202")]
	public interface IHtmlControlDesignerBehavior
	{
		/// <summary>Gets or sets the designer that the behavior is associated with.</summary>
		/// <returns>The <see cref="T:System.Web.UI.Design.HtmlControlDesigner" /> that the behavior is associated with.  
		///
		///  The <see cref="T:System.Web.UI.Design.IHtmlControlDesignerBehavior" /> interface is obsolete. Use the <see cref="T:System.Web.UI.Design.IControlDesignerTag" /> and <see cref="T:System.Web.UI.Design.IControlDesignerView" /> interfaces for equivalent control designer functionality.</returns>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002B1 RID: 689
		// (set) Token: 0x060002B2 RID: 690
		HtmlControlDesigner Designer { get; set; }

		/// <summary>Gets the element that the designer is associated with.</summary>
		/// <returns>The object that the designer is associated with.  
		///
		///  The <see cref="T:System.Web.UI.Design.IHtmlControlDesignerBehavior" /> interface is obsolete. Use the <see cref="T:System.Web.UI.Design.IControlDesignerTag" /> and <see cref="T:System.Web.UI.Design.IControlDesignerView" /> interfaces for equivalent control designer functionality.</returns>
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002B3 RID: 691
		object DesignTimeElement { get; }

		/// <summary>Gets the specified attribute.</summary>
		/// <param name="attribute">The attribute to retrieve.</param>
		/// <param name="ignoreCase">
		///   <see langword="true" /> if the attribute syntax is case-insensitive; otherwise, <see langword="false" />.</param>
		/// <returns>The attribute that was retrieved.</returns>
		// Token: 0x060002B4 RID: 692
		object GetAttribute(string attribute, bool ignoreCase);

		/// <summary>Removes the specified attribute.</summary>
		/// <param name="attribute">The attribute to remove.</param>
		/// <param name="ignoreCase">
		///   <see langword="true" /> if the attribute syntax is case-insensitive; otherwise, <see langword="false" />.</param>
		// Token: 0x060002B5 RID: 693
		void RemoveAttribute(string attribute, bool ignoreCase);

		/// <summary>Sets the specified attribute to the specified object.</summary>
		/// <param name="attribute">The attribute to set.</param>
		/// <param name="value">The object on which to set the attribute.</param>
		/// <param name="ignoreCase">
		///   <see langword="true" /> if the attribute syntax is case-insensitive; otherwise, <see langword="false" />.</param>
		// Token: 0x060002B6 RID: 694
		void SetAttribute(string attribute, object value, bool ignoreCase);

		/// <summary>Gets the specified style attribute.</summary>
		/// <param name="attribute">The style attribute to retrieve.</param>
		/// <param name="designTimeOnly">
		///   <see langword="true" /> if the attribute is only active at design time; otherwise, <see langword="false" />.</param>
		/// <param name="ignoreCase">
		///   <see langword="true" /> if the attribute syntax is case-insensitive; otherwise, <see langword="false" />.</param>
		/// <returns>The style attribute that was retrieved.</returns>
		// Token: 0x060002B7 RID: 695
		object GetStyleAttribute(string attribute, bool designTimeOnly, bool ignoreCase);

		/// <summary>Removes the specified style attribute.</summary>
		/// <param name="attribute">The style attribute to remove.</param>
		/// <param name="designTimeOnly">
		///   <see langword="true" /> if the attribute is only active at design time; otherwise, <see langword="false" />.</param>
		/// <param name="ignoreCase">
		///   <see langword="true" /> if the attribute syntax is case-insensitive; otherwise, <see langword="false" />.</param>
		// Token: 0x060002B8 RID: 696
		void RemoveStyleAttribute(string attribute, bool designTimeOnly, bool ignoreCase);

		/// <summary>Sets the specified style attribute to the specified object.</summary>
		/// <param name="attribute">The attribute to set.</param>
		/// <param name="designTimeOnly">
		///   <see langword="true" /> if the attribute is only active at design-time; otherwise, <see langword="false" />.</param>
		/// <param name="value">The object to set the attribute on.</param>
		/// <param name="ignoreCase">
		///   <see langword="true" /> if the attribute syntax is case-insensitive; otherwise, <see langword="false" />.</param>
		// Token: 0x060002B9 RID: 697
		void SetStyleAttribute(string attribute, bool designTimeOnly, object value, bool ignoreCase);
	}
}
