using System;

namespace System.ComponentModel.Design
{
	/// <summary>Specifies the target framework for a project.</summary>
	// Token: 0x020001BD RID: 445
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
	public sealed class ProjectTargetFrameworkAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.ProjectTargetFrameworkAttribute" /> class.</summary>
		/// <param name="targetFrameworkMoniker">The target framework for the project.</param>
		// Token: 0x06001028 RID: 4136 RVA: 0x0005B675 File Offset: 0x00059875
		public ProjectTargetFrameworkAttribute(string targetFrameworkMoniker)
		{
			this._targetFrameworkMoniker = targetFrameworkMoniker;
		}

		/// <summary>Gets the target framework for the project.</summary>
		/// <returns>The target framework for the project.</returns>
		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x0005B684 File Offset: 0x00059884
		public string TargetFrameworkMoniker
		{
			get
			{
				return this._targetFrameworkMoniker;
			}
		}

		// Token: 0x04000961 RID: 2401
		private string _targetFrameworkMoniker;
	}
}
