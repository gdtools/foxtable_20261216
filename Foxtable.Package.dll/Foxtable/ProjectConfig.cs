using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000434 RID: 1076
	[o_00__("1544")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[StandardModule]
	public sealed class ProjectConfig
	{
		// Token: 0x060046EA RID: 18154 RVA: 0x001CEDC3 File Offset: 0x001CCFC3
		public static void SaveConfigValue(string Name, object Value)
		{
			ConfigFunctions.SaveValue(Name, RuntimeHelpers.GetObjectValue(Value), O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], O00O0_oo_.O.oO__o.());
		}

		// Token: 0x060046EB RID: 18155 RVA: 0x001CEDEA File Offset: 0x001CCFEA
		public static object GetConfigValue(string Name, object DefaultValue)
		{
			return ConfigFunctions.GetValue(Name, RuntimeHelpers.GetObjectValue(DefaultValue), O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], O00O0_oo_.O.oO__o.());
		}

		// Token: 0x060046EC RID: 18156 RVA: 0x001CEE11 File Offset: 0x001CD011
		public static void RemoveConfigItem(string Name)
		{
			ConfigFunctions.RemoveItem(Name, O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], O00O0_oo_.O.oO__o.());
		}

		// Token: 0x060046ED RID: 18157 RVA: 0x001CEE32 File Offset: 0x001CD032
		public static void ClearConfigItem()
		{
			ConfigFunctions.ClearItmes(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()]);
		}

		// Token: 0x060046EE RID: 18158 RVA: 0x001CEE4D File Offset: 0x001CD04D
		public static void SaveAllConfigItem()
		{
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
		}
	}
}
