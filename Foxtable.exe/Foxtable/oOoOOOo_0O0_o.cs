using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb;

namespace Foxtable
{
	// Token: 0x0200004C RID: 76
	internal class oOoOOOo_0O0_o : StringConverter
	{
		// Token: 0x060002C4 RID: 708 RVA: 0x00007824 File Offset: 0x00005A24
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00007827 File Offset: 0x00005A27
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000782C File Offset: 0x00005A2C
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			List<string> list = new List<string>();
			list.Add("");
			try
			{
				foreach (string item in O00O0_oo_.O.o0o_.().Keys)
				{
					list.Add(item);
				}
			}
			finally
			{
				Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			try
			{
				foreach (string item2 in O00O0_oo_.oo___O0OO.0.().Keys)
				{
					list.Add(item2);
				}
			}
			finally
			{
				Dictionary<string, OO00OOO>.KeyCollection.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			return new TypeConverter.StandardValuesCollection(list);
		}
	}
}
