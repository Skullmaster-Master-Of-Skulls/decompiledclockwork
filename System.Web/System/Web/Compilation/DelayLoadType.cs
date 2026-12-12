using System;
using System.Globalization;
using System.Reflection;

namespace System.Web.Compilation
{
	// Token: 0x02000837 RID: 2103
	internal class DelayLoadType : Type
	{
		// Token: 0x06006448 RID: 25672 RVA: 0x0015FF31 File Offset: 0x0015E131
		public DelayLoadType(string assemblyName, string typeName)
		{
			this._assemblyName = assemblyName;
			this._typeName = typeName;
		}

		// Token: 0x17001C3F RID: 7231
		// (get) Token: 0x06006449 RID: 25673 RVA: 0x00143F04 File Offset: 0x00142104
		internal static bool Enabled
		{
			get
			{
				return BuildManagerHost.InClientBuildManager;
			}
		}

		// Token: 0x17001C40 RID: 7232
		// (get) Token: 0x0600644A RID: 25674 RVA: 0x0015FF48 File Offset: 0x0015E148
		public Type Type
		{
			get
			{
				if (this._type == null)
				{
					Assembly assembly = Assembly.Load(this._assemblyName);
					this._type = assembly.GetType(this._typeName);
				}
				return this._type;
			}
		}

		// Token: 0x17001C41 RID: 7233
		// (get) Token: 0x0600644B RID: 25675 RVA: 0x0015FF87 File Offset: 0x0015E187
		public string AssemblyName
		{
			get
			{
				return this._assemblyName;
			}
		}

		// Token: 0x17001C42 RID: 7234
		// (get) Token: 0x0600644C RID: 25676 RVA: 0x0015FF8F File Offset: 0x0015E18F
		public string TypeName
		{
			get
			{
				return this._typeName;
			}
		}

		// Token: 0x17001C43 RID: 7235
		// (get) Token: 0x0600644D RID: 25677 RVA: 0x0015FF97 File Offset: 0x0015E197
		public override Assembly Assembly
		{
			get
			{
				return this.Type.Assembly;
			}
		}

		// Token: 0x17001C44 RID: 7236
		// (get) Token: 0x0600644E RID: 25678 RVA: 0x0015FFA4 File Offset: 0x0015E1A4
		public override string AssemblyQualifiedName
		{
			get
			{
				return this.Type.AssemblyQualifiedName;
			}
		}

		// Token: 0x17001C45 RID: 7237
		// (get) Token: 0x0600644F RID: 25679 RVA: 0x0015FFB1 File Offset: 0x0015E1B1
		public override Type BaseType
		{
			get
			{
				return this.Type.BaseType;
			}
		}

		// Token: 0x17001C46 RID: 7238
		// (get) Token: 0x06006450 RID: 25680 RVA: 0x0015FFBE File Offset: 0x0015E1BE
		public override string FullName
		{
			get
			{
				return this.Type.FullName;
			}
		}

		// Token: 0x17001C47 RID: 7239
		// (get) Token: 0x06006451 RID: 25681 RVA: 0x0015FFCB File Offset: 0x0015E1CB
		public override Guid GUID
		{
			get
			{
				return this.Type.GUID;
			}
		}

		// Token: 0x06006452 RID: 25682 RVA: 0x0015FFD8 File Offset: 0x0015E1D8
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			return this.Type.Attributes;
		}

		// Token: 0x06006453 RID: 25683 RVA: 0x0015FFE5 File Offset: 0x0015E1E5
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return this.Type.GetConstructor(bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x06006454 RID: 25684 RVA: 0x0015FFF9 File Offset: 0x0015E1F9
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			return this.Type.GetConstructors(bindingAttr);
		}

		// Token: 0x06006455 RID: 25685 RVA: 0x00160007 File Offset: 0x0015E207
		public override Type GetElementType()
		{
			return this.Type.GetElementType();
		}

		// Token: 0x06006456 RID: 25686 RVA: 0x00160014 File Offset: 0x0015E214
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			return this.Type.GetEvent(name, bindingAttr);
		}

		// Token: 0x06006457 RID: 25687 RVA: 0x00160023 File Offset: 0x0015E223
		public override EventInfo[] GetEvents(BindingFlags bindingAttr)
		{
			return this.Type.GetEvents(bindingAttr);
		}

		// Token: 0x06006458 RID: 25688 RVA: 0x00160031 File Offset: 0x0015E231
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			return this.Type.GetField(name, bindingAttr);
		}

		// Token: 0x06006459 RID: 25689 RVA: 0x00160040 File Offset: 0x0015E240
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			return this.Type.GetFields(bindingAttr);
		}

		// Token: 0x0600645A RID: 25690 RVA: 0x0016004E File Offset: 0x0015E24E
		public override Type GetInterface(string name, bool ignoreCase)
		{
			return this.Type.GetInterface(name, ignoreCase);
		}

		// Token: 0x0600645B RID: 25691 RVA: 0x0016005D File Offset: 0x0015E25D
		public override Type[] GetInterfaces()
		{
			return this.Type.GetInterfaces();
		}

		// Token: 0x0600645C RID: 25692 RVA: 0x0016006A File Offset: 0x0015E26A
		public override MemberInfo[] GetMembers(BindingFlags bindingAttr)
		{
			return this.Type.GetMembers(bindingAttr);
		}

		// Token: 0x0600645D RID: 25693 RVA: 0x00160078 File Offset: 0x0015E278
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return this.Type.GetMethod(name, bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x0600645E RID: 25694 RVA: 0x0016008E File Offset: 0x0015E28E
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			return this.Type.GetMethods(bindingAttr);
		}

		// Token: 0x0600645F RID: 25695 RVA: 0x0016009C File Offset: 0x0015E29C
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			return this.Type.GetNestedType(name, bindingAttr);
		}

		// Token: 0x06006460 RID: 25696 RVA: 0x001600AB File Offset: 0x0015E2AB
		public override Type[] GetNestedTypes(BindingFlags bindingAttr)
		{
			return this.Type.GetNestedTypes(bindingAttr);
		}

		// Token: 0x06006461 RID: 25697 RVA: 0x001600B9 File Offset: 0x0015E2B9
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			return this.Type.GetProperties(bindingAttr);
		}

		// Token: 0x06006462 RID: 25698 RVA: 0x001600C7 File Offset: 0x0015E2C7
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			return this.Type.GetProperty(name, bindingAttr, binder, returnType, types, modifiers);
		}

		// Token: 0x06006463 RID: 25699 RVA: 0x001600DD File Offset: 0x0015E2DD
		protected override bool HasElementTypeImpl()
		{
			return this.Type.HasElementType;
		}

		// Token: 0x06006464 RID: 25700 RVA: 0x001600EC File Offset: 0x0015E2EC
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			return this.Type.InvokeMember(name, invokeAttr, binder, target, args, modifiers, culture, namedParameters);
		}

		// Token: 0x06006465 RID: 25701 RVA: 0x00160111 File Offset: 0x0015E311
		protected override bool IsArrayImpl()
		{
			return this.Type.IsArray;
		}

		// Token: 0x06006466 RID: 25702 RVA: 0x0016011E File Offset: 0x0015E31E
		protected override bool IsByRefImpl()
		{
			return this.Type.IsByRef;
		}

		// Token: 0x06006467 RID: 25703 RVA: 0x0016012B File Offset: 0x0015E32B
		protected override bool IsCOMObjectImpl()
		{
			return this.Type.IsCOMObject;
		}

		// Token: 0x06006468 RID: 25704 RVA: 0x00160138 File Offset: 0x0015E338
		protected override bool IsPointerImpl()
		{
			return this.Type.IsPointer;
		}

		// Token: 0x06006469 RID: 25705 RVA: 0x00160145 File Offset: 0x0015E345
		protected override bool IsPrimitiveImpl()
		{
			return this.Type.IsPrimitive;
		}

		// Token: 0x17001C48 RID: 7240
		// (get) Token: 0x0600646A RID: 25706 RVA: 0x00160152 File Offset: 0x0015E352
		public override Module Module
		{
			get
			{
				return this.Type.Module;
			}
		}

		// Token: 0x17001C49 RID: 7241
		// (get) Token: 0x0600646B RID: 25707 RVA: 0x0016015F File Offset: 0x0015E35F
		public override string Namespace
		{
			get
			{
				return this.Type.Namespace;
			}
		}

		// Token: 0x17001C4A RID: 7242
		// (get) Token: 0x0600646C RID: 25708 RVA: 0x0016016C File Offset: 0x0015E36C
		public override Type UnderlyingSystemType
		{
			get
			{
				return this.Type.UnderlyingSystemType;
			}
		}

		// Token: 0x0600646D RID: 25709 RVA: 0x00160179 File Offset: 0x0015E379
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this.Type.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x0600646E RID: 25710 RVA: 0x00160188 File Offset: 0x0015E388
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this.Type.GetCustomAttributes(inherit);
		}

		// Token: 0x0600646F RID: 25711 RVA: 0x00160196 File Offset: 0x0015E396
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this.Type.IsDefined(attributeType, inherit);
		}

		// Token: 0x17001C4B RID: 7243
		// (get) Token: 0x06006470 RID: 25712 RVA: 0x001601A5 File Offset: 0x0015E3A5
		public override string Name
		{
			get
			{
				return this.Type.Name;
			}
		}

		// Token: 0x040033DA RID: 13274
		private Type _type;

		// Token: 0x040033DB RID: 13275
		private string _assemblyName;

		// Token: 0x040033DC RID: 13276
		private string _typeName;
	}
}
