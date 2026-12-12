using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Represents a builder policy for mapping build keys.
	/// </summary>
	// Token: 0x02000049 RID: 73
	public class BuildKeyMappingPolicy : IBuildKeyMappingPolicy, IBuilderPolicy
	{
		/// <summary>
		/// Initialize a new instance of the <see cref="T:Microsoft.Practices.ObjectBuilder2.BuildKeyMappingPolicy" /> with the new build key.
		/// </summary>
		/// <param name="newBuildKey">The new build key.</param>
		// Token: 0x0600013A RID: 314 RVA: 0x0000439D File Offset: 0x0000259D
		public BuildKeyMappingPolicy(NamedTypeBuildKey newBuildKey)
		{
			this.newBuildKey = newBuildKey;
		}

		/// <summary>
		/// Maps the build key.
		/// </summary>
		/// <param name="buildKey">The build key to map.</param>
		/// <param name="context">Current build context. Used for contextual information
		/// if writing a more sophisticated mapping, unused in this implementation.</param>
		/// <returns>The new build key.</returns>
		// Token: 0x0600013B RID: 315 RVA: 0x000043AC File Offset: 0x000025AC
		public NamedTypeBuildKey Map(NamedTypeBuildKey buildKey, IBuilderContext context)
		{
			return this.newBuildKey;
		}

		// Token: 0x04000041 RID: 65
		private readonly NamedTypeBuildKey newBuildKey;
	}
}
