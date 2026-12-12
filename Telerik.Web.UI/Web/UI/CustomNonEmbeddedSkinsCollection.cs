using System;
using System.Collections;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents a collection of custom non-embedded skins.
	/// </summary>
	// Token: 0x02000F1C RID: 3868
	public class CustomNonEmbeddedSkinsCollection : CollectionBase
	{
		// Token: 0x17002EB9 RID: 11961
		public CustomNonEmbeddedSkin this[int index]
		{
			get
			{
				return (CustomNonEmbeddedSkin)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>
		/// Returns the index of a given CustomNonEmbeddedSkin object in the collection.
		/// </summary>
		/// <param name="skin">The CustomNonEmbeddedSkin to search for.</param>
		/// <returns>An integer value representing the position of the item in the collection.</returns>
		// Token: 0x060093BB RID: 37819 RVA: 0x002129C1 File Offset: 0x00210BC1
		public int IndexOf(CustomNonEmbeddedSkin skin)
		{
			return base.List.IndexOf(skin);
		}

		/// <summary>
		/// Adds a passed CustomNonEmbeddedSkin to the collection.
		/// </summary>
		/// <param name="skin">A CustomNonEmbeddedSkin item to add to the collection.</param>
		// Token: 0x060093BC RID: 37820 RVA: 0x002129CF File Offset: 0x00210BCF
		public void Add(CustomNonEmbeddedSkin skin)
		{
			base.List.Add(skin);
		}

		/// <summary>
		/// Returns a boolean value indicating whether the passed CustomNonEmbeddedSkin object belongs to the collection.
		/// </summary>
		/// <param name="skin">The CustomNonEmbeddedSkin to search for.</param>
		/// <returns>True if the passed object is found in the collection; otherwise false.</returns>
		// Token: 0x060093BD RID: 37821 RVA: 0x002129DE File Offset: 0x00210BDE
		public bool Contains(CustomNonEmbeddedSkin skin)
		{
			return base.List.Contains(skin);
		}

		/// <summary>
		/// Returns a boolean value indicating whether a CustomNonEmbeddedSkin object, located by the
		/// passed resource name, belongs to the collection.
		/// </summary>
		/// <param name="resourceName">A string value representing the ResourceName of the custom skin.</param>
		/// <returns>True if the resolved CustomNonEmbeddedSkin is found in the collection; otherwise false.</returns>
		// Token: 0x060093BE RID: 37822 RVA: 0x002129EC File Offset: 0x00210BEC
		public bool Contains(string resourceName)
		{
			bool flag = false;
			foreach (object obj in base.List)
			{
				CustomNonEmbeddedSkin customNonEmbeddedSkin = (CustomNonEmbeddedSkin)obj;
				if (customNonEmbeddedSkin.ResourceName == resourceName)
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		/// <summary>
		/// Returns a reference to a CustomNonEmbeddedSkin object by a given resource name.
		/// </summary>
		/// <param name="resourceName">A string representing the resource name.</param>
		/// <returns>The located CustomNonEmbeddedSkin reference.</returns>
		// Token: 0x060093BF RID: 37823 RVA: 0x00212A54 File Offset: 0x00210C54
		public CustomNonEmbeddedSkin GetSkinByResourceName(string resourceName)
		{
			CustomNonEmbeddedSkin customNonEmbeddedSkin = null;
			foreach (object obj in base.List)
			{
				CustomNonEmbeddedSkin customNonEmbeddedSkin2 = (CustomNonEmbeddedSkin)obj;
				if (customNonEmbeddedSkin2.ResourceName == resourceName)
				{
					customNonEmbeddedSkin = customNonEmbeddedSkin2;
					break;
				}
			}
			return customNonEmbeddedSkin;
		}
	}
}
