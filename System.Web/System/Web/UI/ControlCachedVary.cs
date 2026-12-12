using System;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002EC RID: 748
	[Serializable]
	internal class ControlCachedVary
	{
		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x060022C8 RID: 8904 RVA: 0x000717EA File Offset: 0x0006F9EA
		internal Guid CachedVaryId
		{
			get
			{
				return this._cachedVaryId;
			}
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x000717F2 File Offset: 0x0006F9F2
		internal ControlCachedVary(string[] varyByParams, string[] varyByControls, string varyByCustom)
		{
			this._varyByParams = varyByParams;
			this._varyByControls = varyByControls;
			this._varyByCustom = varyByCustom;
			this._cachedVaryId = Guid.NewGuid();
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x0007181C File Offset: 0x0006FA1C
		public override bool Equals(object obj)
		{
			if (!(obj is ControlCachedVary))
			{
				return false;
			}
			ControlCachedVary controlCachedVary = (ControlCachedVary)obj;
			return this._varyByCustom == controlCachedVary._varyByCustom && StringUtil.StringArrayEquals(this._varyByParams, controlCachedVary._varyByParams) && StringUtil.StringArrayEquals(this._varyByControls, controlCachedVary._varyByControls);
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x00071874 File Offset: 0x0006FA74
		public override int GetHashCode()
		{
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			hashCodeCombiner.AddInt(StringUtil.GetNonRandomizedHashCode(this._varyByCustom, false));
			hashCodeCombiner.AddArray(this._varyByParams);
			hashCodeCombiner.AddArray(this._varyByControls);
			return hashCodeCombiner.CombinedHash32;
		}

		// Token: 0x04001C6F RID: 7279
		private Guid _cachedVaryId;

		// Token: 0x04001C70 RID: 7280
		internal readonly string[] _varyByParams;

		// Token: 0x04001C71 RID: 7281
		internal readonly string _varyByCustom;

		// Token: 0x04001C72 RID: 7282
		internal readonly string[] _varyByControls;
	}
}
