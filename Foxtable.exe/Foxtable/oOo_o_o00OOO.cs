using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000CD RID: 205
	internal class oOo_o_o00OOO
	{
		// Token: 0x06000926 RID: 2342 RVA: 0x0004BDD2 File Offset: 0x00049FD2
		[CompilerGenerated]
		internal DataSet <<EMPTY_NAME>>()
		{
			return this.oo_OO.o_0000O0.;
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0004BDDA File Offset: 0x00049FDA
		[CompilerGenerated]
		internal void <<EMPTY_NAME>>(DataSet A_0)
		{
			this.oo_OO.o_0000O0. = A_0;
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x0004BDE3 File Offset: 0x00049FE3
		[CompilerGenerated]
		internal DataSet <<EMPTY_NAME>>()
		{
			return this.o0o_o_.o0o_.;
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0004BDEB File Offset: 0x00049FEB
		[CompilerGenerated]
		internal void <<EMPTY_NAME>>(DataSet A_0)
		{
			this.o0o_o_.o0o_. = A_0;
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0004BDF4 File Offset: 0x00049FF4
		[CompilerGenerated]
		internal TableCollection <<EMPTY_NAME>>()
		{
			return this.oo_OO.o_0000O0.;
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0004BDFC File Offset: 0x00049FFC
		[CompilerGenerated]
		internal void <<EMPTY_NAME>>(TableCollection A_0)
		{
			this.oo_OO.o_0000O0. = A_0;
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0004BE05 File Offset: 0x0004A005
		[CompilerGenerated]
		internal DataTableCollection <<EMPTY_NAME>>()
		{
			return this.O._ooo0__.;
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0004BE0D File Offset: 0x0004A00D
		[CompilerGenerated]
		internal void <<EMPTY_NAME>>(DataTableCollection A_0)
		{
			this.O._ooo0__. = A_0;
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0004BE16 File Offset: 0x0004A016
		[CompilerGenerated]
		internal Dictionary<string, OOOoO__0_o0> <<EMPTY_NAME>>()
		{
			return this.oo_OO.o_0000O0.;
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0004BE1E File Offset: 0x0004A01E
		[CompilerGenerated]
		internal void <<EMPTY_NAME>>(Dictionary<string, OOOoO__0_o0> A_0)
		{
			this.oo_OO.o_0000O0. = A_0;
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0004BE27 File Offset: 0x0004A027
		internal void <<EMPTY_NAME>>()
		{
			this.O._ooo0__.(O00O0_oo_.O_._0o_Oo0.());
			this.o0o_o_.o0o_.(O00O0_oo_.o0._OO.());
			this.O._ooo0__.(OO_00oOO.Tables);
			this.O._ooo0__.(OO_00oOO.DataTables);
			this.O._ooo0__.(O00O0_oo_.o.0_o0.());
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0004BE60 File Offset: 0x0004A060
		internal void <<EMPTY_NAME>>()
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				DataSet[] array = new DataSet[]
				{
					this.oo0.ooOo_OO0O.(),
					this.o.OOoOO.()
				};
				IL_22:
				num2 = 3;
				foreach (DataSet dataSet in array)
				{
					IL_33:
					num2 = 4;
					if (dataSet != null)
					{
						IL_39:
						num2 = 6;
						if (dataSet != O00O0_oo_.O_._0o_Oo0.())
						{
							IL_44:
							num2 = 8;
							dataSet.Reset();
							IL_4D:
							num2 = 9;
							dataSet.Dispose();
						}
					}
					IL_57:
					num2 = 10;
				}
				IL_68:
				num2 = 11;
				this.O._ooo0__.(null);
				IL_72:
				num2 = 12;
				this.o0o_o_.o0o_.(null);
				IL_7C:
				num2 = 13;
				if (this.o.OOoOO.() == null)
				{
					goto IL_14C;
				}
				IL_8A:
				num2 = 14;
				IEnumerator<DataTable> enumerator = this.o.OOoOO.().GetEnumerator();
				while (enumerator.MoveNext())
				{
					DataTable dataTable = enumerator.Current;
					IL_A5:
					num2 = 15;
					if (dataTable.o._oo. != null)
					{
						IL_B1:
						num2 = 16;
						dataTable.o._oo.._Rows = null;
						IL_C1:
						num2 = 17;
						dataTable.o._oo. = null;
						IL_CC:
						num2 = 18;
						dataTable.OO_o0._O0O0..ooo0ooOOOo_.O..Clear();
						IL_E0:
						num2 = 19;
						dataTable.OO_o0._O0O0..ooo0ooOOOo_.O. = null;
						IL_F0:
						num2 = 20;
						dataTable.OO_o0._O0O0. = null;
						IL_FB:
						num2 = 21;
						dataTable._DataTable = null;
					}
					IL_106:
					num2 = 22;
				}
				IL_112:
				num2 = 23;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_120:
				num2 = 24;
				this.o.OOoOO.().Oo_0OO_O.o0O_..Clear();
				IL_133:
				num2 = 25;
				this.o.OOoOO.().Oo_0OO_O.o0O_. = null;
				IL_142:
				num2 = 26;
				this.O._ooo0__.(null);
				IL_14C:
				num2 = 27;
				if (this.O._ooo0__.() == null)
				{
					goto IL_1A1;
				}
				IL_157:
				num2 = 28;
				IEnumerator<Table> enumerator2 = this.O._ooo0__.().GetEnumerator();
				while (enumerator2.MoveNext())
				{
					Table table = enumerator2.Current;
					IL_172:
					num2 = 29;
					table.OO.oOOO0o. = null;
					IL_17D:
					num2 = 30;
				}
				IL_189:
				num2 = 31;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
				IL_197:
				num2 = 32;
				this.O._ooo0__.(null);
				IL_1A1:
				num2 = 33;
				if (this.O._ooo0__.() == null)
				{
					goto IL_1C4;
				}
				IL_1AC:
				num2 = 34;
				this.O._ooo0__.().Clear();
				IL_1BA:
				num2 = 35;
				this.O._ooo0__.(null);
				IL_1C4:
				goto IL_2A6;
				IL_1C9:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_267:
				goto IL_29B;
				IL_269:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_279:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_269;
			}
			IL_29B:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2A6:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x04000341 RID: 833
		[CompilerGenerated]
		private DataSet <<EMPTY_NAME>>;

		// Token: 0x04000342 RID: 834
		[CompilerGenerated]
		private DataSet <<EMPTY_NAME>>;

		// Token: 0x04000343 RID: 835
		[CompilerGenerated]
		private TableCollection <<EMPTY_NAME>>;

		// Token: 0x04000344 RID: 836
		[CompilerGenerated]
		private DataTableCollection <<EMPTY_NAME>>;

		// Token: 0x04000345 RID: 837
		[CompilerGenerated]
		private Dictionary<string, OOOoO__0_o0> <<EMPTY_NAME>>;
	}
}
