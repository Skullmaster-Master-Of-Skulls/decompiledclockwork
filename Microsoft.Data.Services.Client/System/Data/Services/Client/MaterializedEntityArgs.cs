using System;
using Microsoft.Data.OData;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Materialized Entity arguments
	/// </summary>
	// Token: 0x0200004A RID: 74
	public sealed class MaterializedEntityArgs
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.MaterializedEntityArgs" /> class.
		/// </summary>
		/// <param name="entry">The entry.</param>
		/// <param name="entity">The entity.</param>
		// Token: 0x0600025F RID: 607 RVA: 0x0000C90B File Offset: 0x0000AB0B
		public MaterializedEntityArgs(ODataEntry entry, object entity)
		{
			Util.CheckArgumentNull<ODataEntry>(entry, "entry");
			Util.CheckArgumentNull<object>(entity, "entity");
			this.Entry = entry;
			this.Entity = entity;
		}

		/// <summary>
		/// Gets the entry.
		/// </summary>
		/// <value>
		/// The entry.
		/// </value>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000C939 File Offset: 0x0000AB39
		// (set) Token: 0x06000261 RID: 609 RVA: 0x0000C941 File Offset: 0x0000AB41
		public ODataEntry Entry { get; private set; }

		/// <summary>
		/// Gets the entity.
		/// </summary>
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000C94A File Offset: 0x0000AB4A
		// (set) Token: 0x06000263 RID: 611 RVA: 0x0000C952 File Offset: 0x0000AB52
		public object Entity { get; private set; }
	}
}
