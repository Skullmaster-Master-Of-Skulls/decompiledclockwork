using System;

namespace System.Data.Entity.Core.Objects
{
	/// <summary>
	/// Defines options that affect the behavior of the ObjectContext.
	/// </summary>
	// Token: 0x020005A1 RID: 1441
	public sealed class ObjectContextOptions
	{
		// Token: 0x06003906 RID: 14598 RVA: 0x0010FE62 File Offset: 0x0010E062
		internal ObjectContextOptions()
		{
			this.ProxyCreationEnabled = true;
			this.EnsureTransactionsForFunctionsAndCommands = true;
		}

		/// <summary>
		/// Gets or sets the value that determines whether SQL functions and commands should be always executed in a transaction.
		/// </summary>
		/// <remarks>
		/// This flag determines whether a new transaction will be started when methods such as <see cref="M:System.Data.Entity.Core.Objects.ObjectContext.ExecuteFunction(System.String,System.Data.Entity.Core.Objects.ObjectParameter[])" />
		/// and <see cref="M:System.Data.Entity.Core.Objects.ObjectContext.ExecuteStoreCommand(System.String,System.Object[])" /> are executed outside of a transaction.
		/// Note that this does not change the behavior of <see cref="M:System.Data.Entity.Core.Objects.ObjectContext.SaveChanges" />.
		/// </remarks>
		/// <value>
		/// The default transactional behavior.
		/// </value>
		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06003907 RID: 14599 RVA: 0x0010FE78 File Offset: 0x0010E078
		// (set) Token: 0x06003908 RID: 14600 RVA: 0x0010FE80 File Offset: 0x0010E080
		public bool EnsureTransactionsForFunctionsAndCommands { get; set; }

		/// <summary>Gets or sets a Boolean value that determines whether related objects are loaded automatically when a navigation property is accessed.</summary>
		/// <returns>true if lazy loading is enabled; otherwise, false.</returns>
		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06003909 RID: 14601 RVA: 0x0010FE89 File Offset: 0x0010E089
		// (set) Token: 0x0600390A RID: 14602 RVA: 0x0010FE91 File Offset: 0x0010E091
		public bool LazyLoadingEnabled { get; set; }

		/// <summary>Gets or sets a Boolean value that determines whether proxy instances are created for custom data classes that are persistence ignorant.</summary>
		/// <returns>true if proxies are created; otherwise, false. The default value is true.</returns>
		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x0600390B RID: 14603 RVA: 0x0010FE9A File Offset: 0x0010E09A
		// (set) Token: 0x0600390C RID: 14604 RVA: 0x0010FEA2 File Offset: 0x0010E0A2
		public bool ProxyCreationEnabled { get; set; }

		/// <summary>Gets or sets a Boolean value that determines whether to use the legacy PreserveChanges behavior.</summary>
		/// <returns>true if the legacy PreserveChanges behavior should be used; otherwise, false.</returns>
		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x0600390D RID: 14605 RVA: 0x0010FEAB File Offset: 0x0010E0AB
		// (set) Token: 0x0600390E RID: 14606 RVA: 0x0010FEB3 File Offset: 0x0010E0B3
		public bool UseLegacyPreserveChangesBehavior { get; set; }

		/// <summary>Gets or sets a Boolean value that determines whether to use the consistent NullReference behavior.</summary>
		/// <remarks>
		/// If this flag is set to false then setting the Value property of the <see cref="T:System.Data.Entity.Core.Objects.DataClasses.EntityReference`1" /> for an
		/// FK relationship to null when it is already null will have no effect. When this flag is set to true, then
		/// setting the value to null will always cause the FK to be nulled and the relationship to be deleted
		/// even if the value is currently null. The default value is false when using ObjectContext and true
		/// when using DbContext.
		/// </remarks>
		/// <returns>true if the consistent NullReference behavior should be used; otherwise, false.</returns>
		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x0600390F RID: 14607 RVA: 0x0010FEBC File Offset: 0x0010E0BC
		// (set) Token: 0x06003910 RID: 14608 RVA: 0x0010FEC4 File Offset: 0x0010E0C4
		public bool UseConsistentNullReferenceBehavior { get; set; }

		/// <summary>Gets or sets a Boolean value that determines whether to use the C# NullComparison behavior.</summary>
		/// <remarks>
		/// This flag determines whether C# behavior should be exhibited when comparing null values in LinqToEntities.
		/// If this flag is set, then any equality comparison between two operands, both of which are potentially
		/// nullable, will be rewritten to show C# null comparison semantics. As an example:
		/// (operand1 = operand2) will be rewritten as
		/// (((operand1 = operand2) AND NOT (operand1 IS NULL OR operand2 IS NULL)) || (operand1 IS NULL &amp;&amp; operand2 IS NULL))
		/// The default value is false when using <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </remarks>
		/// <returns>true if the C# NullComparison behavior should be used; otherwise, false.</returns>
		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06003911 RID: 14609 RVA: 0x0010FECD File Offset: 0x0010E0CD
		// (set) Token: 0x06003912 RID: 14610 RVA: 0x0010FED5 File Offset: 0x0010E0D5
		public bool UseCSharpNullComparisonBehavior { get; set; }
	}
}
