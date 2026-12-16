using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003D8 RID: 984
	internal class O_0Oo_00o : C1DropDownControl, O_OoO
	{
		// Token: 0x0600402E RID: 16430 RVA: 0x001D351D File Offset: 0x001D171D
		[CompilerGenerated]
		private virtual CustomCheckedListBox <<EMPTY_NAME>>()
		{
			return this.O0.OOOo0o.;
		}

		// Token: 0x0600402F RID: 16431 RVA: 0x001D3528 File Offset: 0x001D1728
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(CustomCheckedListBox A_0)
		{
			ItemCheckEventHandler value = new ItemCheckEventHandler(this.ooOO00_0.0_O_.);
			EventHandler value2 = new EventHandler(this.ooOO00_0.0_O_.);
			ListControlConvertEventHandler value3 = new ListControlConvertEventHandler(this.ooOO00_0.0_O_.);
			CustomCheckedListBox o0.OOOo0o. = this.O0.OOOo0o.;
			if (o0.OOOo0o. != null)
			{
				o0.OOOo0o..ItemCheck -= value;
				o0.OOOo0o..SelectedIndexChanged -= value2;
				o0.OOOo0o..Format -= value3;
			}
			this.O0.OOOo0o. = A_0;
			o0.OOOo0o. = this.O0.OOOo0o.;
			if (o0.OOOo0o. != null)
			{
				o0.OOOo0o..ItemCheck += value;
				o0.OOOo0o..SelectedIndexChanged += value2;
				o0.OOOo0o..Format += value3;
			}
		}

		// Token: 0x06004030 RID: 16432 RVA: 0x001D35A4 File Offset: 0x001D17A4
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O_0Oo_00o.oo_oO___0__Oo A_0)
		{
			O_0Oo_00o.oo_oO___0__Oo oo_oO___0__Oo = this.o._O0o0.;
			O_0Oo_00o.oo_oO___0__Oo oo_oO___0__Oo2;
			do
			{
				oo_oO___0__Oo2 = oo_oO___0__Oo;
				O_0Oo_00o.oo_oO___0__Oo value = (O_0Oo_00o.oo_oO___0__Oo)Delegate.Combine(oo_oO___0__Oo2, A_0);
				oo_oO___0__Oo = Interlocked.CompareExchange<O_0Oo_00o.oo_oO___0__Oo>(ref this.o._O0o0., value, oo_oO___0__Oo2);
			}
			while (oo_oO___0__Oo != oo_oO___0__Oo2);
		}

		// Token: 0x06004031 RID: 16433 RVA: 0x001D35DC File Offset: 0x001D17DC
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O_0Oo_00o.oo_oO___0__Oo A_0)
		{
			O_0Oo_00o.oo_oO___0__Oo oo_oO___0__Oo = this.o._O0o0.;
			O_0Oo_00o.oo_oO___0__Oo oo_oO___0__Oo2;
			do
			{
				oo_oO___0__Oo2 = oo_oO___0__Oo;
				O_0Oo_00o.oo_oO___0__Oo value = (O_0Oo_00o.oo_oO___0__Oo)Delegate.Remove(oo_oO___0__Oo2, A_0);
				oo_oO___0__Oo = Interlocked.CompareExchange<O_0Oo_00o.oo_oO___0__Oo>(ref this.o._O0o0., value, oo_oO___0__Oo2);
			}
			while (oo_oO___0__Oo != oo_oO___0__Oo2);
		}

		// Token: 0x06004032 RID: 16434 RVA: 0x001D3614 File Offset: 0x001D1814
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O_0Oo_00o.OOoO A_0)
		{
			O_0Oo_00o.OOoO oooO = this.o._O0o0.;
			O_0Oo_00o.OOoO oooO2;
			do
			{
				oooO2 = oooO;
				O_0Oo_00o.OOoO value = (O_0Oo_00o.OOoO)Delegate.Combine(oooO2, A_0);
				oooO = Interlocked.CompareExchange<O_0Oo_00o.OOoO>(ref this.o._O0o0., value, oooO2);
			}
			while (oooO != oooO2);
		}

		// Token: 0x06004033 RID: 16435 RVA: 0x001D364C File Offset: 0x001D184C
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O_0Oo_00o.OOoO A_0)
		{
			O_0Oo_00o.OOoO oooO = this.o._O0o0.;
			O_0Oo_00o.OOoO oooO2;
			do
			{
				oooO2 = oooO;
				O_0Oo_00o.OOoO value = (O_0Oo_00o.OOoO)Delegate.Remove(oooO2, A_0);
				oooO = Interlocked.CompareExchange<O_0Oo_00o.OOoO>(ref this.o._O0o0., value, oooO2);
			}
			while (oooO != oooO2);
		}

		// Token: 0x06004034 RID: 16436 RVA: 0x001D3684 File Offset: 0x001D1884
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O_0Oo_00o.O_0_O0_oO A_0)
		{
			O_0Oo_00o.O_0_O0_oO o_0_O0_oO = this.o._O0o0.;
			O_0Oo_00o.O_0_O0_oO o_0_O0_oO2;
			do
			{
				o_0_O0_oO2 = o_0_O0_oO;
				O_0Oo_00o.O_0_O0_oO value = (O_0Oo_00o.O_0_O0_oO)Delegate.Combine(o_0_O0_oO2, A_0);
				o_0_O0_oO = Interlocked.CompareExchange<O_0Oo_00o.O_0_O0_oO>(ref this.o._O0o0., value, o_0_O0_oO2);
			}
			while (o_0_O0_oO != o_0_O0_oO2);
		}

		// Token: 0x06004035 RID: 16437 RVA: 0x001D36BC File Offset: 0x001D18BC
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O_0Oo_00o.O_0_O0_oO A_0)
		{
			O_0Oo_00o.O_0_O0_oO o_0_O0_oO = this.o._O0o0.;
			O_0Oo_00o.O_0_O0_oO o_0_O0_oO2;
			do
			{
				o_0_O0_oO2 = o_0_O0_oO;
				O_0Oo_00o.O_0_O0_oO value = (O_0Oo_00o.O_0_O0_oO)Delegate.Remove(o_0_O0_oO2, A_0);
				o_0_O0_oO = Interlocked.CompareExchange<O_0Oo_00o.O_0_O0_oO>(ref this.o._O0o0., value, o_0_O0_oO2);
			}
			while (o_0_O0_oO != o_0_O0_oO2);
		}

		// Token: 0x06004036 RID: 16438 RVA: 0x001D36F4 File Offset: 0x001D18F4
		internal O_0Oo_00o()
		{
			base.DropDownOpened += this.O0o._.;
			base.Enter += this.o0.__o0ooo.;
			base.FontChanged += this.O0O0oO._oo_.;
			base.GotFocus += this.oo0_0.o__.;
			base.KeyDown += this.o0oo._.;
			base.KeyPress += this.o0oo._.;
			this.O0.OOOo0o. = BooleanEnum.Default;
			this.o._O0o0. = ',';
			this.O0.OOOo0o. = true;
			this.OOOo0O0o__0.oo. = 11;
			this.ShowUpDownButtons = false;
			this.DataType = typeof(string);
			this.o._O0o0. = new o\u3000\u3002\u3000();
			this.oOOo.o.(this.o._O0o0..o_0oooo.0.());
			this.DropDownForm = this.o._O0o0.;
			this.o._O0o0..o_0oooo.0.().Font = this.Font;
			base.VisualStyle = VisualStyle.Custom;
			Main.O0.oOO00..o_._OO.(new object[]
			{
				this
			});
			base.EmptyAsNull = true;
			base.MaskInfo.ShowLiterals = ShowLiteralsEnum.WhenPrevFilled;
			base.MaskInfo.AutoTabWhenFilled = true;
			base.MaskInfo.EmptyAsNull = true;
			base.ErrorInfo.ShowErrorMessage = false;
			base.AutoSize = false;
			base.VerticalAlign = VerticalAlignEnum.Middle;
			base.Padding = new Padding(1, 2, 1, 1);
			this.DateTimeInput = false;
			this.NumericInput = false;
			base.ExitOnLeftRightKey = ExitOnLeftRightKey.Both;
			base.ExitOnLastChar = true;
		}

		// Token: 0x06004037 RID: 16439 RVA: 0x001D3871 File Offset: 0x001D1A71
		protected virtual void <<EMPTY_NAME>>(ref Message A_0)
		{
			if (A_0.Msg != 770 || this.O0O0oO._oo_.())
			{
				base.WndProc(ref A_0);
			}
		}

		// Token: 0x06004038 RID: 16440 RVA: 0x001D388F File Offset: 0x001D1A8F
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.O0.OOOo0o.;
		}

		// Token: 0x06004039 RID: 16441 RVA: 0x001D3897 File Offset: 0x001D1A97
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.O0.OOOo0o. = A_0;
			oooO0.O_0.Oo_00.(this, this.oo_oOO_._.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x0600403A RID: 16442 RVA: 0x001D38B8 File Offset: 0x001D1AB8
		public char <<EMPTY_NAME>>()
		{
			return this.o._O0o0.;
		}

		// Token: 0x0600403B RID: 16443 RVA: 0x001D38C0 File Offset: 0x001D1AC0
		public void <<EMPTY_NAME>>(char A_0)
		{
			this.o._O0o0. = A_0;
			this.o._O0o0..o_0oooo.0.().Separator = Conversions.ToString(A_0);
		}

		// Token: 0x0600403C RID: 16444 RVA: 0x001D38DF File Offset: 0x001D1ADF
		public bool <<EMPTY_NAME>>()
		{
			return this.O0.OOOo0o.;
		}

		// Token: 0x0600403D RID: 16445 RVA: 0x001D38E7 File Offset: 0x001D1AE7
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.O0.OOOo0o. = A_0;
		}

		// Token: 0x0600403E RID: 16446 RVA: 0x001D38F0 File Offset: 0x001D1AF0
		public CheckedListBox.ObjectCollection <<EMPTY_NAME>>()
		{
			return this.o0oo._.().Items;
		}

		// Token: 0x0600403F RID: 16447 RVA: 0x001D38FD File Offset: 0x001D1AFD
		public CheckedListBox.CheckedItemCollection <<EMPTY_NAME>>()
		{
			return this.o0oo._.().CheckedItems;
		}

		// Token: 0x06004040 RID: 16448 RVA: 0x001D390A File Offset: 0x001D1B0A
		public string <<EMPTY_NAME>>()
		{
			return this.o0oo._.().DisplayMember;
		}

		// Token: 0x06004041 RID: 16449 RVA: 0x001D3917 File Offset: 0x001D1B17
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.o0oo._.().DisplayMember = A_0;
		}

		// Token: 0x06004042 RID: 16450 RVA: 0x001D3925 File Offset: 0x001D1B25
		public string <<EMPTY_NAME>>()
		{
			return this.o0oo._.().ValueMember;
		}

		// Token: 0x06004043 RID: 16451 RVA: 0x001D3932 File Offset: 0x001D1B32
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.o0oo._.().ValueMember = A_0;
		}

		// Token: 0x06004044 RID: 16452 RVA: 0x001D3940 File Offset: 0x001D1B40
		public object <<EMPTY_NAME>>()
		{
			return this.o0oo._.().DataSource;
		}

		// Token: 0x06004045 RID: 16453 RVA: 0x001D3950 File Offset: 0x001D1B50
		public void <<EMPTY_NAME>>(object A_0)
		{
			string a_ = this.oo_oOO_._.();
			this.o0oo._.().DataSource = RuntimeHelpers.GetObjectValue(A_0);
			this.Oo0.O00Oo0O_0o.(a_);
		}

		// Token: 0x06004046 RID: 16454 RVA: 0x001D397C File Offset: 0x001D1B7C
		public bool <<EMPTY_NAME>>()
		{
			return this.o0oo._.().MultiColumn;
		}

		// Token: 0x06004047 RID: 16455 RVA: 0x001D3989 File Offset: 0x001D1B89
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0oo._.().MultiColumn = A_0;
		}

		// Token: 0x06004048 RID: 16456 RVA: 0x001D3997 File Offset: 0x001D1B97
		public int <<EMPTY_NAME>>()
		{
			return this.o0oo._.().ColumnWidth;
		}

		// Token: 0x06004049 RID: 16457 RVA: 0x001D39A4 File Offset: 0x001D1BA4
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o0oo._.().ColumnWidth = A_0;
		}

		// Token: 0x0600404A RID: 16458 RVA: 0x001D39B2 File Offset: 0x001D1BB2
		public int <<EMPTY_NAME>>()
		{
			return this.O0.OOOo0o.;
		}

		// Token: 0x0600404B RID: 16459 RVA: 0x001D39BA File Offset: 0x001D1BBA
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.O0.OOOo0o. = A_0;
		}

		// Token: 0x0600404C RID: 16460 RVA: 0x001D39C3 File Offset: 0x001D1BC3
		public int <<EMPTY_NAME>>()
		{
			return this.o0oo_.__.;
		}

		// Token: 0x0600404D RID: 16461 RVA: 0x001D39CB File Offset: 0x001D1BCB
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o0oo_.__. = A_0;
		}

		// Token: 0x0600404E RID: 16462 RVA: 0x001D39D4 File Offset: 0x001D1BD4
		public int <<EMPTY_NAME>>()
		{
			return this.OOOo0O0o__0.oo.;
		}

		// Token: 0x0600404F RID: 16463 RVA: 0x001D39DC File Offset: 0x001D1BDC
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.OOOo0O0o__0.oo. = A_0;
		}

		// Token: 0x06004050 RID: 16464 RVA: 0x001D39E5 File Offset: 0x001D1BE5
		public bool <<EMPTY_NAME>>()
		{
			return this.o0oo._.().CheckOnClick;
		}

		// Token: 0x06004051 RID: 16465 RVA: 0x001D39F2 File Offset: 0x001D1BF2
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0oo._.().CheckOnClick = A_0;
		}

		// Token: 0x06004052 RID: 16466 RVA: 0x001D3A00 File Offset: 0x001D1C00
		internal void <<EMPTY_NAME>>()
		{
			if (this.o_o_.0_O0oOO__.() == 0)
			{
				this.o._O0o0..Width = Math.Max(168, base.Width);
			}
			else
			{
				this.o._O0o0..Width = Math.Max(131, this.o_o_.0_O0oOO__.());
			}
			if (!this.O_OO_0O.oo.())
			{
				int num = Math.Min(this.O___O_OO_0.0.(), Math.Max(1, this.o0oo._.().Items.Count));
				this.o._O0o0..o_0oooo.0.().Height = this.o._O0o0..o_0oooo.0.().ItemHeight * num + 4;
				this.o._O0o0..Height = this.o._O0o0..o_0oooo.0.().Height + 32;
				return;
			}
			if (this.oo_oOO_._.() > 0)
			{
				float num2 = (float)this.o0oo._.().ItemHeight;
				if (num2 == 12f && this.o0oo._.().Font.Size != 9f)
				{
					num2 = this.o0oo._.().Font.Size / 9f * 12f;
				}
				int num3 = (int)Convert.ToInt16(Math.Floor((double)(this.oo_oOO_._.() - 36) / (double)this.o._O0o0..o_0oooo.0.().ItemHeight));
				num3 = Math.Max(1, num3);
				this.o._O0o0..o_0oooo.0.().Height = (int)Math.Round((double)(num2 * (float)num3 + 4f));
				this.o._O0o0..Height = this.o._O0o0..o_0oooo.0.().Height + 32;
			}
		}

		// Token: 0x06004053 RID: 16467 RVA: 0x001D3B80 File Offset: 0x001D1D80
		public int <<EMPTY_NAME>>()
		{
			int result;
			if (base.DroppedDown)
			{
				result = this.o0oo._.().SelectedIndex;
			}
			else if (this.Value == null)
			{
				result = -1;
			}
			else if (this.O_OO_0O.oo.() == null)
			{
				result = this.oo_oOO_._.().IndexOf(RuntimeHelpers.GetObjectValue(this.Value));
			}
			else
			{
				result = ((DataView)this.O_OO_0O.oo.()).Find(RuntimeHelpers.GetObjectValue(this.Value));
			}
			return result;
		}

		// Token: 0x06004054 RID: 16468 RVA: 0x001D3BF0 File Offset: 0x001D1DF0
		public void <<EMPTY_NAME>>(int A_0)
		{
			if (base.DroppedDown)
			{
				this.o0oo._.().SelectedIndex = A_0;
				return;
			}
			if (A_0 == -1)
			{
				this.Value = null;
				return;
			}
			if (this.o0oo._.().DataSource == null)
			{
				this.Value = RuntimeHelpers.GetObjectValue(this.o0oo._.().Items[A_0]);
				return;
			}
			this.Value = RuntimeHelpers.GetObjectValue(((DataView)this.O_OO_0O.oo.())[A_0][this.oo0o.o.()]);
		}

		// Token: 0x06004055 RID: 16469 RVA: 0x001D3C70 File Offset: 0x001D1E70
		public object <<EMPTY_NAME>>()
		{
			object result;
			if (base.DroppedDown)
			{
				int selectedIndex = this.o0oo._.().SelectedIndex;
				if (selectedIndex == -1)
				{
					result = null;
				}
				else if (this.O_OO_0O.oo.() == null)
				{
					result = this.o0oo._.().SelectedItem;
				}
				else
				{
					result = new DataRow(((DataView)this.O_OO_0O.oo.())[selectedIndex].Row);
				}
			}
			else
			{
				if (this.Value != null)
				{
					if (this.O_OO_0O.oo.() == null)
					{
						if (this.oo_oOO_._.().Contains(RuntimeHelpers.GetObjectValue(this.Value)))
						{
							return this.Value;
						}
					}
					else
					{
						int num = ((DataView)this.O_OO_0O.oo.()).Find(RuntimeHelpers.GetObjectValue(this.Value));
						if (num >= 0)
						{
							return new DataRow(((DataView)this.O_OO_0O.oo.())[num].Row);
						}
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x06004056 RID: 16470 RVA: 0x001D3D48 File Offset: 0x001D1F48
		public void <<EMPTY_NAME>>(object A_0)
		{
			if (base.DroppedDown)
			{
				if (A_0 == null)
				{
					this.o_o.oOOOO0Oo_.(-1);
					return;
				}
				if (this.O_OO_0O.oo.() == null)
				{
					if (this.oo_oOO_._.().Contains(RuntimeHelpers.GetObjectValue(A_0)))
					{
						this.o0oo._.().SelectedIndex = this.oo_oOO_._.().IndexOf(RuntimeHelpers.GetObjectValue(A_0));
						return;
					}
					DataRow dataRow = (DataRow)A_0;
					int num = ((DataView)this.O_OO_0O.oo.()).Find(RuntimeHelpers.GetObjectValue(dataRow[this.oo0o.o.()]));
					if (num >= 0)
					{
						this.o_o.oOOOO0Oo_.(num);
					}
					return;
				}
			}
			else
			{
				if (A_0 == null)
				{
					this.Value = null;
					return;
				}
				if (this.O_OO_0O.oo.() == null)
				{
					if (this.oo_oOO_._.().Contains(RuntimeHelpers.GetObjectValue(A_0)))
					{
						this.Value = RuntimeHelpers.GetObjectValue(A_0);
						return;
					}
				}
				else
				{
					DataRow dataRow2 = (DataRow)A_0;
					if (((DataView)this.O_OO_0O.oo.()).Find(RuntimeHelpers.GetObjectValue(dataRow2[this.oo0o.o.()])) >= 0)
					{
						this.Value = RuntimeHelpers.GetObjectValue(dataRow2[this.oo0o.o.()]);
					}
				}
			}
		}

		// Token: 0x06004057 RID: 16471 RVA: 0x001D3E54 File Offset: 0x001D2054
		public object <<EMPTY_NAME>>()
		{
			object result;
			if (this.O_OO_0O.oo.() == null)
			{
				result = this.oo0o.o.();
			}
			else
			{
				object objectValue = RuntimeHelpers.GetObjectValue(this.oo0o.o.());
				if (objectValue == null)
				{
					result = null;
				}
				else
				{
					result = ((DataRow)objectValue)[this.oo0o.o.()];
				}
			}
			return result;
		}

		// Token: 0x06004058 RID: 16472 RVA: 0x001D3E98 File Offset: 0x001D2098
		public void <<EMPTY_NAME>>(object A_0)
		{
			if (A_0 != null && this.O_OO_0O.oo.() != null)
			{
				int num = ((DataView)this.O_OO_0O.oo.()).Find(RuntimeHelpers.GetObjectValue(A_0));
				if (num >= 0)
				{
					A_0 = new DataRow(((DataView)this.O_OO_0O.oo.())[num].Row);
				}
				else
				{
					A_0 = null;
				}
			}
			this.oOO0OOoo_._0__.(RuntimeHelpers.GetObjectValue(A_0));
		}

		// Token: 0x06004059 RID: 16473 RVA: 0x001D3EFB File Offset: 0x001D20FB
		public bool <<EMPTY_NAME>>()
		{
			return this.o0oo._.().FormattingEnabled;
		}

		// Token: 0x0600405A RID: 16474 RVA: 0x001D3F08 File Offset: 0x001D2108
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0oo._.().FormattingEnabled = A_0;
		}

		// Token: 0x0600405B RID: 16475 RVA: 0x001D3F16 File Offset: 0x001D2116
		public void <<EMPTY_NAME>>(int A_0, bool A_1)
		{
			this.o0oo._.().SetItemChecked(A_0, A_1);
		}

		// Token: 0x0600405C RID: 16476 RVA: 0x001D3F25 File Offset: 0x001D2125
		public bool <<EMPTY_NAME>>(int A_0)
		{
			return this.o0oo._.().GetItemChecked(A_0);
		}

		// Token: 0x0600405D RID: 16477 RVA: 0x001D3F34 File Offset: 0x001D2134
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O_o_oo._.();
			if (this.Value == null)
			{
				this.o0oo._.().Value = "";
			}
			else
			{
				this.o0oo._.().Value = this.Value.ToString();
			}
			if (this.DropDownForm != null)
			{
				this.DropDownForm.Owner = null;
			}
		}

		// Token: 0x0600405E RID: 16478 RVA: 0x001D3F8B File Offset: 0x001D218B
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.oo_oOO_._.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x0600405F RID: 16479 RVA: 0x001D3FA5 File Offset: 0x001D21A5
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o._O0o0..o_0oooo.0.().Font = this.Font;
		}

		// Token: 0x06004060 RID: 16480 RVA: 0x001D3FC0 File Offset: 0x001D21C0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.DataBindings.Count > 0 && base.DataBindings[0].BindingManagerBase.Count == 0)
			{
				base.ReadOnly = true;
				return;
			}
			this.O_o_oo._.();
			oooO0.O_0.Oo_00.(this, this.oo_oOO_._.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06004061 RID: 16481 RVA: 0x001D4019 File Offset: 0x001D2219
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (!this.O0O0oO._oo_.() && A_1.KeyCode == Keys.Delete)
			{
				A_1.Handled = true;
				A_1.SuppressKeyPress = true;
			}
		}

		// Token: 0x06004062 RID: 16482 RVA: 0x001D403B File Offset: 0x001D223B
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (!this.O0O0oO._oo_.())
			{
				A_1.Handled = true;
				A_1.KeyChar = '\0';
			}
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06004063 RID: 16483 RVA: 0x001D4054 File Offset: 0x001D2254
		// (set) Token: 0x06004064 RID: 16484 RVA: 0x001D407A File Offset: 0x001D227A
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

		// Token: 0x06004065 RID: 16485 RVA: 0x001D4088 File Offset: 0x001D2288
		private void <<EMPTY_NAME>>(object A_0, ItemCheckEventArgs A_1)
		{
			O_0Oo_00o.oo_oO___0__Oo oo_oO___0__Oo = this.o._O0o0.;
			if (oo_oO___0__Oo != null)
			{
				oo_oO___0__Oo(this, A_1);
			}
		}

		// Token: 0x06004066 RID: 16486 RVA: 0x001D40A8 File Offset: 0x001D22A8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O_0Oo_00o.OOoO oooO = this.o._O0o0.;
			if (oooO != null)
			{
				oooO(this, A_1);
			}
		}

		// Token: 0x06004067 RID: 16487 RVA: 0x001D40C8 File Offset: 0x001D22C8
		private void <<EMPTY_NAME>>(object A_0, ListControlConvertEventArgs A_1)
		{
			O_0Oo_00o.O_0_O0_oO o_0_O0_oO = this.o._O0o0.;
			if (o_0_O0_oO != null)
			{
				o_0_O0_oO(this, A_1);
			}
		}

		// Token: 0x06004068 RID: 16488 RVA: 0x001D40E7 File Offset: 0x001D22E7
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.oo_oOO_._.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06004069 RID: 16489 RVA: 0x001D4101 File Offset: 0x001D2301
		// (set) Token: 0x0600406A RID: 16490 RVA: 0x001D4109 File Offset: 0x001D2309
		public object Value2
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x0600406B RID: 16491 RVA: 0x001D4117 File Offset: 0x001D2317
		public bool <<EMPTY_NAME>>()
		{
			return this.o0oo_.__.;
		}

		// Token: 0x0600406C RID: 16492 RVA: 0x001D411F File Offset: 0x001D231F
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0oo_.__. = A_0;
		}

		// Token: 0x04001A00 RID: 6656
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001A01 RID: 6657
		private char <<EMPTY_NAME>>;

		// Token: 0x04001A02 RID: 6658
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001A03 RID: 6659
		private int <<EMPTY_NAME>>;

		// Token: 0x04001A04 RID: 6660
		private int <<EMPTY_NAME>>;

		// Token: 0x04001A05 RID: 6661
		private int <<EMPTY_NAME>>;

		// Token: 0x04001A06 RID: 6662
		[CompilerGenerated]
		private CustomCheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04001A07 RID: 6663
		internal o\u3000\u3002\u3000 <<EMPTY_NAME>>;

		// Token: 0x04001A08 RID: 6664
		[CompilerGenerated]
		private O_0Oo_00o.oo_oO___0__Oo <<EMPTY_NAME>>;

		// Token: 0x04001A09 RID: 6665
		[CompilerGenerated]
		private O_0Oo_00o.OOoO <<EMPTY_NAME>>;

		// Token: 0x04001A0A RID: 6666
		[CompilerGenerated]
		private O_0Oo_00o.O_0_O0_oO <<EMPTY_NAME>>;

		// Token: 0x04001A0B RID: 6667
		private const int <<EMPTY_NAME>> = 770;

		// Token: 0x04001A0C RID: 6668
		private bool <<EMPTY_NAME>>;

		// Token: 0x020003D9 RID: 985
		// (Invoke) Token: 0x06004070 RID: 16496
		public delegate void oo_oO___0__Oo(object A_0, ItemCheckEventArgs A_1);

		// Token: 0x020003DA RID: 986
		// (Invoke) Token: 0x06004074 RID: 16500
		public delegate void OOoO(object A_0, EventArgs A_1);

		// Token: 0x020003DB RID: 987
		// (Invoke) Token: 0x06004078 RID: 16504
		public delegate void O_0_O0_oO(object A_0, ListControlConvertEventArgs A_1);
	}
}
