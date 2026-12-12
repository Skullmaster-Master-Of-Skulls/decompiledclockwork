using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace System.Web.Mvc
{
	/// <summary>Encapsulates information that describes a controller, such as its name, type, and actions.</summary>
	// Token: 0x02000120 RID: 288
	public abstract class ControllerDescriptor : ICustomAttributeProvider, IUniquelyIdentifiable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ControllerDescriptor" /> class.</summary>
		// Token: 0x06000793 RID: 1939 RVA: 0x00014A0A File Offset: 0x00012C0A
		protected ControllerDescriptor()
		{
			this._uniqueId = new Lazy<string>(new Func<string>(this.CreateUniqueId));
		}

		/// <summary>Gets the name of the controller.</summary>
		/// <returns>The name of the controller.</returns>
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x00014A2C File Offset: 0x00012C2C
		public virtual string ControllerName
		{
			get
			{
				string name = this.ControllerType.Name;
				if (name.EndsWith("Controller", StringComparison.OrdinalIgnoreCase))
				{
					return name.Substring(0, name.Length - "Controller".Length);
				}
				return name;
			}
		}

		/// <summary>Gets the type of the controller.</summary>
		/// <returns>The type of the controller.</returns>
		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000795 RID: 1941
		public abstract Type ControllerType { get; }

		/// <summary>When implemented in a derived class, gets the unique ID for the controller descriptor using lazy initialization.</summary>
		/// <returns>The unique ID.</returns>
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x00014A6D File Offset: 0x00012C6D
		public virtual string UniqueId
		{
			get
			{
				return this._uniqueId.Value;
			}
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00014A7A File Offset: 0x00012C7A
		private string CreateUniqueId()
		{
			return DescriptorUtil.CreateUniqueId(base.GetType(), this.ControllerName, this.ControllerType);
		}

		/// <summary>Finds an action method by using the specified name and controller context.</summary>
		/// <returns>The information about the action method.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="actionName">The name of the action.</param>
		// Token: 0x06000798 RID: 1944
		public abstract ActionDescriptor FindAction(ControllerContext controllerContext, string actionName);

		/// <summary>Retrieves a list of action-method descriptors in the controller.</summary>
		/// <returns>A list of action-method descriptors in the controller.</returns>
		// Token: 0x06000799 RID: 1945
		public abstract ActionDescriptor[] GetCanonicalActions();

		/// <summary>Retrieves custom attributes that are defined for this member, excluding named attributes.</summary>
		/// <returns>An array of custom attributes, or an empty array if no custom attributes exist.</returns>
		/// <param name="inherit">true to look up the hierarchy chain for the inherited custom attribute; otherwise, false.</param>
		/// <exception cref="T:System.TypeLoadException">The custom attribute type cannot be loaded.</exception>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">There is more than one attribute of type <paramref name="attributeType" /> defined for this member.</exception>
		// Token: 0x0600079A RID: 1946 RVA: 0x00014A93 File Offset: 0x00012C93
		public virtual object[] GetCustomAttributes(bool inherit)
		{
			return this.GetCustomAttributes(typeof(object), inherit);
		}

		/// <summary>Retrieves custom attributes of a specified type that are defined for this member, excluding named attributes.</summary>
		/// <returns>An array of custom attributes, or an empty array if no custom attributes exist.</returns>
		/// <param name="attributeType">The type of the custom attributes.</param>
		/// <param name="inherit">true to look up the hierarchy chain for the inherited custom attribute; otherwise, false.</param>
		/// <exception cref="T:System.TypeLoadException">The custom attribute type cannot be loaded.</exception>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">There is more than one attribute of type <paramref name="attributeType" /> defined for this member.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="attributeType" /> parameter is null (Nothing in Visual Basic).</exception>
		// Token: 0x0600079B RID: 1947 RVA: 0x00014AA6 File Offset: 0x00012CA6
		public virtual object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			if (attributeType == null)
			{
				throw new ArgumentNullException("attributeType");
			}
			return (object[])Array.CreateInstance(attributeType, 0);
		}

		/// <summary>Gets the filter attributes.</summary>
		/// <returns>The filter attributes.</returns>
		/// <param name="useCache">true if the cache should be used; otherwise, false.</param>
		// Token: 0x0600079C RID: 1948 RVA: 0x00014AC8 File Offset: 0x00012CC8
		public virtual IEnumerable<FilterAttribute> GetFilterAttributes(bool useCache)
		{
			return this.GetCustomAttributes(typeof(FilterAttribute), true).Cast<FilterAttribute>();
		}

		/// <summary>Retrieves a value that indicates whether one or more instance of the specified custom attribute are defined for this member.</summary>
		/// <returns>true if the <paramref name="attributeType" /> is defined for this member; otherwise, false.</returns>
		/// <param name="attributeType">The type of the custom attribute.</param>
		/// <param name="inherit">true to look up the hierarchy chain for the inherited custom attribute; otherwise, false.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="attributeType" /> parameter is null (Nothing in Visual Basic).</exception>
		// Token: 0x0600079D RID: 1949 RVA: 0x00014AE0 File Offset: 0x00012CE0
		public virtual bool IsDefined(Type attributeType, bool inherit)
		{
			if (attributeType == null)
			{
				throw new ArgumentNullException("attributeType");
			}
			return false;
		}

		// Token: 0x0400021C RID: 540
		private readonly Lazy<string> _uniqueId;
	}
}
