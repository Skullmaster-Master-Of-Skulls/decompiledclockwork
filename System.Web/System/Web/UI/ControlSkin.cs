using System;
using System.ComponentModel;

namespace System.Web.UI
{
	/// <summary>Represents a control skin, which is a means to define stylistic properties that are applied to an ASP.NET Web server control. </summary>
	// Token: 0x02000264 RID: 612
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ControlSkin
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.UI.ControlSkin" /> class using the passed <see cref="T:System.Web.UI.Control" /> type and delegate.</summary>
		/// <param name="controlType">The <see cref="T:System.Type" /> of <see cref="T:System.Web.UI.Control" /> to which the skin is applied, used to enforce type consistency among named skins. </param>
		/// <param name="themeDelegate">The <see cref="T:System.Web.UI.ControlSkinDelegate" /> that applies the style elements defined in a control skin file to the type identified by the <paramref name="controlType" /> parameter. </param>
		// Token: 0x06001D35 RID: 7477 RVA: 0x0005EEA4 File Offset: 0x0005D0A4
		public ControlSkin(Type controlType, ControlSkinDelegate themeDelegate)
		{
			this._controlType = controlType;
			this._controlSkinDelegate = themeDelegate;
		}

		/// <summary>Gets the <see cref="T:System.Type" /> of the control that the <see cref="T:System.Web.UI.ControlSkin" /> object is associated with.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the <see cref="T:System.Web.UI.Control" /> used in this instance.</returns>
		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06001D36 RID: 7478 RVA: 0x0005EEBA File Offset: 0x0005D0BA
		public Type ControlType
		{
			get
			{
				return this._controlType;
			}
		}

		/// <summary>Applies the skin to the <see cref="T:System.Web.UI.Control" /> control contained by the <see cref="T:System.Web.UI.ControlSkin" /> object.</summary>
		/// <param name="control">The control to which to apply the skin. </param>
		// Token: 0x06001D37 RID: 7479 RVA: 0x0005EEC2 File Offset: 0x0005D0C2
		public void ApplySkin(Control control)
		{
			this._controlSkinDelegate(control);
		}

		// Token: 0x04001942 RID: 6466
		private Type _controlType;

		// Token: 0x04001943 RID: 6467
		private ControlSkinDelegate _controlSkinDelegate;
	}
}
