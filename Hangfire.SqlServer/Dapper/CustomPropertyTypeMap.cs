using System;
using System.Reflection;

namespace Dapper
{
	// Token: 0x0200003B RID: 59
	internal sealed class CustomPropertyTypeMap : SqlMapper.ITypeMap
	{
		// Token: 0x060001EE RID: 494 RVA: 0x00009CD8 File Offset: 0x00007ED8
		public CustomPropertyTypeMap(Type type, Func<Type, string, PropertyInfo> propertySelector)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (propertySelector == null)
			{
				throw new ArgumentNullException("propertySelector");
			}
			this._type = type;
			this._propertySelector = propertySelector;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00009D18 File Offset: 0x00007F18
		public ConstructorInfo FindConstructor(string[] names, Type[] types)
		{
			return this._type.GetConstructor(new Type[0]);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00009D2C File Offset: 0x00007F2C
		public ConstructorInfo FindExplicitConstructor()
		{
			return null;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00009D30 File Offset: 0x00007F30
		public SqlMapper.IMemberMap GetConstructorParameter(ConstructorInfo constructor, string columnName)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00009D38 File Offset: 0x00007F38
		public SqlMapper.IMemberMap GetMember(string columnName)
		{
			PropertyInfo propertyInfo = this._propertySelector(this._type, columnName);
			if (!(propertyInfo != null))
			{
				return null;
			}
			return new SimpleMemberMap(columnName, propertyInfo);
		}

		// Token: 0x040000C4 RID: 196
		private readonly Type _type;

		// Token: 0x040000C5 RID: 197
		private readonly Func<Type, string, PropertyInfo> _propertySelector;
	}
}
