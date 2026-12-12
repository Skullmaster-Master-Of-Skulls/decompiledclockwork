using System;

namespace Hangfire.Common
{
	/// <summary>
	/// Defines values that specify the order in which Hangfire filters 
	/// run within the same filter type and filter order.
	/// </summary>
	///
	/// <remarks>
	/// Hangfire supports the following types of filters:
	///
	/// <list type="number">
	///     <item>
	///         <description>
	///             Client / Server filters, which implement
	///             <see cref="T:Hangfire.Client.IClientFilter" /> and <see cref="T:Hangfire.Server.IServerFilter" />
	///             interfaces respectively.
	///         </description>
	///     </item>
	///     <item>
	///         <description>
	///             State changing filters, which implement the
	///             <see cref="T:Hangfire.States.IElectStateFilter" /> interface.
	///         </description>
	///     </item>
	///     <item>
	///         <description>
	///             State changed filters, which implement the
	///             <see cref="T:Hangfire.States.IApplyStateFilter" /> interface.
	///         </description>
	///     </item>
	///     <item>
	///         <description>
	///             Client / Server exception filters, which implement
	///             <see cref="T:Hangfire.Client.IClientExceptionFilter" /> or 
	///             <see cref="T:Hangfire.Server.IServerExceptionFilter" /> interfaces
	///             respectively.
	///         </description>
	///     </item>
	/// </list>
	///
	/// Порядок запуска указанных типов фильтров строго фиксирован, например,
	/// фильтры исключений всегда выполняются после всех остальных фильтров,
	/// а фильтры состояний всегда запускаются внутри клиентских и серверных
	/// фильтров.
	///
	/// Внутри же одного типа фильтров, порядок выполнения сначала определяется
	/// значением Order, а затем значением Scope. Перечисление <see cref="T:Hangfire.Common.JobFilterScope" /> 
	/// определяет следующие значения (в порядке, в котором они будут выполнены):
	///
	/// <list type="number">
	///     <item>
	///         <description>
	///             <see cref="F:Hangfire.Common.JobFilterScope.Global" />.
	///         </description>
	///     </item>
	///     <item>
	///         <description>
	///             <see cref="F:Hangfire.Common.JobFilterScope.Type" />.
	///         </description>
	///     </item>
	///     <item>
	///         <description>
	///             <see cref="F:Hangfire.Common.JobFilterScope.Method" />.
	///         </description>
	///     </item>
	/// </list>
	///
	/// Для примера, клиентский фильтр, у которого свойство Order имеет значение 0,
	/// а значение filter scope равно <see cref="F:Hangfire.Common.JobFilterScope.Global" />,
	/// будет выполнен раньше фильтра с тем же самым значением Order,
	/// но c filter scope, равным <see cref="F:Hangfire.Common.JobFilterScope.Type" />.
	///
	/// Значения Scope задаются, в основном, в реализациях интерфейса
	/// <see cref="T:Hangfire.Common.IJobFilterProvider" />. Так, класс <see cref="T:Hangfire.Common.JobFilterCollection" />
	/// определяет значение Scope как <see cref="F:Hangfire.Common.JobFilterScope.Global" />.
	///
	/// Порядок выполнения фильтров одинакового типа, с одинаковым значением
	/// Order и с одинаковым scope, не оговаривается.
	/// </remarks>
	// Token: 0x020000F1 RID: 241
	public enum JobFilterScope
	{
		/// <summary>
		/// Specifies an order before the <see cref="F:Hangfire.Common.JobFilterScope.Type" />.
		/// </summary>
		// Token: 0x04000204 RID: 516
		Global = 10,
		/// <summary>
		/// Specifies an order after the <see cref="F:Hangfire.Common.JobFilterScope.Global" /> and
		/// before the <see cref="F:Hangfire.Common.JobFilterScope.Method" />.
		/// </summary>
		// Token: 0x04000205 RID: 517
		Type = 20,
		/// <summary>
		/// Specifies an order after the <see cref="F:Hangfire.Common.JobFilterScope.Type" />.
		/// </summary>
		// Token: 0x04000206 RID: 518
		Method = 30
	}
}
