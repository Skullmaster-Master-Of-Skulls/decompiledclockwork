using System;
using System.Globalization;

namespace System.Collections.Specialized
{
	// Token: 0x020003AE RID: 942
	[Serializable]
	internal class CompatibleComparer : IEqualityComparer
	{
		// Token: 0x0600233D RID: 9021 RVA: 0x000A7331 File Offset: 0x000A5531
		internal CompatibleComparer(IComparer comparer, IHashCodeProvider hashCodeProvider)
		{
			this._comparer = comparer;
			this._hcp = hashCodeProvider;
		}

		// Token: 0x0600233E RID: 9022 RVA: 0x000A7348 File Offset: 0x000A5548
		public bool Equals(object a, object b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			try
			{
				if (this._comparer != null)
				{
					return this._comparer.Compare(a, b) == 0;
				}
				IComparable comparable = a as IComparable;
				if (comparable != null)
				{
					return comparable.CompareTo(b) == 0;
				}
			}
			catch (ArgumentException)
			{
				return false;
			}
			return a.Equals(b);
		}

		// Token: 0x0600233F RID: 9023 RVA: 0x000A73B8 File Offset: 0x000A55B8
		public int GetHashCode(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (this._hcp != null)
			{
				return this._hcp.GetHashCode(obj);
			}
			return obj.GetHashCode();
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06002340 RID: 9024 RVA: 0x000A73E3 File Offset: 0x000A55E3
		public IComparer Comparer
		{
			get
			{
				return this._comparer;
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06002341 RID: 9025 RVA: 0x000A73EB File Offset: 0x000A55EB
		public IHashCodeProvider HashCodeProvider
		{
			get
			{
				return this._hcp;
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06002342 RID: 9026 RVA: 0x000A73F3 File Offset: 0x000A55F3
		public static IComparer DefaultComparer
		{
			get
			{
				if (CompatibleComparer.defaultComparer == null)
				{
					CompatibleComparer.defaultComparer = new CaseInsensitiveComparer(CultureInfo.InvariantCulture);
				}
				return CompatibleComparer.defaultComparer;
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06002343 RID: 9027 RVA: 0x000A7416 File Offset: 0x000A5616
		public static IHashCodeProvider DefaultHashCodeProvider
		{
			get
			{
				if (CompatibleComparer.defaultHashProvider == null)
				{
					CompatibleComparer.defaultHashProvider = new CaseInsensitiveHashCodeProvider(CultureInfo.InvariantCulture);
				}
				return CompatibleComparer.defaultHashProvider;
			}
		}

		// Token: 0x04001FBB RID: 8123
		private IComparer _comparer;

		// Token: 0x04001FBC RID: 8124
		private static volatile IComparer defaultComparer;

		// Token: 0x04001FBD RID: 8125
		private IHashCodeProvider _hcp;

		// Token: 0x04001FBE RID: 8126
		private static volatile IHashCodeProvider defaultHashProvider;
	}
}
