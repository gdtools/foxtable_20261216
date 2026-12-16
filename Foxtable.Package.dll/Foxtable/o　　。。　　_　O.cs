using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200036A RID: 874
	[DesignerGenerated]
	internal partial class o\u3000\u3000\u3002\u3002\u3000\u3000_\u3000O\u3000 : Form
	{
		// Token: 0x060036DF RID: 14047 RVA: 0x00174690 File Offset: 0x00172890
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.OOo_0o0oo.0. != null)
				{
					this.OOo_0o0oo.0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060036E0 RID: 14048 RVA: 0x001746D0 File Offset: 0x001728D0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(o\u3000\u3000\u3002\u3002\u3000\u3000_\u3000O\u3000));
			this.OOo_0o0oo.0.(new C1FlexGrid());
			this.OOo_0o0oo.0.(new C1Button());
			((ISupportInitialize)this.oO0.__OOO.()).BeginInit();
			base.SuspendLayout();
			this.oO0.__OOO.().AllowDragging = AllowDraggingEnum.None;
			this.oO0.__OOO.().AllowEditing = false;
			this.oO0.__OOO.().AllowResizing = AllowResizingEnum.None;
			this.oO0.__OOO.().ColumnInfo = "9,0,0,20,0,115,Columns:";
			this.oO0.__OOO.().FocusRect = FocusRectEnum.Solid;
			this.oO0.__OOO.().Font = new Font("宋体", 12f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.oO0.__OOO.().Location = new Point(12, 10);
			this.oO0.__OOO.().Name = "C1FlexGrid1";
			this.oO0.__OOO.().Rows.Count = 9;
			this.oO0.__OOO.().Rows.DefaultSize = 23;
			this.oO0.__OOO.().Rows.Fixed = 0;
			this.oO0.__OOO.().ScrollBars = ScrollBars.None;
			this.oO0.__OOO.().Size = new Size(285, 285);
			this.oO0.__OOO.().StyleInfo = componentResourceManager.GetString("C1FlexGrid1.StyleInfo");
			this.oO0.__OOO.().TabIndex = 0;
			this.oO0.__OOO.().Location = new Point(232, 301);
			this.oO0.__OOO.().Name = "btnMore";
			this.oO0.__OOO.().Size = new Size(64, 23);
			this.oO0.__OOO.().TabIndex = 3;
			this.oO0.__OOO.().Text = "更多...";
			this.oO0.__OOO.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(308, 332);
			base.Controls.Add(this.oO0.__OOO.());
			base.Controls.Add(this.oO0.__OOO.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O......0";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "常用符号";
			((ISupportInitialize)this.oO0.__OOO.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x060036E1 RID: 14049 RVA: 0x00174921 File Offset: 0x00172B21
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.OOo_0o0oo.0.;
		}

		// Token: 0x060036E2 RID: 14050 RVA: 0x0017492C File Offset: 0x00172B2C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			EventHandler value = new EventHandler(this.o0.o_o_Oo__ooo.);
			C1FlexGrid ooo_0o0oo.0. = this.OOo_0o0oo.0.;
			if (ooo_0o0oo.0. != null)
			{
				ooo_0o0oo.0..DoubleClick -= value;
			}
			this.OOo_0o0oo.0. = A_0;
			ooo_0o0oo.0. = this.OOo_0o0oo.0.;
			if (ooo_0o0oo.0. != null)
			{
				ooo_0o0oo.0..DoubleClick += value;
			}
		}

		// Token: 0x060036E3 RID: 14051 RVA: 0x0017496F File Offset: 0x00172B6F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOo_0o0oo.0.;
		}

		// Token: 0x060036E4 RID: 14052 RVA: 0x00174978 File Offset: 0x00172B78
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO0.__OOO.);
			C1Button ooo_0o0oo.0. = this.OOo_0o0oo.0.;
			if (ooo_0o0oo.0. != null)
			{
				ooo_0o0oo.0..Click -= value;
			}
			this.OOo_0o0oo.0. = A_0;
			ooo_0o0oo.0. = this.OOo_0o0oo.0.;
			if (ooo_0o0oo.0. != null)
			{
				ooo_0o0oo.0..Click += value;
			}
		}

		// Token: 0x060036E5 RID: 14053 RVA: 0x001749BC File Offset: 0x00172BBC
		public o\u3000\u3000\u3002\u3002\u3000\u3000_\u3000O\u3000()
		{
			base.Load += this.ooo__O._o_o.;
			base.FormClosed += this.oO0.__OOO.;
			this.oO0.__OOO.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060036E6 RID: 14054 RVA: 0x00174A10 File Offset: 0x00172C10
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num7;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				C1FlexGrid c1FlexGrid = this.oO0.__OOO.();
				IL_11:
				num2 = 3;
				c1FlexGrid.Cols.DefaultSize = (int)Math.Round((double)c1FlexGrid.ClientSize.Width / (double)c1FlexGrid.Cols.Count);
				IL_44:
				num2 = 4;
				c1FlexGrid.Rows.DefaultSize = c1FlexGrid.Cols.DefaultSize;
				IL_5E:
				c1FlexGrid = null;
				IL_61:
				num2 = 6;
				string file = c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + "\\symbol.txt";
				IL_82:
				num2 = 7;
				if (!c.oo0o__o00O._.().FileSystem.FileExists(file))
				{
					goto IL_145;
				}
				IL_99:
				num2 = 8;
				string text = c.oo0o__o00O._.().FileSystem.ReadAllText(file, Encoding.Default);
				IL_B2:
				num2 = 9;
				C1FlexGrid c1FlexGrid2 = this.oO0.__OOO.();
				IL_BD:
				num2 = 10;
				int num3 = c1FlexGrid2.Rows.Count - 1;
				for (int i = 0; i <= num3; i++)
				{
					IL_D5:
					num2 = 11;
					int num4 = c1FlexGrid2.Cols.Count - 1;
					for (int j = 0; j <= num4; j++)
					{
						IL_ED:
						num2 = 12;
						int num5;
						c1FlexGrid2[i, j] = text[num5];
						IL_109:
						num2 = 13;
						num5++;
						IL_112:
						num2 = 14;
						if (num5 > text.Length - 1)
						{
							goto IL_15B;
						}
						IL_122:
						num2 = 16;
					}
					IL_131:
					num2 = 17;
				}
				IL_140:
				c1FlexGrid2 = null;
				goto IL_15B;
				IL_145:
				num2 = 20;
				MessageBox.Show("找不到文件Symbol.Txt", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_15B:
				goto IL_201;
				IL_160:
				int num6 = num7 + 1;
				num7 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num6);
				IL_1C2:
				goto IL_1F6;
				IL_1C4:
				num7 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_1D4:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num7 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1C4;
			}
			IL_1F6:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_201:
			if (num7 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060036E7 RID: 14055 RVA: 0x00174C44 File Offset: 0x00172E44
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			C1FlexGrid c1FlexGrid = this.oO0.__OOO.();
			if (c1FlexGrid.MouseCol >= 0 & c1FlexGrid.MouseRow >= 0)
			{
				this.oO0.__OOO.(c1FlexGrid[c1FlexGrid.MouseRow, c1FlexGrid.MouseCol].ToString());
			}
		}

		// Token: 0x060036E8 RID: 14056 RVA: 0x00174C94 File Offset: 0x00172E94
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				Process.Start("charmap.exe");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			base.Close();
		}

		// Token: 0x060036E9 RID: 14057 RVA: 0x00174CE8 File Offset: 0x00172EE8
		private void <<EMPTY_NAME>>(string A_0)
		{
			int num;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				int num3 = OO_00oOO.CurrentTable.foxGrid.Col;
				IL_19:
				num2 = 3;
				if (!(Main.O0.oOO00..ActiveControl is O0_OooO_o__))
				{
					goto IL_9B;
				}
				IL_2C:
				num2 = 4;
				O0_OooO_o__ o0_OooO_o__ = (O0_OooO_o__)Main.O0.oOO00..ActiveControl;
				IL_3F:
				num2 = 5;
				string columnName = o0_OooO_o__.Rows[o0_OooO_o__.Row].UserData.ToString();
				IL_60:
				num2 = 6;
				if (!OO_00oOO.CurrentTable.foxGrid.Cols.Contains(columnName))
				{
					goto IL_98;
				}
				IL_7A:
				num2 = 7;
				num3 = OO_00oOO.CurrentTable.foxGrid.Cols[columnName].Index;
				IL_98:
				o0_OooO_o__ = null;
				IL_9B:
				num2 = 9;
				oO0__0Oo0 oO0__0Oo = OO_00oOO.CurrentTable.foxGrid;
				IL_AA:
				num2 = 10;
				if (oO0__0Oo.Row == -1 || oO0__0Oo.Rows[oO0__0Oo.Row].DataIndex == -1)
				{
					goto IL_278;
				}
				IL_D8:
				num2 = 12;
				if (oO0__0Oo.Cols[num3].DataType != typeof(string))
				{
					goto IL_278;
				}
				IL_FC:
				num2 = 15;
				if (!oO0__0Oo.O__.0.(oO0__0Oo.Row, num3))
				{
					goto IL_278;
				}
				IL_113:
				oO0__0Oo = null;
				IL_116:
				num2 = 18;
				DataRow row = OO_00oOO.CurrentTable.View.oo_Oo_Oo._oo.().Row;
				IL_12F:
				num2 = 19;
				DataColumn dataColumn = OO_00oOO.CurrentTable.DataTable.DataCols[OO_00oOO.CurrentTable.foxGrid.Cols[num3].Name].BaseColumn;
				IL_167:
				num2 = 20;
				if (row.IsNull(dataColumn))
				{
					goto IL_197;
				}
				IL_175:
				num2 = 21;
				if (row[dataColumn].ToString().Length == dataColumn.MaxLength)
				{
					goto IL_278;
				}
				IL_197:
				num2 = 23;
				OO_00oOO.CurrentTable.O00O00oO.Oo0..oOoo0oOOo_._Oo.(new Oo_0OoOoO(OO_00oOO.CurrentTable, row, dataColumn.ColumnName));
				IL_1BC:
				num2 = 24;
				if (!row.IsNull(dataColumn))
				{
					goto IL_1D9;
				}
				IL_1CA:
				num2 = 25;
				row[dataColumn] = A_0;
				goto IL_1F9;
				IL_1D9:
				num2 = 27;
				row[dataColumn] = row[dataColumn].ToString() + A_0;
				IL_1F9:
				num2 = 28;
				RowColEventArgs rowColEventArgs = new RowColEventArgs(OO_00oOO.CurrentTable, new Row(OO_00oOO.CurrentTable, OO_00oOO.CurrentTable.View.oo_Oo_Oo._oo.()), OO_00oOO.CurrentTable.Cols[dataColumn.ColumnName], null);
				IL_238:
				num2 = 29;
				string a_ = "AfterEdit";
				IL_242:
				num2 = 30;
				O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.CurrentTable.DataTable.O.O00_O., a_, new object[]
				{
					rowColEventArgs
				}, false, OO_00oOO.CurrentTable.DataTable.Name, false);
				IL_278:
				goto IL_346;
				IL_27D:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_307:
				goto IL_33B;
				IL_309:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_319:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_309;
			}
			IL_33B:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_346:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060036EA RID: 14058 RVA: 0x00175060 File Offset: 0x00173260
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001698 RID: 5784
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001699 RID: 5785
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400169A RID: 5786
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}
