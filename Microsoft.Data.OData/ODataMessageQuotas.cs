using System;

namespace Microsoft.Data.OData
{
	/// <summary>Quotas to use for limiting resource consumption when reading or writing OData messages.</summary>
	// Token: 0x020001BB RID: 443
	public sealed class ODataMessageQuotas
	{
		/// <summary>Initializes a new instance of the <see cref="T:Microsoft.Data.OData.ODataMessageQuotas" /> class.</summary>
		// Token: 0x06000DCB RID: 3531 RVA: 0x0003071C File Offset: 0x0002E91C
		public ODataMessageQuotas()
		{
			this.maxPartsPerBatch = 100;
			this.maxOperationsPerChangeset = 1000;
			this.maxNestingDepth = 100;
			this.maxReceivedMessageSize = 1048576L;
			this.maxEntityPropertyMappingsPerType = 100;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Microsoft.Data.OData.ODataMessageQuotas" /> class.</summary>
		/// <param name="other">The instance to copy.</param>
		// Token: 0x06000DCC RID: 3532 RVA: 0x00030754 File Offset: 0x0002E954
		public ODataMessageQuotas(ODataMessageQuotas other)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessageQuotas>(other, "other");
			this.maxPartsPerBatch = other.maxPartsPerBatch;
			this.maxOperationsPerChangeset = other.maxOperationsPerChangeset;
			this.maxNestingDepth = other.maxNestingDepth;
			this.maxReceivedMessageSize = other.maxReceivedMessageSize;
			this.maxEntityPropertyMappingsPerType = other.maxEntityPropertyMappingsPerType;
		}

		/// <summary>Gets or sets the maximum number of top level query operations and changesets allowed in a single batch.</summary>
		/// <returns>The maximum number of top level query operations and changesets allowed in a single batch.</returns>
		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x000307AE File Offset: 0x0002E9AE
		// (set) Token: 0x06000DCE RID: 3534 RVA: 0x000307B6 File Offset: 0x0002E9B6
		public int MaxPartsPerBatch
		{
			get
			{
				return this.maxPartsPerBatch;
			}
			set
			{
				ExceptionUtils.CheckIntegerNotNegative(value, "MaxPartsPerBatch");
				this.maxPartsPerBatch = value;
			}
		}

		/// <summary>Gets or sets the maximum number of operations allowed in a single changeset.</summary>
		/// <returns>The maximum number of operations allowed in a single changeset.</returns>
		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x000307CA File Offset: 0x0002E9CA
		// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x000307D2 File Offset: 0x0002E9D2
		public int MaxOperationsPerChangeset
		{
			get
			{
				return this.maxOperationsPerChangeset;
			}
			set
			{
				ExceptionUtils.CheckIntegerNotNegative(value, "MaxOperationsPerChangeset");
				this.maxOperationsPerChangeset = value;
			}
		}

		/// <summary>Gets or sets the maximum depth of nesting allowed when reading or writing recursive payloads.</summary>
		/// <returns>The maximum depth of nesting allowed when reading or writing recursive payloads.</returns>
		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x000307E6 File Offset: 0x0002E9E6
		// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x000307EE File Offset: 0x0002E9EE
		public int MaxNestingDepth
		{
			get
			{
				return this.maxNestingDepth;
			}
			set
			{
				ExceptionUtils.CheckIntegerPositive(value, "MaxNestingDepth");
				this.maxNestingDepth = value;
			}
		}

		/// <summary>Gets or sets the maximum number of bytes that should be read from the message.</summary>
		/// <returns>The maximum number of bytes that should be read from the message.</returns>
		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x00030802 File Offset: 0x0002EA02
		// (set) Token: 0x06000DD4 RID: 3540 RVA: 0x0003080A File Offset: 0x0002EA0A
		public long MaxReceivedMessageSize
		{
			get
			{
				return this.maxReceivedMessageSize;
			}
			set
			{
				ExceptionUtils.CheckLongPositive(value, "MaxReceivedMessageSize");
				this.maxReceivedMessageSize = value;
			}
		}

		/// <summary>Gets or sets the maximum number of entity mapping attributes to be found for an entity type (on the type itself and all its base types).</summary>
		/// <returns>The maximum number of entity mapping attributes to be found for an entity type.</returns>
		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x0003081E File Offset: 0x0002EA1E
		// (set) Token: 0x06000DD6 RID: 3542 RVA: 0x00030826 File Offset: 0x0002EA26
		public int MaxEntityPropertyMappingsPerType
		{
			get
			{
				return this.maxEntityPropertyMappingsPerType;
			}
			set
			{
				ExceptionUtils.CheckIntegerNotNegative(value, "MaxEntityPropertyMappingsPerType");
				this.maxEntityPropertyMappingsPerType = value;
			}
		}

		/// <summary>The maximum number of top level query operations and changesets allowed in a single batch.</summary>
		// Token: 0x04000496 RID: 1174
		private int maxPartsPerBatch;

		/// <summary>The maximum number of operations allowed in a single changeset.</summary>
		// Token: 0x04000497 RID: 1175
		private int maxOperationsPerChangeset;

		/// <summary>The maximum depth of nesting allowed when reading or writing recursive payloads.</summary>
		// Token: 0x04000498 RID: 1176
		private int maxNestingDepth;

		/// <summary>The maximum number of bytes that should be read from the message.</summary>
		// Token: 0x04000499 RID: 1177
		private long maxReceivedMessageSize;

		/// <summary>The maximum number of entity mapping attributes to be found for an entity type (on the type itself and all its base types).</summary>
		// Token: 0x0400049A RID: 1178
		private int maxEntityPropertyMappingsPerType;
	}
}
