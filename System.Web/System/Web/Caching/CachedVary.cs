using System;
using System.Web.Util;

namespace System.Web.Caching
{
	// Token: 0x02000896 RID: 2198
	[Serializable]
	internal class CachedVary
	{
		// Token: 0x17001CCB RID: 7371
		// (get) Token: 0x0600671B RID: 26395 RVA: 0x0016BDFC File Offset: 0x00169FFC
		internal Guid CachedVaryId
		{
			get
			{
				return this._cachedVaryId;
			}
		}

		// Token: 0x0600671C RID: 26396 RVA: 0x0016BE04 File Offset: 0x0016A004
		internal CachedVary(string[] contentEncodings, string[] headers, string[] parameters, bool varyByAllParams, string varyByCustom)
		{
			this._contentEncodings = contentEncodings;
			this._headers = headers;
			this._params = parameters;
			this._varyByAllParams = varyByAllParams;
			this._varyByCustom = varyByCustom;
			this._cachedVaryId = Guid.NewGuid();
		}

		// Token: 0x0600671D RID: 26397 RVA: 0x0016BE3C File Offset: 0x0016A03C
		public override bool Equals(object obj)
		{
			CachedVary cachedVary = obj as CachedVary;
			return cachedVary != null && (this._varyByAllParams == cachedVary._varyByAllParams && this._varyByCustom == cachedVary._varyByCustom && StringUtil.StringArrayEquals(this._contentEncodings, cachedVary._contentEncodings) && StringUtil.StringArrayEquals(this._headers, cachedVary._headers)) && StringUtil.StringArrayEquals(this._params, cachedVary._params);
		}

		// Token: 0x0600671E RID: 26398 RVA: 0x0016BEB0 File Offset: 0x0016A0B0
		public override int GetHashCode()
		{
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			hashCodeCombiner.AddObject(this._varyByAllParams);
			hashCodeCombiner.AddObject(this._varyByCustom);
			hashCodeCombiner.AddArray(this._contentEncodings);
			hashCodeCombiner.AddArray(this._headers);
			hashCodeCombiner.AddArray(this._params);
			return hashCodeCombiner.CombinedHash32;
		}

		// Token: 0x04003542 RID: 13634
		private Guid _cachedVaryId;

		// Token: 0x04003543 RID: 13635
		internal readonly string[] _contentEncodings;

		// Token: 0x04003544 RID: 13636
		internal readonly string[] _headers;

		// Token: 0x04003545 RID: 13637
		internal readonly string[] _params;

		// Token: 0x04003546 RID: 13638
		internal readonly string _varyByCustom;

		// Token: 0x04003547 RID: 13639
		internal readonly bool _varyByAllParams;
	}
}
