using System;
using System.Collections.Specialized;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200056A RID: 1386
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DetailsViewUpdatedEventArgs : EventArgs
	{
		// Token: 0x06004442 RID: 17474 RVA: 0x00119971 File Offset: 0x00118971
		public DetailsViewUpdatedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
			this._keepInEditMode = false;
		}

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06004443 RID: 17475 RVA: 0x00119995 File Offset: 0x00118995
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x06004444 RID: 17476 RVA: 0x0011999D File Offset: 0x0011899D
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x06004445 RID: 17477 RVA: 0x001199A5 File Offset: 0x001189A5
		// (set) Token: 0x06004446 RID: 17478 RVA: 0x001199AD File Offset: 0x001189AD
		public bool ExceptionHandled
		{
			get
			{
				return this._exceptionHandled;
			}
			set
			{
				this._exceptionHandled = value;
			}
		}

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x06004447 RID: 17479 RVA: 0x001199B6 File Offset: 0x001189B6
		// (set) Token: 0x06004448 RID: 17480 RVA: 0x001199BE File Offset: 0x001189BE
		public bool KeepInEditMode
		{
			get
			{
				return this._keepInEditMode;
			}
			set
			{
				this._keepInEditMode = value;
			}
		}

		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x06004449 RID: 17481 RVA: 0x001199C7 File Offset: 0x001189C7
		public IOrderedDictionary Keys
		{
			get
			{
				if (this._keys == null)
				{
					this._keys = new OrderedDictionary();
				}
				return this._keys;
			}
		}

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x0600444A RID: 17482 RVA: 0x001199E2 File Offset: 0x001189E2
		public IOrderedDictionary NewValues
		{
			get
			{
				if (this._values == null)
				{
					this._values = new OrderedDictionary();
				}
				return this._values;
			}
		}

		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x0600444B RID: 17483 RVA: 0x001199FD File Offset: 0x001189FD
		public IOrderedDictionary OldValues
		{
			get
			{
				if (this._oldValues == null)
				{
					this._oldValues = new OrderedDictionary();
				}
				return this._oldValues;
			}
		}

		// Token: 0x0600444C RID: 17484 RVA: 0x00119A18 File Offset: 0x00118A18
		internal void SetKeys(IOrderedDictionary keys)
		{
			this._keys = keys;
		}

		// Token: 0x0600444D RID: 17485 RVA: 0x00119A21 File Offset: 0x00118A21
		internal void SetNewValues(IOrderedDictionary newValues)
		{
			this._values = newValues;
		}

		// Token: 0x0600444E RID: 17486 RVA: 0x00119A2A File Offset: 0x00118A2A
		internal void SetOldValues(IOrderedDictionary oldValues)
		{
			this._oldValues = oldValues;
		}

		// Token: 0x040029A7 RID: 10663
		private int _affectedRows;

		// Token: 0x040029A8 RID: 10664
		private Exception _exception;

		// Token: 0x040029A9 RID: 10665
		private bool _exceptionHandled;

		// Token: 0x040029AA RID: 10666
		private bool _keepInEditMode;

		// Token: 0x040029AB RID: 10667
		private IOrderedDictionary _values;

		// Token: 0x040029AC RID: 10668
		private IOrderedDictionary _keys;

		// Token: 0x040029AD RID: 10669
		private IOrderedDictionary _oldValues;
	}
}
