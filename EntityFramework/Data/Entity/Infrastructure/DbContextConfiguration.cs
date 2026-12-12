using System;
using System.ComponentModel;
using System.Data.Entity.Internal;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Returned by the Configuration method of <see cref="T:System.Data.Entity.DbContext" /> to provide access to configuration
	/// options for the context.
	/// </summary>
	// Token: 0x0200074B RID: 1867
	public class DbContextConfiguration
	{
		// Token: 0x0600546F RID: 21615 RVA: 0x00171399 File Offset: 0x0016F599
		internal DbContextConfiguration(InternalContext internalContext)
		{
			this._internalContext = internalContext;
		}

		/// <inheritdoc />
		// Token: 0x06005470 RID: 21616 RVA: 0x001713A8 File Offset: 0x0016F5A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06005471 RID: 21617 RVA: 0x001713B0 File Offset: 0x0016F5B0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06005472 RID: 21618 RVA: 0x001713B9 File Offset: 0x0016F5B9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the current instance.
		/// </summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x06005473 RID: 21619 RVA: 0x001713C1 File Offset: 0x0016F5C1
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}

		/// <summary>
		/// Gets or sets the value that determines whether SQL functions and commands should be always executed in a transaction.
		/// </summary>
		/// <remarks>
		/// This flag determines whether a new transaction will be started when methods such as <see cref="M:System.Data.Entity.Database.ExecuteSqlCommand(System.String,System.Object[])" />
		/// are executed outside of a transaction.
		/// Note that this does not change the behavior of <see cref="M:System.Data.Entity.DbContext.SaveChanges" />.
		/// </remarks>
		/// <value>
		/// The default transactional behavior.
		/// </value>
		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06005474 RID: 21620 RVA: 0x001713C9 File Offset: 0x0016F5C9
		// (set) Token: 0x06005475 RID: 21621 RVA: 0x001713D6 File Offset: 0x0016F5D6
		public bool EnsureTransactionsForFunctionsAndCommands
		{
			get
			{
				return this._internalContext.EnsureTransactionsForFunctionsAndCommands;
			}
			set
			{
				this._internalContext.EnsureTransactionsForFunctionsAndCommands = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether lazy loading of relationships exposed as
		/// navigation properties is enabled.  Lazy loading is enabled by default.
		/// </summary>
		/// <value>
		/// <c>true</c> if lazy loading is enabled; otherwise, <c>false</c> .
		/// </value>
		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x06005476 RID: 21622 RVA: 0x001713E4 File Offset: 0x0016F5E4
		// (set) Token: 0x06005477 RID: 21623 RVA: 0x001713F1 File Offset: 0x0016F5F1
		public bool LazyLoadingEnabled
		{
			get
			{
				return this._internalContext.LazyLoadingEnabled;
			}
			set
			{
				this._internalContext.LazyLoadingEnabled = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether or not the framework will create instances of
		/// dynamically generated proxy classes whenever it creates an instance of an entity type.
		/// Note that even if proxy creation is enabled with this flag, proxy instances will only
		/// be created for entity types that meet the requirements for being proxied.
		/// Proxy creation is enabled by default.
		/// </summary>
		/// <value>
		/// <c>true</c> if proxy creation is enabled; otherwise, <c>false</c> .
		/// </value>
		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x06005478 RID: 21624 RVA: 0x001713FF File Offset: 0x0016F5FF
		// (set) Token: 0x06005479 RID: 21625 RVA: 0x0017140C File Offset: 0x0016F60C
		public bool ProxyCreationEnabled
		{
			get
			{
				return this._internalContext.ProxyCreationEnabled;
			}
			set
			{
				this._internalContext.ProxyCreationEnabled = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether database null semantics are exhibited when comparing
		/// two operands, both of which are potentially nullable. The default value is false.
		///
		/// For example (operand1 == operand2) will be translated as:
		///
		/// (operand1 = operand2)
		///
		/// if UseDatabaseNullSemantics is true, respectively
		///
		/// (((operand1 = operand2) AND (NOT (operand1 IS NULL OR operand2 IS NULL))) OR ((operand1 IS NULL) AND (operand2 IS NULL)))
		///
		/// if UseDatabaseNullSemantics is false.
		/// </summary>
		/// <value>
		/// <c>true</c> if database null comparison behavior is enabled, otherwise <c>false</c> .
		/// </value>
		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x0600547A RID: 21626 RVA: 0x0017141A File Offset: 0x0016F61A
		// (set) Token: 0x0600547B RID: 21627 RVA: 0x00171427 File Offset: 0x0016F627
		public bool UseDatabaseNullSemantics
		{
			get
			{
				return this._internalContext.UseDatabaseNullSemantics;
			}
			set
			{
				this._internalContext.UseDatabaseNullSemantics = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the <see cref="M:System.Data.Entity.Infrastructure.DbChangeTracker.DetectChanges" />
		/// method is called automatically by methods of <see cref="T:System.Data.Entity.DbContext" /> and related classes.
		/// The default value is true.
		/// </summary>
		/// <value>
		/// <c>true</c> if should be called automatically; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x0600547C RID: 21628 RVA: 0x00171435 File Offset: 0x0016F635
		// (set) Token: 0x0600547D RID: 21629 RVA: 0x00171442 File Offset: 0x0016F642
		public bool AutoDetectChangesEnabled
		{
			get
			{
				return this._internalContext.AutoDetectChangesEnabled;
			}
			set
			{
				this._internalContext.AutoDetectChangesEnabled = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether tracked entities should be validated automatically when
		/// <see cref="M:System.Data.Entity.DbContext.SaveChanges" /> is invoked.
		/// The default value is true.
		/// </summary>
		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x0600547E RID: 21630 RVA: 0x00171450 File Offset: 0x0016F650
		// (set) Token: 0x0600547F RID: 21631 RVA: 0x0017145D File Offset: 0x0016F65D
		public bool ValidateOnSaveEnabled
		{
			get
			{
				return this._internalContext.ValidateOnSaveEnabled;
			}
			set
			{
				this._internalContext.ValidateOnSaveEnabled = value;
			}
		}

		// Token: 0x04002282 RID: 8834
		private readonly InternalContext _internalContext;
	}
}
