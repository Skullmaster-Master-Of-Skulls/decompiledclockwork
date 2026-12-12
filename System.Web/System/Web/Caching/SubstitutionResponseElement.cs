using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web.Compilation;
using System.Web.UI;

namespace System.Web.Caching
{
	/// <summary>Represents a managed delegate that can be called to insert dynamically generated output into an output-cache response. </summary>
	// Token: 0x02000895 RID: 2197
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Unrestricted)]
	[Serializable]
	public class SubstitutionResponseElement : ResponseElement
	{
		/// <summary>Gets a reference to the substitution callback method.</summary>
		/// <returns>A callback method reference.</returns>
		// Token: 0x17001CCA RID: 7370
		// (get) Token: 0x06006716 RID: 26390 RVA: 0x0016BD67 File Offset: 0x00169F67
		public HttpResponseSubstitutionCallback Callback
		{
			get
			{
				return this._callback;
			}
		}

		// Token: 0x06006717 RID: 26391 RVA: 0x0016931A File Offset: 0x0016751A
		private SubstitutionResponseElement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.SubstitutionResponseElement" /> class.</summary>
		/// <param name="callback">The static substitution callback that was set as part of the response for an output-cached page.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="callback" /> is <see langword="null" />. </exception>
		// Token: 0x06006718 RID: 26392 RVA: 0x0016BD6F File Offset: 0x00169F6F
		public SubstitutionResponseElement(HttpResponseSubstitutionCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			this._callback = callback;
		}

		// Token: 0x06006719 RID: 26393 RVA: 0x0016BD8C File Offset: 0x00169F8C
		[OnSerializing]
		private void OnSerializingMethod(StreamingContext context)
		{
			this._targetTypeName = Util.GetAssemblyQualifiedTypeName(this._callback.Method.ReflectedType);
			this._methodName = this._callback.Method.Name;
		}

		// Token: 0x0600671A RID: 26394 RVA: 0x0016BDC0 File Offset: 0x00169FC0
		[OnDeserialized]
		private void OnDeserializedMethod(StreamingContext context)
		{
			Type type = BuildManager.GetType(this._targetTypeName, true, false);
			this._callback = (HttpResponseSubstitutionCallback)Delegate.CreateDelegate(typeof(HttpResponseSubstitutionCallback), type, this._methodName);
		}

		// Token: 0x0400353F RID: 13631
		[NonSerialized]
		private HttpResponseSubstitutionCallback _callback;

		// Token: 0x04003540 RID: 13632
		private string _targetTypeName;

		// Token: 0x04003541 RID: 13633
		private string _methodName;
	}
}
