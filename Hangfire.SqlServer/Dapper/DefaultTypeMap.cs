using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Dapper
{
	// Token: 0x0200003E RID: 62
	internal sealed class DefaultTypeMap : SqlMapper.ITypeMap
	{
		// Token: 0x06000202 RID: 514 RVA: 0x00009EF4 File Offset: 0x000080F4
		public DefaultTypeMap(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this._fields = DefaultTypeMap.GetSettableFields(type);
			this.Properties = DefaultTypeMap.GetSettableProps(type);
			this._type = type;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00009F34 File Offset: 0x00008134
		internal static MethodInfo GetPropertySetter(PropertyInfo propertyInfo, Type type)
		{
			if (propertyInfo.DeclaringType == type)
			{
				return propertyInfo.GetSetMethod(true);
			}
			return propertyInfo.DeclaringType.GetProperty(propertyInfo.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, Type.DefaultBinder, propertyInfo.PropertyType, (from p in propertyInfo.GetIndexParameters()
				select p.ParameterType).ToArray<Type>(), null).GetSetMethod(true);
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00009FB8 File Offset: 0x000081B8
		internal static List<PropertyInfo> GetSettableProps(Type t)
		{
			return (from p in t.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
				where DefaultTypeMap.GetPropertySetter(p, t) != null
				select p).ToList<PropertyInfo>();
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00009FFC File Offset: 0x000081FC
		internal static List<FieldInfo> GetSettableFields(Type t)
		{
			return t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).ToList<FieldInfo>();
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000A00C File Offset: 0x0000820C
		public ConstructorInfo FindConstructor(string[] names, Type[] types)
		{
			foreach (ConstructorInfo constructorInfo in this._type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).OrderBy<ConstructorInfo, int>(delegate(ConstructorInfo c)
			{
				if (c.IsPublic)
				{
					return 0;
				}
				if (!c.IsPrivate)
				{
					return 1;
				}
				return 2;
			}).ThenBy<ConstructorInfo, int>((ConstructorInfo c) => c.GetParameters().Length))
			{
				ParameterInfo[] parameters = constructorInfo.GetParameters();
				if (parameters.Length == 0)
				{
					return constructorInfo;
				}
				if (parameters.Length == types.Length)
				{
					int num = 0;
					while (num < parameters.Length && string.Equals(parameters[num].Name, names[num], StringComparison.OrdinalIgnoreCase))
					{
						if (!(types[num] == typeof(byte[])) || !(parameters[num].ParameterType.FullName == "System.Data.Linq.Binary"))
						{
							Type type = Nullable.GetUnderlyingType(parameters[num].ParameterType) ?? parameters[num].ParameterType;
							if (type != types[num] && !SqlMapper.HasTypeHandler(type) && (!type.IsEnum() || !(Enum.GetUnderlyingType(type) == types[num])) && (!(type == typeof(char)) || !(types[num] == typeof(string))) && (!type.IsEnum() || !(types[num] == typeof(string))))
							{
								break;
							}
						}
						num++;
					}
					if (num == parameters.Length)
					{
						return constructorInfo;
					}
				}
			}
			return null;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000A230 File Offset: 0x00008430
		public ConstructorInfo FindExplicitConstructor()
		{
			List<ConstructorInfo> list = (from c in this._type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
				where c.GetCustomAttributes(typeof(ExplicitConstructorAttribute), true).Length != 0
				select c).ToList<ConstructorInfo>();
			if (list.Count == 1)
			{
				return list[0];
			}
			return null;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000A290 File Offset: 0x00008490
		public SqlMapper.IMemberMap GetConstructorParameter(ConstructorInfo constructor, string columnName)
		{
			ParameterInfo[] parameters = constructor.GetParameters();
			return new SimpleMemberMap(columnName, parameters.FirstOrDefault<ParameterInfo>((ParameterInfo p) => string.Equals(p.Name, columnName, StringComparison.OrdinalIgnoreCase)));
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000A2D4 File Offset: 0x000084D4
		public SqlMapper.IMemberMap GetMember(string columnName)
		{
			PropertyInfo propertyInfo = this.Properties.FirstOrDefault<PropertyInfo>((PropertyInfo p) => string.Equals(p.Name, columnName, StringComparison.Ordinal)) ?? this.Properties.FirstOrDefault<PropertyInfo>((PropertyInfo p) => string.Equals(p.Name, columnName, StringComparison.OrdinalIgnoreCase));
			if (propertyInfo == null && DefaultTypeMap.MatchNamesWithUnderscores)
			{
				propertyInfo = this.Properties.FirstOrDefault<PropertyInfo>((PropertyInfo p) => string.Equals(p.Name, columnName.Replace("_", ""), StringComparison.Ordinal)) ?? this.Properties.FirstOrDefault<PropertyInfo>((PropertyInfo p) => string.Equals(p.Name, columnName.Replace("_", ""), StringComparison.OrdinalIgnoreCase));
			}
			if (propertyInfo != null)
			{
				return new SimpleMemberMap(columnName, propertyInfo);
			}
			string backingFieldName = "<" + columnName + ">k__BackingField";
			FieldInfo fieldInfo;
			if ((fieldInfo = this._fields.FirstOrDefault<FieldInfo>((FieldInfo p) => string.Equals(p.Name, columnName, StringComparison.Ordinal))) == null && (fieldInfo = this._fields.FirstOrDefault<FieldInfo>((FieldInfo p) => string.Equals(p.Name, backingFieldName, StringComparison.Ordinal))) == null)
			{
				fieldInfo = this._fields.FirstOrDefault<FieldInfo>((FieldInfo p) => string.Equals(p.Name, columnName, StringComparison.OrdinalIgnoreCase)) ?? this._fields.FirstOrDefault<FieldInfo>((FieldInfo p) => string.Equals(p.Name, backingFieldName, StringComparison.OrdinalIgnoreCase));
			}
			FieldInfo fieldInfo2 = fieldInfo;
			if (fieldInfo2 == null && DefaultTypeMap.MatchNamesWithUnderscores)
			{
				string effectiveColumnName = columnName.Replace("_", "");
				backingFieldName = "<" + effectiveColumnName + ">k__BackingField";
				FieldInfo fieldInfo3;
				if ((fieldInfo3 = this._fields.FirstOrDefault<FieldInfo>((FieldInfo p) => string.Equals(p.Name, effectiveColumnName, StringComparison.Ordinal))) == null && (fieldInfo3 = this._fields.FirstOrDefault<FieldInfo>((FieldInfo p) => string.Equals(p.Name, backingFieldName, StringComparison.Ordinal))) == null)
				{
					fieldInfo3 = this._fields.FirstOrDefault<FieldInfo>((FieldInfo p) => string.Equals(p.Name, effectiveColumnName, StringComparison.OrdinalIgnoreCase)) ?? this._fields.FirstOrDefault<FieldInfo>((FieldInfo p) => string.Equals(p.Name, backingFieldName, StringComparison.OrdinalIgnoreCase));
				}
				fieldInfo2 = fieldInfo3;
			}
			if (fieldInfo2 != null)
			{
				return new SimpleMemberMap(columnName, fieldInfo2);
			}
			return null;
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000A4F8 File Offset: 0x000086F8
		// (set) Token: 0x0600020B RID: 523 RVA: 0x0000A500 File Offset: 0x00008700
		public static bool MatchNamesWithUnderscores { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000A508 File Offset: 0x00008708
		public List<PropertyInfo> Properties { get; }

		// Token: 0x040000CC RID: 204
		private readonly List<FieldInfo> _fields;

		// Token: 0x040000CD RID: 205
		private readonly Type _type;
	}
}
