using System;

namespace Hangfire.Annotations
{
	/// <summary>
	/// When applied to a target attribute, specifies a requirement for any type marked
	/// with the target attribute to implement or inherit specific type or types.
	/// </summary>
	/// <example><code>
	/// [BaseTypeRequired(typeof(IComponent)] // Specify requirement
	/// public class ComponentAttribute : Attribute { }
	/// [Component] // ComponentAttribute requires implementing IComponent interface
	/// public class MyComponent : IComponent { }
	/// </code></example>
	// Token: 0x02000099 RID: 153
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	[BaseTypeRequired(typeof(Attribute))]
	public sealed class BaseTypeRequiredAttribute : Attribute
	{
		// Token: 0x06000459 RID: 1113 RVA: 0x0000B2AC File Offset: 0x000094AC
		public BaseTypeRequiredAttribute([NotNull] Type baseType)
		{
			this.BaseType = baseType;
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x0000B2BC File Offset: 0x000094BC
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x0000B2C4 File Offset: 0x000094C4
		[NotNull]
		public Type BaseType { get; private set; }
	}
}
