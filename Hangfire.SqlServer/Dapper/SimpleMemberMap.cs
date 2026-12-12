using System;
using System.Reflection;

namespace Dapper
{
	// Token: 0x02000042 RID: 66
	internal sealed class SimpleMemberMap : SqlMapper.IMemberMap
	{
		// Token: 0x06000222 RID: 546 RVA: 0x0000B434 File Offset: 0x00009634
		public SimpleMemberMap(string columnName, PropertyInfo property)
		{
			if (columnName == null)
			{
				throw new ArgumentNullException("columnName");
			}
			if (property == null)
			{
				throw new ArgumentNullException("property");
			}
			this.ColumnName = columnName;
			this.Property = property;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000B474 File Offset: 0x00009674
		public SimpleMemberMap(string columnName, FieldInfo field)
		{
			if (columnName == null)
			{
				throw new ArgumentNullException("columnName");
			}
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			this.ColumnName = columnName;
			this.Field = field;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000B4B4 File Offset: 0x000096B4
		public SimpleMemberMap(string columnName, ParameterInfo parameter)
		{
			if (columnName == null)
			{
				throw new ArgumentNullException("columnName");
			}
			if (parameter == null)
			{
				throw new ArgumentNullException("parameter");
			}
			this.ColumnName = columnName;
			this.Parameter = parameter;
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000B4EC File Offset: 0x000096EC
		public string ColumnName { get; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000226 RID: 550 RVA: 0x0000B4F4 File Offset: 0x000096F4
		public Type MemberType
		{
			get
			{
				FieldInfo field = this.Field;
				Type type;
				if ((type = ((field != null) ? field.FieldType : null)) == null)
				{
					PropertyInfo property = this.Property;
					if ((type = ((property != null) ? property.PropertyType : null)) == null)
					{
						ParameterInfo parameter = this.Parameter;
						if (parameter == null)
						{
							return null;
						}
						type = parameter.ParameterType;
					}
				}
				return type;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0000B558 File Offset: 0x00009758
		public PropertyInfo Property { get; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000228 RID: 552 RVA: 0x0000B560 File Offset: 0x00009760
		public FieldInfo Field { get; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000229 RID: 553 RVA: 0x0000B568 File Offset: 0x00009768
		public ParameterInfo Parameter { get; }
	}
}
