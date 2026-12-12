using System;

namespace System.Web.UI
{
	/// <summary>Serves as the base class for all property entries that require a control builder.</summary>
	// Token: 0x0200024E RID: 590
	public abstract class BuilderPropertyEntry : PropertyEntry
	{
		// Token: 0x06001B35 RID: 6965 RVA: 0x00054F8B File Offset: 0x0005318B
		internal BuilderPropertyEntry()
		{
		}

		/// <summary>Gets or sets the control builder for the property entry.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlBuilder" /> for this property entry.</returns>
		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06001B36 RID: 6966 RVA: 0x000550D8 File Offset: 0x000532D8
		// (set) Token: 0x06001B37 RID: 6967 RVA: 0x000550E0 File Offset: 0x000532E0
		public ControlBuilder Builder
		{
			get
			{
				return this._builder;
			}
			set
			{
				this._builder = value;
			}
		}

		// Token: 0x0400188D RID: 6285
		private ControlBuilder _builder;
	}
}
