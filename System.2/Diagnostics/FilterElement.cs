using System;

namespace System.Diagnostics
{
	// Token: 0x02000499 RID: 1177
	internal class FilterElement : TypedElement
	{
		// Token: 0x06002BAA RID: 11178 RVA: 0x000C5B78 File Offset: 0x000C3D78
		public FilterElement()
			: base(typeof(TraceFilter))
		{
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x000C5B8C File Offset: 0x000C3D8C
		public TraceFilter GetRuntimeObject()
		{
			TraceFilter traceFilter = (TraceFilter)base.BaseGetRuntimeObject();
			traceFilter.initializeData = base.InitData;
			return traceFilter;
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x000C5BB2 File Offset: 0x000C3DB2
		internal TraceFilter RefreshRuntimeObject(TraceFilter filter)
		{
			if (Type.GetType(this.TypeName) != filter.GetType() || base.InitData != filter.initializeData)
			{
				this._runtimeObject = null;
				return this.GetRuntimeObject();
			}
			return filter;
		}
	}
}
