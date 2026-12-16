using System;
using System.ComponentModel;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000437 RID: 1079
	[EditorBrowsable(EditorBrowsableState.Never)]
	[StandardModule]
	public sealed class ConfigFunctions
	{
		// Token: 0x0600474A RID: 18250 RVA: 0x001D73CC File Offset: 0x001D55CC
		public static void SaveValue(string Name, object Value, DataTable dt, string ProjectIdentify)
		{
			if (Value == null)
			{
				Value = "";
			}
			DataRow dataRow = dt.Rows.Find(new object[]
			{
				o__Oo__OOO0_.EncryptText(Name, "Config", ProjectIdentify.Substring(6)),
				oooOo.oo._oo.
			});
			if (dataRow == null)
			{
				dataRow = dt.NewRow();
				dataRow["Name"] = o__Oo__OOO0_.EncryptText(Name, "Config", ProjectIdentify.Substring(6));
				dataRow["Type"] = oooOo.oo._oo.;
				dt.Rows.Add(dataRow);
			}
			dataRow["Config"] = o__Oo__OOO0_.EncryptText(Value.ToString(), Name, ProjectIdentify.Substring(6));
			OooOOoOOo.oO.Oo_OO.(dataRow);
		}

		// Token: 0x0600474B RID: 18251 RVA: 0x001D7480 File Offset: 0x001D5680
		public static object GetValue(string Name, object DefaultValue, DataTable dt, string ProjectIdentify)
		{
			DataRow dataRow = dt.Rows.Find(new object[]
			{
				o__Oo__OOO0_.EncryptText(Name, "Config", ProjectIdentify.Substring(6)),
				oooOo.oo._oo.
			});
			object result;
			if (dataRow == null || dataRow.IsNull("Config"))
			{
				result = DefaultValue;
			}
			else
			{
				result = o__Oo__OOO0_.DecryptText(dataRow["Config"].ToString(), Name, ProjectIdentify.Substring(6));
			}
			return result;
		}

		// Token: 0x0600474C RID: 18252 RVA: 0x001D74F4 File Offset: 0x001D56F4
		public static void RemoveItem(string Name, DataTable dt, string ProjectIdentify)
		{
			DataRow dataRow = dt.Rows.Find(new object[]
			{
				o__Oo__OOO0_.EncryptText(Name, "Config", ProjectIdentify.Substring(6)),
				oooOo.oo._oo.
			});
			if (dataRow != null)
			{
				dataRow.Delete();
				OooOOoOOo.oO.Oo_OO.(dataRow);
			}
		}

		// Token: 0x0600474D RID: 18253 RVA: 0x001D7544 File Offset: 0x001D5744
		public static void ClearItmes(DataTable dt)
		{
			foreach (DataRow dataRow in dt.Select("[Type] = " + Conversions.ToString(16), "", DataViewRowState.CurrentRows))
			{
				dataRow.Delete();
				OooOOoOOo.oO.Oo_OO.(dataRow);
			}
		}
	}
}
