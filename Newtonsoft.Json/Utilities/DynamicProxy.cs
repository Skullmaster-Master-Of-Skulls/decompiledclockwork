using System;
using System.Collections.Generic;
using System.Dynamic;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000043 RID: 67
	internal class DynamicProxy<T>
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x00013B0E File Offset: 0x00011D0E
		public virtual IEnumerable<string> GetDynamicMemberNames(T instance)
		{
			return CollectionUtils.ArrayEmpty<string>();
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00013B15 File Offset: 0x00011D15
		public virtual bool TryBinaryOperation(T instance, BinaryOperationBinder binder, object arg, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00013B1C File Offset: 0x00011D1C
		public virtual bool TryConvert(T instance, ConvertBinder binder, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00013B22 File Offset: 0x00011D22
		public virtual bool TryCreateInstance(T instance, CreateInstanceBinder binder, object[] args, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00013B29 File Offset: 0x00011D29
		public virtual bool TryDeleteIndex(T instance, DeleteIndexBinder binder, object[] indexes)
		{
			return false;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00013B2C File Offset: 0x00011D2C
		public virtual bool TryDeleteMember(T instance, DeleteMemberBinder binder)
		{
			return false;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00013B2F File Offset: 0x00011D2F
		public virtual bool TryGetIndex(T instance, GetIndexBinder binder, object[] indexes, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00013B36 File Offset: 0x00011D36
		public virtual bool TryGetMember(T instance, GetMemberBinder binder, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00013B3C File Offset: 0x00011D3C
		public virtual bool TryInvoke(T instance, InvokeBinder binder, object[] args, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00013B43 File Offset: 0x00011D43
		public virtual bool TryInvokeMember(T instance, InvokeMemberBinder binder, object[] args, out object result)
		{
			result = null;
			return false;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00013B4A File Offset: 0x00011D4A
		public virtual bool TrySetIndex(T instance, SetIndexBinder binder, object[] indexes, object value)
		{
			return false;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00013B4D File Offset: 0x00011D4D
		public virtual bool TrySetMember(T instance, SetMemberBinder binder, object value)
		{
			return false;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00013B50 File Offset: 0x00011D50
		public virtual bool TryUnaryOperation(T instance, UnaryOperationBinder binder, out object result)
		{
			result = null;
			return false;
		}
	}
}
