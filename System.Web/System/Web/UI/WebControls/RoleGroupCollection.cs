using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Principal;

namespace System.Web.UI.WebControls
{
	/// <summary>Contains a sequential list of role groups that the <see cref="T:System.Web.UI.WebControls.LoginView" /> control uses to determine which control template to display to users based on their role. This class cannot be inherited.</summary>
	// Token: 0x020004BC RID: 1212
	[Editor("System.Web.UI.Design.WebControls.RoleGroupCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class RoleGroupCollection : CollectionBase
	{
		/// <summary>Gets the role group at the specified index.</summary>
		/// <param name="index">The index of the role group to return. </param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.RoleGroup" /> at the specified index.</returns>
		// Token: 0x170011AE RID: 4526
		public RoleGroup this[int index]
		{
			get
			{
				return (RoleGroup)base.List[index];
			}
		}

		/// <summary>Adds a role group to the end of the collection.</summary>
		/// <param name="group">The <see cref="T:System.Web.UI.WebControls.RoleGroup" /> to add to the collection. </param>
		// Token: 0x06003C7B RID: 15483 RVA: 0x000C40AE File Offset: 0x000C22AE
		public void Add(RoleGroup group)
		{
			base.List.Add(group);
		}

		/// <summary>Copies all the items from the <see cref="T:System.Web.UI.WebControls.RoleGroupCollection" /> collection to a compatible one-dimensional array of <see cref="T:System.Web.UI.WebControls.RoleGroup" /> objects, starting at the specified index in the target array.</summary>
		/// <param name="array">A zero-based array of <see cref="T:System.Web.UI.WebControls.RoleGroup" /> objects that receives the items copied from the collection.</param>
		/// <param name="index">The position in the target array at which the array starts receiving the copied items.</param>
		// Token: 0x06003C7C RID: 15484 RVA: 0x00017192 File Offset: 0x00015392
		public void CopyTo(RoleGroup[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Indicates whether the collection contains the specified role group.</summary>
		/// <param name="group">The <see cref="T:System.Web.UI.WebControls.RoleGroup" /> to look for in the collection. </param>
		/// <returns>
		///     <see langword="true" /> if the specified role group is a member of the collection; otherwise <see langword="false" />.</returns>
		// Token: 0x06003C7D RID: 15485 RVA: 0x00017184 File Offset: 0x00015384
		public bool Contains(RoleGroup group)
		{
			return base.List.Contains(group);
		}

		/// <summary>Returns the first role group that contains the specified user account.</summary>
		/// <param name="user">An <see cref="T:System.Security.Principal.IPrincipal" /> that represents the user account to find the role group collection.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.RoleGroup" /> representing the first role group in the collection that contains the specified user account. If the user is not part of a role group in the collection, it returns <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="user" /> is <see langword="null" />.</exception>
		// Token: 0x06003C7E RID: 15486 RVA: 0x000C40C0 File Offset: 0x000C22C0
		public RoleGroup GetMatchingRoleGroup(IPrincipal user)
		{
			int matchingRoleGroupInternal = this.GetMatchingRoleGroupInternal(user);
			if (matchingRoleGroupInternal != -1)
			{
				return this[matchingRoleGroupInternal];
			}
			return null;
		}

		// Token: 0x06003C7F RID: 15487 RVA: 0x000C40E4 File Offset: 0x000C22E4
		internal int GetMatchingRoleGroupInternal(IPrincipal user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			int num = 0;
			foreach (object obj in this)
			{
				RoleGroup roleGroup = (RoleGroup)obj;
				if (roleGroup.ContainsUser(user))
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		/// <summary>Searches the collection and returns the zero-based index of the first occurrence of the specified <see cref="T:System.Web.UI.WebControls.RoleGroup" />.</summary>
		/// <param name="group">The <see cref="T:System.Web.UI.WebControls.RoleGroup" /> to locate in the collection. </param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="group" /> within the entire <see cref="T:System.Web.UI.WebControls.RoleGroupCollection" />, if found; otherwise, -1.</returns>
		// Token: 0x06003C80 RID: 15488 RVA: 0x000171A1 File Offset: 0x000153A1
		public int IndexOf(RoleGroup group)
		{
			return base.List.IndexOf(group);
		}

		/// <summary>Adds a <see cref="T:System.Web.UI.WebControls.RoleGroup" /> to the collection at the specified index.</summary>
		/// <param name="index">The zero-based index at which to insert the role group. </param>
		/// <param name="group">The role group to insert. </param>
		// Token: 0x06003C81 RID: 15489 RVA: 0x000171AF File Offset: 0x000153AF
		public void Insert(int index, RoleGroup group)
		{
			base.List.Insert(index, group);
		}

		// Token: 0x06003C82 RID: 15490 RVA: 0x000C4158 File Offset: 0x000C2358
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			if (!(value is RoleGroup))
			{
				throw new ArgumentException(SR.GetString("RoleGroupCollection_InvalidType"), "value");
			}
		}

		/// <summary>Deletes the first occurrence of the specified role group from the collection.</summary>
		/// <param name="group">The <see cref="T:System.Web.UI.WebControls.RoleGroup" /> to remove from the collection. </param>
		// Token: 0x06003C83 RID: 15491 RVA: 0x000C4180 File Offset: 0x000C2380
		public void Remove(RoleGroup group)
		{
			int num = this.IndexOf(group);
			if (num >= 0)
			{
				base.List.RemoveAt(num);
			}
		}
	}
}
