using System;
using System.Collections;
using System.Collections.Specialized;
using System.Linq.Expressions;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.Util;

namespace Microsoft.Web.Infrastructure.DynamicValidationHelper
{
	// Token: 0x02000015 RID: 21
	[SecurityCritical]
	internal sealed class GranularValidationReflectionUtil
	{
		// Token: 0x06000060 RID: 96 RVA: 0x000034F4 File Offset: 0x000016F4
		public ArrayList GetNameObjectCollectionEntriesArray(NameObjectCollectionBase target)
		{
			return this._del_get_NameObjectCollectionBase_entriesArray(target);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003502 File Offset: 0x00001702
		public void SetNameObjectCollectionEntriesArray(NameObjectCollectionBase target, ArrayList array)
		{
			this._del_set_NameObjectCollectionBase_entriesArray(target, array);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003511 File Offset: 0x00001711
		public Hashtable GetNameObjectCollectionEntriesTable(NameObjectCollectionBase target)
		{
			return this._del_get_NameObjectCollectionBase_entriesTable(target);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000351F File Offset: 0x0000171F
		public void SetNameObjectCollectionEntriesTable(NameObjectCollectionBase target, Hashtable table)
		{
			this._del_set_NameObjectCollectionBase_entriesTable(target, table);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000352E File Offset: 0x0000172E
		public string GetNameObjectEntryKey(object target)
		{
			return this._del_get_NameObjectEntry_Key(target);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0000353C File Offset: 0x0000173C
		public object GetNameObjectEntryValue(object target)
		{
			return this._del_get_NameObjectEntry_Value(target);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000354A File Offset: 0x0000174A
		public void SetNameObjectEntryValue(object target, object newValue)
		{
			this._del_set_NameObjectEntry_Value(target, newValue);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003559 File Offset: 0x00001759
		public ValidateStringCallback MakeValidateStringCallback(HttpRequest request)
		{
			return this._del_validateStringCallback(request);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003567 File Offset: 0x00001767
		public bool GetRequestValidationFlag(HttpRequest target, ValidationSourceFlag flag)
		{
			return this._del_BitVector32_get_Item(target, (int)flag);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003576 File Offset: 0x00001776
		public void SetRequestValidationFlag(HttpRequest target, ValidationSourceFlag flag, bool value)
		{
			this._del_BitVector32_set_Item(target, (int)flag, value);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003586 File Offset: 0x00001786
		public NameValueCollection GetHttpRequestFormField(HttpRequest target)
		{
			return this._del_get_HttpRequest_form(target);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003594 File Offset: 0x00001794
		public void SetHttpRequestFormField(HttpRequest target, NameValueCollection value)
		{
			this._del_set_HttpRequest_form(target, value);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000035A3 File Offset: 0x000017A3
		public NameValueCollection GetHttpRequestQueryStringField(HttpRequest target)
		{
			return this._del_get_HttpRequest_queryString(target);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000035B1 File Offset: 0x000017B1
		public void SetHttpRequestQueryStringField(HttpRequest target, NameValueCollection value)
		{
			this._del_set_HttpRequest_queryString(target, value);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000035C0 File Offset: 0x000017C0
		public NameValueCollection NewHttpValueCollection()
		{
			return this._del_HttpValueCollection_ctor();
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000035CD File Offset: 0x000017CD
		private GranularValidationReflectionUtil()
		{
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000035D8 File Offset: 0x000017D8
		private static GranularValidationReflectionUtil GetInstance()
		{
			GranularValidationReflectionUtil granularValidationReflectionUtil;
			try
			{
				if (DynamicValidationShimReflectionUtil.Instance != null)
				{
					granularValidationReflectionUtil = null;
				}
				else
				{
					GranularValidationReflectionUtil granularValidationReflectionUtil2 = new GranularValidationReflectionUtil();
					Type typeFromHandle = typeof(NameObjectCollectionBase);
					string text = "_entriesArray";
					bool flag = false;
					Type typeFromHandle2 = typeof(ArrayList);
					FieldInfo fieldInfo = CommonReflectionUtil.FindField(typeFromHandle, text, flag, typeFromHandle2);
					granularValidationReflectionUtil2._del_get_NameObjectCollectionBase_entriesArray = GranularValidationReflectionUtil.MakeFieldGetterFunc<NameObjectCollectionBase, ArrayList>(fieldInfo);
					granularValidationReflectionUtil2._del_set_NameObjectCollectionBase_entriesArray = GranularValidationReflectionUtil.MakeFieldSetterFunc<NameObjectCollectionBase, ArrayList>(fieldInfo);
					Type typeFromHandle3 = typeof(NameObjectCollectionBase);
					string text2 = "_entriesTable";
					bool flag2 = false;
					Type typeFromHandle4 = typeof(Hashtable);
					FieldInfo fieldInfo2 = CommonReflectionUtil.FindField(typeFromHandle3, text2, flag2, typeFromHandle4);
					granularValidationReflectionUtil2._del_get_NameObjectCollectionBase_entriesTable = GranularValidationReflectionUtil.MakeFieldGetterFunc<NameObjectCollectionBase, Hashtable>(fieldInfo2);
					granularValidationReflectionUtil2._del_set_NameObjectCollectionBase_entriesTable = GranularValidationReflectionUtil.MakeFieldSetterFunc<NameObjectCollectionBase, Hashtable>(fieldInfo2);
					Type type = CommonAssemblies.System.GetType("System.Collections.Specialized.NameObjectCollectionBase+NameObjectEntry");
					Type type2 = type;
					string text3 = "Key";
					bool flag3 = false;
					Type typeFromHandle5 = typeof(string);
					FieldInfo fieldInfo3 = CommonReflectionUtil.FindField(type2, text3, flag3, typeFromHandle5);
					granularValidationReflectionUtil2._del_get_NameObjectEntry_Key = GranularValidationReflectionUtil.MakeFieldGetterFunc<string>(type, fieldInfo3);
					Type type3 = type;
					string text4 = "Value";
					bool flag4 = false;
					Type typeFromHandle6 = typeof(object);
					FieldInfo fieldInfo4 = CommonReflectionUtil.FindField(type3, text4, flag4, typeFromHandle6);
					granularValidationReflectionUtil2._del_get_NameObjectEntry_Value = GranularValidationReflectionUtil.MakeFieldGetterFunc<object>(type, fieldInfo4);
					granularValidationReflectionUtil2._del_set_NameObjectEntry_Value = GranularValidationReflectionUtil.MakeFieldSetterFunc(type, fieldInfo4);
					Type typeFromHandle7 = typeof(HttpRequest);
					string text5 = "ValidateString";
					bool flag5 = false;
					Type[] array = new Type[]
					{
						typeof(string),
						typeof(string),
						typeof(RequestValidationSource)
					};
					Type typeFromHandle8 = typeof(void);
					MethodInfo methodInfo = CommonReflectionUtil.FindMethod(typeFromHandle7, text5, flag5, array, typeFromHandle8);
					granularValidationReflectionUtil2._del_validateStringCallback = CommonReflectionUtil.MakeFastCreateDelegate<HttpRequest, ValidateStringCallback>(methodInfo);
					Type type4 = CommonAssemblies.SystemWeb.GetType("System.Web.HttpValueCollection");
					granularValidationReflectionUtil2._del_HttpValueCollection_ctor = CommonReflectionUtil.MakeFastNewObject<Func<NameValueCollection>>(type4);
					Type typeFromHandle9 = typeof(HttpRequest);
					string text6 = "_form";
					bool flag6 = false;
					Type type5 = type4;
					FieldInfo fieldInfo5 = CommonReflectionUtil.FindField(typeFromHandle9, text6, flag6, type5);
					granularValidationReflectionUtil2._del_get_HttpRequest_form = GranularValidationReflectionUtil.MakeFieldGetterFunc<HttpRequest, NameValueCollection>(fieldInfo5);
					granularValidationReflectionUtil2._del_set_HttpRequest_form = GranularValidationReflectionUtil.MakeFieldSetterFunc(typeof(HttpRequest), fieldInfo5);
					Type typeFromHandle10 = typeof(HttpRequest);
					string text7 = "_queryString";
					bool flag7 = false;
					Type type6 = type4;
					FieldInfo fieldInfo6 = CommonReflectionUtil.FindField(typeFromHandle10, text7, flag7, type6);
					granularValidationReflectionUtil2._del_get_HttpRequest_queryString = GranularValidationReflectionUtil.MakeFieldGetterFunc<HttpRequest, NameValueCollection>(fieldInfo6);
					granularValidationReflectionUtil2._del_set_HttpRequest_queryString = GranularValidationReflectionUtil.MakeFieldSetterFunc(typeof(HttpRequest), fieldInfo6);
					Type type7 = CommonAssemblies.SystemWeb.GetType("System.Web.Util.SimpleBitVector32");
					Type typeFromHandle11 = typeof(HttpRequest);
					string text8 = "_flags";
					bool flag8 = false;
					Type type8 = type7;
					FieldInfo fieldInfo7 = CommonReflectionUtil.FindField(typeFromHandle11, text8, flag8, type8);
					Type type9 = type7;
					string text9 = "get_Item";
					bool flag9 = false;
					Type[] array2 = new Type[] { typeof(int) };
					Type typeFromHandle12 = typeof(bool);
					MethodInfo methodInfo2 = CommonReflectionUtil.FindMethod(type9, text9, flag9, array2, typeFromHandle12);
					Type type10 = type7;
					string text10 = "set_Item";
					bool flag10 = false;
					Type[] array3 = new Type[]
					{
						typeof(int),
						typeof(bool)
					};
					Type typeFromHandle13 = typeof(void);
					MethodInfo methodInfo3 = CommonReflectionUtil.FindMethod(type10, text10, flag10, array3, typeFromHandle13);
					GranularValidationReflectionUtil.MakeRequestValidationFlagsAccessors(fieldInfo7, methodInfo2, methodInfo3, out granularValidationReflectionUtil2._del_BitVector32_get_Item, out granularValidationReflectionUtil2._del_BitVector32_set_Item);
					granularValidationReflectionUtil = granularValidationReflectionUtil2;
				}
			}
			catch
			{
				granularValidationReflectionUtil = null;
			}
			return granularValidationReflectionUtil;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003954 File Offset: 0x00001B54
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		private static Func<TTarget, TFieldType> MakeFieldGetterFunc<TTarget, TFieldType>(FieldInfo fieldInfo)
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(TTarget));
			MemberExpression memberExpression = Expression.Field(parameterExpression, fieldInfo);
			Expression<Func<TTarget, TFieldType>> expression = Expression.Lambda<Func<TTarget, TFieldType>>(memberExpression, new ParameterExpression[] { parameterExpression });
			return expression.Compile();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003994 File Offset: 0x00001B94
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		private static Func<object, TFieldType> MakeFieldGetterFunc<TFieldType>(Type targetType, FieldInfo fieldInfo)
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(object));
			UnaryExpression unaryExpression = Expression.Convert(parameterExpression, targetType);
			MemberExpression memberExpression = Expression.Field(unaryExpression, fieldInfo);
			Expression<Func<object, TFieldType>> expression = Expression.Lambda<Func<object, TFieldType>>(memberExpression, new ParameterExpression[] { parameterExpression });
			return expression.Compile();
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000039E0 File Offset: 0x00001BE0
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		private static Action<TTarget, TFieldType> MakeFieldSetterFunc<TTarget, TFieldType>(FieldInfo fieldInfo)
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(TTarget));
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(TFieldType));
			MemberExpression memberExpression = Expression.Field(parameterExpression, fieldInfo);
			BinaryExpression binaryExpression = Expression.Assign(memberExpression, parameterExpression2);
			Expression<Action<TTarget, TFieldType>> expression = Expression.Lambda<Action<TTarget, TFieldType>>(binaryExpression, new ParameterExpression[] { parameterExpression, parameterExpression2 });
			return expression.Compile();
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003A40 File Offset: 0x00001C40
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		private static Action<object, object> MakeFieldSetterFunc(Type targetType, FieldInfo fieldInfo)
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(object));
			UnaryExpression unaryExpression = Expression.Convert(parameterExpression, targetType);
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(object));
			UnaryExpression unaryExpression2 = Expression.Convert(parameterExpression2, fieldInfo.FieldType);
			MemberExpression memberExpression = Expression.Field(unaryExpression, fieldInfo);
			BinaryExpression binaryExpression = Expression.Assign(memberExpression, unaryExpression2);
			Expression<Action<object, object>> expression = Expression.Lambda<Action<object, object>>(binaryExpression, new ParameterExpression[] { parameterExpression, parameterExpression2 });
			return expression.Compile();
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003ABC File Offset: 0x00001CBC
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		private static void MakeRequestValidationFlagsAccessors(FieldInfo flagsFieldInfo, MethodInfo itemGetter, MethodInfo itemSetter, out Func<HttpRequest, int, bool> delGetter, out Action<HttpRequest, int, bool> delSetter)
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(HttpRequest));
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(int));
			ParameterExpression parameterExpression3 = Expression.Parameter(typeof(bool));
			MemberExpression memberExpression = Expression.Field(parameterExpression, flagsFieldInfo);
			MethodCallExpression methodCallExpression = Expression.Call(memberExpression, itemGetter, new Expression[] { parameterExpression2 });
			Expression<Func<HttpRequest, int, bool>> expression = Expression.Lambda<Func<HttpRequest, int, bool>>(methodCallExpression, new ParameterExpression[] { parameterExpression, parameterExpression2 });
			delGetter = expression.Compile();
			MethodCallExpression methodCallExpression2 = Expression.Call(memberExpression, itemSetter, parameterExpression2, parameterExpression3);
			Expression<Action<HttpRequest, int, bool>> expression2 = Expression.Lambda<Action<HttpRequest, int, bool>>(methodCallExpression2, new ParameterExpression[] { parameterExpression, parameterExpression2, parameterExpression3 });
			delSetter = expression2.Compile();
		}

		// Token: 0x04000032 RID: 50
		private Func<NameObjectCollectionBase, ArrayList> _del_get_NameObjectCollectionBase_entriesArray;

		// Token: 0x04000033 RID: 51
		private Action<NameObjectCollectionBase, ArrayList> _del_set_NameObjectCollectionBase_entriesArray;

		// Token: 0x04000034 RID: 52
		private Func<NameObjectCollectionBase, Hashtable> _del_get_NameObjectCollectionBase_entriesTable;

		// Token: 0x04000035 RID: 53
		private Action<NameObjectCollectionBase, Hashtable> _del_set_NameObjectCollectionBase_entriesTable;

		// Token: 0x04000036 RID: 54
		private Func<object, string> _del_get_NameObjectEntry_Key;

		// Token: 0x04000037 RID: 55
		private Func<object, object> _del_get_NameObjectEntry_Value;

		// Token: 0x04000038 RID: 56
		private Action<object, object> _del_set_NameObjectEntry_Value;

		// Token: 0x04000039 RID: 57
		private Func<HttpRequest, ValidateStringCallback> _del_validateStringCallback;

		// Token: 0x0400003A RID: 58
		private Func<HttpRequest, int, bool> _del_BitVector32_get_Item;

		// Token: 0x0400003B RID: 59
		private Action<HttpRequest, int, bool> _del_BitVector32_set_Item;

		// Token: 0x0400003C RID: 60
		private Func<HttpRequest, NameValueCollection> _del_get_HttpRequest_form;

		// Token: 0x0400003D RID: 61
		private Action<object, object> _del_set_HttpRequest_form;

		// Token: 0x0400003E RID: 62
		private Func<HttpRequest, NameValueCollection> _del_get_HttpRequest_queryString;

		// Token: 0x0400003F RID: 63
		private Action<object, object> _del_set_HttpRequest_queryString;

		// Token: 0x04000040 RID: 64
		private Func<NameValueCollection> _del_HttpValueCollection_ctor;

		// Token: 0x04000041 RID: 65
		public static readonly GranularValidationReflectionUtil Instance = GranularValidationReflectionUtil.GetInstance();
	}
}
