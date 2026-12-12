using System;
using System.Dynamic;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000048 RID: 72
	internal class NoThrowSetBinderMember : SetMemberBinder
	{
		// Token: 0x060004D4 RID: 1236 RVA: 0x00014E56 File Offset: 0x00013056
		public NoThrowSetBinderMember(SetMemberBinder innerBinder)
			: base(innerBinder.Name, innerBinder.IgnoreCase)
		{
			this._innerBinder = innerBinder;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00014E74 File Offset: 0x00013074
		public override DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, DynamicMetaObject errorSuggestion)
		{
			DynamicMetaObject dynamicMetaObject = this._innerBinder.Bind(target, new DynamicMetaObject[] { value });
			return new DynamicMetaObject(new NoThrowExpressionVisitor().Visit(dynamicMetaObject.Expression), dynamicMetaObject.Restrictions);
		}

		// Token: 0x040001B1 RID: 433
		private readonly SetMemberBinder _innerBinder;
	}
}
