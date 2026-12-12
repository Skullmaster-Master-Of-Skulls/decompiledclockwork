using System;
using System.Data;

namespace Dapper
{
	// Token: 0x0200004A RID: 74
	internal abstract class XmlTypeHandler<T> : SqlMapper.StringTypeHandler<T>
	{
		// Token: 0x06000322 RID: 802 RVA: 0x00011D28 File Offset: 0x0000FF28
		public override void SetValue(IDbDataParameter parameter, T value)
		{
			base.SetValue(parameter, value);
			parameter.DbType = DbType.Xml;
		}
	}
}
