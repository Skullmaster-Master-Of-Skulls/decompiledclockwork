using System;

namespace System.Web.UI
{
	/// <summary>Enables property entry for <see cref="T:System.Web.UI.ITemplate" /> class properties. </summary>
	// Token: 0x02000317 RID: 791
	public class TemplatePropertyEntry : BuilderPropertyEntry
	{
		// Token: 0x060024F6 RID: 9462 RVA: 0x0005720A File Offset: 0x0005540A
		internal TemplatePropertyEntry()
		{
		}

		// Token: 0x060024F7 RID: 9463 RVA: 0x0007A237 File Offset: 0x00078437
		internal TemplatePropertyEntry(bool bindableTemplate)
		{
			this._bindableTemplate = bindableTemplate;
		}

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x060024F8 RID: 9464 RVA: 0x0007A246 File Offset: 0x00078446
		internal bool IsMultiple
		{
			get
			{
				return Util.IsMultiInstanceTemplateProperty(base.PropertyInfo);
			}
		}

		/// <summary>Gets a value indicating if the <see cref="T:System.Web.UI.ITemplate" /> property can have data bound to it.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.ITemplate" /> property is bindable; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x060024F9 RID: 9465 RVA: 0x0007A253 File Offset: 0x00078453
		public bool BindableTemplate
		{
			get
			{
				return this._bindableTemplate;
			}
		}

		// Token: 0x04001D5B RID: 7515
		private bool _bindableTemplate;
	}
}
