using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000477 RID: 1143
	internal sealed class MethodParametersDictionary : IDictionary<string, MethodParameterValue>, ICollection<KeyValuePair<string, MethodParameterValue>>, IEnumerable<KeyValuePair<string, MethodParameterValue>>, IEnumerable, IStateManager
	{
		// Token: 0x06003864 RID: 14436 RVA: 0x000B7AB2 File Offset: 0x000B5CB2
		internal void CallOnParametersChanged()
		{
			this.OnParametersChanged(EventArgs.Empty);
		}

		// Token: 0x06003865 RID: 14437 RVA: 0x000B7ABF File Offset: 0x000B5CBF
		private void OnParametersChanged(EventArgs e)
		{
			if (this._parametersChangedHandler != null)
			{
				this._parametersChangedHandler(this, e);
			}
		}

		// Token: 0x140000BC RID: 188
		// (add) Token: 0x06003866 RID: 14438 RVA: 0x000B7AD6 File Offset: 0x000B5CD6
		// (remove) Token: 0x06003867 RID: 14439 RVA: 0x000B7AEF File Offset: 0x000B5CEF
		public event EventHandler ParametersChanged
		{
			add
			{
				this._parametersChangedHandler = (EventHandler)Delegate.Combine(this._parametersChangedHandler, value);
			}
			remove
			{
				this._parametersChangedHandler = (EventHandler)Delegate.Remove(this._parametersChangedHandler, value);
			}
		}

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x06003868 RID: 14440 RVA: 0x000B7B08 File Offset: 0x000B5D08
		public int Count
		{
			get
			{
				return this.InnerDictionary.Count;
			}
		}

		// Token: 0x06003869 RID: 14441 RVA: 0x000B7B18 File Offset: 0x000B5D18
		private void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				Pair pair = (Pair)savedState;
				string[] array = (string[])pair.First;
				object[] array2 = (object[])pair.Second;
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i];
					MethodParameterValue methodParameterValue = new MethodParameterValue();
					this.Add(text, methodParameterValue);
					((IStateManager)methodParameterValue).LoadViewState(array2[i]);
				}
			}
		}

		// Token: 0x0600386A RID: 14442 RVA: 0x000B7B78 File Offset: 0x000B5D78
		private object SaveViewState()
		{
			bool flag = false;
			int count = this.Count;
			string[] array = new string[count];
			object[] array2 = new object[count];
			int num = 0;
			foreach (KeyValuePair<string, MethodParameterValue> keyValuePair in this.InnerDictionary)
			{
				array[num] = keyValuePair.Key;
				array2[num] = ((IStateManager)keyValuePair.Value).SaveViewState();
				if (array2[num] != null)
				{
					flag = true;
				}
				num++;
			}
			if (!flag)
			{
				return null;
			}
			return new Pair(array, array2);
		}

		// Token: 0x0600386B RID: 14443 RVA: 0x000B7C18 File Offset: 0x000B5E18
		private void TrackViewState()
		{
			this._tracking = true;
			foreach (MethodParameterValue methodParameterValue in this.InnerDictionary.Values)
			{
				((IStateManager)methodParameterValue).TrackViewState();
			}
		}

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x0600386C RID: 14444 RVA: 0x000B7C78 File Offset: 0x000B5E78
		private Dictionary<string, MethodParameterValue> InnerDictionary
		{
			get
			{
				if (this._innerDictionary == null)
				{
					this._innerDictionary = new Dictionary<string, MethodParameterValue>();
				}
				return this._innerDictionary;
			}
		}

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x0600386D RID: 14445 RVA: 0x000B7C93 File Offset: 0x000B5E93
		public ICollection<string> Keys
		{
			get
			{
				return this.InnerDictionary.Keys;
			}
		}

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x0600386E RID: 14446 RVA: 0x000B7CA0 File Offset: 0x000B5EA0
		public ICollection<MethodParameterValue> Values
		{
			get
			{
				return this.InnerDictionary.Values;
			}
		}

		// Token: 0x17001088 RID: 4232
		public MethodParameterValue this[string key]
		{
			get
			{
				return this.InnerDictionary[key];
			}
			set
			{
				this.InnerDictionary[key] = value;
				if (value != null)
				{
					value.SetOwner(this);
				}
			}
		}

		// Token: 0x06003871 RID: 14449 RVA: 0x000B7CD4 File Offset: 0x000B5ED4
		public void Add(string key, MethodParameterValue value)
		{
			this.InnerDictionary.Add(key, value);
			if (value != null)
			{
				value.SetOwner(this);
				if (this._tracking)
				{
					((IStateManager)value).TrackViewState();
				}
			}
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x000B7CFB File Offset: 0x000B5EFB
		public bool ContainsKey(string key)
		{
			return this.InnerDictionary.ContainsKey(key);
		}

		// Token: 0x06003873 RID: 14451 RVA: 0x000B7D0C File Offset: 0x000B5F0C
		public bool Remove(string key)
		{
			if (this.InnerDictionary.ContainsKey(key))
			{
				MethodParameterValue methodParameterValue = this.InnerDictionary[key];
				if (methodParameterValue != null)
				{
					methodParameterValue.SetOwner(null);
				}
			}
			return this.InnerDictionary.Remove(key);
		}

		// Token: 0x06003874 RID: 14452 RVA: 0x000B7D4A File Offset: 0x000B5F4A
		public bool TryGetValue(string key, out MethodParameterValue value)
		{
			return this.InnerDictionary.TryGetValue(key, out value);
		}

		// Token: 0x06003875 RID: 14453 RVA: 0x000B7D59 File Offset: 0x000B5F59
		void ICollection<KeyValuePair<string, MethodParameterValue>>.Clear()
		{
			this.InnerDictionary.Clear();
		}

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x06003876 RID: 14454 RVA: 0x000B7D66 File Offset: 0x000B5F66
		bool ICollection<KeyValuePair<string, MethodParameterValue>>.IsReadOnly
		{
			get
			{
				return ((ICollection<KeyValuePair<string, MethodParameterValue>>)this.InnerDictionary).IsReadOnly;
			}
		}

		// Token: 0x06003877 RID: 14455 RVA: 0x000B7D73 File Offset: 0x000B5F73
		void ICollection<KeyValuePair<string, MethodParameterValue>>.Add(KeyValuePair<string, MethodParameterValue> item)
		{
			this.Add(item.Key, item.Value);
		}

		// Token: 0x06003878 RID: 14456 RVA: 0x000B7D89 File Offset: 0x000B5F89
		bool ICollection<KeyValuePair<string, MethodParameterValue>>.Contains(KeyValuePair<string, MethodParameterValue> item)
		{
			return ((ICollection<KeyValuePair<string, MethodParameterValue>>)this.InnerDictionary).Contains(item);
		}

		// Token: 0x06003879 RID: 14457 RVA: 0x000B7D97 File Offset: 0x000B5F97
		void ICollection<KeyValuePair<string, MethodParameterValue>>.CopyTo(KeyValuePair<string, MethodParameterValue>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<string, MethodParameterValue>>)this.InnerDictionary).CopyTo(array, arrayIndex);
		}

		// Token: 0x0600387A RID: 14458 RVA: 0x000B7DA6 File Offset: 0x000B5FA6
		bool ICollection<KeyValuePair<string, MethodParameterValue>>.Remove(KeyValuePair<string, MethodParameterValue> item)
		{
			return ((ICollection<KeyValuePair<string, MethodParameterValue>>)this.InnerDictionary).Remove(item);
		}

		// Token: 0x0600387B RID: 14459 RVA: 0x000B7DB4 File Offset: 0x000B5FB4
		public IEnumerator<KeyValuePair<string, MethodParameterValue>> GetEnumerator()
		{
			return this.InnerDictionary.GetEnumerator();
		}

		// Token: 0x0600387C RID: 14460 RVA: 0x000B7DC6 File Offset: 0x000B5FC6
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x0600387D RID: 14461 RVA: 0x000B7DCE File Offset: 0x000B5FCE
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._tracking;
			}
		}

		// Token: 0x0600387E RID: 14462 RVA: 0x000B7DD6 File Offset: 0x000B5FD6
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		// Token: 0x0600387F RID: 14463 RVA: 0x000B7DDF File Offset: 0x000B5FDF
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x06003880 RID: 14464 RVA: 0x000B7DE7 File Offset: 0x000B5FE7
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x04002283 RID: 8835
		private bool _tracking;

		// Token: 0x04002284 RID: 8836
		private EventHandler _parametersChangedHandler;

		// Token: 0x04002285 RID: 8837
		private Dictionary<string, MethodParameterValue> _innerDictionary;
	}
}
