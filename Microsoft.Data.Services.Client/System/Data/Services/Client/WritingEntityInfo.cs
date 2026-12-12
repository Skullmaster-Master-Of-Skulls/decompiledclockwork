using System;
using System.Xml.Linq;

namespace System.Data.Services.Client
{
	/// <summary>
	/// To cache the entity instance as annotation for firing WritingEntity event
	/// </summary>
	// Token: 0x02000123 RID: 291
	internal sealed class WritingEntityInfo
	{
		/// <summary>
		/// Creates a new instance of WritingEntityInfo
		/// </summary>
		/// <param name="entity">Entity instance that is currently getting serialized.</param>
		/// <param name="requestInfo">RequestInfo instance.</param>
		// Token: 0x060009B5 RID: 2485 RVA: 0x00027C20 File Offset: 0x00025E20
		internal WritingEntityInfo(object entity, RequestInfo requestInfo)
		{
			this.Entity = entity;
			this.EntryPayload = new XDocument();
			this.RequestInfo = requestInfo;
		}

		/// <summary>Entity instance that is currently getting serialized.</summary>
		// Token: 0x04000599 RID: 1433
		internal readonly object Entity;

		/// <summary>XDocument instance to cache the payload.</summary>
		// Token: 0x0400059A RID: 1434
		internal readonly XDocument EntryPayload;

		/// <summary>RequestInfo instance.</summary>
		// Token: 0x0400059B RID: 1435
		internal readonly RequestInfo RequestInfo;
	}
}
