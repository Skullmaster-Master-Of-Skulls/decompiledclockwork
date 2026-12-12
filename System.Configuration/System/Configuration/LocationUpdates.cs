using System;

namespace System.Configuration
{
	// Token: 0x0200006C RID: 108
	internal class LocationUpdates
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x000144D9 File Offset: 0x000126D9
		internal LocationUpdates(OverrideModeSetting overrideMode, bool inheritInChildApps)
		{
			this._overrideMode = overrideMode;
			this._inheritInChildApps = inheritInChildApps;
			this._sectionUpdates = new SectionUpdates(string.Empty);
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x000144FF File Offset: 0x000126FF
		internal OverrideModeSetting OverrideMode
		{
			get
			{
				return this._overrideMode;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00014507 File Offset: 0x00012707
		internal bool InheritInChildApps
		{
			get
			{
				return this._inheritInChildApps;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0001450F File Offset: 0x0001270F
		internal SectionUpdates SectionUpdates
		{
			get
			{
				return this._sectionUpdates;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00014517 File Offset: 0x00012717
		internal bool IsDefault
		{
			get
			{
				return this._overrideMode.IsDefaultForLocationTag && this._inheritInChildApps;
			}
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0001452E File Offset: 0x0001272E
		internal void CompleteUpdates()
		{
			this._sectionUpdates.CompleteUpdates();
		}

		// Token: 0x04000296 RID: 662
		private OverrideModeSetting _overrideMode;

		// Token: 0x04000297 RID: 663
		private bool _inheritInChildApps;

		// Token: 0x04000298 RID: 664
		private SectionUpdates _sectionUpdates;
	}
}
