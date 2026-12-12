using System;
using System.ComponentModel.Design;

namespace System.Web.UI.Design
{
	/// <summary>Provides the abstract base class for creating formats that can be applied to a custom Web server control at design time.</summary>
	// Token: 0x0200002E RID: 46
	public abstract class DesignerAutoFormat
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> class.</summary>
		/// <param name="name">A string that identifies a specific <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> object.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		// Token: 0x06000178 RID: 376 RVA: 0x0000C906 File Offset: 0x0000AB06
		protected DesignerAutoFormat(string name)
		{
			if (name == null || name.Length == 0)
			{
				throw new ArgumentNullException("name");
			}
			this._name = name;
		}

		/// <summary>Gets the name of a <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> object.</summary>
		/// <returns>The <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> name.</returns>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000179 RID: 377 RVA: 0x0000C92B File Offset: 0x0000AB2B
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.Design.DesignerAutoFormatStyle" /> object that is used by the <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> object to render a design-time preview of the associated control.</summary>
		/// <returns>An  object that is used by the <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> object to render a design-time preview of the associated control.</returns>
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0000C933 File Offset: 0x0000AB33
		public DesignerAutoFormatStyle Style
		{
			get
			{
				if (this._style == null)
				{
					this._style = new DesignerAutoFormatStyle();
				}
				return this._style;
			}
		}

		/// <summary>Applies the associated formatting to the specified control.</summary>
		/// <param name="control">A Web server control to apply the formatting to.</param>
		// Token: 0x0600017B RID: 379
		public abstract void Apply(Control control);

		/// <summary>Returns a copy of the associated control in order to provide a preview before applying the format to the control.</summary>
		/// <param name="runtimeControl">A run-time version of the Web server control.</param>
		/// <returns>The <see cref="M:System.Web.UI.Design.DesignerAutoFormat.GetPreviewControl(System.Web.UI.Control)" /> method returns a copy of the associated Web server control.</returns>
		// Token: 0x0600017C RID: 380 RVA: 0x0000C950 File Offset: 0x0000AB50
		public virtual Control GetPreviewControl(Control runtimeControl)
		{
			IDesignerHost designerHost = (IDesignerHost)runtimeControl.Site.GetService(typeof(IDesignerHost));
			ControlDesigner controlDesigner = designerHost.GetDesigner(runtimeControl) as ControlDesigner;
			if (controlDesigner != null)
			{
				return controlDesigner.CreateClonedControl(designerHost, true);
			}
			return null;
		}

		/// <summary>Returns a string that represents the current <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> object.</summary>
		/// <returns>The <see cref="P:System.Web.UI.Design.DesignerAutoFormat.Name" /> property of the current <see cref="T:System.Web.UI.Design.DesignerAutoFormat" />.</returns>
		// Token: 0x0600017D RID: 381 RVA: 0x0000C992 File Offset: 0x0000AB92
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x04000118 RID: 280
		private string _name;

		// Token: 0x04000119 RID: 281
		private DesignerAutoFormatStyle _style;
	}
}
