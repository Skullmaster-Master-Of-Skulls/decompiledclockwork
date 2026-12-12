using System;
using System.ComponentModel.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides methods for creating a Web server <see cref="T:System.Web.UI.Control" /> control or <see cref="T:System.Web.UI.ITemplate" /> interface from a string of markup that represents a persisted control or template.</summary>
	// Token: 0x0200001C RID: 28
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public sealed class ControlParser
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x0000362F File Offset: 0x0000182F
		private ControlParser()
		{
		}

		/// <summary>Creates a control from the specified markup using the specified designer host.</summary>
		/// <param name="designerHost">An <see cref="T:System.ComponentModel.Design.IDesignerHost" /> instance that is the designer host for the page.</param>
		/// <param name="controlText">The HTML markup for the control.</param>
		/// <returns>The <see cref="T:System.Web.UI.Control" /> that controlText represents; otherwise, <see langword="null" />, if the parser cannot build the control.</returns>
		/// <exception cref="T:System.ArgumentNullException">A parameter is not valid.</exception>
		// Token: 0x060000C4 RID: 196 RVA: 0x00006D1C File Offset: 0x00004F1C
		public static Control ParseControl(IDesignerHost designerHost, string controlText)
		{
			if (designerHost == null)
			{
				throw new ArgumentNullException("designerHost");
			}
			if (controlText == null || controlText.Length == 0)
			{
				throw new ArgumentNullException("controlText");
			}
			return ControlSerializer.DeserializeControl(controlText, designerHost);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00006D49 File Offset: 0x00004F49
		internal static Control ParseControl(IDesignerHost designerHost, string controlText, bool applyTheme)
		{
			if (designerHost == null)
			{
				throw new ArgumentNullException("designerHost");
			}
			if (controlText == null || controlText.Length == 0)
			{
				throw new ArgumentNullException("controlText");
			}
			return ControlSerializer.DeserializeControlInternal(controlText, designerHost, applyTheme);
		}

		/// <summary>Creates a control from the specified markup using the specified designer host and directives.</summary>
		/// <param name="designerHost">An <see cref="T:System.ComponentModel.Design.IDesignerHost" /> instance that is the designer host for the page.</param>
		/// <param name="controlText">The text of the HTML markup for the control.</param>
		/// <param name="directives">The page directives to include in the code for the control.</param>
		/// <returns>The <see cref="T:System.Web.UI.Control" /> that <paramref name="controlText" /> represents.</returns>
		/// <exception cref="T:System.ArgumentNullException">A parameter is not valid.</exception>
		// Token: 0x060000C6 RID: 198 RVA: 0x00006D78 File Offset: 0x00004F78
		public static Control ParseControl(IDesignerHost designerHost, string controlText, string directives)
		{
			if (designerHost == null)
			{
				throw new ArgumentNullException("designerHost");
			}
			if (controlText == null || controlText.Length == 0)
			{
				throw new ArgumentNullException("controlText");
			}
			if (directives != null && directives.Length != 0)
			{
				controlText = directives + controlText;
			}
			return ControlSerializer.DeserializeControl(controlText, designerHost);
		}

		/// <summary>Creates an array of controls from the specified markup using the specified designer host.</summary>
		/// <param name="designerHost">An <see cref="T:System.ComponentModel.Design.IDesignerHost" /> instance that is the designer host for the page.</param>
		/// <param name="controlText">A string that represents a collection of markup for controls.</param>
		/// <returns>An array of <see cref="T:System.Web.UI.Control" /> elements, parsed from <paramref name="controlText" />; otherwise, <see langword="null" />, if the parser cannot build the controls.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="designerHost" /> is <see langword="null" />.  
		/// -or-
		///  <paramref name="controlText" /> is <see langword="null" /> or an empty string ("").</exception>
		// Token: 0x060000C7 RID: 199 RVA: 0x00006DC4 File Offset: 0x00004FC4
		public static Control[] ParseControls(IDesignerHost designerHost, string controlText)
		{
			if (designerHost == null)
			{
				throw new ArgumentNullException("designerHost");
			}
			if (controlText == null || controlText.Length == 0)
			{
				throw new ArgumentNullException("controlText");
			}
			return ControlSerializer.DeserializeControls(controlText, designerHost);
		}

		/// <summary>Creates an <see cref="T:System.Web.UI.ITemplate" /> interface from the specified template markup.</summary>
		/// <param name="designerHost">An <see cref="T:System.ComponentModel.Design.IDesignerHost" /> instance that is the designer host for the page.</param>
		/// <param name="templateText">A string containing the template markup.</param>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> instance created by parsing <paramref name="templateText" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="designerHost" /> is <see langword="null" />.</exception>
		// Token: 0x060000C8 RID: 200 RVA: 0x00006DF1 File Offset: 0x00004FF1
		public static ITemplate ParseTemplate(IDesignerHost designerHost, string templateText)
		{
			if (designerHost == null)
			{
				throw new ArgumentNullException("designerHost");
			}
			return ControlSerializer.DeserializeTemplate(templateText, designerHost);
		}

		/// <summary>Parses the specified template markup and creates an <see cref="T:System.Web.UI.ITemplate" /> interface.</summary>
		/// <param name="designerHost">An <see cref="T:System.ComponentModel.Design.IDesignerHost" /> instance that is the designer host for the page.</param>
		/// <param name="templateText">A string containing the template markup.</param>
		/// <param name="directives">Any directives to add to the beginning of the code for the template.</param>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> instance created by parsing <paramref name="templateText" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="designerHost" /> is <see langword="null" />.</exception>
		// Token: 0x060000C9 RID: 201 RVA: 0x00006DF1 File Offset: 0x00004FF1
		public static ITemplate ParseTemplate(IDesignerHost designerHost, string templateText, string directives)
		{
			if (designerHost == null)
			{
				throw new ArgumentNullException("designerHost");
			}
			return ControlSerializer.DeserializeTemplate(templateText, designerHost);
		}
	}
}
