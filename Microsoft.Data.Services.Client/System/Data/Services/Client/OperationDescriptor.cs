using System;

namespace System.Data.Services.Client
{
	/// <summary> Holds information about a service operation. </summary>
	// Token: 0x02000020 RID: 32
	public abstract class OperationDescriptor : Descriptor
	{
		/// <summary>
		/// Creates a new instance of the Operation descriptor.
		/// </summary>
		// Token: 0x060000BA RID: 186 RVA: 0x00004CA4 File Offset: 0x00002EA4
		internal OperationDescriptor()
			: base(EntityStates.Unchanged)
		{
		}

		/// <summary>Human-readable description of the service operation.</summary>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00004CAD File Offset: 0x00002EAD
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00004CB5 File Offset: 0x00002EB5
		public string Title
		{
			get
			{
				return this.title;
			}
			internal set
			{
				this.title = value;
			}
		}

		/// <summary>Identifies the service operation.</summary>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00004CBE File Offset: 0x00002EBE
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00004CC6 File Offset: 0x00002EC6
		public Uri Metadata
		{
			get
			{
				return this.metadata;
			}
			internal set
			{
				this.metadata = value;
			}
		}

		/// <summary>The URI to invoke the service operation.</summary>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00004CCF File Offset: 0x00002ECF
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00004CD7 File Offset: 0x00002ED7
		public Uri Target
		{
			get
			{
				return this.target;
			}
			internal set
			{
				this.target = value;
			}
		}

		/// <summary>
		/// this is an operation descriptor.
		/// </summary>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00004CE0 File Offset: 0x00002EE0
		internal override DescriptorKind DescriptorKind
		{
			get
			{
				return DescriptorKind.OperationDescriptor;
			}
		}

		/// <summary>
		/// Nothing to clear in case of operation descriptor.
		/// </summary>
		// Token: 0x060000C2 RID: 194 RVA: 0x00004CE3 File Offset: 0x00002EE3
		internal override void ClearChanges()
		{
		}

		/// <summary>Maps to m:action\@title. Human-readable description of the service operation.</summary>
		// Token: 0x0400019E RID: 414
		private string title;

		/// <summary>maps to m:action\@metadata. Identifies the service operation.</summary>
		// Token: 0x0400019F RID: 415
		private Uri metadata;

		/// <summary>maps to m:action\@target. The URI to invoke the service operation.</summary>
		// Token: 0x040001A0 RID: 416
		private Uri target;
	}
}
