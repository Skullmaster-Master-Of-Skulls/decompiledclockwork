using System;

namespace AutoMapper
{
	/// <summary>
	/// Represents the result of resolving a value
	/// </summary>
	// Token: 0x02000038 RID: 56
	public class ResolutionResult
	{
		/// <summary>
		/// Create a resolution result based on source values of a resolution context
		/// </summary>
		/// <param name="context">Resolution context</param>
		// Token: 0x0600025A RID: 602 RVA: 0x00005BBE File Offset: 0x00003DBE
		public ResolutionResult(ResolutionContext context)
			: this(context.SourceValue, context, context.SourceType)
		{
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00005BD3 File Offset: 0x00003DD3
		private ResolutionResult(object value, ResolutionContext context, Type memberType)
		{
			this.Value = value;
			this.Context = context;
			this.Type = ResolutionResult.ResolveType(value, memberType);
			this.MemberType = memberType;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00005BFD File Offset: 0x00003DFD
		private ResolutionResult(object value, ResolutionContext context)
		{
			this.Value = value;
			this.Context = context;
			this.Type = ResolutionResult.ResolveType(value, typeof(object));
			this.MemberType = this.Type;
		}

		/// <summary>
		/// Resultant value
		/// </summary>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600025D RID: 605 RVA: 0x00005C35 File Offset: 0x00003E35
		public object Value { get; }

		/// <summary>
		/// Type of value resolved
		/// </summary>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00005C3D File Offset: 0x00003E3D
		public Type Type { get; }

		/// <summary>
		/// Type of member, in case the value is null
		/// </summary>
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600025F RID: 607 RVA: 0x00005C45 File Offset: 0x00003E45
		public Type MemberType { get; }

		/// <summary>
		/// Context for resolving this value
		/// </summary>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00005C4D File Offset: 0x00003E4D
		public ResolutionContext Context { get; }

		/// <summary>
		/// Directs mappers to ignore this value
		/// </summary>
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000261 RID: 609 RVA: 0x00005C55 File Offset: 0x00003E55
		// (set) Token: 0x06000262 RID: 610 RVA: 0x00005C5D File Offset: 0x00003E5D
		public bool ShouldIgnore { get; set; }

		// Token: 0x06000263 RID: 611 RVA: 0x00005C66 File Offset: 0x00003E66
		private static Type ResolveType(object value, Type memberType)
		{
			if (value != null)
			{
				return value.GetType();
			}
			return memberType;
		}

		/// <summary>
		/// Create a new resolution result representing ignoring the value
		/// </summary>
		/// <returns>New resolution result based on this context with ignored value</returns>
		// Token: 0x06000264 RID: 612 RVA: 0x00005C73 File Offset: 0x00003E73
		public ResolutionResult Ignore()
		{
			return new ResolutionResult(this.Context)
			{
				ShouldIgnore = true
			};
		}

		/// <summary>
		/// Create a new resolution result representing the value provided
		/// </summary>
		/// <param name="value">Resolved value</param>
		/// <returns>Resolution result containing resolved value</returns>
		// Token: 0x06000265 RID: 613 RVA: 0x00005C87 File Offset: 0x00003E87
		public ResolutionResult New(object value)
		{
			return new ResolutionResult(value, this.Context);
		}

		/// <summary>
		/// Constructs a new resolution result based on the context of this value result
		/// </summary>
		/// <param name="value">Value resolved</param>
		/// <param name="memberType">Type of value as reference in case value is null</param>
		/// <returns>New resolutino result</returns>
		// Token: 0x06000266 RID: 614 RVA: 0x00005C95 File Offset: 0x00003E95
		public ResolutionResult New(object value, Type memberType)
		{
			return new ResolutionResult(value, this.Context, memberType);
		}
	}
}
