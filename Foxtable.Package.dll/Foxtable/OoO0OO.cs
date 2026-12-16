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
	// Token: 0x0200006C RID: 108
	internal class OoO0OO : C1DropDownControl
	{
		// Token: 0x0600039B RID: 923 RVA: 0x0000C1EA File Offset: 0x0000A3EA
		[CompilerGenerated]
		private virtual CustomCheckedListBox <<EMPTY_NAME>>()
		{
			return this.OO.0_.;
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0000C1F2 File Offset: 0x0000A3F2
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(CustomCheckedListBox A_0)
		{
			this.OO.0_. = A_0;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000C1FB File Offset: 0x0000A3FB
		[CompilerGenerated]
		private virtual o\u3000\u3002\u3000 <<EMPTY_NAME>>()
		{
			return this.OO.0_.;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0000C204 File Offset: 0x0000A404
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

		// Token: 0x0600039F RID: 927 RVA: 0x0000C248 File Offset: 0x0000A448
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

		// Token: 0x060003A0 RID: 928 RVA: 0x0000C323 File Offset: 0x0000A523
		protected virtual void <<EMPTY_NAME>>(ref Message A_0)
		{
			if (A_0.Msg != 770 || this.O.0__O_.())
			{
				base.WndProc(ref A_0);
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0000C341 File Offset: 0x0000A541
		public string <<EMPTY_NAME>>()
		{
			return this.OO.0_.;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0000C349 File Offset: 0x0000A549
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.OO.0_. = A_0;
			this.o_o.0OO___oo.().o_0oooo.0.().Separator = A_0;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0000C363 File Offset: 0x0000A563
		public bool <<EMPTY_NAME>>()
		{
			return this.OO.0_.;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0000C36B File Offset: 0x0000A56B
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.OO.0_. = A_0;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000C374 File Offset: 0x0000A574
		public CheckedListBox.ObjectCollection <<EMPTY_NAME>>()
		{
			return this.O.0__O_.().Items;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000C381 File Offset: 0x0000A581
		public string <<EMPTY_NAME>>()
		{
			return this.O.0__O_.().DisplayMember;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0000C38E File Offset: 0x0000A58E
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.O.0__O_.().DisplayMember = A_0;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000C39C File Offset: 0x0000A59C
		public string <<EMPTY_NAME>>()
		{
			return this.O.0__O_.().ValueMember;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000C3A9 File Offset: 0x0000A5A9
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.O.0__O_.().ValueMember = A_0;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0000C3B7 File Offset: 0x0000A5B7
		public object <<EMPTY_NAME>>()
		{
			return this.O.0__O_.().DataSource;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000C3C4 File Offset: 0x0000A5C4
		public void <<EMPTY_NAME>>(object A_0)
		{
			string a_ = this.oOOO.o0_.();
			this.O.0__O_.().DataSource = RuntimeHelpers.GetObjectValue(A_0);
			this.O.o_oO0O_oO.(a_);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000C3F0 File Offset: 0x0000A5F0
		public bool <<EMPTY_NAME>>()
		{
			return this.O.0__O_.().MultiColumn;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000C3FD File Offset: 0x0000A5FD
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.O.0__O_.().MultiColumn = A_0;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0000C40B File Offset: 0x0000A60B
		public int <<EMPTY_NAME>>()
		{
			return this.O.0__O_.().ColumnWidth;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000C418 File Offset: 0x0000A618
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.O.0__O_.().ColumnWidth = A_0;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000C426 File Offset: 0x0000A626
		public int <<EMPTY_NAME>>()
		{
			return this.OO.0_.;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000C42E File Offset: 0x0000A62E
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.OO.0_. = A_0;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000C437 File Offset: 0x0000A637
		public int <<EMPTY_NAME>>()
		{
			return this.O_.0.;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000C43F File Offset: 0x0000A63F
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.O_.0. = A_0;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0000C448 File Offset: 0x0000A648
		public int <<EMPTY_NAME>>()
		{
			return this.OoOooo0o__O.oO.;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0000C450 File Offset: 0x0000A650
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.OoOooo0o__O.oO. = A_0;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0000C45C File Offset: 0x0000A65C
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

		// Token: 0x060003B7 RID: 951 RVA: 0x0000C590 File Offset: 0x0000A790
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

		// Token: 0x060003B8 RID: 952 RVA: 0x0000C5DF File Offset: 0x0000A7DF
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_o.0OO___oo.().o_0oooo.0.().Font = this.Font;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0000C5F7 File Offset: 0x0000A7F7
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO.0_.();
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0000C600 File Offset: 0x0000A800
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

		// Token: 0x060003BB RID: 955 RVA: 0x0000C694 File Offset: 0x0000A894
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (!this.O.0__O_.())
			{
				A_1.Handled = true;
				A_1.KeyChar = '\0';
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0000C6AC File Offset: 0x0000A8AC
		// (set) Token: 0x060003BD RID: 957 RVA: 0x0000C6D2 File Offset: 0x0000A8D2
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

		// Token: 0x060003BE RID: 958 RVA: 0x0000C6E0 File Offset: 0x0000A8E0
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

		// Token: 0x040000C6 RID: 198
		private string <<EMPTY_NAME>>;

		// Token: 0x040000C7 RID: 199
		private bool <<EMPTY_NAME>>;

		// Token: 0x040000C8 RID: 200
		private int <<EMPTY_NAME>>;

		// Token: 0x040000C9 RID: 201
		private int <<EMPTY_NAME>>;

		// Token: 0x040000CA RID: 202
		private int <<EMPTY_NAME>>;

		// Token: 0x040000CB RID: 203
		[CompilerGenerated]
		private CustomCheckedListBox <<EMPTY_NAME>>;

		// Token: 0x040000CC RID: 204
		[CompilerGenerated]
		private o\u3000\u3002\u3000 <<EMPTY_NAME>>;

		// Token: 0x040000CD RID: 205
		private const int <<EMPTY_NAME>> = 770;
	}
}
