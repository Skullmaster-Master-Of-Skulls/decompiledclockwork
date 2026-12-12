using System;
using NLog.Config;

namespace NLog.Conditions
{
	/// <summary>
	/// Marks class as a log event Condition and assigns a name to it.
	/// </summary>
	// Token: 0x02000032 RID: 50
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public sealed class ConditionMethodAttribute : NameBaseAttribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Conditions.ConditionMethodAttribute" /> class.
		/// </summary>
		/// <param name="name">Condition method name.</param>
		// Token: 0x060000D5 RID: 213 RVA: 0x00003619 File Offset: 0x00001819
		public ConditionMethodAttribute(string name)
			: base(name)
		{
		}
	}
}
