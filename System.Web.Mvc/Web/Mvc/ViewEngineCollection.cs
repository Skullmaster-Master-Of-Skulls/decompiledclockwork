using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Web.Mvc.Properties;

namespace System.Web.Mvc
{
	/// <summary>Represents a collection of view engines that are available to the application.</summary>
	// Token: 0x020001EE RID: 494
	public class ViewEngineCollection : Collection<IViewEngine>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ViewEngineCollection" /> class.</summary>
		// Token: 0x06000F0E RID: 3854 RVA: 0x00027A4D File Offset: 0x00025C4D
		public ViewEngineCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ViewEngineCollection" /> class using the specified list of view engines.</summary>
		/// <param name="list">The list that is wrapped by the new collection.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="list" /> is null.</exception>
		// Token: 0x06000F0F RID: 3855 RVA: 0x00027A55 File Offset: 0x00025C55
		public ViewEngineCollection(IList<IViewEngine> list)
			: base(list)
		{
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x00027A5E File Offset: 0x00025C5E
		internal ViewEngineCollection(IList<IViewEngine> list, IDependencyResolver dependencyResolver)
			: base(list)
		{
			this._dependencyResolver = dependencyResolver;
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x00027A70 File Offset: 0x00025C70
		internal IViewEngine[] CombinedItems
		{
			get
			{
				IViewEngine[] array = this._combinedItems;
				if (array == null)
				{
					array = MultiServiceResolver.GetCombined<IViewEngine>(base.Items, this._dependencyResolver);
					this._combinedItems = array;
				}
				return array;
			}
		}

		/// <summary>Removes all elements from the <see cref="T:System.Collections.ObjectModel.Collection`1" />.</summary>
		// Token: 0x06000F12 RID: 3858 RVA: 0x00027AA1 File Offset: 0x00025CA1
		protected override void ClearItems()
		{
			this._combinedItems = null;
			base.ClearItems();
		}

		/// <summary>Inserts an element into the collection at the specified index.</summary>
		/// <param name="index">The zero-based index at which item should be inserted.</param>
		/// <param name="item">The object to insert.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.-or-<paramref name="index" /> is greater than the number of items in the collection.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="item" /> parameter is null.</exception>
		// Token: 0x06000F13 RID: 3859 RVA: 0x00027AB0 File Offset: 0x00025CB0
		protected override void InsertItem(int index, IViewEngine item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this._combinedItems = null;
			base.InsertItem(index, item);
		}

		/// <summary>Removes the element at the specified index of the <see cref="T:System.Collections.ObjectModel.Collection`1" />.</summary>
		/// <param name="index">The zero-based index of the element to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.-or-<paramref name="index" /> is equal to or greater than <see cref="T:System.Collections.ObjectModel.Collection`1.Count" /></exception>
		// Token: 0x06000F14 RID: 3860 RVA: 0x00027ACF File Offset: 0x00025CCF
		protected override void RemoveItem(int index)
		{
			this._combinedItems = null;
			base.RemoveItem(index);
		}

		/// <summary>Replaces the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to replace.</param>
		/// <param name="item">The new value for the element at the specified index.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.-or-<paramref name="index" /> is greater than the number of items in the collection.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="item" /> parameter is null.</exception>
		// Token: 0x06000F15 RID: 3861 RVA: 0x00027ADF File Offset: 0x00025CDF
		protected override void SetItem(int index, IViewEngine item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this._combinedItems = null;
			base.SetItem(index, item);
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x00027AFE File Offset: 0x00025CFE
		private ViewEngineResult Find(Func<IViewEngine, ViewEngineResult> cacheLocator, Func<IViewEngine, ViewEngineResult> locator)
		{
			return this.Find(cacheLocator, false) ?? this.Find(locator, true);
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x00027B14 File Offset: 0x00025D14
		private ViewEngineResult Find(Func<IViewEngine, ViewEngineResult> lookup, bool trackSearchedPaths)
		{
			List<string> list = null;
			if (trackSearchedPaths)
			{
				list = new List<string>();
			}
			foreach (IViewEngine viewEngine in this.CombinedItems)
			{
				if (viewEngine != null)
				{
					ViewEngineResult viewEngineResult = lookup(viewEngine);
					if (viewEngineResult.View != null)
					{
						return viewEngineResult;
					}
					if (trackSearchedPaths)
					{
						list.AddRange(viewEngineResult.SearchedLocations);
					}
				}
			}
			if (trackSearchedPaths)
			{
				return new ViewEngineResult(list.Distinct<string>().ToList<string>());
			}
			return null;
		}

		/// <summary>Finds the specified partial view by using the specified controller context.</summary>
		/// <returns>The partial view.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="partialViewName">The name of the partial view.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="controllerContext" /> parameter is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="partialViewName" /> parameter is null or empty.</exception>
		// Token: 0x06000F18 RID: 3864 RVA: 0x00027BBC File Offset: 0x00025DBC
		public virtual ViewEngineResult FindPartialView(ControllerContext controllerContext, string partialViewName)
		{
			if (controllerContext == null)
			{
				throw new ArgumentNullException("controllerContext");
			}
			if (string.IsNullOrEmpty(partialViewName))
			{
				throw new ArgumentException(MvcResources.Common_NullOrEmpty, "partialViewName");
			}
			return this.Find((IViewEngine e) => e.FindPartialView(controllerContext, partialViewName, true), (IViewEngine e) => e.FindPartialView(controllerContext, partialViewName, false));
		}

		/// <summary>Finds the specified view by using the specified controller context and master view.</summary>
		/// <returns>The view.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="viewName">The name of the view.</param>
		/// <param name="masterName">The name of the master view.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="controllerContext" /> parameter is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="partialViewName" /> parameter is null or empty.</exception>
		// Token: 0x06000F19 RID: 3865 RVA: 0x00027C6C File Offset: 0x00025E6C
		public virtual ViewEngineResult FindView(ControllerContext controllerContext, string viewName, string masterName)
		{
			if (controllerContext == null)
			{
				throw new ArgumentNullException("controllerContext");
			}
			if (string.IsNullOrEmpty(viewName))
			{
				throw new ArgumentException(MvcResources.Common_NullOrEmpty, "viewName");
			}
			return this.Find((IViewEngine e) => e.FindView(controllerContext, viewName, masterName, true), (IViewEngine e) => e.FindView(controllerContext, viewName, masterName, false));
		}

		// Token: 0x040003ED RID: 1005
		private IViewEngine[] _combinedItems;

		// Token: 0x040003EE RID: 1006
		private IDependencyResolver _dependencyResolver;
	}
}
