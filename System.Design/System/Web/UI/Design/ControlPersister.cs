using System;
using System.ComponentModel.Design;
using System.IO;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides methods for persisting Web server controls at design-time.</summary>
	// Token: 0x0200001D RID: 29
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public sealed class ControlPersister
	{
		// Token: 0x060000CA RID: 202 RVA: 0x0000362F File Offset: 0x0000182F
		private ControlPersister()
		{
		}

		/// <summary>Gets a string of data that can persist the inner properties of the specified control.</summary>
		/// <param name="component">The component to persist the inner properties of.</param>
		/// <param name="host">An <see cref="T:System.ComponentModel.Design.IDesignerHost" /> that is the designer host for the control.</param>
		/// <returns>A string that contains the information to persist about the inner properties of the control.</returns>
		// Token: 0x060000CB RID: 203 RVA: 0x00006E08 File Offset: 0x00005008
		public static string PersistInnerProperties(object component, IDesignerHost host)
		{
			return ControlSerializer.SerializeInnerProperties(component, host);
		}

		/// <summary>Outputs a string of data that can persist the inner properties of the specified control to the specified <see cref="T:System.IO.TextWriter" />, using the specified designer host.</summary>
		/// <param name="sw">The <see cref="T:System.IO.TextWriter" /> to use.</param>
		/// <param name="component">The component to persist.</param>
		/// <param name="host">An <see cref="T:System.ComponentModel.Design.IDesignerHost" /> that is the designer host for the control.</param>
		// Token: 0x060000CC RID: 204 RVA: 0x00006E11 File Offset: 0x00005011
		public static void PersistInnerProperties(TextWriter sw, object component, IDesignerHost host)
		{
			ControlSerializer.SerializeInnerProperties(component, host, sw);
		}

		/// <summary>Gets a string of data that represents the persisted form of the specified control.</summary>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> to persist.</param>
		/// <returns>A string that represents the persisted form of the control.</returns>
		// Token: 0x060000CD RID: 205 RVA: 0x00006E1B File Offset: 0x0000501B
		public static string PersistControl(Control control)
		{
			return ControlSerializer.SerializeControl(control);
		}

		/// <summary>Gets a string of data that represents the persisted form of the specified control, using the specified designer host.</summary>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> to persist.</param>
		/// <param name="host">An <see cref="T:System.ComponentModel.Design.IDesignerHost" /> that is the designer host for the control.</param>
		/// <returns>A string that represents the persisted form of the control.</returns>
		// Token: 0x060000CE RID: 206 RVA: 0x00006E23 File Offset: 0x00005023
		public static string PersistControl(Control control, IDesignerHost host)
		{
			return ControlSerializer.SerializeControl(control, host);
		}

		/// <summary>Outputs a string of data that represents the persisted form of the specified control to the specified <see cref="T:System.IO.TextWriter" />.</summary>
		/// <param name="sw">The <see cref="T:System.IO.TextWriter" /> to output the persisted control data to.</param>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> to persist.</param>
		// Token: 0x060000CF RID: 207 RVA: 0x00006E2C File Offset: 0x0000502C
		public static void PersistControl(TextWriter sw, Control control)
		{
			ControlSerializer.SerializeControl(control, sw);
		}

		/// <summary>Outputs a string of data that represents the persisted form of the specified control to the specified <see cref="T:System.IO.TextWriter" />, using the specified designer host.</summary>
		/// <param name="sw">The <see cref="T:System.IO.TextWriter" /> to output the persisted control data to.</param>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> to persist.</param>
		/// <param name="host">An <see cref="T:System.ComponentModel.Design.IDesignerHost" /> that is the designer host for the control.</param>
		// Token: 0x060000D0 RID: 208 RVA: 0x00006E35 File Offset: 0x00005035
		public static void PersistControl(TextWriter sw, Control control, IDesignerHost host)
		{
			ControlSerializer.SerializeControl(control, host, sw);
		}

		/// <summary>Gets a string of data that represents the persisted form of the specified template.</summary>
		/// <param name="template">The template to persist.</param>
		/// <param name="host">An <see cref="T:System.ComponentModel.Design.IDesignerHost" /> that is the designer host for the control.</param>
		/// <returns>A string that represents the persisted form of the template.</returns>
		// Token: 0x060000D1 RID: 209 RVA: 0x00006E3F File Offset: 0x0000503F
		public static string PersistTemplate(ITemplate template, IDesignerHost host)
		{
			return ControlSerializer.SerializeTemplate(template, host);
		}

		/// <summary>Writes a string of data that represents the persisted form of the specified template to the specified <see cref="T:System.IO.TextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> to write the persisted template data to.</param>
		/// <param name="template">The template to persist.</param>
		/// <param name="host">An <see cref="T:System.ComponentModel.Design.IDesignerHost" /> that is the designer host for the control.</param>
		// Token: 0x060000D2 RID: 210 RVA: 0x00006E48 File Offset: 0x00005048
		public static void PersistTemplate(TextWriter writer, ITemplate template, IDesignerHost host)
		{
			ControlSerializer.SerializeTemplate(template, writer, host);
		}
	}
}
