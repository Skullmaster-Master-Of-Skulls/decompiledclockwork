using System;
using System.Collections;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x020005C4 RID: 1476
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	internal sealed class WeakHashtable : Hashtable
	{
		// Token: 0x0600372D RID: 14125 RVA: 0x000EF77C File Offset: 0x000ED97C
		internal WeakHashtable()
			: base(WeakHashtable._comparer)
		{
		}

		// Token: 0x0600372E RID: 14126 RVA: 0x000EF789 File Offset: 0x000ED989
		public override void Clear()
		{
			base.Clear();
		}

		// Token: 0x0600372F RID: 14127 RVA: 0x000EF791 File Offset: 0x000ED991
		public override void Remove(object key)
		{
			base.Remove(key);
		}

		// Token: 0x06003730 RID: 14128 RVA: 0x000EF79A File Offset: 0x000ED99A
		public void SetWeak(object key, object value)
		{
			this.ScavengeKeys();
			this[new WeakHashtable.EqualityWeakReference(key)] = value;
		}

		// Token: 0x06003731 RID: 14129 RVA: 0x000EF7B0 File Offset: 0x000ED9B0
		private void ScavengeKeys()
		{
			int count = this.Count;
			if (count == 0)
			{
				return;
			}
			if (this._lastHashCount == 0)
			{
				this._lastHashCount = count;
				return;
			}
			long totalMemory = GC.GetTotalMemory(false);
			if (this._lastGlobalMem == 0L)
			{
				this._lastGlobalMem = totalMemory;
				return;
			}
			float num = (float)(totalMemory - this._lastGlobalMem) / (float)this._lastGlobalMem;
			float num2 = (float)(count - this._lastHashCount) / (float)this._lastHashCount;
			if (num < 0f && num2 >= 0f)
			{
				ArrayList arrayList = null;
				foreach (object obj in this.Keys)
				{
					WeakReference weakReference = obj as WeakReference;
					if (weakReference != null && !weakReference.IsAlive)
					{
						if (arrayList == null)
						{
							arrayList = new ArrayList();
						}
						arrayList.Add(weakReference);
					}
				}
				if (arrayList != null)
				{
					foreach (object obj2 in arrayList)
					{
						this.Remove(obj2);
					}
				}
			}
			this._lastGlobalMem = totalMemory;
			this._lastHashCount = count;
		}

		// Token: 0x04002AC7 RID: 10951
		private static IEqualityComparer _comparer = new WeakHashtable.WeakKeyComparer();

		// Token: 0x04002AC8 RID: 10952
		private long _lastGlobalMem;

		// Token: 0x04002AC9 RID: 10953
		private int _lastHashCount;

		// Token: 0x020008A6 RID: 2214
		private class WeakKeyComparer : IEqualityComparer
		{
			// Token: 0x060045C7 RID: 17863 RVA: 0x0012361C File Offset: 0x0012181C
			bool IEqualityComparer.Equals(object x, object y)
			{
				if (x == null)
				{
					return y == null;
				}
				if (y != null && x.GetHashCode() == y.GetHashCode())
				{
					WeakReference weakReference = x as WeakReference;
					WeakReference weakReference2 = y as WeakReference;
					if (weakReference != null)
					{
						if (!weakReference.IsAlive)
						{
							return false;
						}
						x = weakReference.Target;
					}
					if (weakReference2 != null)
					{
						if (!weakReference2.IsAlive)
						{
							return false;
						}
						y = weakReference2.Target;
					}
					return x == y;
				}
				return false;
			}

			// Token: 0x060045C8 RID: 17864 RVA: 0x00123680 File Offset: 0x00121880
			int IEqualityComparer.GetHashCode(object obj)
			{
				return obj.GetHashCode();
			}
		}

		// Token: 0x020008A7 RID: 2215
		private sealed class EqualityWeakReference : WeakReference
		{
			// Token: 0x060045CA RID: 17866 RVA: 0x00123690 File Offset: 0x00121890
			internal EqualityWeakReference(object o)
				: base(o)
			{
				this._hashCode = o.GetHashCode();
			}

			// Token: 0x060045CB RID: 17867 RVA: 0x001236A5 File Offset: 0x001218A5
			public override bool Equals(object o)
			{
				return o != null && o.GetHashCode() == this._hashCode && (o == this || (this.IsAlive && o == this.Target));
			}

			// Token: 0x060045CC RID: 17868 RVA: 0x001236D4 File Offset: 0x001218D4
			public override int GetHashCode()
			{
				return this._hashCode;
			}

			// Token: 0x040037DB RID: 14299
			private int _hashCode;
		}
	}
}
