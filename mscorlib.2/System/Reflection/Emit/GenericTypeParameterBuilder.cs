using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	/// <summary>Defines and creates generic type parameters for dynamically defined generic types and methods. This class cannot be inherited.</summary>
	// Token: 0x02000638 RID: 1592
	[ComVisible(true)]
	public sealed class GenericTypeParameterBuilder : TypeInfo
	{
		/// <summary>Throws a <see cref="T:System.NotSupportedException" /> exception in all cases.</summary>
		/// <param name="typeInfo">The object to test.</param>
		/// <returns>Throws a <see cref="T:System.NotSupportedException" /> exception in all cases.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D06 RID: 19718 RVA: 0x00116A69 File Offset: 0x00114C69
		public override bool IsAssignableFrom(TypeInfo typeInfo)
		{
			return !(typeInfo == null) && this.IsAssignableFrom(typeInfo.AsType());
		}

		// Token: 0x06004D07 RID: 19719 RVA: 0x00116A82 File Offset: 0x00114C82
		internal GenericTypeParameterBuilder(TypeBuilder type)
		{
			this.m_type = type;
		}

		/// <summary>Returns a string representation of the current generic type parameter.</summary>
		/// <returns>A string that contains the name of the generic type parameter.</returns>
		// Token: 0x06004D08 RID: 19720 RVA: 0x00116A91 File Offset: 0x00114C91
		public override string ToString()
		{
			return this.m_type.Name;
		}

		/// <summary>Tests whether the given object is an instance of <see langword="EventToken" /> and is equal to the current instance.</summary>
		/// <param name="o">The object to be compared with the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="o" /> is an instance of <see langword="EventToken" /> and equals the current instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004D09 RID: 19721 RVA: 0x00116AA0 File Offset: 0x00114CA0
		public override bool Equals(object o)
		{
			GenericTypeParameterBuilder genericTypeParameterBuilder = o as GenericTypeParameterBuilder;
			return !(genericTypeParameterBuilder == null) && genericTypeParameterBuilder.m_type == this.m_type;
		}

		/// <summary>Returns a 32-bit integer hash code for the current instance.</summary>
		/// <returns>A 32-bit integer hash code.</returns>
		// Token: 0x06004D0A RID: 19722 RVA: 0x00116ACD File Offset: 0x00114CCD
		public override int GetHashCode()
		{
			return this.m_type.GetHashCode();
		}

		/// <summary>Gets the generic type definition or generic method definition to which the generic type parameter belongs.</summary>
		/// <returns>If the type parameter belongs to a generic type, a <see cref="T:System.Type" /> object representing that generic type; if the type parameter belongs to a generic method, a <see cref="T:System.Type" /> object representing that type that declared that generic method.</returns>
		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x06004D0B RID: 19723 RVA: 0x00116ADA File Offset: 0x00114CDA
		public override Type DeclaringType
		{
			get
			{
				return this.m_type.DeclaringType;
			}
		}

		/// <summary>Gets the <see cref="T:System.Type" /> object that was used to obtain the <see cref="T:System.Reflection.Emit.GenericTypeParameterBuilder" />.</summary>
		/// <returns>The <see cref="T:System.Type" /> object that was used to obtain the <see cref="T:System.Reflection.Emit.GenericTypeParameterBuilder" />.</returns>
		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x06004D0C RID: 19724 RVA: 0x00116AE7 File Offset: 0x00114CE7
		public override Type ReflectedType
		{
			get
			{
				return this.m_type.ReflectedType;
			}
		}

		/// <summary>Gets the name of the generic type parameter.</summary>
		/// <returns>The name of the generic type parameter.</returns>
		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06004D0D RID: 19725 RVA: 0x00116AF4 File Offset: 0x00114CF4
		public override string Name
		{
			get
			{
				return this.m_type.Name;
			}
		}

		/// <summary>Gets the dynamic module that contains the generic type parameter.</summary>
		/// <returns>A <see cref="T:System.Reflection.Module" /> object that represents the dynamic module that contains the generic type parameter.</returns>
		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06004D0E RID: 19726 RVA: 0x00116B01 File Offset: 0x00114D01
		public override Module Module
		{
			get
			{
				return this.m_type.Module;
			}
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06004D0F RID: 19727 RVA: 0x00116B0E File Offset: 0x00114D0E
		internal int MetadataTokenInternal
		{
			get
			{
				return this.m_type.MetadataTokenInternal;
			}
		}

		/// <summary>Returns a <see cref="T:System.Type" /> object that represents a pointer to the current generic type parameter.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents a pointer to the current generic type parameter.</returns>
		// Token: 0x06004D10 RID: 19728 RVA: 0x00116B1B File Offset: 0x00114D1B
		public override Type MakePointerType()
		{
			return SymbolType.FormCompoundType("*".ToCharArray(), this, 0);
		}

		/// <summary>Returns a <see cref="T:System.Type" /> object that represents the current generic type parameter when passed as a reference parameter.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents the current generic type parameter when passed as a reference parameter.</returns>
		// Token: 0x06004D11 RID: 19729 RVA: 0x00116B2E File Offset: 0x00114D2E
		public override Type MakeByRefType()
		{
			return SymbolType.FormCompoundType("&".ToCharArray(), this, 0);
		}

		/// <summary>Returns the type of a one-dimensional array whose element type is the generic type parameter.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents the type of a one-dimensional array whose element type is the generic type parameter.</returns>
		// Token: 0x06004D12 RID: 19730 RVA: 0x00116B41 File Offset: 0x00114D41
		public override Type MakeArrayType()
		{
			return SymbolType.FormCompoundType("[]".ToCharArray(), this, 0);
		}

		/// <summary>Returns the type of an array whose element type is the generic type parameter, with the specified number of dimensions.</summary>
		/// <param name="rank">The number of dimensions for the array.</param>
		/// <returns>A <see cref="T:System.Type" /> object that represents the type of an array whose element type is the generic type parameter, with the specified number of dimensions.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="rank" /> is not a valid number of dimensions. For example, its value is less than 1.</exception>
		// Token: 0x06004D13 RID: 19731 RVA: 0x00116B54 File Offset: 0x00114D54
		public override Type MakeArrayType(int rank)
		{
			if (rank <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			string text = "";
			if (rank == 1)
			{
				text = "*";
			}
			else
			{
				for (int i = 1; i < rank; i++)
				{
					text += ",";
				}
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "[{0}]", text);
			return SymbolType.FormCompoundType(text2.ToCharArray(), this, 0) as SymbolType;
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x06004D14 RID: 19732 RVA: 0x00116BBA File Offset: 0x00114DBA
		public override Guid GUID
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="name">Not supported.</param>
		/// <param name="invokeAttr">Not supported.</param>
		/// <param name="binder">Not supported.</param>
		/// <param name="target">Not supported.</param>
		/// <param name="args">Not supported.</param>
		/// <param name="modifiers">Not supported.</param>
		/// <param name="culture">Not supported.</param>
		/// <param name="namedParameters">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D15 RID: 19733 RVA: 0x00116BC1 File Offset: 0x00114DC1
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			throw new NotSupportedException();
		}

		/// <summary>Gets an <see cref="T:System.Reflection.Assembly" /> object representing the dynamic assembly that contains the generic type definition the current type parameter belongs to.</summary>
		/// <returns>An <see cref="T:System.Reflection.Assembly" /> object representing the dynamic assembly that contains the generic type definition the current type parameter belongs to.</returns>
		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06004D16 RID: 19734 RVA: 0x00116BC8 File Offset: 0x00114DC8
		public override Assembly Assembly
		{
			get
			{
				return this.m_type.Assembly;
			}
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x06004D17 RID: 19735 RVA: 0x00116BD5 File Offset: 0x00114DD5
		public override RuntimeTypeHandle TypeHandle
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Gets <see langword="null" /> in all cases.</summary>
		/// <returns>A null reference (<see langword="Nothing" /> in Visual Basic) in all cases.</returns>
		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x06004D18 RID: 19736 RVA: 0x00116BDC File Offset: 0x00114DDC
		public override string FullName
		{
			get
			{
				return null;
			}
		}

		/// <summary>Gets <see langword="null" /> in all cases.</summary>
		/// <returns>A null reference (<see langword="Nothing" /> in Visual Basic) in all cases.</returns>
		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x06004D19 RID: 19737 RVA: 0x00116BDF File Offset: 0x00114DDF
		public override string Namespace
		{
			get
			{
				return null;
			}
		}

		/// <summary>Gets <see langword="null" /> in all cases.</summary>
		/// <returns>A null reference (<see langword="Nothing" /> in Visual Basic) in all cases.</returns>
		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06004D1A RID: 19738 RVA: 0x00116BE2 File Offset: 0x00114DE2
		public override string AssemblyQualifiedName
		{
			get
			{
				return null;
			}
		}

		/// <summary>Gets the base type constraint of the current generic type parameter.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents the base type constraint of the generic type parameter, or <see langword="null" /> if the type parameter has no base type constraint.</returns>
		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06004D1B RID: 19739 RVA: 0x00116BE5 File Offset: 0x00114DE5
		public override Type BaseType
		{
			get
			{
				return this.m_type.BaseType;
			}
		}

		// Token: 0x06004D1C RID: 19740 RVA: 0x00116BF2 File Offset: 0x00114DF2
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D1D RID: 19741 RVA: 0x00116BF9 File Offset: 0x00114DF9
		[ComVisible(true)]
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004D1E RID: 19742 RVA: 0x00116C00 File Offset: 0x00114E00
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D1F RID: 19743 RVA: 0x00116C07 File Offset: 0x00114E07
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="name">Not supported.</param>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D20 RID: 19744 RVA: 0x00116C0E File Offset: 0x00114E0E
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D21 RID: 19745 RVA: 0x00116C15 File Offset: 0x00114E15
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="name">The name of the interface.</param>
		/// <param name="ignoreCase">
		///   <see langword="true" /> to search without regard for case; <see langword="false" /> to make a case-sensitive search.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D22 RID: 19746 RVA: 0x00116C1C File Offset: 0x00114E1C
		public override Type GetInterface(string name, bool ignoreCase)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D23 RID: 19747 RVA: 0x00116C23 File Offset: 0x00114E23
		public override Type[] GetInterfaces()
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="name">Not supported.</param>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D24 RID: 19748 RVA: 0x00116C2A File Offset: 0x00114E2A
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D25 RID: 19749 RVA: 0x00116C31 File Offset: 0x00114E31
		public override EventInfo[] GetEvents()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004D26 RID: 19750 RVA: 0x00116C38 File Offset: 0x00114E38
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D27 RID: 19751 RVA: 0x00116C3F File Offset: 0x00114E3F
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D28 RID: 19752 RVA: 0x00116C46 File Offset: 0x00114E46
		public override Type[] GetNestedTypes(BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="name">Not supported.</param>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D29 RID: 19753 RVA: 0x00116C4D File Offset: 0x00114E4D
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="name">Not supported.</param>
		/// <param name="type">Not supported.</param>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D2A RID: 19754 RVA: 0x00116C54 File Offset: 0x00114E54
		public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="interfaceType">A <see cref="T:System.Type" /> object that represents the interface type for which the mapping is to be retrieved.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D2B RID: 19755 RVA: 0x00116C5B File Offset: 0x00114E5B
		[ComVisible(true)]
		public override InterfaceMapping GetInterfaceMap(Type interfaceType)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D2C RID: 19756 RVA: 0x00116C62 File Offset: 0x00114E62
		public override EventInfo[] GetEvents(BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D2D RID: 19757 RVA: 0x00116C69 File Offset: 0x00114E69
		public override MemberInfo[] GetMembers(BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004D2E RID: 19758 RVA: 0x00116C70 File Offset: 0x00114E70
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			return TypeAttributes.Public;
		}

		// Token: 0x06004D2F RID: 19759 RVA: 0x00116C73 File Offset: 0x00114E73
		protected override bool IsArrayImpl()
		{
			return false;
		}

		// Token: 0x06004D30 RID: 19760 RVA: 0x00116C76 File Offset: 0x00114E76
		protected override bool IsByRefImpl()
		{
			return false;
		}

		// Token: 0x06004D31 RID: 19761 RVA: 0x00116C79 File Offset: 0x00114E79
		protected override bool IsPointerImpl()
		{
			return false;
		}

		// Token: 0x06004D32 RID: 19762 RVA: 0x00116C7C File Offset: 0x00114E7C
		protected override bool IsPrimitiveImpl()
		{
			return false;
		}

		// Token: 0x06004D33 RID: 19763 RVA: 0x00116C7F File Offset: 0x00114E7F
		protected override bool IsCOMObjectImpl()
		{
			return false;
		}

		/// <summary>Throws a <see cref="T:System.NotSupportedException" /> in all cases.</summary>
		/// <returns>The type referred to by the current array type, pointer type, or <see langword="ByRef" /> type; or <see langword="null" /> if the current type is not an array type, is not a pointer type, and is not passed by reference.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D34 RID: 19764 RVA: 0x00116C82 File Offset: 0x00114E82
		public override Type GetElementType()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004D35 RID: 19765 RVA: 0x00116C89 File Offset: 0x00114E89
		protected override bool HasElementTypeImpl()
		{
			return false;
		}

		/// <summary>Gets the current generic type parameter.</summary>
		/// <returns>The current <see cref="T:System.Reflection.Emit.GenericTypeParameterBuilder" /> object.</returns>
		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06004D36 RID: 19766 RVA: 0x00116C8C File Offset: 0x00114E8C
		public override Type UnderlyingSystemType
		{
			get
			{
				return this;
			}
		}

		/// <summary>Not valid for generic type parameters.</summary>
		/// <returns>Not valid for generic type parameters.</returns>
		/// <exception cref="T:System.InvalidOperationException">In all cases.</exception>
		// Token: 0x06004D37 RID: 19767 RVA: 0x00116C8F File Offset: 0x00114E8F
		public override Type[] GetGenericArguments()
		{
			throw new InvalidOperationException();
		}

		/// <summary>Gets <see langword="false" /> in all cases.</summary>
		/// <returns>
		///   <see langword="false" /> in all cases.</returns>
		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06004D38 RID: 19768 RVA: 0x00116C96 File Offset: 0x00114E96
		public override bool IsGenericTypeDefinition
		{
			get
			{
				return false;
			}
		}

		/// <summary>Returns <see langword="false" /> in all cases.</summary>
		/// <returns>
		///   <see langword="false" /> in all cases.</returns>
		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06004D39 RID: 19769 RVA: 0x00116C99 File Offset: 0x00114E99
		public override bool IsGenericType
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets <see langword="true" /> in all cases.</summary>
		/// <returns>
		///   <see langword="true" /> in all cases.</returns>
		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06004D3A RID: 19770 RVA: 0x00116C9C File Offset: 0x00114E9C
		public override bool IsGenericParameter
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets a value that indicates whether this object represents a constructed generic type.</summary>
		/// <returns>
		///   <see langword="true" /> if this object represents a constructed generic type; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x06004D3B RID: 19771 RVA: 0x00116C9F File Offset: 0x00114E9F
		public override bool IsConstructedGenericType
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the position of the type parameter in the type parameter list of the generic type or method that declared the parameter.</summary>
		/// <returns>The position of the type parameter in the type parameter list of the generic type or method that declared the parameter.</returns>
		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x06004D3C RID: 19772 RVA: 0x00116CA2 File Offset: 0x00114EA2
		public override int GenericParameterPosition
		{
			get
			{
				return this.m_type.GenericParameterPosition;
			}
		}

		/// <summary>Gets <see langword="true" /> in all cases.</summary>
		/// <returns>
		///   <see langword="true" /> in all cases.</returns>
		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x06004D3D RID: 19773 RVA: 0x00116CAF File Offset: 0x00114EAF
		public override bool ContainsGenericParameters
		{
			get
			{
				return this.m_type.ContainsGenericParameters;
			}
		}

		/// <summary>Gets a combination of <see cref="T:System.Reflection.GenericParameterAttributes" /> flags that describe the covariance and special constraints of the current generic type parameter.</summary>
		/// <returns>A bitwise combination of values that describes the covariance and special constraints of the current generic type parameter.</returns>
		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06004D3E RID: 19774 RVA: 0x00116CBC File Offset: 0x00114EBC
		public override GenericParameterAttributes GenericParameterAttributes
		{
			get
			{
				return this.m_type.GenericParameterAttributes;
			}
		}

		/// <summary>Gets a <see cref="T:System.Reflection.MethodInfo" /> that represents the declaring method, if the current <see cref="T:System.Reflection.Emit.GenericTypeParameterBuilder" /> represents a type parameter of a generic method.</summary>
		/// <returns>A <see cref="T:System.Reflection.MethodInfo" /> that represents the declaring method, if the current <see cref="T:System.Reflection.Emit.GenericTypeParameterBuilder" /> represents a type parameter of a generic method; otherwise, <see langword="null" />.</returns>
		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06004D3F RID: 19775 RVA: 0x00116CC9 File Offset: 0x00114EC9
		public override MethodBase DeclaringMethod
		{
			get
			{
				return this.m_type.DeclaringMethod;
			}
		}

		/// <summary>Not valid for generic type parameters.</summary>
		/// <returns>Not valid for generic type parameters.</returns>
		/// <exception cref="T:System.InvalidOperationException">In all cases.</exception>
		// Token: 0x06004D40 RID: 19776 RVA: 0x00116CD6 File Offset: 0x00114ED6
		public override Type GetGenericTypeDefinition()
		{
			throw new InvalidOperationException();
		}

		/// <summary>Not valid for incomplete generic type parameters.</summary>
		/// <param name="typeArguments">An array of type arguments.</param>
		/// <returns>This method is invalid for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.InvalidOperationException">In all cases.</exception>
		// Token: 0x06004D41 RID: 19777 RVA: 0x00116CDD File Offset: 0x00114EDD
		public override Type MakeGenericType(params Type[] typeArguments)
		{
			throw new InvalidOperationException(Environment.GetResourceString("Arg_NotGenericTypeDefinition"));
		}

		// Token: 0x06004D42 RID: 19778 RVA: 0x00116CEE File Offset: 0x00114EEE
		protected override bool IsValueTypeImpl()
		{
			return false;
		}

		/// <summary>Throws a <see cref="T:System.NotSupportedException" /> exception in all cases.</summary>
		/// <param name="c">The object to test.</param>
		/// <returns>Throws a <see cref="T:System.NotSupportedException" /> exception in all cases.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D43 RID: 19779 RVA: 0x00116CF1 File Offset: 0x00114EF1
		public override bool IsAssignableFrom(Type c)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="c">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D44 RID: 19780 RVA: 0x00116CF8 File Offset: 0x00114EF8
		[ComVisible(true)]
		public override bool IsSubclassOf(Type c)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the attributes.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D45 RID: 19781 RVA: 0x00116CFF File Offset: 0x00114EFF
		public override object[] GetCustomAttributes(bool inherit)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="attributeType">The type of attribute to search for. Only attributes that are assignable to this type are returned.</param>
		/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the attributes.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D46 RID: 19782 RVA: 0x00116D06 File Offset: 0x00114F06
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw new NotSupportedException();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="attributeType">Not supported.</param>
		/// <param name="inherit">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06004D47 RID: 19783 RVA: 0x00116D0D File Offset: 0x00114F0D
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw new NotSupportedException();
		}

		/// <summary>Sets a custom attribute using a specified custom attribute blob.</summary>
		/// <param name="con">The constructor for the custom attribute.</param>
		/// <param name="binaryAttribute">A byte blob representing the attribute.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="con" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="binaryAttribute" /> is a null reference.</exception>
		// Token: 0x06004D48 RID: 19784 RVA: 0x00116D14 File Offset: 0x00114F14
		public void SetCustomAttribute(ConstructorInfo con, byte[] binaryAttribute)
		{
			this.m_type.SetGenParamCustomAttribute(con, binaryAttribute);
		}

		/// <summary>Set a custom attribute using a custom attribute builder.</summary>
		/// <param name="customBuilder">An instance of a helper class that defines the custom attribute.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="customBuilder" /> is <see langword="null" />.</exception>
		// Token: 0x06004D49 RID: 19785 RVA: 0x00116D23 File Offset: 0x00114F23
		public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
		{
			this.m_type.SetGenParamCustomAttribute(customBuilder);
		}

		/// <summary>Sets the base type that a type must inherit in order to be substituted for the type parameter.</summary>
		/// <param name="baseTypeConstraint">The <see cref="T:System.Type" /> that must be inherited by any type that is to be substituted for the type parameter.</param>
		// Token: 0x06004D4A RID: 19786 RVA: 0x00116D31 File Offset: 0x00114F31
		public void SetBaseTypeConstraint(Type baseTypeConstraint)
		{
			this.m_type.CheckContext(new Type[] { baseTypeConstraint });
			this.m_type.SetParent(baseTypeConstraint);
		}

		/// <summary>Sets the interfaces a type must implement in order to be substituted for the type parameter.</summary>
		/// <param name="interfaceConstraints">An array of <see cref="T:System.Type" /> objects that represent the interfaces a type must implement in order to be substituted for the type parameter.</param>
		// Token: 0x06004D4B RID: 19787 RVA: 0x00116D54 File Offset: 0x00114F54
		[ComVisible(true)]
		public void SetInterfaceConstraints(params Type[] interfaceConstraints)
		{
			this.m_type.CheckContext(interfaceConstraints);
			this.m_type.SetInterfaces(interfaceConstraints);
		}

		/// <summary>Sets the variance characteristics and special constraints of the generic parameter, such as the parameterless constructor constraint.</summary>
		/// <param name="genericParameterAttributes">A bitwise combination of <see cref="T:System.Reflection.GenericParameterAttributes" /> values that represent the variance characteristics and special constraints of the generic type parameter.</param>
		// Token: 0x06004D4C RID: 19788 RVA: 0x00116D6E File Offset: 0x00114F6E
		public void SetGenericParameterAttributes(GenericParameterAttributes genericParameterAttributes)
		{
			this.m_type.SetGenParamAttributes(genericParameterAttributes);
		}

		// Token: 0x04002115 RID: 8469
		internal TypeBuilder m_type;
	}
}
