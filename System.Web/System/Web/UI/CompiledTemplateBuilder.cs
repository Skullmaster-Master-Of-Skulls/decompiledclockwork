using System;

namespace System.Web.UI
{
	/// <summary>An <see cref="T:System.Web.UI.ITemplate" /> implementation that is called from the generated page class code. This class cannot be inherited.</summary>
	// Token: 0x0200030D RID: 781
	public sealed class CompiledTemplateBuilder : ITemplate
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.CompiledTemplateBuilder" /> class.</summary>
		/// <param name="buildTemplateMethod">A delegate used to handle the <see cref="M:System.Web.UI.CompiledTemplateBuilder.InstantiateIn(System.Web.UI.Control)" /> method call.</param>
		// Token: 0x06002407 RID: 9223 RVA: 0x000758FC File Offset: 0x00073AFC
		public CompiledTemplateBuilder(BuildTemplateMethod buildTemplateMethod)
		{
			this._buildTemplateMethod = buildTemplateMethod;
		}

		/// <summary>Populates the <see cref="T:System.Web.UI.Control" /> object with the child controls contained in the template.</summary>
		/// <param name="container">A <see cref="T:System.Web.UI.Control" /> that represents the container used to store the child controls in the template.</param>
		// Token: 0x06002408 RID: 9224 RVA: 0x0007590B File Offset: 0x00073B0B
		public void InstantiateIn(Control container)
		{
			this._buildTemplateMethod(container);
		}

		// Token: 0x04001CE0 RID: 7392
		private BuildTemplateMethod _buildTemplateMethod;
	}
}
