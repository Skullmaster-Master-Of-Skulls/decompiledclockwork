using System;
using System.Collections.Generic;

namespace Telerik.Web.UI.PersistenceFramework
{
	/// <summary>
	/// StateSerializer interface that should be implemented by different serializers used by the StatePersisters
	/// </summary>
	// Token: 0x02000497 RID: 1175
	public interface IStateSerializer
	{
		/// <summary>
		/// Serialize the provided control's state to require format.
		/// </summary>
		/// <param name="state">Control's state object.</param>
		/// <returns>Serialized state as a string</returns>
		// Token: 0x060029D0 RID: 10704
		string Serialize(RadControlState state);

		/// <summary>
		/// Serialize the provided control's state to require format.
		/// </summary>
		/// <param name="state">Collection of controls' state object.</param>
		/// <returns>Serialized state as a string</returns>
		// Token: 0x060029D1 RID: 10705
		string Serialize(List<RadControlState> state);

		/// <summary>
		/// Deserialize formated string back to RadControlState object
		/// </summary>
		/// <param name="stateData">Serialized state string</param>
		/// <returns>RadControlState object ready to be applied to the control by the StatePersister</returns>
		// Token: 0x060029D2 RID: 10706
		RadControlState Deserialize(string stateData);

		/// <summary>
		/// Deserialize formated string back to RadControlState collection of objects
		/// </summary>
		/// <param name="stateData">Serialized state string</param>
		/// <returns>RadControlState objects ready to be applied to the control by the StatePersister</returns>
		// Token: 0x060029D3 RID: 10707
		List<RadControlState> DeserializeCollection(string stateData);
	}
}
