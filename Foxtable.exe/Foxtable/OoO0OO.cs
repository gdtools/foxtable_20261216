using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000079 RID: 121
	internal class OoO0OO : C1DropDownControl
	{
		// Token: 0x06000472 RID: 1138 RVA: 0x0001ECFA File Offset: 0x0001CEFA
		[CompilerGenerated]
		private virtual CustomCheckedListBox <<EMPTY_NAME>>()
		{
			return this.OO.0_.;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0001ED02 File Offset: 0x0001CF02
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(CustomCheckedListBox A_0)
		{
			this.OO.0_. = A_0;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0001ED0B File Offset: 0x0001CF0B
		[CompilerGenerated]
		private virtual o\u3000\u3002\u3000 <<EMPTY_NAME>>()
		{
			return this.OO.0_.;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0001ED14 File Offset: 0x0001CF14
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(o\u3000\u3002\u3000 A_0)
		{
			EventHandler value = new EventHandler(this.O.0__O_.);
			o\u3000\u3002\u3000 oo.0_. = this.OO.0_.;
			if (oo.0_. != null)
			{
				oo.0_..Disposed -= value;
			}
			this.OO.0_. = A_0;
			oo.0_. = this.OO.0_.;
			if (oo.0_. != null)
			{
				oo.0_..Disposed += value;
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0001ED58 File Offset: 0x0001CF58
		public OoO0OO()
		{
			base.DropDownOpened += this.OoO0_oO.__O_.;
			base.FontChanged += this.O.__o.;
			base.GotFocus += this.O__o_OoO__oo.o.;
			base.KeyDown += this.O.0__O_.;
			base.KeyPress += this.O.0__O_.;
			this.OO.0_. = ",";
			this.OO.0_. = true;
			this.ShowUpDownButtons = false;
			this.DataType = typeof(string);
			this.o._O.(new o\u3000\u3002\u3000());
			this.o_o.0OO___oo.(this.o_o.0OO___oo.().o_0oooo.0.());
			this.DropDownForm = this.o_o.0OO___oo.();
			base.VisualStyle = C1.Win.C1Input.VisualStyle.System;
			this.o_o.0OO___oo.().o_0oooo.0.().Font = this.Font;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0001EE33 File Offset: 0x0001D033
		protected virtual void <<EMPTY_NAME>>(ref Message A_0)
		{
			if (A_0.Msg != 770 || this.O.0__O_.())
			{
				base.WndProc(ref A_0);
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0001EE51 File Offset: 0x0001D051
		public string <<EMPTY_NAME>>()
		{
			return this.OO.0_.;
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0001EE59 File Offset: 0x0001D059
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.OO.0_. = A_0;
			this.o_o.0OO___oo.().o_0oooo.0.().Separator = A_0;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0001EE73 File Offset: 0x0001D073
		public bool <<EMPTY_NAME>>()
		{
			return this.OO.0_.;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0001EE7B File Offset: 0x0001D07B
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.OO.0_. = A_0;
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0001EE84 File Offset: 0x0001D084
		public CheckedListBox.ObjectCollection <<EMPTY_NAME>>()
		{
			return this.O.0__O_.().Items;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0001EE91 File Offset: 0x0001D091
		public string <<EMPTY_NAME>>()
		{
			return this.O.0__O_.().DisplayMember;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0001EE9E File Offset: 0x0001D09E
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.O.0__O_.().DisplayMember = A_0;
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0001EEAC File Offset: 0x0001D0AC
		public string <<EMPTY_NAME>>()
		{
			return this.O.0__O_.().ValueMember;
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0001EEB9 File Offset: 0x0001D0B9
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.O.0__O_.().ValueMember = A_0;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0001EEC7 File Offset: 0x0001D0C7
		public object <<EMPTY_NAME>>()
		{
			return this.O.0__O_.().DataSource;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0001EED4 File Offset: 0x0001D0D4
		public void <<EMPTY_NAME>>(object A_0)
		{
			string a_ = this.oOOO.o0_.();
			this.O.0__O_.().DataSource = RuntimeHelpers.GetObjectValue(A_0);
			this.O.o_oO0O_oO.(a_);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0001EF00 File Offset: 0x0001D100
		public bool <<EMPTY_NAME>>()
		{
			return this.O.0__O_.().MultiColumn;
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0001EF0D File Offset: 0x0001D10D
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.O.0__O_.().MultiColumn = A_0;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0001EF1B File Offset: 0x0001D11B
		public int <<EMPTY_NAME>>()
		{
			return this.O.0__O_.().ColumnWidth;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0001EF28 File Offset: 0x0001D128
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.O.0__O_.().ColumnWidth = A_0;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0001EF36 File Offset: 0x0001D136
		public int <<EMPTY_NAME>>()
		{
			return this.OO.0_.;
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0001EF3E File Offset: 0x0001D13E
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.OO.0_. = A_0;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0001EF47 File Offset: 0x0001D147
		public int <<EMPTY_NAME>>()
		{
			return this.O_.0.;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0001EF4F File Offset: 0x0001D14F
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.O_.0. = A_0;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0001EF58 File Offset: 0x0001D158
		public int <<EMPTY_NAME>>()
		{
			return this.OoOooo0o__O.oO.;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0001EF60 File Offset: 0x0001D160
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.OoOooo0o__O.oO. = A_0;
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0001EF6C File Offset: 0x0001D16C
		internal void <<EMPTY_NAME>>()
		{
			if (this.O0._o0OOo_o.() == 0)
			{
				this.o_o.0OO___oo.().Width = Math.Max(168, base.Width);
			}
			else
			{
				this.o_o.0OO___oo.().Width = Math.Max(131, this.O0._o0OOo_o.());
			}
			if (!this.O.0oO0_o_o_.())
			{
				int num = Math.Min(this.O.0oO0_o_o_.(), Math.Max(1, this.O.0__O_.().Items.Count));
				this.o_o.0OO___oo.().o_0oooo.0.().Height = this.o_o.0OO___oo.().o_0oooo.0.().ItemHeight * num + 4;
				this.o_o.0OO___oo.().Height = this.o_o.0OO___oo.().o_0oooo.0.().Height + 32;
				return;
			}
			if (this.O.0__O_.() > 0)
			{
				int num2 = (int)Convert.ToInt16(Math.Floor((double)(this.O.0__O_.() - 36) / (double)this.o_o.0OO___oo.().o_0oooo.0.().ItemHeight));
				num2 = Math.Max(1, num2);
				this.o_o.0OO___oo.().o_0oooo.0.().Height = this.o_o.0OO___oo.().o_0oooo.0.().ItemHeight * num2 + 4;
				this.o_o.0OO___oo.().Height = this.o_o.0OO___oo.().o_0oooo.0.().Height + 32;
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0001F0A0 File Offset: 0x0001D2A0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO.0_.();
			if (this.Value == null)
			{
				this.O.0__O_.().Value = "";
			}
			else
			{
				this.O.0__O_.().Value = this.Value.ToString();
			}
			this.o_o.0OO___oo.().Owner = null;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0001F0EF File Offset: 0x0001D2EF
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_o.0OO___oo.().o_0oooo.0.().Font = this.Font;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0001F107 File Offset: 0x0001D307
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO.0_.();
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0001F110 File Offset: 0x0001D310
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (!this.O.0__O_.() && A_1.KeyCode == Keys.Delete)
			{
				A_1.Handled = true;
				A_1.SuppressKeyPress = true;
			}
			if (A_1.KeyCode == Keys.Down)
			{
				if (base.Parent is oO0__0Oo0 && ((oO0__0Oo0)base.Parent).FinishEditing())
				{
					SendKeys.Send("{DOWN}");
					return;
				}
			}
			else if (A_1.KeyCode == Keys.Up && base.Parent is oO0__0Oo0 && ((oO0__0Oo0)base.Parent).FinishEditing())
			{
				SendKeys.Send("{UP}");
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0001F1A4 File Offset: 0x0001D3A4
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (!this.O.0__O_.())
			{
				A_1.Handled = true;
				A_1.KeyChar = '\0';
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x0001F1BC File Offset: 0x0001D3BC
		// (set) Token: 0x06000494 RID: 1172 RVA: 0x0001F1E2 File Offset: 0x0001D3E2
		public new object Value
		{
			get
			{
				object result;
				if (base.Value == DBNull.Value)
				{
					result = null;
				}
				else
				{
					result = base.Value;
				}
				return result;
			}
			set
			{
				base.Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0001F1F0 File Offset: 0x0001D3F0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!Main.O0.oOO00..Disposing && !Main.O0.oOO00..IsDisposed && !Main.O0.oOO00..OO._O0O00OO0_.)
			{
				string right = "";
				bool flag;
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (Operators.CompareString(table.Name, table.DataTable.Name, true) == 0)
						{
							try
							{
								foreach (object obj in ((IEnumerable)table.Grid.Cols))
								{
									Column column = (Column)obj;
									if (column.Editor == this && table.DataTable.DataCols[column.Name].OO._oOO0_OO. == this)
									{
										flag = true;
										right = table.DataTable.Name;
										table.DataTable.DataCols[column.Name].OO._oOO0_OO. = null;
										break;
									}
								}
							}
							finally
							{
								IEnumerator enumerator2;
								if (enumerator2 is IDisposable)
								{
									(enumerator2 as IDisposable).Dispose();
								}
							}
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				if (flag)
				{
					try
					{
						foreach (Table table2 in OO_00oOO.Tables)
						{
							if (Operators.CompareString(table2.DataTable.Name, right, true) == 0)
							{
								try
								{
									foreach (object obj2 in ((IEnumerable)table2.Grid.Cols))
									{
										Column column2 = (Column)obj2;
										if (column2.Editor == this)
										{
											column2.Editor = null;
											table2.Cols[column2.Name].o0._.();
										}
									}
								}
								finally
								{
									IEnumerator enumerator4;
									if (enumerator4 is IDisposable)
									{
										(enumerator4 as IDisposable).Dispose();
									}
								}
							}
						}
						return;
					}
					finally
					{
						IEnumerator<Table> enumerator3;
						if (enumerator3 != null)
						{
							enumerator3.Dispose();
						}
					}
				}
				try
				{
					foreach (Table table3 in OO_00oOO.Tables)
					{
						try
						{
							foreach (object obj3 in ((IEnumerable)table3.Grid.Cols))
							{
								Column column3 = (Column)obj3;
								if (column3.Editor == this)
								{
									column3.Editor = null;
									Col col = table3.Cols[column3.Name];
									if (Operators.CompareString(col.o.0_., "", true) > 0)
									{
										col.ComboList = col.o.0_.;
									}
									else if (Operators.CompareString(col.DataSource, "", true) > 0)
									{
										col.DataSource = col.DataSource;
									}
								}
							}
						}
						finally
						{
							IEnumerator enumerator6;
							if (enumerator6 is IDisposable)
							{
								(enumerator6 as IDisposable).Dispose();
							}
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator5;
					if (enumerator5 != null)
					{
						enumerator5.Dispose();
					}
				}
			}
		}

		// Token: 0x04000131 RID: 305
		private string <<EMPTY_NAME>>;

		// Token: 0x04000132 RID: 306
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000133 RID: 307
		private int <<EMPTY_NAME>>;

		// Token: 0x04000134 RID: 308
		private int <<EMPTY_NAME>>;

		// Token: 0x04000135 RID: 309
		private int <<EMPTY_NAME>>;

		// Token: 0x04000136 RID: 310
		[CompilerGenerated]
		private CustomCheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04000137 RID: 311
		[CompilerGenerated]
		private o\u3000\u3002\u3000 <<EMPTY_NAME>>;

		// Token: 0x04000138 RID: 312
		private const int <<EMPTY_NAME>> = 770;
	}
}
