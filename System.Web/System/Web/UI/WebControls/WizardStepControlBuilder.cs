using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Interacts with the parser to build a <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived control. This class cannot be inherited.</summary>
	// Token: 0x0200051C RID: 1308
	public sealed class WizardStepControlBuilder : ControlBuilder
	{
		// Token: 0x0600423B RID: 16955 RVA: 0x000D8318 File Offset: 0x000D6518
		internal override void SetParentBuilder(ControlBuilder parentBuilder)
		{
			if (base.Parser.FInDesigner || base.Parser is PageThemeParser)
			{
				return;
			}
			if (parentBuilder.ControlType == null || !typeof(WizardStepCollection).IsAssignableFrom(parentBuilder.ControlType))
			{
				throw new HttpException(SR.GetString("WizardStep_WrongContainment"));
			}
			base.SetParentBuilder(parentBuilder);
		}
	}
}
