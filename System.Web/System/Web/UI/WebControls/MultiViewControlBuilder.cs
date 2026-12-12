using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Interacts with the parser to build a <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</summary>
	// Token: 0x02000481 RID: 1153
	public class MultiViewControlBuilder : ControlBuilder
	{
		/// <summary>Adds builders to the <see cref="T:System.Web.UI.ControlBuilder" /> object for any child controls that belong to the <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</summary>
		/// <param name="subBuilder">The <see langword="ControlBuilder" /> object assigned to the child control. </param>
		// Token: 0x0600392F RID: 14639 RVA: 0x000BA0B1 File Offset: 0x000B82B1
		public override void AppendSubBuilder(ControlBuilder subBuilder)
		{
			if (subBuilder is CodeBlockBuilder)
			{
				throw new Exception(SR.GetString("Multiview_rendering_block_not_allowed"));
			}
			base.AppendSubBuilder(subBuilder);
		}
	}
}
