using System;
using System.Dynamic;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000047 RID: 71
	internal class NoThrowGetBinderMember : GetMemberBinder
	{
		// Token: 0x060004D2 RID: 1234 RVA: 0x00014E00 File Offset: 0x00013000
		public NoThrowGetBinderMember(GetMemberBinder innerBinder)
			: base(innerBinder.Name, innerBinder.IgnoreCase)
		{
			this._innerBinder = innerBinder;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00014E1C File Offset: 0x0001301C
		public override DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion)
		{
			DynamicMetaObject dynamicMetaObject = this._innerBinder.Bind(target, CollectionUtils.ArrayEmpty<DynamicMetaObject>());
			return new DynamicMetaObject(new NoThrowExpressionVisitor().Visit(dynamicMetaObject.Expression), dynamicMetaObject.Restrictions);
		}

		// Token: 0x040001B0 RID: 432
		private readonly GetMemberBinder _innerBinder;
	}
}
