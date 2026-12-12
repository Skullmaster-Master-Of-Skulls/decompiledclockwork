using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides design-time support in a visual designer for the <see cref="T:System.Web.UI.WebControls.Panel" /> control.</summary>
	// Token: 0x020000F4 RID: 244
	[Obsolete("The recommended alternative is PanelContainerDesigner because it uses an EditableDesignerRegion for editing the content. Designer regions allow for better control of the content being edited. http://go.microsoft.com/fwlink/?linkid=14202")]
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class PanelDesigner : ReadWriteControlDesigner
	{
		/// <summary>Maps a specified property and value to a specified markup style.</summary>
		/// <param name="propName">A string containing the property name.</param>
		/// <param name="varPropValue">An object that is the property value.</param>
		// Token: 0x06000880 RID: 2176 RVA: 0x0003015C File Offset: 0x0002E35C
		protected override void MapPropertyToStyle(string propName, object varPropValue)
		{
			if (propName == null || varPropValue == null)
			{
				return;
			}
			if (varPropValue != null)
			{
				try
				{
					if (propName.Equals("BackImageUrl"))
					{
						string text = Convert.ToString(varPropValue, CultureInfo.InvariantCulture);
						if (text != null && text.Length != 0)
						{
							text = "url(" + text + ")";
							this.BehaviorInternal.SetStyleAttribute("backgroundImage", true, text, true);
						}
					}
					else if (propName.Equals("HorizontalAlign"))
					{
						string text2 = string.Empty;
						if ((HorizontalAlign)varPropValue != HorizontalAlign.NotSet)
						{
							text2 = Enum.Format(typeof(HorizontalAlign), varPropValue, "G");
						}
						this.BehaviorInternal.SetStyleAttribute("textAlign", true, text2, true);
					}
					else
					{
						base.MapPropertyToStyle(propName, varPropValue);
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		/// <summary>Provides notification when a behavior is attached to the designer.</summary>
		// Token: 0x06000881 RID: 2177 RVA: 0x00030224 File Offset: 0x0002E424
		[Obsolete("The recommended alternative is ControlDesigner.Tag. http://go.microsoft.com/fwlink/?linkid=14202")]
		protected override void OnBehaviorAttached()
		{
			base.OnBehaviorAttached();
			Panel panel = (Panel)base.Component;
			string backImageUrl = panel.BackImageUrl;
			if (backImageUrl != null)
			{
				this.MapPropertyToStyle("BackImageUrl", backImageUrl);
			}
			HorizontalAlign horizontalAlign = panel.HorizontalAlign;
			if (horizontalAlign != HorizontalAlign.NotSet)
			{
				this.MapPropertyToStyle("HorizontalAlign", horizontalAlign);
			}
		}
	}
}
