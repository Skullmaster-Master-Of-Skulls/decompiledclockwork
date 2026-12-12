using System;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace System.Net
{
	// Token: 0x02000229 RID: 553
	internal class TrackingValidationObjectDictionary : StringDictionary
	{
		// Token: 0x06001453 RID: 5203 RVA: 0x0006B8A3 File Offset: 0x00069AA3
		internal TrackingValidationObjectDictionary(IDictionary<string, TrackingValidationObjectDictionary.ValidateAndParseValue> validators)
		{
			this.IsChanged = false;
			this.validators = validators;
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x0006B8BC File Offset: 0x00069ABC
		private void PersistValue(string key, string value, bool addValue)
		{
			key = key.ToLowerInvariant();
			if (!string.IsNullOrEmpty(value))
			{
				if (this.validators != null && this.validators.ContainsKey(key))
				{
					object obj = this.validators[key](value);
					if (this.internalObjects == null)
					{
						this.internalObjects = new Dictionary<string, object>();
					}
					if (addValue)
					{
						this.internalObjects.Add(key, obj);
						base.Add(key, obj.ToString());
					}
					else
					{
						this.internalObjects[key] = obj;
						base[key] = obj.ToString();
					}
				}
				else if (addValue)
				{
					base.Add(key, value);
				}
				else
				{
					base[key] = value;
				}
				this.IsChanged = true;
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06001455 RID: 5205 RVA: 0x0006B96F File Offset: 0x00069B6F
		// (set) Token: 0x06001456 RID: 5206 RVA: 0x0006B977 File Offset: 0x00069B77
		internal bool IsChanged { get; set; }

		// Token: 0x06001457 RID: 5207 RVA: 0x0006B980 File Offset: 0x00069B80
		internal object InternalGet(string key)
		{
			if (this.internalObjects != null && this.internalObjects.ContainsKey(key))
			{
				return this.internalObjects[key];
			}
			return base[key];
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x0006B9AC File Offset: 0x00069BAC
		internal void InternalSet(string key, object value)
		{
			if (this.internalObjects == null)
			{
				this.internalObjects = new Dictionary<string, object>();
			}
			this.internalObjects[key] = value;
			base[key] = value.ToString();
			this.IsChanged = true;
		}

		// Token: 0x1700043E RID: 1086
		public override string this[string key]
		{
			get
			{
				return base[key];
			}
			set
			{
				this.PersistValue(key, value, false);
			}
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x0006B9F6 File Offset: 0x00069BF6
		public override void Add(string key, string value)
		{
			this.PersistValue(key, value, true);
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x0006BA01 File Offset: 0x00069C01
		public override void Clear()
		{
			if (this.internalObjects != null)
			{
				this.internalObjects.Clear();
			}
			base.Clear();
			this.IsChanged = true;
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x0006BA23 File Offset: 0x00069C23
		public override void Remove(string key)
		{
			if (this.internalObjects != null && this.internalObjects.ContainsKey(key))
			{
				this.internalObjects.Remove(key);
			}
			base.Remove(key);
			this.IsChanged = true;
		}

		// Token: 0x04001615 RID: 5653
		private IDictionary<string, object> internalObjects;

		// Token: 0x04001616 RID: 5654
		private readonly IDictionary<string, TrackingValidationObjectDictionary.ValidateAndParseValue> validators;

		// Token: 0x02000768 RID: 1896
		// (Invoke) Token: 0x0600422B RID: 16939
		internal delegate object ValidateAndParseValue(object valueToValidate);
	}
}
