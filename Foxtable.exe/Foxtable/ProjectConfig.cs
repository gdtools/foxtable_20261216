using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000444 RID: 1092
	[o_00__("1544")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[StandardModule]
	public sealed class ProjectConfig
	{
		// Token: 0x0600499C RID: 18844 RVA: 0x00202A8B File Offset: 0x00200C8B
		public static void SaveConfigValue(string Name, object Value)
		{
			ConfigFunctions.SaveValue(Name, RuntimeHelpers.GetObjectValue(Value), O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], O00O0_oo_.O.oO__o.());
		}

		// Token: 0x0600499D RID: 18845 RVA: 0x00202AB2 File Offset: 0x00200CB2
		public static object GetConfigValue(string Name, object DefaultValue)
		{
			return ConfigFunctions.GetValue(Name, RuntimeHelpers.GetObjectValue(DefaultValue), O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], O00O0_oo_.O.oO__o.());
		}

		// Token: 0x0600499E RID: 18846 RVA: 0x00202AD9 File Offset: 0x00200CD9
		public static void RemoveConfigItem(string Name)
		{
			ConfigFunctions.RemoveItem(Name, O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], O00O0_oo_.O.oO__o.());
		}

		// Token: 0x0600499F RID: 18847 RVA: 0x00202AFA File Offset: 0x00200CFA
		public static void ClearConfigItem()
		{
			ConfigFunctions.ClearItmes(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()]);
		}

		// Token: 0x060049A0 RID: 18848 RVA: 0x00202B15 File Offset: 0x00200D15
		public static void SaveAllConfigItem()
		{
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
		}
	}
}
