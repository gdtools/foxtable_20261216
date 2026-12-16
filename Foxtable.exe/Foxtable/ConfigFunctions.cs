using System;
using System.ComponentModel;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000448 RID: 1096
	[EditorBrowsable(EditorBrowsableState.Never)]
	[StandardModule]
	public sealed class ConfigFunctions
	{
		// Token: 0x060049FF RID: 18943 RVA: 0x0020BAE8 File Offset: 0x00209CE8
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

		// Token: 0x06004A00 RID: 18944 RVA: 0x0020BB9C File Offset: 0x00209D9C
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

		// Token: 0x06004A01 RID: 18945 RVA: 0x0020BC10 File Offset: 0x00209E10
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

		// Token: 0x06004A02 RID: 18946 RVA: 0x0020BC60 File Offset: 0x00209E60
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
