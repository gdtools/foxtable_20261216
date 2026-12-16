using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Foxtable.My.Resources;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000397 RID: 919
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u30020\u3000\u3002\u3000 : Form
	{
		// Token: 0x06003C6A RID: 15466 RVA: 0x001B679D File Offset: 0x001B499D
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.OO.o__0o_o0o. != null)
			{
				this.OO.o__0o_o0o..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x06003C6B RID: 15467 RVA: 0x001B67BC File Offset: 0x001B49BC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OO.o__0o_o0o.(new C1FlexGrid());
			this.O.0OoO0oO.(new C1Button());
			this.o_.oOO0_o_o.(new C1Button());
			this.ooo._.(new C1Button());
			((ISupportInitialize)this.O.0OoO0oO.()).BeginInit();
			base.SuspendLayout();
			this.O.0OoO0oO.().ColumnInfo = "2,1,0,20,0,0,Columns:";
			this.O.0OoO0oO.().ExtendLastCol = true;
			this.O.0OoO0oO.().Location = new Point(12, 12);
			this.O.0OoO0oO.().Name = "C1FlexGrid1";
			this.O.0OoO0oO.().Rows.Count = 1;
			this.O.0OoO0oO.().Rows.DefaultSize = 19;
			this.O.0OoO0oO.().Rows.Fixed = 0;
			this.O.0OoO0oO.().Size = new Size(260, 342);
			this.O.0OoO0oO.().TabIndex = 0;
			this.O.0OoO0oO.().SelectionMode = SelectionModeEnum.Row;
			this.O.0OoO0oO.().FocusRect = FocusRectEnum.None;
			this.O.0OoO0oO.().DialogResult = DialogResult.OK;
			this.O.0OoO0oO.().Location = new Point(278, 301);
			this.O.0OoO0oO.().Name = "btnOK";
			this.O.0OoO0oO.().Size = new Size(75, 23);
			this.O.0OoO0oO.().TabIndex = 2;
			this.O.0OoO0oO.().Text = "确定";
			this.O.0OoO0oO.().UseVisualStyleBackColor = true;
			this.o_.oOO0_o_o.().DialogResult = DialogResult.Cancel;
			this.o_.oOO0_o_o.().Location = new Point(278, 331);
			this.o_.oOO0_o_o.().Name = "btnCancel";
			this.o_.oOO0_o_o.().Size = new Size(75, 23);
			this.o_.oOO0_o_o.().TabIndex = 3;
			this.o_.oOO0_o_o.().Text = "取消";
			this.o_.oOO0_o_o.().UseVisualStyleBackColor = true;
			this.ooo._.().Location = new Point(278, 12);
			this.ooo._.().Name = "Button1";
			this.ooo._.().Size = new Size(75, 23);
			this.ooo._.().TabIndex = 1;
			this.ooo._.().Text = "全选";
			this.ooo._.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(363, 367);
			base.Controls.Add(this.ooo._.());
			base.Controls.Add(this.o_.oOO0_o_o.());
			base.Controls.Add(this.O.0OoO0oO.());
			base.Controls.Add(this.O.0OoO0oO.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O0..o...";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "选择列";
			((ISupportInitialize)this.O.0OoO0oO.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x06003C6C RID: 15468 RVA: 0x001B6AC6 File Offset: 0x001B4CC6
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.OO.o__0o_o0o.;
		}

		// Token: 0x06003C6D RID: 15469 RVA: 0x001B6ACE File Offset: 0x001B4CCE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.OO.o__0o_o0o. = A_0;
		}

		// Token: 0x06003C6E RID: 15470 RVA: 0x001B6AD7 File Offset: 0x001B4CD7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO.o__0o_o0o.;
		}

		// Token: 0x06003C6F RID: 15471 RVA: 0x001B6ADF File Offset: 0x001B4CDF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.OO.o__0o_o0o. = A_0;
		}

		// Token: 0x06003C70 RID: 15472 RVA: 0x001B6AE8 File Offset: 0x001B4CE8
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOoO00o.0_O_o.;
		}

		// Token: 0x06003C71 RID: 15473 RVA: 0x001B6AF0 File Offset: 0x001B4CF0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oOoO00o.0_O_o. = A_0;
		}

		// Token: 0x06003C72 RID: 15474 RVA: 0x001B6AF9 File Offset: 0x001B4CF9
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0O.0_oO_0o0.;
		}

		// Token: 0x06003C73 RID: 15475 RVA: 0x001B6B04 File Offset: 0x001B4D04
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO.o_Oo_.);
			C1Button o0O.0_oO_0o0. = this.O0O.0_oO_0o0.;
			if (o0O.0_oO_0o0. != null)
			{
				o0O.0_oO_0o0..Click -= value;
			}
			this.O0O.0_oO_0o0. = A_0;
			o0O.0_oO_0o0. = this.O0O.0_oO_0o0.;
			if (o0O.0_oO_0o0. != null)
			{
				o0O.0_oO_0o0..Click += value;
			}
		}

		// Token: 0x06003C74 RID: 15476 RVA: 0x001B6B48 File Offset: 0x001B4D48
		public o\u3000\u3002\u30020\u3000\u3002\u3000(OleDbConnection A_0, OO00OOO A_1, string A_2, string A_3)
		{
			base.FormClosed += this.O.0OoO0oO.;
			this.OO.o__0o_o0o. = a.oOoO.o_o00000.().ToBitmap();
			int num2;
			int num5;
			object obj3;
			try
			{
				IL_28:
				int num = 1;
				this.O.0OoO0oO.();
				IL_30:
				num = 2;
				Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
				IL_47:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_4E:
				num = 4;
				if ((A_0 == null || !O__OO0__O.OO_.0oo00Oo0O_.(A_0)) && (A_1 == null || A_1.Oo.o00. != DataServerTypeEnum.Oracle))
				{
					goto IL_B8;
				}
				IL_67:
				num = 5;
				string[] array = A_2.Split(new char[]
				{
					'"',
					'.'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_82:
				num = 6;
				string text = string.Concat(new string[]
				{
					"select column_name from all_tab_columns Where  table_name = '",
					array[1],
					"' And owner = '",
					array[0],
					"'"
				});
				goto IL_107;
				IL_B8:
				num = 8;
				if (A_2.IndexOf("].[") <= 0 || !A_2.StartsWith("[") || !A_2.EndsWith("]"))
				{
					goto IL_F3;
				}
				IL_E2:
				num = 9;
				text = "Select * from " + A_2;
				goto IL_107;
				IL_F3:
				num = 11;
				text = "Select * from [" + A_2 + "]";
				IL_107:
				num = 12;
				ArrayList arrayList = new ArrayList();
				IL_111:
				num = 13;
				ArrayList arrayList2 = new ArrayList();
				IL_11B:
				num = 14;
				string[] array2 = A_3.Split(new char[]
				{
					','
				});
				IL_132:
				num = 15;
				foreach (string value in array2)
				{
					IL_145:
					num = 16;
					arrayList.Add(value);
					IL_152:
					num = 17;
				}
				IL_163:
				num = 18;
				this.O.0OoO0oO.().Rows.Count = 0;
				IL_177:
				num = 19;
				DataTable dataTable = new DataTable();
				IL_181:
				num = 20;
				if (A_0 == null)
				{
					goto IL_1BB;
				}
				IL_187:
				num = 21;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text, A_0);
				IL_193:
				num = 22;
				oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
				IL_1A1:
				num = 23;
				if (!O__OO0__O.OO_.0oo00Oo0O_.(A_0))
				{
					goto IL_1C8;
				}
				IL_1AC:
				num = 24;
				oleDbDataAdapter.Fill(dataTable);
				goto IL_1C8;
				IL_1BB:
				num = 26;
				dataTable = A_1.o.00_0o.(text, true);
				IL_1C8:
				num = 27;
				if (dataTable.Rows.Count != 0)
				{
					goto IL_219;
				}
				IL_1D9:
				num = 28;
				foreach (DataColumn dataColumn in dataTable.PrimaryKey)
				{
					IL_1F1:
					num = 29;
					arrayList2.Add(dataColumn.ColumnName.ToLower());
					IL_208:
					num = 30;
				}
				IL_219:
				num = 31;
				if (A_0 == null || !O__OO0__O.OO_.0oo00Oo0O_.(A_0))
				{
					goto IL_29E;
				}
				IL_227:
				num = 32;
				IEnumerator enumerator = dataTable.Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow = (DataRow)obj;
					IL_248:
					num = 33;
					this.O.0OoO0oO.().AddItem("\t" + dataRow["COLUMN_NAME"].ToString());
					IL_272:
					num = 34;
				}
				IL_27E:
				num = 35;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
					goto IL_344;
				}
				goto IL_344;
				IL_29E:
				num = 37;
				C1FlexGrid c1FlexGrid = this.O.0OoO0oO.();
				IL_2A9:
				num = 38;
				IEnumerator enumerator2 = dataTable.Columns.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					DataColumn dataColumn2 = (DataColumn)obj2;
					IL_2CA:
					num = 39;
					c1FlexGrid.AddItem("\t" + dataColumn2.ColumnName);
					IL_2E6:
					num = 40;
					if (arrayList2.Contains(dataColumn2.ColumnName.ToLower()))
					{
						IL_2FE:
						num = 41;
						c1FlexGrid.SetCellImage(c1FlexGrid.Rows.Count - 1, 0, this.OO.o__0o_o0o.);
					}
					IL_31D:
					num = 42;
				}
				IL_329:
				num = 43;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
				IL_341:
				c1FlexGrid = null;
				IL_344:
				num = 45;
				C1FlexGrid c1FlexGrid2 = this.O.0OoO0oO.();
				IL_34F:
				num = 46;
				int num3 = c1FlexGrid2.Rows.Count - 1;
				for (int k = 0; k <= num3; k++)
				{
					IL_367:
					num = 47;
					string str = c1FlexGrid2.Rows[k][1].ToString();
					IL_385:
					num = 48;
					if (arrayList.Contains("[" + str + "]"))
					{
						IL_3A2:
						num = 49;
						c1FlexGrid2.SetCellCheck(k, 1, CheckEnum.Checked);
					}
					else
					{
						IL_3B2:
						num = 51;
						c1FlexGrid2.SetCellCheck(k, 1, CheckEnum.Unchecked);
					}
					IL_3C0:
					num = 52;
				}
				IL_3CF:
				c1FlexGrid2 = null;
				IL_3D2:
				goto IL_4FC;
				IL_3D7:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_4BD:
				goto IL_4F1;
				IL_4BF:
				num5 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_4CF:;
			}
			catch when (endfilter(obj3 is Exception & num2 != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_4BF;
			}
			IL_4F1:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_4FC:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003C75 RID: 15477 RVA: 0x001B7078 File Offset: 0x001B5278
		internal string <<EMPTY_NAME>>()
		{
			StringBuilder stringBuilder = new StringBuilder();
			C1FlexGrid c1FlexGrid = this.O.0OoO0oO.();
			int num = c1FlexGrid.Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				if (c1FlexGrid.GetCellCheck(i, 1) == CheckEnum.Checked)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append("[" + c1FlexGrid[i, 1].ToString() + "]");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003C76 RID: 15478 RVA: 0x001B70F8 File Offset: 0x001B52F8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new StringBuilder();
			C1FlexGrid c1FlexGrid = this.O.0OoO0oO.();
			int num = c1FlexGrid.Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				c1FlexGrid.SetCellCheck(i, 1, CheckEnum.Checked);
			}
		}

		// Token: 0x06003C77 RID: 15479 RVA: 0x001B7137 File Offset: 0x001B5337
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040018DD RID: 6365
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040018DE RID: 6366
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040018DF RID: 6367
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018E0 RID: 6368
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018E1 RID: 6369
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018E2 RID: 6370
		private string <<EMPTY_NAME>>;

		// Token: 0x040018E3 RID: 6371
		private Image <<EMPTY_NAME>>;
	}
}
