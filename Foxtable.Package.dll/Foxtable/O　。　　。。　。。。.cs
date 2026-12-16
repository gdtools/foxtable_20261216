using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000375 RID: 885
	[DesignerGenerated]
	internal partial class O\u3000\u3002\u3000\u3000\u3002\u3002\u3000\u3002\u3002\u3002 : Form
	{
		// Token: 0x060037DF RID: 14303 RVA: 0x0017C917 File Offset: 0x0017AB17
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.OoO0O.o000O. != null)
			{
				this.OoO0O.o000O..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x060037E0 RID: 14304 RVA: 0x0017C938 File Offset: 0x0017AB38
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0O.o_o0.(new C1Button());
			this.O.000ooOO.(new C1Button());
			this.oO_0_00.0OO0oo.(new O_Oo());
			this.oo00.0oo0_oO.(new C1Button());
			this.oo__o._00_00o.(new C1Button());
			this.oo_O.O_OO_O.(new C1Button());
			this.oO_0_00.0OO0oo.(new Label());
			this.oO_0_00.0OO0oo.(new C1ComboBox());
			base.SuspendLayout();
			this.oO00.oOo_.().Location = new Point(411, 400);
			this.oO00.oOo_.().Name = "Button1";
			this.oO00.oOo_.().Size = new Size(75, 23);
			this.oO00.oOo_.().TabIndex = 5;
			this.oO00.oOo_.().Text = "确定";
			this.oO00.oOo_.().UseVisualStyleBackColor = true;
			this.oo__o._00_00o.().DialogResult = DialogResult.Cancel;
			this.oo__o._00_00o.().Location = new Point(492, 400);
			this.oo__o._00_00o.().Name = "Button2";
			this.oo__o._00_00o.().Size = new Size(75, 23);
			this.oo__o._00_00o.().TabIndex = 6;
			this.oo__o._00_00o.().Text = "取消";
			this.oo__o._00_00o.().UseVisualStyleBackColor = true;
			this.oo__o._00_00o.().Location = new Point(15, 41);
			this.oo__o._00_00o.().Name = "StructureEditor1";
			this.oo__o._00_00o.().Size = new Size(552, 337);
			this.oo__o._00_00o.().TabIndex = 1;
			this.Oo0___0__o.oo.().Location = new Point(15, 400);
			this.Oo0___0__o.oo.().Name = "btnMoveUp";
			this.Oo0___0__o.oo.().Size = new Size(75, 23);
			this.Oo0___0__o.oo.().TabIndex = 2;
			this.Oo0___0__o.oo.().Text = "上移行";
			this.Oo0___0__o.oo.().UseVisualStyleBackColor = true;
			this.oO_0._.().Location = new Point(97, 400);
			this.oO_0._.().Name = "btnMoveDown";
			this.oO_0._.().Size = new Size(75, 23);
			this.oO_0._.().TabIndex = 3;
			this.oO_0._.().Text = "下移行";
			this.oO_0._.().UseVisualStyleBackColor = true;
			this.o._0OOOO0_.().Location = new Point(179, 400);
			this.o._0OOOO0_.().Name = "btnDelete";
			this.o._0OOOO0_.().Size = new Size(75, 23);
			this.o._0OOOO0_.().TabIndex = 4;
			this.o._0OOOO0_.().Text = "删除行";
			this.o._0OOOO0_.().UseVisualStyleBackColor = true;
			this.oo__o._00_00o.().AutoSize = true;
			this.oo__o._00_00o.().Location = new Point(15, 13);
			this.oo__o._00_00o.().Name = "Label1";
			this.oo__o._00_00o.().Size = new Size(71, 12);
			this.oo__o._00_00o.().TabIndex = 6;
			this.oo__o._00_00o.().Text = "选择数据源:";
			this.oo__o._00_00o.().DropDownStyle = DropDownStyle.DropDownList;
			this.oo__o._00_00o.().Location = new Point(97, 10);
			this.oo__o._00_00o.().Name = "cmbDatasource";
			this.oo__o._00_00o.().Size = new Size(201, 20);
			this.oo__o._00_00o.().TabIndex = 0;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(583, 435);
			base.Controls.Add(this.oo__o._00_00o.());
			base.Controls.Add(this.oo__o._00_00o.());
			base.Controls.Add(this.o._0OOOO0_.());
			base.Controls.Add(this.oO_0._.());
			base.Controls.Add(this.Oo0___0__o.oo.());
			base.Controls.Add(this.oo__o._00_00o.());
			base.Controls.Add(this.oo__o._00_00o.());
			base.Controls.Add(this.oO00.oOo_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "ooo.O.O.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "增加表";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060037E1 RID: 14305 RVA: 0x0017CDAA File Offset: 0x0017AFAA
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO_0_00.0OO0oo.;
		}

		// Token: 0x060037E2 RID: 14306 RVA: 0x0017CDB4 File Offset: 0x0017AFB4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOooo_._Oo0O.);
			C1Button c1Button = this.oO_0_00.0OO0oo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO_0_00.0OO0oo. = A_0;
			c1Button = this.oO_0_00.0OO0oo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060037E3 RID: 14307 RVA: 0x0017CDF7 File Offset: 0x0017AFF7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.0O_0.;
		}

		// Token: 0x060037E4 RID: 14308 RVA: 0x0017CDFF File Offset: 0x0017AFFF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O.0O_0. = A_0;
		}

		// Token: 0x060037E5 RID: 14309 RVA: 0x0017CE08 File Offset: 0x0017B008
		[CompilerGenerated]
		internal virtual O_Oo <<EMPTY_NAME>>()
		{
			return this.OoO0O.o000O.;
		}

		// Token: 0x060037E6 RID: 14310 RVA: 0x0017CE10 File Offset: 0x0017B010
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O_Oo A_0)
		{
			this.OoO0O.o000O. = A_0;
		}

		// Token: 0x060037E7 RID: 14311 RVA: 0x0017CE19 File Offset: 0x0017B019
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOO0Oo.o_.;
		}

		// Token: 0x060037E8 RID: 14312 RVA: 0x0017CE24 File Offset: 0x0017B024
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o._0OOOO0_.);
			C1Button ooo0Oo.o_. = this.OOO0Oo.o_.;
			if (ooo0Oo.o_. != null)
			{
				ooo0Oo.o_..Click -= value;
			}
			this.OOO0Oo.o_. = A_0;
			ooo0Oo.o_. = this.OOO0Oo.o_.;
			if (ooo0Oo.o_. != null)
			{
				ooo0Oo.o_..Click += value;
			}
		}

		// Token: 0x060037E9 RID: 14313 RVA: 0x0017CE67 File Offset: 0x0017B067
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0oooo_o0o._.;
		}

		// Token: 0x060037EA RID: 14314 RVA: 0x0017CE70 File Offset: 0x0017B070
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo._o0o_o.);
			C1Button c1Button = this.o0oooo_o0o._.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0oooo_o0o._. = A_0;
			c1Button = this.o0oooo_o0o._.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060037EB RID: 14315 RVA: 0x0017CEB3 File Offset: 0x0017B0B3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.O0O_0o_oO.;
		}

		// Token: 0x060037EC RID: 14316 RVA: 0x0017CEBC File Offset: 0x0017B0BC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO.0_0o_oO_o.);
			C1Button c1Button = this.o.O0O_0o_oO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.O0O_0o_oO. = A_0;
			c1Button = this.o.O0O_0o_oO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060037ED RID: 14317 RVA: 0x0017CEFF File Offset: 0x0017B0FF
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO_0_00.0OO0oo.;
		}

		// Token: 0x060037EE RID: 14318 RVA: 0x0017CF07 File Offset: 0x0017B107
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO_0_00.0OO0oo. = A_0;
		}

		// Token: 0x060037EF RID: 14319 RVA: 0x0017CF10 File Offset: 0x0017B110
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.oO_0_00.0OO0oo.;
		}

		// Token: 0x060037F0 RID: 14320 RVA: 0x0017CF18 File Offset: 0x0017B118
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.oOo0._.);
			C1ComboBox c1ComboBox = this.oO_0_00.0OO0oo.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.oO_0_00.0OO0oo. = A_0;
			c1ComboBox = this.oO_0_00.0OO0oo.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x060037F1 RID: 14321 RVA: 0x0017CF5C File Offset: 0x0017B15C
		public O\u3000\u3002\u3000\u3000\u3002\u3002\u3000\u3002\u3002\u3002()
		{
			base.Load += this.oO00.oOo_.;
			base.FormClosed += this.oOo0._.;
			this.oo__o._00_00o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060037F2 RID: 14322 RVA: 0x0017CFB0 File Offset: 0x0017B1B0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num4;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				string text = "";
				IL_0F:
				num2 = 3;
				if (this.oo__o._00_00o.().Ooo.0_0oOo_..Rows.Count != 0)
				{
					goto IL_36;
				}
				IL_28:
				num2 = 4;
				base.DialogResult = DialogResult.OK;
				goto IL_6A3;
				IL_36:
				num2 = 6;
				IEnumerator enumerator = this.oo__o._00_00o.().Ooo.0_0oOo_..Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow = (DataRow)obj;
					IL_5F:
					num2 = 7;
					if (dataRow.IsNull("列名") || Operators.CompareString(Conversions.ToString(dataRow["列名"]), "", true) == 0)
					{
						IL_8D:
						num2 = 8;
						MessageBox.Show("请输入列名！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						goto IL_6A3;
					}
					IL_A7:
					num2 = 10;
				}
				IL_B3:
				num2 = 11;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_CB:
				num2 = 12;
				o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u = new o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002("", "");
				IL_DF:
				num2 = 13;
				o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.oo0OO000OO._.(true);
				IL_EA:
				num2 = 14;
				if (o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.ShowDialog() != DialogResult.OK)
				{
					goto IL_6A3;
				}
				IL_FA:
				num2 = 15;
				text = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.();
				IL_105:
				num2 = 16;
				string text2 = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.OOO_.o.();
				IL_111:
				num2 = 19;
				if (!this.OoO0O.o000O.)
				{
					goto IL_3FF;
				}
				IL_11F:
				num2 = 20;
				foreach (DataRow dataRow2 in this.oo__o._00_00o.().Ooo.0_0oOo_..Select("", "ID", DataViewRowState.CurrentRows))
				{
					IL_14F:
					num2 = 21;
					DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()];
					IL_168:
					num2 = 22;
					DataRow dataRow3 = dataTable.NewRow();
					IL_174:
					num2 = 23;
					dataRow3["Table"] = text;
					IL_184:
					num2 = 24;
					dataRow3["Column"] = RuntimeHelpers.GetObjectValue(dataRow2["列名"]);
					IL_1A4:
					num2 = 25;
					dataRow3["DataType"] = (ColumnDataTypeEnum)Conversions.ToInteger(dataRow2["类型"]);
					IL_1C9:
					num2 = 26;
					if (!dataRow2.IsNull("长度"))
					{
						IL_1DA:
						num2 = 27;
						dataRow3["MaxLength"] = Conversions.ToInteger(dataRow2["长度"]);
					}
					IL_1FF:
					num2 = 28;
					dataRow3["Expression"] = "";
					IL_213:
					num2 = 29;
					if (!dataRow2.IsNull("标题"))
					{
						IL_227:
						num2 = 30;
						DataRow dataRow4 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
						{
							text,
							dataRow2["列名"]
						});
						IL_263:
						num2 = 31;
						if (dataRow4 == null)
						{
							IL_26A:
							num2 = 32;
							dataRow4 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].NewRow();
							IL_288:
							num2 = 33;
							dataRow4["Table"] = text;
							IL_298:
							num2 = 34;
							dataRow4["Column"] = RuntimeHelpers.GetObjectValue(dataRow2["列名"]);
							IL_2B8:
							num2 = 35;
							O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Add(dataRow4);
						}
						IL_2DB:
						num2 = 36;
						dataRow4["Config"] = "Caption\v" + Conversions.ToString(dataRow2["标题"]);
					}
					IL_305:
					num2 = 37;
					dataTable.Rows.Add(dataRow3);
					IL_316:
					dataTable = null;
					IL_319:
					num2 = 39;
				}
				IL_32D:
				num2 = 40;
				DataTable dataTable2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.O_oo.()];
				IL_346:
				num2 = 41;
				DataRow dataRow5 = dataTable2.NewRow();
				IL_352:
				num2 = 42;
				dataRow5["Name"] = text;
				IL_362:
				num2 = 43;
				dataTable2.Rows.Add(dataRow5);
				IL_373:
				num2 = 44;
				OooOOo.O0o_ooo.o.(dataRow5, O00O0_oo_.O_._0o_Oo0.(), O00O0_oo_.o0._OO.(), OO_00oOO.DataTables, true);
				IL_38D:
				num2 = 45;
				OO_00oOO.DataTables[text].Oo0O._.();
				IL_3A0:
				dataTable2 = null;
				IL_3A3:
				num2 = 47;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()], true);
				IL_3C0:
				num2 = 48;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.O_oo.()], true);
				IL_3DD:
				num2 = 49;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()], true);
				goto IL_5D5;
				IL_3FF:
				num2 = 51;
				if (this.oo__o._00_00o.().SelectedIndex != 0)
				{
					goto IL_422;
				}
				IL_40F:
				num2 = 52;
				OOoOO__0_O_0O oooOO__0_O_0O = new OOoOO__0_O_0O(O00O0_oo_.O_._0o_Oo0.(), false, true);
				goto IL_455;
				IL_422:
				num2 = 54;
				OleDbConnection a_ = O00O0_oo_.O.o0o_.()[this.oo__o._00_00o.().SelectedItem.ToString()];
				IL_441:
				num2 = 55;
				oooOO__0_O_0O = new OOoOO__0_O_0O(a_, O__OO0__O.oO_OO0.OOoOO.(a_), false);
				IL_455:
				num2 = 56;
				if (!OooOOoOOo.oooOoo.Oo.(oooOO__0_O_0O, this.oo__o._00_00o.().Ooo.0_0oOo_., text, ""))
				{
					goto IL_6A3;
				}
				IL_475:
				num2 = 58;
				oooOO__0_O_0O.O_.oO0_0oOOOOO.(true, false);
				IL_482:
				num2 = 59;
				if (this.oo__o._00_00o.().SelectedIndex != 0)
				{
					goto IL_4CA;
				}
				IL_492:
				num2 = 60;
				OooOOo.o_o_.O_.(O00O0_oo_.O_._0o_Oo0.(), OO_00oOO.DataTables, O00O0_oo_.o0._OO.(), "~TMPCLP" + text, true, OO_00oOO.User, O00O0_oo_.O___.O_0OoO., O00O0_oo_.O_._0o_Oo0.(), false);
				goto IL_5C2;
				IL_4CA:
				num2 = 62;
				DataRow dataRow6 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].NewRow();
				IL_4E8:
				num2 = 63;
				dataRow6["Type"] = OtherTableTypeEnum.Table;
				IL_4FD:
				num2 = 64;
				dataRow6["Name"] = text;
				IL_50D:
				num2 = 65;
				OuterTableSetting outerTableSetting = new OuterTableSetting();
				IL_517:
				num2 = 66;
				outerTableSetting.SourceTable = text;
				IL_522:
				num2 = 67;
				dataRow6["DataSource"] = this.oo__o._00_00o.().SelectedItem.ToString();
				IL_541:
				num2 = 68;
				dataRow6["Property"] = O__OO0__O.O.__.(outerTableSetting, false, '\v', false);
				IL_55B:
				num2 = 69;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].Rows.Add(dataRow6);
				IL_57E:
				num2 = 70;
				OooOOoOOo.oO.Oo_OO.(dataRow6);
				IL_588:
				num2 = 71;
				OooOOo.O0o_ooo.o.(dataRow6, O00O0_oo_.O.o0o_.(), O00O0_oo_.oo___O0OO.0.(), O00O0_oo_.Oooo.0_o_O.(), O00O0_oo_.O_._0o_Oo0.(), O00O0_oo_.o0._OO.(), OO_00oOO.DataTables, OO_00oOO.User, O00O0_oo_.O___.O_0OoO., O00O0_oo_.O_._0o_Oo0.(), true, false, null);
				IL_5C2:
				num2 = 72;
				OO_00oOO.DataTables[text].Oo0O._.();
				IL_5D5:
				num2 = 73;
				OO_00oOO.DataTables[text].Caption = text2;
				IL_5EA:
				num2 = 74;
				OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[text]);
				IL_602:
				num2 = 75;
				Main.O0.oOO00..O.0o_Oo0__.(text, true, false);
				IL_612:
				num2 = 76;
				Main.O0.oOO00..oO00_.O.().SelectedIndex = Main.O0.oOO00..oO00_.O.().TabPages.Count - 1;
				IL_63A:
				num2 = 77;
				if (Operators.CompareString(text2, "", true) <= 0 && !O00O0_oo_.O__o00o0.Ooo..DevelopByCreater)
				{
					goto IL_68A;
				}
				IL_659:
				num2 = 78;
				OO_00oOO.DataTables[text].Developer = OO_00oOO.User.Name;
				IL_676:
				num2 = 79;
				OO_00oOO.DataTables[text].o0O_oO0._.(false);
				IL_68A:
				num2 = 80;
				O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
				IL_699:
				num2 = 81;
				base.DialogResult = DialogResult.OK;
				IL_6A3:
				goto IL_83D;
				IL_6A8:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_7FE:
				goto IL_832;
				IL_800:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_810:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_800;
			}
			IL_832:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_83D:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060037F3 RID: 14323 RVA: 0x0017D820 File Offset: 0x0017BA20
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OoO0O.o000O.)
			{
				this.oo__o._00_00o.().Ooo.0_0oOo_. = false;
			}
			else
			{
				this.oo__o._00_00o.().Ooo.0_0oOo_. = true;
			}
			this.oo__o._00_00o.().O__o_.OoOo.();
			OooOOoOOo.OOO._OO_.(this.oo__o._00_00o.().Ooo.0_0oOo_.);
			this.oo__o._00_00o.().Items.Add("内部数据源");
			DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()];
			try
			{
				foreach (object obj in dataTable.Rows)
				{
					string text = ((DataRow)obj)["Name"].ToString();
					if (O00O0_oo_.O.o0o_.().ContainsKey(text) && (OO_00oOO.Connections[text].SourceType == 1 || OO_00oOO.Connections[text].SourceType == 2))
					{
						this.oo__o._00_00o.().Items.Add(text);
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			this.oo__o._00_00o.().SelectedIndex = 0;
		}

		// Token: 0x060037F4 RID: 14324 RVA: 0x0017D940 File Offset: 0x0017BB40
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo__o._00_00o.().ooOO_.oO0.();
		}

		// Token: 0x060037F5 RID: 14325 RVA: 0x0017D94D File Offset: 0x0017BB4D
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo__o._00_00o.().ooOO0o0o.o_.();
		}

		// Token: 0x060037F6 RID: 14326 RVA: 0x0017D95A File Offset: 0x0017BB5A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo__o._00_00o.().o_O00oo___.0O.();
		}

		// Token: 0x060037F7 RID: 14327 RVA: 0x0017D968 File Offset: 0x0017BB68
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo__o._00_00o.().SelectedIndex == 0)
			{
				this.oo__o._00_00o.().Ooo.0_0oOo_. = true;
			}
			else
			{
				OleDbConnection a_ = O00O0_oo_.O.o0o_.()[this.oo__o._00_00o.().SelectedItem.ToString()];
				this.oo__o._00_00o.().Ooo.0_0oOo_. = !O__OO0__O.oO_OO0.OOoOO.(a_);
			}
			this.oo__o._00_00o.().O.oo0_0O.();
		}

		// Token: 0x060037F8 RID: 14328 RVA: 0x0017D9CA File Offset: 0x0017BBCA
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400170E RID: 5902
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400170F RID: 5903
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001710 RID: 5904
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001711 RID: 5905
		[CompilerGenerated]
		private O_Oo <<EMPTY_NAME>>;

		// Token: 0x04001712 RID: 5906
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001713 RID: 5907
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001714 RID: 5908
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001715 RID: 5909
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001716 RID: 5910
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001717 RID: 5911
		internal bool <<EMPTY_NAME>>;
	}
}
