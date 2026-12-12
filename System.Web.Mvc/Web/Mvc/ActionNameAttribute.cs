using System;
using System.Reflection;
using System.Web.Mvc.Properties;

namespace System.Web.Mvc
{
	/// <summary>Represents an attribute that is used for the name of an action.</summary>
	// Token: 0x0200017B RID: 379
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class ActionNameAttribute : ActionNameSelectorAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ActionNameAttribute" /> class.</summary>
		/// <param name="name">Name of the action.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="name" /> parameter is null or empty.</exception>
		// Token: 0x06000A23 RID: 2595 RVA: 0x0001BF74 File Offset: 0x0001A174
		public ActionNameAttribute(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(MvcResources.Common_NullOrEmpty, "name");
			}
			this.Name = name;
		}

		/// <summary>Gets or sets the name of the action.</summary>
		/// <returns>The name of the action.</returns>
		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000A24 RID: 2596 RVA: 0x0001BF9B File Offset: 0x0001A19B
		// (set) Token: 0x06000A25 RID: 2597 RVA: 0x0001BFA3 File Offset: 0x0001A1A3
		public string Name { get; private set; }

		/// <summary>Determines whether the action name is valid within the specified controller context.</summary>
		/// <returns>true if the action name is valid within the specified controller context; otherwise, false.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="actionName">The name of the action.</param>
		/// <param name="methodInfo">Information about the action method.</param>
		// Token: 0x06000A26 RID: 2598 RVA: 0x0001BFAC File Offset: 0x0001A1AC
		public override bool IsValidName(ControllerContext controllerContext, string actionName, MethodInfo methodInfo)
		{
			return string.Equals(actionName, this.Name, StringComparison.OrdinalIgnoreCase);
		}
	}
}
