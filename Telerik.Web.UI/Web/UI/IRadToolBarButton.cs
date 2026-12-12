using System;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Defines properties that must be implemented to allow a control to act like
	/// a RadToolBarButton item in a <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see>.
	/// </summary>
	// Token: 0x0200093E RID: 2366
	public interface IRadToolBarButton
	{
		/// <summary>
		/// Gets or sets a value, indicating if the item will perform a postback.
		/// </summary>
		/// <remarks>
		/// Used to indicate that an item should not perform a postback when
		/// the containing <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> performs postback through.
		/// </remarks>
		// Token: 0x17001DB6 RID: 7606
		// (get) Token: 0x06005A1A RID: 23066
		// (set) Token: 0x06005A1B RID: 23067
		bool PostBack { get; set; }

		/// <summary>Gets or sets the value associated with the toolbar item.</summary>
		/// <value>The value associated with the item. The default value is empty string.</value>
		/// <remarks>
		/// 	<para>Use the <b>Value</b> property to specify or determine the value associated
		///     with the item.</para>
		/// </remarks>
		// Token: 0x17001DB7 RID: 7607
		// (get) Token: 0x06005A1C RID: 23068
		// (set) Token: 0x06005A1D RID: 23069
		string Value { get; set; }

		/// <summary>Gets or sets the URL to link to when the item is clicked.</summary>
		/// <value>
		/// The URL to link to when the item is clicked. The default value is empty
		/// string.
		/// </value>
		/// <remarks>
		/// Use the <strong>NavigateUrl</strong> property to specify the URL to link to when
		/// the item is clicked. Use "~" (tilde) in front of an URL within the same ASP.NET
		/// application. When specifying external URL do not forget the protocol (e.g.
		/// "http://").
		/// </remarks>
		// Token: 0x17001DB8 RID: 7608
		// (get) Token: 0x06005A1E RID: 23070
		// (set) Token: 0x06005A1F RID: 23071
		string NavigateUrl { get; set; }

		/// <summary>
		/// Gets or sets the target window or frame to display the Web page content linked to
		/// when the toolbar item is clicked.
		/// </summary>
		/// <value>
		/// 	<para>The target window or frame to load the Web page linked to when the item is
		///     selected. Values must begin with a letter in the range of a through z (case
		///     insensitive), except for the following special values, which begin with an
		///     underscore:</para>
		/// 	<para>
		/// 		<list type="Itemle">
		/// 			<item>
		/// 				<term>_blank</term>
		/// 				<description>Renders the content in a new window without
		///                 frames.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>_parent</term>
		/// 				<description>Renders the content in the immediate frameset
		///                 parent.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>_self</term>
		/// 				<description>Renders the content in the frame with focus.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>_top</term>
		/// 				<description>Renders the content in the full window without
		///                 frames.</description>
		/// 			</item>
		/// 		</list>
		/// 	</para>The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>
		///         Use the <b>Target</b> property to specify the frame or window that displays the
		///         Web page linked to when the toolbar item is clicked. The Web page is specified by
		///         setting the <see cref="P:Telerik.Web.UI.IRadToolBarButton.NavigateUrl">NavigateUrl</see> property.
		///     </para>
		/// 	<para>If this property is not set, the Web page specified by the
		///     <strong>NavigateUrl</strong> property is loaded in the current window.</para>
		/// </remarks>
		// Token: 0x17001DB9 RID: 7609
		// (get) Token: 0x06005A20 RID: 23072
		// (set) Token: 0x06005A21 RID: 23073
		string Target { get; set; }

		/// <summary>Gets or sets the template for displaying the item.</summary>
		/// <value>
		/// 	<para>A <strong>ITemplate</strong> implemented object that contains the template
		///     for displaying the item. The default value is a null reference (<b>Nothing</b> in
		///     Visual Basic), which indicates that this property is not set.</para>
		/// </value>
		// Token: 0x17001DBA RID: 7610
		// (get) Token: 0x06005A22 RID: 23074
		// (set) Token: 0x06005A23 RID: 23075
		ITemplate ItemTemplate { get; set; }

		/// <summary>
		/// Gets or sets the command name associated with the toolbar item that is passed to the
		/// 	ItemCommand event of the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> instance.
		/// </summary>
		/// <value>
		/// 	The command name of the toolbar item. The default value is an empty string.
		/// </value>
		// Token: 0x17001DBB RID: 7611
		// (get) Token: 0x06005A24 RID: 23076
		// (set) Token: 0x06005A25 RID: 23077
		string CommandName { get; set; }

		/// <summary>
		/// Gets or sets an optional parameter passed to the Command event of the
		/// 	<see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> instance along with the associated
		/// 	<see cref="P:Telerik.Web.UI.IRadToolBarButton.CommandName">CommandName</see>
		/// </summary>
		/// <value>
		/// 	An optional parameter passed to the Command event of the
		/// 	<see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> instance along with the associated
		/// 	<see cref="P:Telerik.Web.UI.IRadToolBarButton.CommandName">CommandName</see>. The default value is an empty string.
		/// </value>
		// Token: 0x17001DBC RID: 7612
		// (get) Token: 0x06005A26 RID: 23078
		// (set) Token: 0x06005A27 RID: 23079
		string CommandArgument { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether clicking the button causes page validation
		/// to occur.
		/// </summary>
		/// <value>
		/// true if clicking the button causes page validation to occur; otherwise, false.
		/// </value>
		// Token: 0x17001DBD RID: 7613
		// (get) Token: 0x06005A28 RID: 23080
		// (set) Token: 0x06005A29 RID: 23081
		bool CausesValidation { get; set; }

		/// <summary>
		/// Gets or sets the URL of the Web page to post to from the current page when
		/// the button control is clicked.
		/// </summary>
		/// <value>
		/// The URL of the Web page to post to from the current page when the button
		/// control is clicked.
		/// </value>
		// Token: 0x17001DBE RID: 7614
		// (get) Token: 0x06005A2A RID: 23082
		// (set) Token: 0x06005A2B RID: 23083
		string PostBackUrl { get; set; }

		/// <summary>
		/// Gets or sets the name for the group of controls for which the button control
		/// causes validation when it posts back to the server.
		/// </summary>
		/// <value>
		/// The name for the group of controls for which the button control causes validation
		///  when it posts back to the server.
		/// </value>
		// Token: 0x17001DBF RID: 7615
		// (get) Token: 0x06005A2C RID: 23084
		// (set) Token: 0x06005A2D RID: 23085
		string ValidationGroup { get; set; }

		/// <summary>Gets the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> instance which contains the item.</summary>
		/// <remarks>
		///     Use this property to obtain an instance to the
		///     <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> object containing the item.
		/// </remarks>
		// Token: 0x17001DC0 RID: 7616
		// (get) Token: 0x06005A2E RID: 23086
		RadToolBar ToolBar { get; }

		/// <summary>
		/// 	Gets or sets the text displayed for the current item.
		/// </summary>
		/// <value>
		/// 	The text an item in the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control displays. The default is empty string.
		/// </value>
		/// <remarks>
		/// 	Use the <b>Text</b> property to specify or determine the text an item displays displays
		/// 	in the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control.
		/// </remarks>
		// Token: 0x17001DC1 RID: 7617
		// (get) Token: 0x06005A2F RID: 23087
		// (set) Token: 0x06005A30 RID: 23088
		string Text { get; set; }

		/// <summary>Gets or sets the path to an image to display for the item.</summary>
		/// <value>
		/// The path to the image to display for the item. The default value is empty
		/// string.
		/// </value>
		/// <remarks>
		/// Use the <strong>ImageUrl</strong> property to specify the image for the item. If
		/// the <strong>ImageUrl</strong> property is set to empty string no image will be
		/// rendered. Use "~" (tilde) when referring to images within the current ASP.NET
		/// application.
		/// </remarks>
		// Token: 0x17001DC2 RID: 7618
		// (get) Token: 0x06005A31 RID: 23089
		// (set) Token: 0x06005A32 RID: 23090
		string ImageUrl { get; set; }

		/// <summary>
		/// Gets or sets the path to an image to display when the user moves the
		/// mouse over the item.
		/// </summary>
		/// <value>
		/// The path to the image to display when the user moves the mouse over the item. The
		/// default value is empty string.
		/// </value>
		/// <example>
		/// 	<para class="sourcecode">&lt;telerik:RadToolBar id="RadToolBar1" runat="server"&gt;<br />
		///     &lt;Items&gt;<br />
		///     &lt;telerik:RadToolBarButton ImageUrl="~/Img/inbox.gif"
		///     <strong>HoveredImageUrl="~/Img/inboxOver.gif"</strong> Text="Index" /&gt;<br />
		///     &lt;/Items&gt;<br />
		///     &lt;/telerik:RadToolBar&gt;</para>
		/// </example>
		// Token: 0x17001DC3 RID: 7619
		// (get) Token: 0x06005A33 RID: 23091
		// (set) Token: 0x06005A34 RID: 23092
		string HoveredImageUrl { get; set; }

		/// <summary>
		/// Gets or sets the Cascading Style Sheet (CSS) class applied when the user moves the mouse
		/// over the toolbar item.
		/// </summary>
		/// <value>
		/// The CSS class applied when the user moves the mouse over the toolbar item. The default value is
		/// <strong>String.Empty</strong>.
		/// </value>
		/// <remarks>
		/// By default the visual appearance of a hovered toolbar items is defined in the skin CSS
		/// file. You can use the <strong>HoveredCssClass</strong> property to specify unique
		/// appearance for the toolbar item when it is hovered.
		/// </remarks>
		// Token: 0x17001DC4 RID: 7620
		// (get) Token: 0x06005A35 RID: 23093
		// (set) Token: 0x06005A36 RID: 23094
		string HoveredCssClass { get; set; }

		/// <summary>
		/// Gets or sets the Cascading Style Sheet (CSS) class applied when the toolbar item is
		/// clicked.
		/// </summary>
		/// <value>
		/// The CSS class applied when the toolbar item is clicked. The default value is
		/// <strong>String.Empty</strong>.
		/// </value>
		/// <example>
		/// By default the visual appearance of clicked toolbar items is defined in the skin CSS
		/// file. You can use the <strong>ClickedCssClass</strong> property to specify unique
		/// appearance for the toolbar item when it is clicked.
		/// </example>
		// Token: 0x17001DC5 RID: 7621
		// (get) Token: 0x06005A37 RID: 23095
		// (set) Token: 0x06005A38 RID: 23096
		string ClickedCssClass { get; set; }

		/// <summary>
		/// Gets or sets the path to an image to display for the item when the user clicks it.
		/// </summary>
		/// <value>
		/// The path to the image to display when the user clicks the item. The default value
		/// is empty string.
		/// </value>
		/// <remarks>
		/// Use the <strong>ClickedImageUrl</strong> property to specify the image that will be
		/// used when the user clicks the item. If the <strong>ClickedImageUrl</strong>
		/// property is set to empty string the image specified by the <strong>ImageUrl</strong>
		/// property will be used. Use "~" (tilde) when referring to images within the current
		/// ASP.NET application.
		/// </remarks>
		// Token: 0x17001DC6 RID: 7622
		// (get) Token: 0x06005A39 RID: 23097
		// (set) Token: 0x06005A3A RID: 23098
		string ClickedImageUrl { get; set; }

		/// <summary>
		/// Gets or sets the path to an image to display when the item is disabled.
		/// </summary>
		/// <value>
		/// The path to the image to display when the item is disabled. The
		/// default value is empty string.
		/// </value>
		/// <remarks>
		/// Use the <strong>DisabledImageUrl</strong> property to specify the image that will be
		/// used when the item is disabled. If the <strong>DisabledImageUrl</strong>
		/// property is set to empty string the image specified by the <strong>ImageUrl</strong>
		/// property will be used. Use "~" (tilde) when referring to images within the current
		/// ASP.NET application.
		/// </remarks>
		// Token: 0x17001DC7 RID: 7623
		// (get) Token: 0x06005A3B RID: 23099
		// (set) Token: 0x06005A3C RID: 23100
		string DisabledImageUrl { get; set; }

		/// <summary>
		/// Gets or sets the Cascading Style Sheet (CSS) class applied when the toolbar item is
		/// disabled.
		/// </summary>
		/// <value>
		/// The CSS class applied when the toolbar item is disabled. The default value is
		/// <strong>String.Empty</strong>.
		/// </value>
		/// <remarks>
		/// By default the visual appearance of disabled toolbar items is defined in the skin CSS
		/// file. You can use the <strong>DisabledCssClass</strong> property to specify unique
		/// appearance for the toolbar item when it is disabled.
		/// </remarks>
		// Token: 0x17001DC8 RID: 7624
		// (get) Token: 0x06005A3D RID: 23101
		// (set) Token: 0x06005A3E RID: 23102
		string DisabledCssClass { get; set; }

		/// <summary>
		/// Gets or sets the Cascading Style Sheet (CSS) class applied when the toolBar item is
		/// focused after tabbing to it, or by using its AccessKey
		/// </summary>
		/// <value>
		/// The CSS class applied when the toolBar item is focused. The default value is
		/// <strong>String.Empty</strong>.
		/// </value>
		/// <remarks>
		/// By default the visual appearance of focused toolBar items is defined in the skin CSS
		/// file. You can use the <strong>FocusedCssClass</strong> property to specify unique
		/// appearance for the toolBar item when it is focused.
		/// </remarks>
		// Token: 0x17001DC9 RID: 7625
		// (get) Token: 0x06005A3F RID: 23103
		// (set) Token: 0x06005A40 RID: 23104
		string FocusedCssClass { get; set; }

		/// <summary>
		/// Gets or sets the path to an image to display when the user focuses the
		/// item either by tabbing to it or by using the AccessKey
		/// </summary>
		/// <value>
		/// The path to the image to display when the user user focuses the
		/// item either by tabbing to that it or by using the AccessKey. The
		/// default value is empty string.
		/// </value>
		/// <remarks>
		/// Use the <strong>FocusedImageUrl</strong> property to specify the image that will be
		/// used when the item gets the focus after tabbing or using its AccessKey.
		/// If the <strong>FocusedImageUrl</strong> property is set to empty string the image specified
		/// by the <strong>ImageUrl</strong> property will be used. Use "~" (tilde) when referring to
		/// images within the current ASP.NET application.
		/// </remarks>
		// Token: 0x17001DCA RID: 7626
		// (get) Token: 0x06005A41 RID: 23105
		// (set) Token: 0x06005A42 RID: 23106
		string FocusedImageUrl { get; set; }

		/// <summary>
		/// Gets or sets the position of the item image according to the item text.
		/// </summary>
		/// <value>
		/// The position of the item image according to the item text. The
		/// default value is <strong>ToolBarImagePosition.Left</strong>.
		/// </value>
		// Token: 0x17001DCB RID: 7627
		// (get) Token: 0x06005A43 RID: 23107
		// (set) Token: 0x06005A44 RID: 23108
		ToolBarImagePosition ImagePosition { get; set; }
	}
}
