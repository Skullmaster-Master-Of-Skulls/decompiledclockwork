using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;

namespace Hangfire.Common
{
	/// <summary>
	/// Represents the base class for job filter attributes.
	/// </summary>
	// Token: 0x020000F5 RID: 245
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Interface)]
	public abstract class JobFilterAttribute : Attribute, IJobFilter
	{
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x00016338 File Offset: 0x00014538
		public bool AllowMultiple
		{
			get
			{
				return JobFilterAttribute.AllowsMultiple(base.GetType());
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x00016348 File Offset: 0x00014548
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x00016350 File Offset: 0x00014550
		public int Order
		{
			get
			{
				return this._order;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value", "The Order value should be greater or equal to '-1'");
				}
				this._order = value;
			}
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00016370 File Offset: 0x00014570
		private static bool AllowsMultiple(Type attributeType)
		{
			return JobFilterAttribute.MultiuseAttributeCache.GetOrAdd(attributeType, (Type type) => type.GetTypeInfo().GetCustomAttributes(typeof(AttributeUsageAttribute), true).Cast<AttributeUsageAttribute>()
				.First<AttributeUsageAttribute>()
				.AllowMultiple);
		}

		// Token: 0x0400020A RID: 522
		private static readonly ConcurrentDictionary<Type, bool> MultiuseAttributeCache = new ConcurrentDictionary<Type, bool>();

		// Token: 0x0400020B RID: 523
		private int _order = -1;
	}
}
